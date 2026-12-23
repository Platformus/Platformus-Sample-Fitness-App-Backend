using Magicalizer.Filters.Abstractions;
using Platformus.Core.Filters;

namespace FitnessAppBackend.Filters;

/// <summary>
/// Filter for localized activities. Only the conditions that are set are applied.
/// </summary>
public class LocalizedActivityFilter : IFilter
{
  /// <summary>
  /// Filters by activity the localization belongs to.
  /// </summary>
  public ActivityFilter? Activity { get; set; }

  /// <summary>
  /// Filters by culture of the localization.
  /// </summary>
  public CultureFilter? Culture { get; set; }

  /// <summary>
  /// Filters by name of the activity.
  /// </summary>
  public StringFilter? Name { get; set; }

  /// <summary>
  /// Filters by description of the activity.
  /// </summary>
  public StringFilter? Description { get; set; }

  public LocalizedActivityFilter() { }

  /// <summary>
  /// Creates a filter with the given conditions.
  /// </summary>
  public LocalizedActivityFilter(ActivityFilter? activity = null, CultureFilter? culture = null, StringFilter? name = null, StringFilter? description = null)
  {
    this.Activity = activity;
    this.Culture = culture;
    this.Name = name;
    this.Description = description;
  }
}
