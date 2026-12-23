using FitnessAppBackend.Filters;
using Magicalizer.Domain.Models.Abstractions;
using Platformus.Core.Domain.Models;
namespace FitnessAppBackend.Domain.Models;

/// <summary>
/// Localization of an activity.
/// </summary>
public class LocalizedActivity : IModel<Data.Entities.LocalizedActivity, LocalizedActivityFilter>
{
  /// <summary>
  /// Activity the localization belongs to (only its ID is set if it isn’t included).
  /// </summary>
  public Activity? Activity { get; set; }

  /// <summary>
  /// Culture of the localization.
  /// </summary>
  public Culture? Culture { get; set; }

  /// <summary>
  /// Name of the activity (e.g. "Yoga").
  /// </summary>
  public string? Name { get; set; }

  /// <summary>
  /// Description of the activity.
  /// </summary>
  public string? Description { get; set; }

  public LocalizedActivity() { }

  /// <summary>
  /// Creates a model from the entity.
  /// </summary>
  public LocalizedActivity(Data.Entities.LocalizedActivity localizedActivityEntity) : this(localizedActivityEntity, mapActivity: true, mapCulture: true) { }

  /// <summary>
  /// Creates a model from the entity, the references back to it are skipped by the flags (to avoid the cycles).
  /// </summary>
  public LocalizedActivity(Data.Entities.LocalizedActivity localizedActivityEntity, bool mapActivity = true, bool mapCulture = true)
  {
    this.Activity = mapActivity ? localizedActivityEntity.Activity == null ? new Activity { Id = localizedActivityEntity.ActivityId } : new Activity(localizedActivityEntity.Activity, mapLocalizedActivities: false) : null;
    this.Culture = mapCulture ? localizedActivityEntity.Culture == null ? new Culture { Id = localizedActivityEntity.CultureId } : new Culture(localizedActivityEntity.Culture) : null;
    this.Name = localizedActivityEntity.Name;
    this.Description = localizedActivityEntity.Description;
  }

  /// <inheritdoc/>
  public Data.Entities.LocalizedActivity ToEntity()
  {
    return new Data.Entities.LocalizedActivity {
      ActivityId = this.Activity?.Id ?? 0,
      CultureId = this.Culture!.Id,
      Name = this.Name!,
      Description = this.Description
    };
  }
}
