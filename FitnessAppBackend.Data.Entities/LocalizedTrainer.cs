using Magicalizer.Data.Entities.Abstractions;
using Platformus.Core.Data.Entities;

namespace FitnessAppBackend.Data.Entities;

/// <summary>
/// Localization of a trainer.
/// </summary>
public class LocalizedTrainer : IEntity<int, string>
{
  /// <summary>
  /// ID of the trainer the localization belongs to.
  /// </summary>
  public int TrainerId { get; set; }

  /// <summary>
  /// ID of the culture of the localization (e.g. "en").
  /// </summary>
  public string CultureId { get; set; } = null!;

  /// <summary>
  /// Name of the trainer (e.g. "Olena Kovalenko").
  /// </summary>
  public string Name { get; set; } = null!;

  /// <summary>
  /// About the trainer.
  /// </summary>
  public string? Bio { get; set; }

  /// <summary>
  /// Trainer the localization belongs to.
  /// </summary>
  public virtual Trainer? Trainer { get; set; }

  /// <summary>
  /// Culture of the localization.
  /// </summary>
  public virtual Culture? Culture { get; set; }
}
