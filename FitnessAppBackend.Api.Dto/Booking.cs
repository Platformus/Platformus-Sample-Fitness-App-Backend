using Magicalizer.Api.Dto.Abstractions;
using HttpMethod = Magicalizer.Api.Dto.Abstractions.HttpMethod;

namespace FitnessAppBackend.Api.Dto;

/// <summary>
/// Booking of a place in a session by a member of the studio (the "My schedule" of the app). A booking can be made or
/// canceled, but not changed.
/// </summary>
[Magicalized("/api/v1/bookings", HttpMethod.Get, HttpMethod.Post, HttpMethod.Delete)]
[AuthorizedOnly($"{nameof(Booking)}.{nameof(HttpMethod.Get)}", HttpMethod.Get)]
[AuthorizedOnly($"{nameof(Booking)}.{nameof(HttpMethod.Post)}", HttpMethod.Post)]
[AuthorizedOnly($"{nameof(Booking)}.{nameof(HttpMethod.Delete)}", HttpMethod.Delete)]
public class Booking : IDto<Domain.Models.Booking>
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
  public Platformus.Core.Api.Dto.User? User { get; set; }

  /// <summary>
  /// Creation time (UTC).
  /// </summary>
  public DateTime Created { get; set; }

  public Booking() { }

  /// <summary>
  /// Creates a DTO from the model.
  /// </summary>
  public Booking(Domain.Models.Booking bookingModel)
  {
    this.Id = bookingModel.Id;
    this.Session = bookingModel.Session == null ? null : new Session(bookingModel.Session);
    this.User = bookingModel.User == null ? null : new Platformus.Core.Api.Dto.User(bookingModel.User);
    this.Created = bookingModel.Created;
  }

  /// <inheritdoc/>
  public Domain.Models.Booking ToModel()
  {
    return new Domain.Models.Booking {
      Id = this.Id,
      Session = this.Session?.ToModel(),
      User = this.User?.ToModel(),
      Created = this.Created
    };
  }
}
