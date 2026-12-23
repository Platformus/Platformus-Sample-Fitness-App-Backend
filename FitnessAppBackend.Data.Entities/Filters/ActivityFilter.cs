using Magicalizer.Filters.Abstractions;

namespace FitnessAppBackend.Filters;

/// <summary>
/// Filter for activities. Only the conditions that are set are applied.
/// </summary>
public class ActivityFilter : IFilter
{
  /// <summary>
  /// Filters by activity ID.
  /// </summary>
  public IntegerFilter? Id { get; set; }

  /// <summary>
  /// Filters by color of the activity in the schedule of the app.
  /// </summary>
  public StringFilter? Color { get; set; }

  /// <summary>
  /// Filters by usual duration of the sessions in minutes.
  /// </summary>
  public IntegerFilter? Duration { get; set; }

  /// <summary>
  /// Filters by position of the activity.
  /// </summary>
  public IntegerFilter? Position { get; set; }

  /// <summary>
  /// Filters by localizations of the activity.
  /// </summary>
  public EnumerableFilter<LocalizedActivityFilter>? LocalizedActivities { get; set; }

  public ActivityFilter() { }

  /// <summary>
  /// Creates a filter with the given conditions.
  /// </summary>
  public ActivityFilter(IntegerFilter? id = null, StringFilter? color = null, IntegerFilter? duration = null, IntegerFilter? position = null, EnumerableFilter<LocalizedActivityFilter>? localizedActivities = null)
  {
    this.Id = id;
    this.Color = color;
    this.Duration = duration;
    this.Position = position;
    this.LocalizedActivities = localizedActivities;
  }
}
