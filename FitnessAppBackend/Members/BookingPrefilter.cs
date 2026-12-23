using FitnessAppBackend.Filters;
using Magicalizer.Domain.Services.Abstractions;

namespace FitnessAppBackend.Members;

/// <summary>
/// Restricts the bookings to the own ones of the member (the "My schedule" of the app), the staff gets all of them.
/// It's applied to every query of the bookings before the filter of the request, so a member can't get others' bookings
/// with any filter or ID.
/// </summary>
public class BookingPrefilter : IQueryPrefilter<Data.Entities.Booking, BookingFilter>
{
  private readonly CurrentUser currentUser;

  /// <summary>
  /// Creates the prefilter.
  /// </summary>
  public BookingPrefilter(CurrentUser currentUser)
  {
    this.currentUser = currentUser;
  }

  /// <inheritdoc/>
  public IQueryable<Data.Entities.Booking> Apply(IQueryable<Data.Entities.Booking> query, BookingFilter? filter)
  {
    if (this.currentUser.IsStaff)
      return query;

    int? userId = this.currentUser.Id;

    return query.Where(b => b.UserId == userId);
  }
}
