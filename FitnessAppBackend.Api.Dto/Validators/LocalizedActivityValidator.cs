using FluentValidation;

namespace FitnessAppBackend.Api.Dto.Validators;

/// <summary>
/// Validates the <see cref="LocalizedActivity"/> DTOs, both in the API and in the admin panel forms.
/// </summary>
public class LocalizedActivityValidator : AbstractValidator<LocalizedActivity>
{
  /// <summary>
  /// Creates the validator (the activity isn’t validated when it’s validated itself with its localizations).
  /// </summary>
  public LocalizedActivityValidator(bool validateActivity = true)
  {
    if (validateActivity)
      this.RuleFor(la => la.Activity).NotNull().DependentRules(() => {
        this.RuleFor(la => la.Activity!.Id).GreaterThan(0);
      });

    this.RuleFor(la => la.Culture).NotNull().DependentRules(() => {
      this.RuleFor(la => la.Culture!.Id).NotEmpty().Length(2, 2);
    });
    this.RuleFor(la => la.Name).NotEmpty().MaximumLength(64);
    this.RuleFor(la => la.Description).MaximumLength(1024);
  }
}
