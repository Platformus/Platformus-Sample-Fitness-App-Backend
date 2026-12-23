using FluentValidation;
using Platformus.Core.Api.Dto.Validators;

namespace FitnessAppBackend.Api.Dto.Validators;

/// <summary>
/// Validates the <see cref="SignUp"/> DTOs. The password has the same length as the passwords of Platformus.
/// </summary>
public class SignUpValidator : AbstractValidator<SignUp>
{
  /// <summary>
  /// Creates the validator.
  /// </summary>
  public SignUpValidator()
  {
    this.RuleFor(su => su.Name).NotEmpty().MaximumLength(64);
    this.RuleFor(su => su.Email).NotEmpty().EmailAddress().MaximumLength(128);
    this.RuleFor(su => su.Password).NotEmpty().MinimumLength(Passwords.MinimumLength).MaximumLength(Passwords.MaximumLength);
  }
}
