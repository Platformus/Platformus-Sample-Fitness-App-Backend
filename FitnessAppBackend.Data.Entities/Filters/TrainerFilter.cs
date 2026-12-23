using Magicalizer.Filters.Abstractions;

namespace FitnessAppBackend.Filters;

/// <summary>
/// Filter for trainers. Only the conditions that are set are applied.
/// </summary>
public class TrainerFilter : IFilter
{
  /// <summary>
  /// Filters by trainer ID.
  /// </summary>
  public IntegerFilter? Id { get; set; }

  /// <summary>
  /// Filters by position of the trainer.
  /// </summary>
  public IntegerFilter? Position { get; set; }

  /// <summary>
  /// Filters by localizations of the trainer.
  /// </summary>
  public EnumerableFilter<LocalizedTrainerFilter>? LocalizedTrainers { get; set; }

  public TrainerFilter() { }

  /// <summary>
  /// Creates a filter with the given conditions.
  /// </summary>
  public TrainerFilter(IntegerFilter? id = null, IntegerFilter? position = null, EnumerableFilter<LocalizedTrainerFilter>? localizedTrainers = null)
  {
    this.Id = id;
    this.Position = position;
    this.LocalizedTrainers = localizedTrainers;
  }
}
