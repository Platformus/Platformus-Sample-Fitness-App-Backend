using FitnessAppBackend.Filters;
using Magicalizer.Domain.Models.Abstractions;
namespace FitnessAppBackend.Domain.Models;

/// <summary>
/// Session of the schedule: an activity led by a trainer at a time, with a limited number of places that the members
/// book in the app.
/// </summary>
public class Session : IModel<Data.Entities.Session, SessionFilter>
{
  /// <summary>
  /// Session ID.
  /// </summary>
  public int Id { get; set; }

  /// <summary>
  /// Activity of the session (only its ID is set if it isn’t included).
  /// </summary>
  public Activity? Activity { get; set; }

  /// <summary>
  /// Trainer of the session (null if it isn’t set yet) (only its ID is set if it isn’t included).
  /// </summary>
  public Trainer? Trainer { get; set; }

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

  public Session() { }

  /// <summary>
  /// Creates a model from the entity.
  /// </summary>
  public Session(Data.Entities.Session sessionEntity)
  {
    this.Id = sessionEntity.Id;
    this.Activity = sessionEntity.Activity == null ? new Activity { Id = sessionEntity.ActivityId } : new Activity(sessionEntity.Activity);
    this.Trainer = sessionEntity.TrainerId == null ? null : sessionEntity.Trainer == null ? new Trainer { Id = (int)sessionEntity.TrainerId } : new Trainer(sessionEntity.Trainer);
    this.Starts = sessionEntity.Starts;
    this.Duration = sessionEntity.Duration;
    this.Capacity = sessionEntity.Capacity;
    this.BookingCount = sessionEntity.BookingCount;
  }

  /// <inheritdoc/>
  public Data.Entities.Session ToEntity()
  {
    return new Data.Entities.Session {
      Id = this.Id,
      ActivityId = this.Activity?.Id ?? 0,
      TrainerId = this.Trainer?.Id,
      Starts = this.Starts,
      Duration = this.Duration,
      Capacity = this.Capacity,
      BookingCount = this.BookingCount
    };
  }
}
