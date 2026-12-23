using Magicalizer.Data.Entities.Abstractions;

namespace FitnessAppBackend.Data.Entities;

/// <summary>
/// Session of the schedule: an activity led by a trainer at a time, with a limited number of places that the members
/// book in the app.
/// </summary>
public class Session : IEntity<int>
{
  /// <summary>
  /// Session ID.
  /// </summary>
  public int Id { get; set; }

  /// <summary>
  /// ID of the activity of the session.
  /// </summary>
  public int ActivityId { get; set; }

  /// <summary>
  /// ID of the trainer of the session (null if it isn’t set yet), or <c>null</c> if there is none.
  /// </summary>
  public int? TrainerId { get; set; }

  /// <summary>
  /// Start time (UTC).
  /// </summary>
  public DateTime Starts { get; set; }

  /// <summary>
  /// Duration in minutes.
  /// </summary>
  public int Duration { get; set; }

  /// <summary>
  /// Number of places.
  /// </summary>
  public int Capacity { get; set; }

  /// <summary>
  /// Number of the booked places, it’s kept by the bookings.
  /// </summary>
  public int BookingCount { get; set; }

  /// <summary>
  /// Activity of the session.
  /// </summary>
  public virtual Activity? Activity { get; set; }

  /// <summary>
  /// Trainer of the session (null if it isn’t set yet).
  /// </summary>
  public virtual Trainer? Trainer { get; set; }
}
