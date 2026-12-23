using Magicalizer.Api.Dto.Abstractions;
using HttpMethod = Magicalizer.Api.Dto.Abstractions.HttpMethod;

namespace FitnessAppBackend.Api.Dto;

/// <summary>
/// Session of the schedule: an activity led by a trainer at a time, with a limited number of places that the members
/// book in the app.
/// </summary>
[Magicalized("/api/v1/sessions")]
[AuthorizedOnly($"{nameof(Session)}.{nameof(HttpMethod.Get)}", HttpMethod.Get)]
[AuthorizedOnly($"{nameof(Session)}.{nameof(HttpMethod.Post)}", HttpMethod.Post)]
[AuthorizedOnly($"{nameof(Session)}.{nameof(HttpMethod.Put)}", HttpMethod.Put)]
[AuthorizedOnly($"{nameof(Session)}.{nameof(HttpMethod.Patch)}", HttpMethod.Patch)]
[AuthorizedOnly($"{nameof(Session)}.{nameof(HttpMethod.Delete)}", HttpMethod.Delete)]
public class Session : IDto<Domain.Models.Session>
{
  /// <summary>
  /// Session ID.
  /// </summary>
  public int Id { get; set; }

  /// <summary>
  /// Activity of the session (only its ID is set if it isn’t included).
  /// </summary>
  public Activity? Activity { get; set; }

  /// <summary>
  /// Trainer of the session (null if it isn’t set yet) (only its ID is set if it isn’t included).
  /// </summary>
  public Trainer? Trainer { get; set; }

  /// <summary>
  /// Start time (UTC).
  /// </summary>
  public DateTime Starts { get; set; }

  /// <summary>
  /// Duration in minutes.
  /// </summary>
  public int Duration { get; set; }

  /// <summary>
  /// Number of places.
  /// </summary>
  public int Capacity { get; set; }

  /// <summary>
  /// Number of the booked places, it’s kept by the bookings.
  /// </summary>
  public int BookingCount { get; set; }

  public Session() { }

  /// <summary>
  /// Creates a DTO from the model.
  /// </summary>
  public Session(Domain.Models.Session sessionModel)
  {
    this.Id = sessionModel.Id;
    this.Activity = sessionModel.Activity == null ? null : new Activity(sessionModel.Activity);
    this.Trainer = sessionModel.Trainer == null ? null : new Trainer(sessionModel.Trainer);
    this.Starts = sessionModel.Starts;
    this.Duration = sessionModel.Duration;
    this.Capacity = sessionModel.Capacity;
    this.BookingCount = sessionModel.BookingCount;
  }

  /// <inheritdoc/>
  public Domain.Models.Session ToModel()
  {
    return new Domain.Models.Session {
      Id = this.Id,
      Activity = this.Activity?.ToModel(),
      Trainer = this.Trainer?.ToModel(),
      Starts = this.Starts,
      Duration = this.Duration,
      Capacity = this.Capacity,
      BookingCount = this.BookingCount
    };
  }
}
