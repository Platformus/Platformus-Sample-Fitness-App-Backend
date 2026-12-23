using Magicalizer.Filters.Abstractions;

namespace FitnessAppBackend.Filters;

/// <summary>
/// Filter for sessions. Only the conditions that are set are applied.
/// </summary>
public class SessionFilter : IFilter
{
  /// <summary>
  /// Filters by session ID.
  /// </summary>
  public IntegerFilter? Id { get; set; }

  /// <summary>
  /// Filters by activity of the session.
  /// </summary>
  public ActivityFilter? Activity { get; set; }

  /// <summary>
  /// Filters by trainer of the session.
  /// </summary>
  public TrainerFilter? Trainer { get; set; }

  /// <summary>
  /// Filters by start time.
  /// </summary>
  public DateTimeFilter? Starts { get; set; }

  /// <summary>
  /// Filters by duration in minutes.
  /// </summary>
  public IntegerFilter? Duration { get; set; }

  /// <summary>
  /// Filters by number of places.
  /// </summary>
  public IntegerFilter? Capacity { get; set; }

  /// <summary>
  /// Filters by number of the booked places.
  /// </summary>
  public IntegerFilter? BookingCount { get; set; }

  public SessionFilter() { }

  /// <summary>
  /// Creates a filter with the given conditions.
  /// </summary>
  public SessionFilter(IntegerFilter? id = null, ActivityFilter? activity = null, TrainerFilter? trainer = null, DateTimeFilter? starts = null, IntegerFilter? duration = null, IntegerFilter? capacity = null, IntegerFilter? bookingCount = null)
  {
    this.Id = id;
    this.Activity = activity;
    this.Trainer = trainer;
    this.Starts = starts;
    this.Duration = duration;
    this.Capacity = capacity;
    this.BookingCount = bookingCount;
  }
}
