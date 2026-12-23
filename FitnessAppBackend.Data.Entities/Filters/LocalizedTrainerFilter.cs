using Magicalizer.Filters.Abstractions;
using Platformus.Core.Filters;

namespace FitnessAppBackend.Filters;

/// <summary>
/// Filter for localized trainers. Only the conditions that are set are applied.
/// </summary>
public class LocalizedTrainerFilter : IFilter
{
  /// <summary>
  /// Filters by trainer the localization belongs to.
  /// </summary>
  public TrainerFilter? Trainer { get; set; }

  /// <summary>
  /// Filters by culture of the localization.
  /// </summary>
  public CultureFilter? Culture { get; set; }

  /// <summary>
  /// Filters by name of the trainer.
  /// </summary>
  public StringFilter? Name { get; set; }

  /// <summary>
  /// Filters by about the trainer.
  /// </summary>
  public StringFilter? Bio { get; set; }

  public LocalizedTrainerFilter() { }

  /// <summary>
  /// Creates a filter with the given conditions.
  /// </summary>
  public LocalizedTrainerFilter(TrainerFilter? trainer = null, CultureFilter? culture = null, StringFilter? name = null, StringFilter? bio = null)
  {
    this.Trainer = trainer;
    this.Culture = culture;
    this.Name = name;
    this.Bio = bio;
  }
}
