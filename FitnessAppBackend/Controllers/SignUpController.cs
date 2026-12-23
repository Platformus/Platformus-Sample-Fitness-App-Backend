using FitnessAppBackend.Api.Dto;
using FitnessAppBackend.Members;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc;
using Platformus.Core.Domain.Services.Abstractions;
using Platformus.Core.Shared;
using AccessToken = Platformus.Core.Api.Dto.AccessToken.Get.AccessToken;

namespace FitnessAppBackend.Controllers;

/// <summary>
/// Sign-up of the members in the app ("POST /api/v1/sign-up"): creates a user with the email and password credential
/// and the "Member" role (see <see cref="SignUpService"/>), then signs the user in as "POST /api/v1/access-tokens" does
/// (the app gets the same tokens).
/// The app signs the member in later with "POST /api/v1/access-tokens" too, and refreshes the access token with the
/// refresh token there.
/// </summary>
[ApiController]
[Route("api/v1/sign-up")]
public class SignUpController : ControllerBase
{
  private readonly SignUpService signUpService;
  private readonly IEnumerable<IAccessTokenService> accessTokenServices;
  private readonly IValidator<SignUp> validator;

  /// <summary>
  /// Creates the controller.
  /// </summary>
  public SignUpController(SignUpService signUpService, IEnumerable<IAccessTokenService> accessTokenServices, IValidator<SignUp> validator)
  {
    this.signUpService = signUpService;
    this.accessTokenServices = accessTokenServices;
    this.validator = validator;
  }

  /// <summary>
  /// Signs a member up.
  /// </summary>
  /// <param name="signUp">Name, email, and password of the member.</param>
  /// <param name="cancellationToken">Token to cancel the request.</param>
  /// <returns>200 with the tokens, or 400 if the data is invalid or the email is already used.</returns>
  [HttpPost]
  public async Task<ActionResult<AccessToken>> PostAsync([FromBody] SignUp signUp, CancellationToken cancellationToken)
  {
    ValidationResult validationResult = await this.validator.ValidateAsync(signUp, cancellationToken);

    if (!validationResult.IsValid)
      return this.ValidationProblem(new ValidationProblemDetails(validationResult.ToDictionary()));

    string email = EmailNormalizer.Normalize(signUp.Email!);

    if (!await this.signUpService.SignUpAsync(signUp.Name!.Trim(), email, signUp.Password!, cancellationToken))
      return this.ValidationProblem(new ValidationProblemDetails(new Dictionary<string, string[]> { ["Email"] = ["The email is already used."] }));

    // The member is signed in by the same services as "POST /api/v1/access-tokens" (the email and password one).
    AccessTokenRequest request = new AccessTokenRequest { Identifier = email, Secret = signUp.Password };

    foreach (IAccessTokenService accessTokenService in this.accessTokenServices)
    {
      AccessTokenResponse? response = await accessTokenService.CreateAsync(request, cancellationToken);

      if (response != null)
        return this.Ok(new AccessToken { Id = response.AccessToken, RefreshToken = response.RefreshToken });
    }

    throw new InvalidOperationException("The member is created, but can't be signed in.");
  }
}
