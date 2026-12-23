namespace FitnessAppBackend.Api.Dto;

/// <summary>
/// Sign-up of a member in the app: the name, the email, and the password (see the sign-up controller of the app).
/// </summary>
public class SignUp
{
  /// <summary>
  /// Name of the member.
  /// </summary>
  public string? Name { get; set; }

  /// <summary>
  /// Email, the identifier of the credential.
  /// </summary>
  public string? Email { get; set; }

  /// <summary>
  /// Password, the secret of the credential.
  /// </summary>
  public string? Password { get; set; }
}
