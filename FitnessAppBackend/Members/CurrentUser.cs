using System.Security.Claims;
using Platformus.Content.Shared;
using Platformus.Core.Api.Extensions;
using ClaimTypes = Platformus.Core.Shared.ClaimTypes;

namespace FitnessAppBackend.Members;

/// <summary>
/// The user of the request: a member of the studio (from the app) or the staff (from the admin panel, the users who can
/// view the content). The bookings use it: the members get and change only their own ones, the staff gets all of them.
/// </summary>
public class CurrentUser
{
  private readonly IHttpContextAccessor httpContextAccessor;

  private ClaimsPrincipal? Principal => this.httpContextAccessor.HttpContext?.User;

  /// <summary>
  /// ID of the user, or <c>null</c> if the user isn't authenticated.
  /// </summary>
  public int? Id => this.Principal?.Identity?.IsAuthenticated == true ? this.Principal.GetUserId() : null;

  /// <summary>
  /// Whether the user is the staff (has the content permissions of the admin panel).
  /// </summary>
  public bool IsStaff => this.Principal?.HasClaim(c => c.Type == ClaimTypes.Permission && (c.Value == Permissions.ContentView || c.Value == Permissions.ContentManage)) == true;

  /// <summary>
  /// Creates the current user.
  /// </summary>
  public CurrentUser(IHttpContextAccessor httpContextAccessor)
  {
    this.httpContextAccessor = httpContextAccessor;
  }
}
