using Magicalizer.Data.Entities.Abstractions;

namespace FitnessAppBackend.Data.Entities;

/// <summary>
/// Trainer of the studio who leads the sessions. The photo is a file of the file manager referenced by its ID.
/// </summary>
public class Trainer : IEntity<int>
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
  /// Position of the trainer.
  /// </summary>
  public int Position { get; set; }

  /// <summary>
  /// Photo file.
  /// </summary>
  public virtual Platformus.Core.Data.Entities.File? Photo { get; set; }

  /// <summary>
  /// Localizations of the trainer.
  /// </summary>
  public virtual ICollection<LocalizedTrainer>? LocalizedTrainers { get; set; }
}
