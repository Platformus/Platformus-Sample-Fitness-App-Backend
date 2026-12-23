using System.Reflection;
using Platformus.Core.Domain.Services;

namespace FitnessAppBackend;

/// <summary>
/// Module of the schedule: the activities, the trainers, the sessions, and the bookings. Their entities, models, and
/// DTOs are in their own assemblies, and Magicalizer builds their services and API.
/// </summary>
public class FitnessAppBackendModule : PlatformusModule
{
  /// <inheritdoc/>
  public override IEnumerable<Assembly> Assemblies => [
    typeof(Data.Entities.Booking).Assembly,
    typeof(Domain.Models.Booking).Assembly,
    typeof(Api.Dto.Booking).Assembly
  ];
}
