using FitnessAppBackend.Filters;
using Magicalizer.Domain.Models.Abstractions;
using Platformus.Core.Domain.Models;
namespace FitnessAppBackend.Domain.Models;

/// <summary>
/// Localization of a trainer.
/// </summary>
public class LocalizedTrainer : IModel<Data.Entities.LocalizedTrainer, LocalizedTrainerFilter>
{
  /// <summary>
  /// Trainer the localization belongs to (only its ID is set if it isn’t included).
  /// </summary>
  public Trainer? Trainer { get; set; }

  /// <summary>
  /// Culture of the localization.
  /// </summary>
  public Culture? Culture { get; set; }

  /// <summary>
  /// Name of the trainer (e.g. "Olena Kovalenko").
  /// </summary>
  public string? Name { get; set; }

  /// <summary>
  /// About the trainer.
  /// </summary>
  public string? Bio { get; set; }

  public LocalizedTrainer() { }

  /// <summary>
  /// Creates a model from the entity.
  /// </summary>
  public LocalizedTrainer(Data.Entities.LocalizedTrainer localizedTrainerEntity) : this(localizedTrainerEntity, mapTrainer: true, mapCulture: true) { }

  /// <summary>
  /// Creates a model from the entity, the references back to it are skipped by the flags (to avoid the cycles).
  /// </summary>
  public LocalizedTrainer(Data.Entities.LocalizedTrainer localizedTrainerEntity, bool mapTrainer = true, bool mapCulture = true)
  {
    this.Trainer = mapTrainer ? localizedTrainerEntity.Trainer == null ? new Trainer { Id = localizedTrainerEntity.TrainerId } : new Trainer(localizedTrainerEntity.Trainer, mapLocalizedTrainers: false) : null;
    this.Culture = mapCulture ? localizedTrainerEntity.Culture == null ? new Culture { Id = localizedTrainerEntity.CultureId } : new Culture(localizedTrainerEntity.Culture) : null;
    this.Name = localizedTrainerEntity.Name;
    this.Bio = localizedTrainerEntity.Bio;
  }

  /// <inheritdoc/>
  public Data.Entities.LocalizedTrainer ToEntity()
  {
    return new Data.Entities.LocalizedTrainer {
      TrainerId = this.Trainer?.Id ?? 0,
      CultureId = this.Culture!.Id,
      Name = this.Name!,
      Bio = this.Bio
    };
  }
}
