using FitnessAppBackend;
using FitnessAppBackend.Api.Dto.Validators;
using FitnessAppBackend.Members;
using FluentValidation;
using Magicalizer.Domain.Services.Abstractions;
using Microsoft.EntityFrameworkCore;
using Platformus.Content.Api;
using Platformus.Content.Api.OpenApi.Extensions;
using Platformus.Content.Shared;
using Platformus.Core.Admin.Hosting.Extensions;
using Platformus.Core.Api.Authorization;
using Platformus.Core.Api.Extensions;
using Platformus.Core.Api.OpenApi.Extensions;
using Platformus.Core.Data.Extensions;
using Platformus.Files.Extensions;
using Platformus.Installation.Api;
using Platformus.Installation.Api.Extensions;
using AuthenticationSchemes = Platformus.Core.Shared.AuthenticationSchemes;
using ClaimTypes = Platformus.Core.Shared.ClaimTypes;
using Dto = FitnessAppBackend.Api.Dto;
using HttpMethod = Magicalizer.Api.Dto.Abstractions.HttpMethod;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
string connectionString = builder.Configuration.GetConnectionString("Default")!;

builder.Services.AddDbContext<DbContext, FitnessAppBackendDbContext>(options => options.UseSqlite(connectionString));
builder.Configuration.AddPlatformusDatabase(options => options.UseSqlite(connectionString), optional: true);
builder.Services.AddPlatformus(p => p
  .AddModule<InstallationModule>()
  .AddModule<ContentModule>()
  .AddModule<FitnessAppBackendModule>()
);

builder.Services.AddPlatformusFiles();

builder.Services.AddAuthorization(options => {
  // The schedule (the activities, the trainers, and the sessions) is managed by the users who manage the content, and
  // anyone gets it (the app shows it before the member signs in).
  options.AddCrudPolicies<Dto.Activity>(Permissions.ContentView, Permissions.ContentManage);
  options.AddCrudPolicies<Dto.Trainer>(Permissions.ContentView, Permissions.ContentManage);
  options.AddCrudPolicies<Dto.Session>(Permissions.ContentView, Permissions.ContentManage);
  options.ExtendPolicies(
    [PlatformusPolicies.Of<Dto.Activity>(HttpMethod.Get), PlatformusPolicies.Of<Dto.Trainer>(HttpMethod.Get), PlatformusPolicies.Of<Dto.Session>(HttpMethod.Get)],
    p => p.RequireAssertion(_ => true)
  );

  // The members (the users with the "Member" role, see SignUpController) get, make, and cancel the bookings too, only
  // their own ones (see BookingPrefilter and BookingService). The staff sees and cancels all of them. A booking isn't
  // changed (it's made or canceled), so there are no PUT and PATCH.
  options.AddPolicy(Members.PolicyName, p => p.AddAuthenticationSchemes(AuthenticationSchemes.Platformus).RequireAuthenticatedUser().RequireClaim(ClaimTypes.Role, Members.RoleCode));
  options.AddRPolicies<Dto.Booking>(Permissions.ContentView, Permissions.ContentManage);
  options.AddPermissionPolicy(PlatformusPolicies.Of<Dto.Booking>(HttpMethod.Post), Permissions.ContentManage);
  options.AddPermissionPolicy(PlatformusPolicies.Of<Dto.Booking>(HttpMethod.Delete), Permissions.ContentManage);
  options.ExtendPolicies(
    [PlatformusPolicies.Of<Dto.Booking>(HttpMethod.Get), PlatformusPolicies.Of<Dto.Booking>(HttpMethod.Post), PlatformusPolicies.Of<Dto.Booking>(HttpMethod.Delete)],
    Members.PolicyName
  );
});

// The API is described by OpenAPI ("/openapi/v1.json"): the sample's API (the entities and the sign-up), the API of
// Platformus (e.g. the access tokens and the profile), and the API of the objects of the classes (the announcements,
// the FAQ, the memberships, and the studio info).
builder.Services.AddOpenApi(options => {
  options.AddPlatformusCoreApi().AddPlatformusContentApi();
  options.AddDocumentTransformer((document, context, cancellationToken) => {
    document.Info.Title = "Pulse fitness studio API";
    document.Info.Description = "The API of the mobile app: sign up (POST /api/v1/sign-up) or sign in (POST /api/v1/access-tokens), then authorize with the access token. The member member@platformus.net with the password Member123! has the bookings already.";
    return Task.CompletedTask;
  });
});

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<CurrentUser>();
builder.Services.AddScoped<SignUpService>();
builder.Services.AddScoped<IQueryPrefilter<FitnessAppBackend.Data.Entities.Booking, FitnessAppBackend.Filters.BookingFilter>, BookingPrefilter>();
builder.Services.AddValidatorsFromAssemblyContaining<SignUpValidator>();
builder.Services.AddScoped<ContentSeeder>();

WebApplication app = builder.Build();

await app.EnsurePlatformusDatabaseCreatedAsync();

// The installer creates the administrator from the configuration, and the seeder creates the content (see below). Both
// skip what exists already, so they break nothing on the next starts, but in production it's better to remove them
// after the first start, so the app doesn't do this extra work on every start.
await app.InstallPlatformusAsync();

// The classes, the objects, the schedule, and a member with the bookings are created on the first start.
using (IServiceScope scope = app.Services.CreateScope())
  await scope.ServiceProvider.GetRequiredService<ContentSeeder>().SeedAsync();

if (!app.Environment.IsDevelopment())
  app.UseHsts();

app.UseHttpsRedirection();

// There is no site: the root is the documentation of the API for the developers of the app (Swagger UI), where the
// requests can be tried (sign in, then authorize with the access token). The admin panel is at "/admin".
app.UseSwaggerUI(options => {
  options.RoutePrefix = string.Empty;
  options.DocumentTitle = "Pulse fitness studio API";
  options.SwaggerEndpoint("/openapi/v1.json", "Pulse fitness studio API");
  options.EnablePersistAuthorization();
});

app.UsePlatformusAdmin();
app.UseStaticFiles();
// The API returns the content in the language of the request (the "Accept-Language" header or the "culture" query
// parameter) if it's one of the cultures created in the admin panel, otherwise in the default one (English).
app.UseRequestLocalization();
app.UseRouting();
app.UsePlatformusCoreApi();
app.MapPlatformusFiles();
app.MapOpenApi();
app.Run();
