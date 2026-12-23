using FluentValidation;

namespace FitnessAppBackend.Api.Dto.Validators;

/// <summary>
/// Validates the <see cref="LocalizedTrainer"/> DTOs, both in the API and in the admin panel forms.
/// </summary>
public class LocalizedTrainerValidator : AbstractValidator<LocalizedTrainer>
{
  /// <summary>
  /// Creates the validator (the trainer isn’t validated when it’s validated itself with its localizations).
  /// </summary>
  public LocalizedTrainerValidator(bool validateTrainer = true)
  {
    if (validateTrainer)
      this.RuleFor(lt => lt.Trainer).NotNull().DependentRules(() => {
        this.RuleFor(lt => lt.Trainer!.Id).GreaterThan(0);
      });

    this.RuleFor(lt => lt.Culture).NotNull().DependentRules(() => {
      this.RuleFor(lt => lt.Culture!.Id).NotEmpty().Length(2, 2);
    });
    this.RuleFor(lt => lt.Name).NotEmpty().MaximumLength(64);
    this.RuleFor(lt => lt.Bio).MaximumLength(1024);
  }
}
