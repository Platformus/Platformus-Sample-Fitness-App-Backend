using Magicalizer.Api.Dto.Abstractions;
using Platformus.Core.Api.Dto;

namespace FitnessAppBackend.Api.Dto;

/// <summary>
/// Localization of an activity.
/// </summary>
public class LocalizedActivity : IDto<Domain.Models.LocalizedActivity>
{
  /// <summary>
  /// Activity the localization belongs to (only its ID is set if it isn’t included).
  /// </summary>
  public Activity? Activity { get; set; }

  /// <summary>
  /// Culture of the localization.
  /// </summary>
  public Culture? Culture { get; set; }

  /// <summary>
  /// Name of the activity (e.g. "Yoga").
  /// </summary>
  public string? Name { get; set; }

  /// <summary>
  /// Description of the activity.
  /// </summary>
  public string? Description { get; set; }

  public LocalizedActivity() { }

  /// <summary>
  /// Creates a DTO from the model.
  /// </summary>
  public LocalizedActivity(Domain.Models.LocalizedActivity localizedActivityModel)
  {
    this.Activity = localizedActivityModel.Activity == null ? null : new Activity(localizedActivityModel.Activity);
    this.Culture = localizedActivityModel.Culture == null ? null : new Culture(localizedActivityModel.Culture);
    this.Name = localizedActivityModel.Name;
    this.Description = localizedActivityModel.Description;
  }

  /// <inheritdoc/>
  public Domain.Models.LocalizedActivity ToModel()
  {
    return new Domain.Models.LocalizedActivity {
      Activity = this.Activity?.ToModel(),
      Culture = this.Culture?.ToModel(),
      Name = this.Name,
      Description = this.Description
    };
  }
}
