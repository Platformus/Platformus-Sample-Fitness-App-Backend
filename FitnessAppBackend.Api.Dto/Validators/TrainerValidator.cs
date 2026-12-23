using FluentValidation;
using Magicalizer.Validators.Abstractions;

namespace FitnessAppBackend.Api.Dto.Validators;

/// <summary>
/// Validates the <see cref="Trainer"/> DTOs, both in the API and in the admin panel forms.
/// </summary>
public class TrainerValidator : AbstractValidator<Trainer>
{
  /// <summary>
  /// Creates the validator.
  /// </summary>
  public TrainerValidator()
  {
    this.RuleFor(t => t.Position).GreaterThanOrEqualTo(0);
    this.When(t => t.LocalizedTrainers != null, () => {
      this.RuleForEach(t => t.LocalizedTrainers!).SetValidator(new LocalizedTrainerValidator(validateTrainer: false));
    });

    this.RuleSet(RuleSetName.Edit, () => {
      this.RuleFor(t => t.Id).NotEmpty();
    });
  }
}
