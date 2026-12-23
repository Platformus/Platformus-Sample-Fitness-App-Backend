using FitnessAppBackend.Domain.Models;
using FitnessAppBackend.Filters;
using FluentValidation;
using Magicalizer.Domain.Services;
using Magicalizer.Domain.Services.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace FitnessAppBackend.Services;

/// <summary>
/// Session service. It replaces the standard service of Magicalizer (it's found as the implementation of the service
/// interface): the number of the booked places is kept by the bookings only (see <see cref="BookingService"/>), so it
/// isn't taken from the admin panel or the API.
/// </summary>
public class SessionService : Service<int, Data.Entities.Session, Session, SessionFilter>
{
  /// <summary>
  /// Creates the service.
  /// </summary>
  public SessionService(DbContext dbContext, IEnumerable<IQueryPrefilter<Data.Entities.Session, SessionFilter>>? queryPrefilters = null, IValidator<Session>? validator = null) : base(dbContext, queryPrefilters, validator)
  {
  }

  /// <inheritdoc/>
  /// <remarks>
  /// A new session has no bookings.
  /// </remarks>
  public override Task<Session> CreateAsync(Session session, CancellationToken cancellationToken = default)
  {
    session.BookingCount = 0;
    return base.CreateAsync(session, cancellationToken);
  }

  /// <inheritdoc/>
  /// <remarks>
  /// Keeps the number of the booked places of the session.
  /// </remarks>
  public override async Task EditAsync(Session session, CancellationToken cancellationToken = default)
  {
    session.BookingCount = await this.dbContext.Set<Data.Entities.Session>().Where(s => s.Id == session.Id).Select(s => s.BookingCount).FirstOrDefaultAsync(cancellationToken);
    await base.EditAsync(session, cancellationToken);
  }
}
