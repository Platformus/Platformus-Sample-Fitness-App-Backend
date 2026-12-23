using FitnessAppBackend.Filters;
using Magicalizer.Domain.Models.Abstractions;
namespace FitnessAppBackend.Domain.Models;

/// <summary>
/// Activity of the studio (e.g. yoga or pilates): the sessions of the schedule are the activities with the trainers and
/// the times.
/// </summary>
public class Activity : IModel<Data.Entities.Activity, ActivityFilter>
{
  /// <summary>
  /// Activity ID.
  /// </summary>
  public int Id { get; set; }

  /// <summary>
  /// Color of the activity in the schedule of the app (e.g. "#22AA66").
  /// </summary>
  public string? Color { get; set; }

  /// <summary>
  /// Usual duration of the sessions in minutes (e.g. 60), the new sessions get it.
  /// </summary>
  public int Duration { get; set; }

  /// <summary>
  /// Position of the activity.
  /// </summary>
  public int Position { get; set; }

  /// <summary>
  /// Localizations of the activity (if they are included).
  /// </summary>
  public IEnumerable<LocalizedActivity>? LocalizedActivities { get; set; }

  public Activity() { }

  /// <summary>
  /// Creates a model from the entity.
  /// </summary>
  public Activity(Data.Entities.Activity activityEntity) : this(activityEntity, mapLocalizedActivities: true) { }

  /// <summary>
  /// Creates a model from the entity, the references back to it are skipped by the flags (to avoid the cycles).
  /// </summary>
  public Activity(Data.Entities.Activity activityEntity, bool mapLocalizedActivities = true)
  {
    this.Id = activityEntity.Id;
    this.Color = activityEntity.Color;
    this.Duration = activityEntity.Duration;
    this.Position = activityEntity.Position;
    this.LocalizedActivities = mapLocalizedActivities ? activityEntity.LocalizedActivities?.Select(la => new LocalizedActivity(la, mapActivity: false)).ToList() : null;
  }

  /// <inheritdoc/>
  public Data.Entities.Activity ToEntity()
  {
    return new Data.Entities.Activity {
      Id = this.Id,
      Color = this.Color!,
      Duration = this.Duration,
      Position = this.Position,
      LocalizedActivities = this.LocalizedActivities?.Select(la => la.ToEntity()).ToList()
    };
  }
}
