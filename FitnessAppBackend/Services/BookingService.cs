using FitnessAppBackend.Domain.Models;
using FitnessAppBackend.Filters;
using FitnessAppBackend.Members;
using FluentValidation;
using FluentValidation.Results;
using Magicalizer.Domain;
using Magicalizer.Domain.Services;
using Magicalizer.Domain.Services.Abstractions;
using Microsoft.EntityFrameworkCore;
using Platformus.Core.Data.Extensions;

namespace FitnessAppBackend.Services;

/// <summary>
/// Booking service. It replaces the standard service of Magicalizer (it's found as the implementation of the service
/// interface) with the rules of the studio: a member books a place in a future session for themselves, once, while
/// there are free places, and cancels only their own bookings before the session starts. The number of the booked
/// places of the session is changed with the bookings. The members get only their own bookings (see
/// <see cref="BookingPrefilter"/>).
/// </summary>
public class BookingService : Service<int, Data.Entities.Booking, Booking, BookingFilter>
{
  private readonly CurrentUser currentUser;

  /// <summary>
  /// Creates the service.
  /// </summary>
  public BookingService(DbContext dbContext, CurrentUser currentUser, IEnumerable<IQueryPrefilter<Data.Entities.Booking, BookingFilter>>? queryPrefilters = null, IValidator<Booking>? validator = null) : base(dbContext, queryPrefilters, validator)
  {
    this.currentUser = currentUser;
  }

  /// <inheritdoc/>
  /// <remarks>
  /// The booking is made for the current member (the staff can make it for anyone).
  /// </remarks>
  /// <exception cref="ValidationException">The session can't be booked.</exception>
  public override async Task<Booking> CreateAsync(Booking booking, CancellationToken cancellationToken = default)
  {
    if (!this.currentUser.IsStaff || booking.User == null)
      booking.User = new Platformus.Core.Domain.Models.User { Id = this.currentUser.Id ?? throw new InvalidOperationException("The user isn't authenticated.") };

    booking.Created = DateTime.UtcNow;

    int sessionId = booking.Session?.Id ?? 0;
    int userId = booking.User.Id;
    Data.Entities.Session? session = await this.dbContext.Set<Data.Entities.Session>().AsNoTracking().FirstOrDefaultAsync(s => s.Id == sessionId, cancellationToken);

    if (session == null)
      throw Invalid("Session", "The session is not found.");

    if (session.Starts <= DateTime.UtcNow)
      throw Invalid("Session", "The session has already started.");

    if (await this.dbContext.Set<Data.Entities.Booking>().AnyAsync(b => b.SessionId == sessionId && b.UserId == userId, cancellationToken))
      throw Invalid("Session", "The session is already booked.");

    Booking? created = null;

    try
    {
      await this.dbContext.InTransactionAsync(async () => {
        // The place is taken only if there is a free one, in one statement, so two members can't take the last place.
        int updated = await this.dbContext.Set<Data.Entities.Session>()
          .Where(s => s.Id == sessionId && s.BookingCount < s.Capacity)
          .ExecuteUpdateAsync(s => s.SetProperty(x => x.BookingCount, x => x.BookingCount + 1), cancellationToken);

        if (updated == 0)
          throw Invalid("Session", "There are no free places.");

        created = await base.CreateAsync(booking, cancellationToken);
      }, cancellationToken);
    }

    // The same member can book the session twice at the same time (e.g. a double tap): both pass the check above, and
    // the second one hits the unique index. The transaction is rolled back then (with the taken place), so it's the
    // same error as the check gives.
    catch (DbUpdateException)
    {
      if (await this.dbContext.Set<Data.Entities.Booking>().AnyAsync(b => b.SessionId == sessionId && b.UserId == userId, cancellationToken))
        throw Invalid("Session", "The session is already booked.");

      throw;
    }

    return created!;
  }

  /// <inheritdoc/>
  /// <remarks>
  /// A member cancels only their own booking (the others aren't found for them) before the session starts.
  /// </remarks>
  /// <exception cref="ValidationException">The session has already started.</exception>
  public override async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
  {
    Booking? booking = await this.GetByIdAsync(id, [new InclusionBuilder<Booking>().Add(b => b.Session).Build()], cancellationToken);

    if (booking == null)
      return;

    if (!this.currentUser.IsStaff && booking.Session!.Starts <= DateTime.UtcNow)
      throw Invalid("Session", "The session has already started, the booking can't be canceled.");

    await this.dbContext.InTransactionAsync(async () => {
      await base.DeleteAsync(id, cancellationToken);
      await this.dbContext.Set<Data.Entities.Session>()
        .Where(s => s.Id == booking.Session!.Id && s.BookingCount > 0)
        .ExecuteUpdateAsync(s => s.SetProperty(x => x.BookingCount, x => x.BookingCount - 1), cancellationToken);
    }, cancellationToken);
  }

  private static ValidationException Invalid(string propertyName, string message)
  {
    return new ValidationException([new ValidationFailure(propertyName, message)]);
  }
}
