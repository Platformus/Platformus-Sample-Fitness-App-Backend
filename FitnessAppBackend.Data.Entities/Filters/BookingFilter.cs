using Magicalizer.Filters.Abstractions;
using Platformus.Core.Filters;

namespace FitnessAppBackend.Filters;

/// <summary>
/// Filter for bookings. Only the conditions that are set are applied.
/// </summary>
public class BookingFilter : IFilter
{
  /// <summary>
  /// Filters by booking ID.
  /// </summary>
  public IntegerFilter? Id { get; set; }

  /// <summary>
  /// Filters by session that is booked.
  /// </summary>
  public SessionFilter? Session { get; set; }

  /// <summary>
  /// Filters by member who booked the session.
  /// </summary>
  public UserFilter? User { get; set; }

  /// <summary>
  /// Filters by creation time.
  /// </summary>
  public DateTimeFilter? Created { get; set; }

  public BookingFilter() { }

  /// <summary>
  /// Creates a filter with the given conditions.
  /// </summary>
  public BookingFilter(IntegerFilter? id = null, SessionFilter? session = null, UserFilter? user = null, DateTimeFilter? created = null)
  {
    this.Id = id;
    this.Session = session;
    this.User = user;
    this.Created = created;
  }
}
