# Platformus Sample Fitness App Backend

The backend and the admin panel of a mobile app of a fitness studio built with [Platformus](https://platformus.net/), a
simple headless CMS for .NET developers: there is no site, the app gets everything by the API. The members sign up and
sign in, see the schedule, book the places in the sessions, and cancel the bookings; the app shows the announcements,
the FAQ, the memberships (the prices), and the studio info too. The content is in English and Ukrainian.

The mobile app itself isn't here: the requests it makes are in
[`FitnessAppBackend.http`](FitnessAppBackend/FitnessAppBackend.http).

**[Live demo](https://fitness-app-backend-demo.platformus.net/)** · [Admin panel](https://fitness-app-backend-demo.platformus.net/admin) (log in as `admin@platformus.net` with the password
`Platformus123!`). Feel free to change anything there, the content is reset regularly.

![The documentation of the API](images/api.png)

## What It Shows

- the registration and the sign-in of the users of an app, with the tokens of Platformus;
- the users who get only their own data, whatever they request;
- the simple content as classes (no code) next to the entities with their rules;
- the policies of the API: some of it is public, some is for the members, the rest is for the staff;
- the OpenAPI document and Swagger UI.

![The schedule in the admin panel](images/admin-sessions.png)

![The widgets on the home page of the admin panel](images/admin-home.png)

## Quick Start

With the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0) installed, clone the repository and run the
`FitnessAppBackend` project:

```
git clone https://github.com/Platformus/Platformus-Sample-Fitness-App-Backend.git
cd Platformus-Sample-Fitness-App-Backend
dotnet run --project FitnessAppBackend
```

Or open `FitnessAppBackend.slnx` in Visual Studio or Rider and run the same project. No database server is needed, and
Platformus is restored from NuGet.

On the first start the app creates the SQLite database (`fitness-app-backend.db`), the administrator, and the content
(see `ContentSeeder.cs`), then:

| What | Where |
|---|---|
| The documentation of the API (Swagger UI) | http://localhost:5204 |
| The OpenAPI document | http://localhost:5204/openapi/v1.json |
| The admin panel | http://localhost:5204/admin, log in as `admin@platformus.net` with the password `Platformus123!` |

To try the API in Swagger UI, sign in with `POST /api/v1/access-tokens`:

```json
{ "identifier": "member@platformus.net", "secret": "Member123!" }
```

Then authorize with the access token of the response (the "Authorize" button). This member has the bookings already. The
requests of the app are step by step in `FitnessAppBackend/FitnessAppBackend.http`, they can be sent from Visual Studio,
Rider, or Visual Studio Code (with the REST Client extension).

The email and the password are the same in all the samples and are published here, so change them (and
`AccessTokenGenerator:ServerKey` in `appsettings.json`) before you publish a backend made from the sample.

To start again with the original content, stop the app and delete `fitness-app-backend.db` in the `FitnessAppBackend`
folder.

## Structure

| Folder | Contents |
|---|---|
| `FitnessAppBackend` | The backend: the setup (`Program.cs`), the content created on the first start (`ContentSeeder.cs`), the sign-up of the members, and the services with the rules of the studio |
| `FitnessAppBackend.Admin` | The admin panel (Blazor WebAssembly), hosted by the backend, with the pages of the schedule and the widgets |
| `FitnessAppBackend.Api.Dto` | The DTOs of the API and their validators |
| `FitnessAppBackend.Domain.Models` | The models the services work with |
| `FitnessAppBackend.Data.Entities` | The entities and their filters |

The content can be replaced in the admin panel, or in `ContentSeeder.cs` before the first start.

## How It Works

The sample shows the two kinds of the types of Platformus side by side, the authentication of the users of an app with
the credentials of Platformus, and how the users see only their own data.

### The Simple Content (Classes)

- The announcements, the FAQ, the memberships, and the studio info (a singleton) are the classes of Platformus with the
  objects: they are just the content without any rules, so there is no code for them. The editors change them in the
  admin panel (the Studio dropdown: the classes set their place in the menu, and the dropdown is declared in
  `FitnessAppBackend.Admin/FitnessAppBackendAdminModule.cs` to have the icon and the position), the classes can be
  changed there too (e.g. a new member).
- The app gets them with the API of the objects (`/api/v1/objects/{slug}`, e.g. `/api/v1/objects/faq`):
  the GET method is enabled for the classes without a policy, so anyone can get them (see `CreateClassesAsync` in
  `ContentSeeder.cs`, or the API methods on the page of a class in the admin panel). The localizable values are in the
  culture of the `culture` parameter.

### The Schedule (Entities)

- The activities, the trainers, the sessions, and the bookings are the entities of the sample, each one in the layers as
  the entities of Platformus: `FitnessAppBackend.Data.Entities` (the entities and the filters),
  `FitnessAppBackend.Domain.Models` (the models), and `FitnessAppBackend.Api.Dto` (the DTOs with the validators,
  Magicalizer builds the API from them, e.g. `/api/v1/sessions`). The tables are configured in
  `FitnessAppBackendDbContext.cs`, the assemblies are listed in the module of the sample (`FitnessAppBackendModule.cs`).
  They are the entities, as they have the relations and the rules (the places, the
  times), and the bookings are the data of the users.
- The activities and the trainers are localized (`LocalizedActivity` and `LocalizedTrainer`, a row per culture), their
  services (the `Services` folder) replace the localizations when they are edited.
- The schedule is public (the app shows it before the member signs in): the GET policies of the activities, the
  trainers, and the sessions are extended to allow anyone, the other methods are for the users who manage the content
  (see the policies in `Program.cs`).
- The admin panel (`FitnessAppBackend.Admin`) has the Schedule section: the sessions (a session shows its bookings, the
  staff can cancel them), the activities, and the trainers. The members are in Access (Users), with the "Member" role.

### The Members

- A member signs up with `POST /api/v1/sign-up` (`Controllers/SignUpController.cs`): it creates a user with the email
  and password credential and the "Member" role (`Members/SignUpService.cs`), and returns the same tokens as the
  standard sign-in (`POST /api/v1/access-tokens`). The app sends the access token in the `Authorization` header,
  refreshes it with the refresh token there, and revokes it on the sign-out (`POST /api/v1/access-tokens/revoke`). `GET
  /api/v1/profile` is the profile of the member.
- The "Member" role has no permissions, so the admin panel has nothing for the members (they can sign in there, but see
  no sections). They satisfy the `Member` policy (an authenticated user with the role), it's added to the GET, POST, and
  DELETE policies of the bookings.
- The members get only their own bookings: `Members/BookingPrefilter.cs` is applied to every query of the bookings
  before the filter of the request, so a member can't get others' bookings with any filter or ID (the staff gets all of
  them, see `Members/CurrentUser.cs`).
- `Services/BookingService.cs` has the rules of the studio: a member books a place for themselves (the user isn't taken
  from the request), once, in a future session, while there are free places (the place is taken in one statement, so two
  members can't take the last one), and cancels a booking before the session starts. A booking can't be changed (there
  are no PUT and PATCH). The number of the booked places of a session (`BookingCount`) is changed with the bookings only
  (see `Services/SessionService.cs`).
- The times are in UTC (e.g. `"2026-11-20T07:00:00Z"`), the app shows them in its time zone, as the admin panel does.

## Learn More

- [The article about this sample](https://docs.platformus.net/guide/samples/fitness-app-backend.html)
- [Registration of the users](https://docs.platformus.net/guide/recipes/registration.html)
- [Users see only their own data](https://docs.platformus.net/guide/recipes/own-data.html)
- [Installation](https://docs.platformus.net/guide/getting-started/installation.html): start your own project from the
  template

The other samples:

| Sample | What it shows |
|---|---|
| [Personal Website](https://github.com/Platformus/Platformus-Sample-Personal-Website) | The simplest one: everything is content, and the code is only the views |
| [Personal Blog](https://github.com/Platformus/Platformus-Sample-Personal-Blog) | A blog with the categories, the tags, the comments, and the RSS |
| [Headless Blog](https://github.com/Platformus/Platformus-Sample-Headless-Blog) | The same blog with the site on Next.js, updated by the webhooks |
| [Ecommerce](https://github.com/Platformus/Platformus-Sample-Ecommerce) | An online store: its own module with the products, the cart, and the orders |

## Links

Platformus: https://platformus.net/

Documentation: https://docs.platformus.net/

Sources on GitHub: https://github.com/Platformus/Platformus

Author: https://sikorsky.pro/

## License

Licensed under the [Apache License 2.0](LICENSE.txt), see also [NOTICE.txt](NOTICE.txt).
