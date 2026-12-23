using FluentValidation;
using Magicalizer.Validators.Abstractions;

namespace FitnessAppBackend.Api.Dto.Validators;

/// <summary>
/// Validates the <see cref="Activity"/> DTOs, both in the API and in the admin panel forms.
/// </summary>
public class ActivityValidator : AbstractValidator<Activity>
{
  /// <summary>
  /// Creates the validator.
  /// </summary>
  public ActivityValidator()
  {
    this.RuleFor(a => a.Color).NotEmpty().MaximumLength(7).Matches("^#[0-9A-Fa-f]{6}$");
    this.RuleFor(a => a.Duration).GreaterThanOrEqualTo(1);
    this.RuleFor(a => a.Position).GreaterThanOrEqualTo(0);
    this.When(a => a.LocalizedActivities != null, () => {
      this.RuleForEach(a => a.LocalizedActivities!).SetValidator(new LocalizedActivityValidator(validateActivity: false));
    });

    this.RuleSet(RuleSetName.Edit, () => {
      this.RuleFor(a => a.Id).NotEmpty();
    });
  }
}
