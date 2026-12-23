namespace FitnessAppBackend.Members;

/// <summary>
/// The members of the studio: the users who sign up in the app. They have the "Member" role without the permissions of
/// the admin panel, so they can only use the API of the app (see the policies in Program.cs).
/// </summary>
public static class Members
{
  /// <summary>
  /// Code of the role of the members.
  /// </summary>
  public const string RoleCode = "Member";

  /// <summary>
  /// Name of the policy that the members satisfy (the authenticated users with the role).
  /// </summary>
  public const string PolicyName = "Member";
}
