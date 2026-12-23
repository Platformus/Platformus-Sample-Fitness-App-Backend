using FitnessAppBackend.Filters;
using Magicalizer.Domain.Models.Abstractions;
using File = Platformus.Core.Domain.Models.File;

namespace FitnessAppBackend.Domain.Models;

/// <summary>
/// Trainer of the studio who leads the sessions. The photo is a file of the file manager referenced by its ID.
/// </summary>
public class Trainer : IModel<Data.Entities.Trainer, TrainerFilter>
{
  /// <summary>
  /// Trainer ID.
  /// </summary>
  public int Id { get; set; }

  /// <summary>
  /// ID of the photo file, or <c>null</c> if there is no photo.
  /// </summary>
  public string? PhotoId { get; set; }

  /// <summary>
  /// Photo file (if it’s included).
  /// </summary>
  public File? Photo { get; set; }

  /// <summary>
  /// Position of the trainer.
  /// </summary>
  public int Position { get; set; }

  /// <summary>
  /// Localizations of the trainer (if they are included).
  /// </summary>
  public IEnumerable<LocalizedTrainer>? LocalizedTrainers { get; set; }

  public Trainer() { }

  /// <summary>
  /// Creates a model from the entity.
  /// </summary>
  public Trainer(Data.Entities.Trainer trainerEntity) : this(trainerEntity, mapLocalizedTrainers: true) { }

  /// <summary>
  /// Creates a model from the entity, the references back to it are skipped by the flags (to avoid the cycles).
  /// </summary>
  public Trainer(Data.Entities.Trainer trainerEntity, bool mapLocalizedTrainers = true)
  {
    this.Id = trainerEntity.Id;
    this.PhotoId = trainerEntity.PhotoId;
    this.Photo = trainerEntity.Photo == null ? null : new File(trainerEntity.Photo);
    this.Position = trainerEntity.Position;
    this.LocalizedTrainers = mapLocalizedTrainers ? trainerEntity.LocalizedTrainers?.Select(lt => new LocalizedTrainer(lt, mapTrainer: false)).ToList() : null;
  }

  /// <inheritdoc/>
  /// <remarks>
  /// The files are referenced by their IDs only.
  /// </remarks>
  public Data.Entities.Trainer ToEntity()
  {
    return new Data.Entities.Trainer {
      Id = this.Id,
      PhotoId = this.PhotoId,
      Position = this.Position,
      LocalizedTrainers = this.LocalizedTrainers?.Select(lt => lt.ToEntity()).ToList()
    };
  }
}
