using Magicalizer.Data.Entities.Abstractions;
using Platformus.Core.Data.Entities;

namespace FitnessAppBackend.Data.Entities;

/// <summary>
/// Localization of an activity.
/// </summary>
public class LocalizedActivity : IEntity<int, string>
{
  /// <summary>
  /// ID of the activity the localization belongs to.
  /// </summary>
  public int ActivityId { get; set; }

  /// <summary>
  /// ID of the culture of the localization (e.g. "en").
  /// </summary>
  public string CultureId { get; set; } = null!;

  /// <summary>
  /// Name of the activity (e.g. "Yoga").
  /// </summary>
  public string Name { get; set; } = null!;

  /// <summary>
  /// Description of the activity.
  /// </summary>
  public string? Description { get; set; }

  /// <summary>
  /// Activity the localization belongs to.
  /// </summary>
  public virtual Activity? Activity { get; set; }

  /// <summary>
  /// Culture of the localization.
  /// </summary>
  public virtual Culture? Culture { get; set; }
}
