using FitnessAppBackend.Filters;
using Magicalizer.Domain.Models.Abstractions;
namespace FitnessAppBackend.Domain.Models;

/// <summary>
/// Booking of a place in a session by a member of the studio (the "My schedule" of the app). A booking can be made or
/// canceled, but not changed.
/// </summary>
public class Booking : IModel<Data.Entities.Booking, BookingFilter>
{
  /// <summary>
  /// Booking ID.
  /// </summary>
  public int Id { get; set; }

  /// <summary>
  /// Session that is booked (only its ID is set if it isn’t included).
  /// </summary>
  public Session? Session { get; set; }

  /// <summary>
  /// Member who booked the session (only its ID is set if it isn’t included).
  /// </summary>
  public Platformus.Core.Domain.Models.User? User { get; set; }

  /// <summary>
  /// Creation time (UTC).
  /// </summary>
  public DateTime Created { get; set; }

  public Booking() { }

  /// <summary>
  /// Creates a model from the entity.
  /// </summary>
  public Booking(Data.Entities.Booking bookingEntity)
  {
    this.Id = bookingEntity.Id;
    this.Session = bookingEntity.Session == null ? new Session { Id = bookingEntity.SessionId } : new Session(bookingEntity.Session);
    this.User = bookingEntity.User == null ? new Platformus.Core.Domain.Models.User { Id = bookingEntity.UserId } : new Platformus.Core.Domain.Models.User(bookingEntity.User, mapCredentials: false, mapUserRoles: false);
    this.Created = bookingEntity.Created;
  }

  /// <inheritdoc/>
  public Data.Entities.Booking ToEntity()
  {
    return new Data.Entities.Booking {
      Id = this.Id,
      SessionId = this.Session?.Id ?? 0,
      UserId = this.User?.Id ?? 0,
      Created = this.Created
    };
  }
}
