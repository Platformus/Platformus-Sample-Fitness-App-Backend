using FitnessAppBackend.Admin;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Platformus.Content.Admin;
using Platformus.Core.Admin;
using Platformus.Core.Admin.Extensions;
using Platformus.Installation.Admin;

// The admin panel of the app: the standard sections of Platformus (the content: the announcements, the FAQ, the
// memberships, and the studio info; the files, the access: the staff and the members; and the configuration) and the
// module of the sample (see FitnessAppBackendAdminModule.cs): the pages of its entities (the Schedule section: the
// sessions with the bookings, the activities, and the trainers). The rich text editor (TinyMCE) is loaded from the CDN,
// so the app works without copying its files.
WebAssemblyHostBuilder builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddPlatformusAdmin(p => p
  .AddModule<InstallationAdminModule>()
  .AddModule<ContentAdminModule>()
  .AddModule<FitnessAppBackendAdminModule>()
);

builder.Services.Configure<TinyMCEOptions>(o => o.ScriptSrc = "https://cdn.jsdelivr.net/npm/tinymce@8.10.2/tinymce.min.js");
await builder.Build().RunAsync();
