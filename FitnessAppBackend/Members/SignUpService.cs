using Microsoft.EntityFrameworkCore;
using Platformus.Core.Data.Entities;
using Platformus.Core.Domain.Services.Abstractions;
using Platformus.Core.Shared;

namespace FitnessAppBackend.Members;

/// <summary>
/// Signs the members up: creates a user with the email and password credential and the "Member" role (see
/// <see cref="Members.RoleCode"/>) in a single save, so there is no user without the credential or the role.
/// </summary>
public class SignUpService
{
  private readonly DbContext dbContext;
  private readonly IPasswordHasher passwordHasher;

  /// <summary>
  /// Creates the service.
  /// </summary>
  public SignUpService(DbContext dbContext, IPasswordHasher passwordHasher)
  {
    this.dbContext = dbContext;
    this.passwordHasher = passwordHasher;
  }

  /// <summary>
  /// Signs a member up.
  /// </summary>
  /// <param name="name">Name of the member.</param>
  /// <param name="email">
  /// Normalized email (see <see cref="EmailNormalizer"/>), the identifier of the credential.
  /// </param>
  /// <param name="password">Password, it's stored hashed.</param>
  /// <param name="cancellationToken">Token to cancel the operation.</param>
  /// <returns><c>true</c> if the member is signed up, <c>false</c> if the email is already used.</returns>
  public async Task<bool> SignUpAsync(string name, string email, string password, CancellationToken cancellationToken = default)
  {
    if (await this.dbContext.Set<Credential>().AnyAsync(c => c.CredentialTypeId == CredentialTypes.EmailAndPassword && c.Identifier == email, cancellationToken))
      return false;

    Role role = await this.dbContext.Set<Role>().FirstAsync(r => r.Code == Members.RoleCode, cancellationToken);

    User user = new User {
      Name = name,
      Created = DateTime.UtcNow,
      Credentials = [new Credential { CredentialTypeId = CredentialTypes.EmailAndPassword, Identifier = email, Secret = this.passwordHasher.Hash(password) }],
      UserRoles = [new UserRole { RoleId = role.Id }]
    };

    this.dbContext.Add(user);

    try
    {
      await this.dbContext.SaveChangesAsync(cancellationToken);
    }

    // The same email can be signed up twice at the same time: both pass the check above, and the second one hits the
    // unique index of the credentials. Nothing is saved then, so it's the same result as the check gives.
    catch (DbUpdateException)
    {
      this.dbContext.Entry(user).State = EntityState.Detached;

      foreach (object entity in user.Credentials!.Cast<object>().Concat(user.UserRoles!))
        this.dbContext.Entry(entity).State = EntityState.Detached;

      if (await this.dbContext.Set<Credential>().AnyAsync(c => c.CredentialTypeId == CredentialTypes.EmailAndPassword && c.Identifier == email, cancellationToken))
        return false;

      throw;
    }

    return true;
  }
}
