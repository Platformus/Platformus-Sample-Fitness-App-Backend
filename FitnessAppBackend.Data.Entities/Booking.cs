using Magicalizer.Data.Entities.Abstractions;

namespace FitnessAppBackend.Data.Entities;

/// <summary>
/// Booking of a place in a session by a member of the studio (the "My schedule" of the app). A booking can be made or
/// canceled, but not changed.
/// </summary>
public class Booking : IEntity<int>
{
  /// <summary>
  /// Booking ID.
  /// </summary>
  public int Id { get; set; }

  /// <summary>
  /// ID of the session that is booked.
  /// </summary>
  public int SessionId { get; set; }

  /// <summary>
  /// ID of the member who booked the session.
  /// </summary>
  public int UserId { get; set; }

  /// <summary>
  /// Creation time (UTC).
  /// </summary>
  public DateTime Created { get; set; }

  /// <summary>
  /// Session that is booked.
  /// </summary>
  public virtual Session? Session { get; set; }

  /// <summary>
  /// Member who booked the session.
  /// </summary>
  public virtual Platformus.Core.Data.Entities.User? User { get; set; }
}
