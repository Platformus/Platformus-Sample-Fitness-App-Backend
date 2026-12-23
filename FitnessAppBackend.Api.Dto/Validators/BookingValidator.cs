using FluentValidation;
using Magicalizer.Validators.Abstractions;

namespace FitnessAppBackend.Api.Dto.Validators;

/// <summary>
/// Validates the <see cref="Booking"/> DTOs, both in the API and in the admin panel forms.
/// </summary>
public class BookingValidator : AbstractValidator<Booking>
{
  /// <summary>
  /// Creates the validator.
  /// </summary>
  public BookingValidator()
  {
    this.RuleFor(b => b.Session).NotNull().DependentRules(() => {
      this.RuleFor(b => b.Session!.Id).GreaterThan(0);
    });

    this.RuleSet(RuleSetName.Edit, () => {
      this.RuleFor(b => b.Id).NotEmpty();
    });
  }
}
