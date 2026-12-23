using System.Globalization;
using Magicalizer.Api.Dto.Abstractions;
using Platformus.Core.Api.Dto;
using HttpMethod = Magicalizer.Api.Dto.Abstractions.HttpMethod;

namespace FitnessAppBackend.Api.Dto;

/// <summary>
/// Activity of the studio (e.g. yoga or pilates): the sessions of the schedule are the activities with the trainers and
/// the times.
/// </summary>
[Magicalized("/api/v1/activities")]
[AuthorizedOnly($"{nameof(Activity)}.{nameof(HttpMethod.Get)}", HttpMethod.Get)]
[AuthorizedOnly($"{nameof(Activity)}.{nameof(HttpMethod.Post)}", HttpMethod.Post)]
[AuthorizedOnly($"{nameof(Activity)}.{nameof(HttpMethod.Put)}", HttpMethod.Put)]
[AuthorizedOnly($"{nameof(Activity)}.{nameof(HttpMethod.Patch)}", HttpMethod.Patch)]
[AuthorizedOnly($"{nameof(Activity)}.{nameof(HttpMethod.Delete)}", HttpMethod.Delete)]
public class Activity : IDto<Domain.Models.Activity>
{
  /// <summary>
  /// Activity ID.
  /// </summary>
  public int Id { get; set; }

  /// <summary>
  /// Color of the activity in the schedule of the app (e.g. "#22AA66").
  /// </summary>
  public string? Color { get; set; }

  /// <summary>
  /// Usual duration of the sessions in minutes (e.g. 60), the new sessions get it.
  /// </summary>
  public int Duration { get; set; }

  /// <summary>
  /// Position of the activity.
  /// </summary>
  public int Position { get; set; }

  /// <summary>
  /// Localizations of the activity (if they are included).
  /// </summary>
  public IEnumerable<LocalizedActivity>? LocalizedActivities { get; set; }

  public Activity() { }

  /// <summary>
  /// Creates a DTO from the model.
  /// </summary>
  public Activity(Domain.Models.Activity activityModel)
  {
    this.Id = activityModel.Id;
    this.Color = activityModel.Color;
    this.Duration = activityModel.Duration;
    this.Position = activityModel.Position;
    this.LocalizedActivities = activityModel.LocalizedActivities?.Select(la => new LocalizedActivity(la)).ToList();
  }

  /// <inheritdoc/>
  public Domain.Models.Activity ToModel()
  {
    return new Domain.Models.Activity {
      Id = this.Id,
      Color = this.Color,
      Duration = this.Duration,
      Position = this.Position,
      LocalizedActivities = this.LocalizedActivities?.Select(la => la.ToModel())
    };
  }

  /// <summary>
  /// Returns the localization for the current culture, adding an empty one to <see cref="LocalizedActivities"/> if it’s
  /// missing.
  /// </summary>
  public LocalizedActivity Localized()
  {
    return this.Localized(CultureInfo.CurrentCulture.TwoLetterISOLanguageName);
  }

  /// <summary>
  /// Returns the localization for the culture, adding an empty one to <see cref="LocalizedActivities"/> if it’s
  /// missing.
  /// </summary>
  public LocalizedActivity Localized(string cultureId)
  {
    LocalizedActivity? localizedActivity = this.LocalizedActivities?.FirstOrDefault(la => la.Culture?.Id == cultureId);

    if (localizedActivity != null)
      return localizedActivity;

    localizedActivity = new LocalizedActivity { Culture = new Culture { Id = cultureId } };
    this.LocalizedActivities = (this.LocalizedActivities ?? []).Append(localizedActivity).ToList();
    return localizedActivity;
  }
}
