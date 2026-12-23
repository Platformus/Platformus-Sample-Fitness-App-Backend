using FitnessAppBackend.Admin.HomePageWidgets;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Platformus.Content.Shared;
using Platformus.Core.Admin;
using Platformus.Core.Admin.HomePageWidgets;

namespace FitnessAppBackend.Admin;

/// <summary>
/// Module of the sample in the admin panel: its pages, the Schedule dropdown (the sessions with the bookings, the
/// activities, and the trainers), the Studio dropdown (it's only declared here, the classes of the simple content put
/// their items into it, as their group is its code, see ContentSeeder.cs), and the widgets of the home page.
/// </summary>
public class FitnessAppBackendAdminModule : PlatformusAdminModule
{
  /// <inheritdoc/>
  public override IEnumerable<HomePageWidget> HomePageWidgets => [
    // The next sessions of the schedule with their booked places are the first widget, the latest bookings made by the
    // members in the app are next to them.
    new HomePageWidget { Type = typeof(UpcomingSessionsWidget), Position = 100 },
    new HomePageWidget { Type = typeof(LatestBookingsWidget), Position = 200 }
  ];

  /// <inheritdoc/>
  public override void ConfigureServices(IServiceCollection services)
  {
    services.AddValidatorsFromAssemblyContaining<Api.Dto.Validators.SessionValidator>();
  }

  /// <inheritdoc/>
  public override Task<IEnumerable<NavElement>> GetNavAsync(IServiceProvider services)
  {
    return Task.FromResult<IEnumerable<NavElement>>([
      new NavItem {
        Code = "Schedule",
        Icon = "calendar-week",
        Label = "Schedule",
        Position = 100,
        Items = [
          new NavItem { Url = "/sessions", Icon = "calendar-event", Label = "Sessions", Position = 410, Policy = Permissions.ContentView },
          new NavItem { Url = "/activities", Icon = "activity", Label = "Activities", Position = 420, Policy = Permissions.ContentView },
          new NavItem { Url = "/trainers", Icon = "person-badge", Label = "Trainers", Position = 430, Policy = Permissions.ContentView }
        ]
      },
      new NavItem { Code = "Studio", Icon = "building", Label = "Studio", Position = 150, Items = [] }
    ]);
  }
}
