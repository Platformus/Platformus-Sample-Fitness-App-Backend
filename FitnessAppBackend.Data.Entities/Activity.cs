using Magicalizer.Data.Entities.Abstractions;

namespace FitnessAppBackend.Data.Entities;

/// <summary>
/// Activity of the studio (e.g. yoga or pilates): the sessions of the schedule are the activities with the trainers and
/// the times.
/// </summary>
public class Activity : IEntity<int>
{
  /// <summary>
  /// Activity ID.
  /// </summary>
  public int Id { get; set; }

  /// <summary>
  /// Color of the activity in the schedule of the app (e.g. "#22AA66").
  /// </summary>
  public string Color { get; set; } = null!;

  /// <summary>
  /// Usual duration of the sessions in minutes (e.g. 60), the new sessions get it.
  /// </summary>
  public int Duration { get; set; }

  /// <summary>
  /// Position of the activity.
  /// </summary>
  public int Position { get; set; }

  /// <summary>
  /// Localizations of the activity.
  /// </summary>
  public virtual ICollection<LocalizedActivity>? LocalizedActivities { get; set; }
}
