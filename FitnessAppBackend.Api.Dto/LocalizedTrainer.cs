using Magicalizer.Api.Dto.Abstractions;
using Platformus.Core.Api.Dto;

namespace FitnessAppBackend.Api.Dto;

/// <summary>
/// Localization of a trainer.
/// </summary>
public class LocalizedTrainer : IDto<Domain.Models.LocalizedTrainer>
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
  /// Creates a DTO from the model.
  /// </summary>
  public LocalizedTrainer(Domain.Models.LocalizedTrainer localizedTrainerModel)
  {
    this.Trainer = localizedTrainerModel.Trainer == null ? null : new Trainer(localizedTrainerModel.Trainer);
    this.Culture = localizedTrainerModel.Culture == null ? null : new Culture(localizedTrainerModel.Culture);
    this.Name = localizedTrainerModel.Name;
    this.Bio = localizedTrainerModel.Bio;
  }

  /// <inheritdoc/>
  public Domain.Models.LocalizedTrainer ToModel()
  {
    return new Domain.Models.LocalizedTrainer {
      Trainer = this.Trainer?.ToModel(),
      Culture = this.Culture?.ToModel(),
      Name = this.Name,
      Bio = this.Bio
    };
  }
}
