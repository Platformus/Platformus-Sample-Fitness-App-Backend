using System.Globalization;
using Magicalizer.Api.Dto.Abstractions;
using Platformus.Core.Api.Dto;
using HttpMethod = Magicalizer.Api.Dto.Abstractions.HttpMethod;
using File = Platformus.Core.Api.Dto.File;

namespace FitnessAppBackend.Api.Dto;

/// <summary>
/// Trainer of the studio who leads the sessions. The photo is a file of the file manager referenced by its ID.
/// </summary>
[Magicalized("/api/v1/trainers")]
[AuthorizedOnly($"{nameof(Trainer)}.{nameof(HttpMethod.Get)}", HttpMethod.Get)]
[AuthorizedOnly($"{nameof(Trainer)}.{nameof(HttpMethod.Post)}", HttpMethod.Post)]
[AuthorizedOnly($"{nameof(Trainer)}.{nameof(HttpMethod.Put)}", HttpMethod.Put)]
[AuthorizedOnly($"{nameof(Trainer)}.{nameof(HttpMethod.Patch)}", HttpMethod.Patch)]
[AuthorizedOnly($"{nameof(Trainer)}.{nameof(HttpMethod.Delete)}", HttpMethod.Delete)]
public class Trainer : IDto<Domain.Models.Trainer>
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
  /// Creates a DTO from the model.
  /// </summary>
  public Trainer(Domain.Models.Trainer trainerModel)
  {
    this.Id = trainerModel.Id;
    this.PhotoId = trainerModel.PhotoId;
    this.Photo = trainerModel.Photo == null ? null : new File(trainerModel.Photo);
    this.Position = trainerModel.Position;
    this.LocalizedTrainers = trainerModel.LocalizedTrainers?.Select(lt => new LocalizedTrainer(lt)).ToList();
  }

  /// <inheritdoc/>
  public Domain.Models.Trainer ToModel()
  {
    return new Domain.Models.Trainer {
      Id = this.Id,
      PhotoId = this.PhotoId,
      Position = this.Position,
      LocalizedTrainers = this.LocalizedTrainers?.Select(lt => lt.ToModel())
    };
  }

  /// <summary>
  /// Returns the localization for the current culture, adding an empty one to <see cref="LocalizedTrainers"/> if it’s
  /// missing.
  /// </summary>
  public LocalizedTrainer Localized()
  {
    return this.Localized(CultureInfo.CurrentCulture.TwoLetterISOLanguageName);
  }

  /// <summary>
  /// Returns the localization for the culture, adding an empty one to <see cref="LocalizedTrainers"/> if it’s missing.
  /// </summary>
  public LocalizedTrainer Localized(string cultureId)
  {
    LocalizedTrainer? localizedTrainer = this.LocalizedTrainers?.FirstOrDefault(lt => lt.Culture?.Id == cultureId);

    if (localizedTrainer != null)
      return localizedTrainer;

    localizedTrainer = new LocalizedTrainer { Culture = new Culture { Id = cultureId } };
    this.LocalizedTrainers = (this.LocalizedTrainers ?? []).Append(localizedTrainer).ToList();
    return localizedTrainer;
  }
}
