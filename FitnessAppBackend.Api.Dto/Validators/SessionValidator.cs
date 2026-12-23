using FluentValidation;
using Magicalizer.Validators.Abstractions;

namespace FitnessAppBackend.Api.Dto.Validators;

/// <summary>
/// Validates the <see cref="Session"/> DTOs, both in the API and in the admin panel forms.
/// </summary>
public class SessionValidator : AbstractValidator<Session>
{
  /// <summary>
  /// Creates the validator.
  /// </summary>
  public SessionValidator()
  {
    this.RuleFor(s => s.Activity).NotNull().DependentRules(() => {
      this.RuleFor(s => s.Activity!.Id).GreaterThan(0);
    });
    this.RuleFor(s => s.Duration).GreaterThanOrEqualTo(1);
    this.RuleFor(s => s.Capacity).GreaterThanOrEqualTo(1);
    this.RuleFor(s => s.BookingCount).GreaterThanOrEqualTo(0);

    this.RuleSet(RuleSetName.Edit, () => {
      this.RuleFor(s => s.Id).NotEmpty();
    });
  }
}
