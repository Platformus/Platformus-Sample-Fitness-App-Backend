using System.Text.Json;
using FitnessAppBackend.Members;
using Magicalizer.Filters.Abstractions;
using Microsoft.EntityFrameworkCore;
using Platformus.Content.Data.Entities;
using Platformus.Content.Domain.Services;
using Platformus.Content.Filters;
using Platformus.Content.Shared;
using Platformus.Core.Data.Entities;
using Platformus.Core.Data.Extensions;
using Platformus.Core.Domain.Services.Abstractions;
using Platformus.Core.Shared;

namespace FitnessAppBackend;

/// <summary>
/// Creates the content of the app on the first start (if there are no classes yet): the Ukrainian culture, the role of
/// the members, the classes of the simple content with their objects (the announcements, the FAQ, the memberships, and
/// the studio info; anyone can get them with the API), then the entities of the sample: the activities, the trainers,
/// the sessions of two weeks, and a member with the bookings. Everything can be changed in the admin panel then.
/// </summary>
public class ContentSeeder
{
  /// <summary>
  /// Email of the member created on the first start, to try the API of the app.
  /// </summary>
  public const string MemberEmail = "member@platformus.net";

  /// <summary>
  /// Password of the member created on the first start.
  /// </summary>
  public const string MemberPassword = "Member123!";

  private readonly DbContext dbContext;
  private readonly ClassCache classCache;
  private readonly ObjectService objectService;
  private readonly IPasswordHasher passwordHasher;

  /// <summary>
  /// Creates the seeder.
  /// </summary>
  public ContentSeeder(DbContext dbContext, ClassCache classCache, ObjectService objectService, IPasswordHasher passwordHasher)
  {
    this.dbContext = dbContext;
    this.classCache = classCache;
    this.objectService = objectService;
    this.passwordHasher = passwordHasher;
  }

  /// <summary>
  /// Creates the content if there are no classes yet.
  /// </summary>
  /// <param name="cancellationToken">Token to cancel the operation.</param>
  public async Task SeedAsync(CancellationToken cancellationToken = default)
  {
    if (await this.dbContext.Set<Class>().AnyAsync(cancellationToken)) return;

    await this.dbContext.InTransactionAsync(async () => {
      await this.CreateCulturesAsync(cancellationToken);
      await this.CreateMemberRoleAsync(cancellationToken);
      await this.CreateClassesAsync(cancellationToken);
      await this.CreateAnnouncementsAsync(cancellationToken);
      await this.CreateFaqItemsAsync(cancellationToken);
      await this.CreateMembershipsAsync(cancellationToken);
      await this.CreateStudioInfoAsync(cancellationToken);

      Dictionary<string, Data.Entities.Activity> activities = await this.CreateActivitiesAsync(cancellationToken);
      List<Data.Entities.Trainer> trainers = await this.CreateTrainersAsync(cancellationToken);
      List<Data.Entities.Session> sessions = await this.CreateSessionsAsync(activities, trainers, cancellationToken);

      await this.CreateMemberAsync(sessions, cancellationToken);
    }, cancellationToken);
  }

  // English is created by Platformus, Ukrainian is added.
  private async Task CreateCulturesAsync(CancellationToken cancellationToken)
  {
    if (!await this.dbContext.Set<Culture>().AnyAsync(c => c.Id == "uk", cancellationToken))
      this.dbContext.Add(new Culture { Id = "uk", Name = "Українська" });

    await this.dbContext.SaveChangesAsync(cancellationToken);
  }

  // The role of the members has no permissions: the members can't use the admin panel, only the API of the app.
  private async Task CreateMemberRoleAsync(CancellationToken cancellationToken)
  {
    this.dbContext.Add(new Role { Name = "Member", Code = Members.Members.RoleCode, Position = 100 });
    await this.dbContext.SaveChangesAsync(cancellationToken);
  }

  // The classes of the simple content: the editors change it in the admin panel (Objects), and the app gets it with the
  // API of the objects ("/api/v1/objects/{slug}"), anyone can get it (the GET method is enabled without a policy).
  // The schedule and the bookings have the rules, so they are the entities (see FitnessAppBackendDbContext).
  private async Task CreateClassesAsync(CancellationToken cancellationToken)
  {
    this.dbContext.Add(new Class {
      Name = "Announcement",
      PluralName = "Announcements",
      Code = "Announcement",
      Slug = "announcements",
      IsShownInMenu = true,
      Icon = "megaphone",
      Group = "Studio",
      Position = 110,
      Members = [
        CreateMember("Title", "Title", MemberTypes.SingleLinePlainText, 1, isLocalizable: true, isTitle: true, isShownInList: true, isFilterable: true, parameters: Parameters(isRequired: true, maxLength: 128)),
        CreateMember("Text", "Text", MemberTypes.MultilinePlainText, 2, isLocalizable: true, parameters: Parameters(isRequired: true, maxLength: 2000)),
        CreateMember("IsPinned", "Pinned", MemberTypes.BooleanFlag, 3, isShownInList: true, isFilterable: true)
      ],
      ApiMethods = [new ClassApiMethod { Method = "GET" }]
    });

    this.dbContext.Add(new Class {
      Name = "FAQ item",
      PluralName = "FAQ",
      Code = "FaqItem",
      Slug = "faq",
      IsShownInMenu = true,
      Icon = "question-circle",
      Group = "Studio",
      Position = 120,
      Members = [
        CreateMember("Question", "Question", MemberTypes.SingleLinePlainText, 1, isLocalizable: true, isTitle: true, isShownInList: true, isFilterable: true, parameters: Parameters(isRequired: true, maxLength: 256)),
        CreateMember("Answer", "Answer", MemberTypes.MultilinePlainText, 2, isLocalizable: true, parameters: Parameters(isRequired: true, maxLength: 2000)),
        CreateMember("Position", "Position", MemberTypes.IntegerNumber, 3, isShownInList: true)
      ],
      ApiMethods = [new ClassApiMethod { Method = "GET" }]
    });

    this.dbContext.Add(new Class {
      Name = "Membership",
      PluralName = "Memberships",
      Code = "Membership",
      Slug = "memberships",
      IsShownInMenu = true,
      Icon = "credit-card",
      Group = "Studio",
      Position = 130,
      Members = [
        CreateMember("Name", "Name", MemberTypes.SingleLinePlainText, 1, isLocalizable: true, isTitle: true, isShownInList: true, isFilterable: true, parameters: Parameters(isRequired: true, maxLength: 64)),
        CreateMember("Description", "Description", MemberTypes.MultilinePlainText, 2, isLocalizable: true, parameters: Parameters(maxLength: 512)),
        CreateMember("Price", "Price, ₴", MemberTypes.DecimalNumber, 3, isShownInList: true, isFilterable: true, parameters: Parameters(isRequired: true)),
        CreateMember("Position", "Position", MemberTypes.IntegerNumber, 4, isShownInList: true)
      ],
      ApiMethods = [new ClassApiMethod { Method = "GET" }]
    });

    this.dbContext.Add(new Class {
      IsSingleton = true,
      Name = "Studio info",
      Code = "StudioInfo",
      Slug = "studio-info",
      IsShownInMenu = true,
      Icon = "info-circle",
      Group = "Studio",
      Position = 140,
      Members = [
        CreateMember("Name", "Name", MemberTypes.SingleLinePlainText, 1, isLocalizable: true, isTitle: true, parameters: Parameters(isRequired: true, maxLength: 64)),
        CreateMember("Address", "Address", MemberTypes.SingleLinePlainText, 2, isLocalizable: true, parameters: Parameters(isRequired: true, maxLength: 256)),
        CreateMember("Phone", "Phone", MemberTypes.SingleLinePlainText, 3, parameters: Parameters(isRequired: true, maxLength: 32)),
        CreateMember("Email", "Email", MemberTypes.SingleLinePlainText, 4, parameters: Parameters(maxLength: 128)),
        CreateMember("OpeningHours", "Opening hours", MemberTypes.MultilinePlainText, 5, isLocalizable: true, parameters: Parameters(maxLength: 512))
      ],
      ApiMethods = [new ClassApiMethod { Method = "GET" }]
    });

    await this.dbContext.SaveChangesAsync(cancellationToken);

    // The objects are created by the services, they must get the classes from the database, not the tracked ones.
    this.dbContext.ChangeTracker.Clear();
    await this.classCache.ClearAsync();
  }

  private async Task CreateAnnouncementsAsync(CancellationToken cancellationToken)
  {
    (string En, string Uk)[][] announcements = [
      [
        ("The cycling studio is open!", "Відкрили студію сайклу!"),
        ("Twelve new bikes and the evening sessions on weekdays. Book a place in the app.", "Дванадцять нових велотренажерів і вечірні заняття в будні. Бронюйте місце в застосунку.")
      ],
      [
        ("Open day on Saturday", "День відкритих дверей у суботу"),
        ("Bring a friend: all the sessions are free for the guests this Saturday.", "Приходьте з другом: цієї суботи всі заняття для гостей безкоштовні.")
      ],
      [
        ("The new yoga trainer", "Новий тренер з йоги"),
        ("Olena leads the morning yoga now, try the session at 9:00.", "Тепер ранкову йогу веде Олена, спробуйте заняття о 9:00.")
      ]
    ];

    bool isPinned = true;

    foreach ((string En, string Uk)[] announcement in announcements)
    {
      await this.CreateObjectAsync("Announcement", new Dictionary<string, JsonElement> {
        ["Title"] = Localized(announcement[0]),
        ["Text"] = Localized(announcement[1]),
        ["IsPinned"] = JsonSerializer.SerializeToElement(isPinned)
      }, cancellationToken);

      isPinned = false;
    }
  }

  private async Task CreateFaqItemsAsync(CancellationToken cancellationToken)
  {
    (string En, string Uk)[][] faqItems = [
      [
        ("How do I book a session?", "Як забронювати заняття?"),
        ("Sign up in the app, open the schedule, and tap “Book”. The session appears in “My schedule”.", "Зареєструйтеся в застосунку, відкрийте розклад і натисніть «Забронювати». Заняття з’явиться в «Моєму розкладі».")
      ],
      [
        ("Can I cancel a booking?", "Чи можна скасувати бронювання?"),
        ("Yes, any time before the session starts, so someone else can take the place.", "Так, будь-коли до початку заняття, щоб місце могла зайняти інша людина.")
      ],
      [
        ("What should I bring?", "Що взяти з собою?"),
        ("Sportswear, a towel, and water. We have the mats and the lockers.", "Спортивний одяг, рушник і воду. Килимки та шафки в нас є.")
      ],
      [
        ("Is there parking?", "Чи є парковка?"),
        ("Yes, free parking for the members in the yard of the building.", "Так, безкоштовна парковка для учасників у дворі будинку.")
      ]
    ];

    int position = 10;

    foreach ((string En, string Uk)[] faqItem in faqItems)
    {
      await this.CreateObjectAsync("FaqItem", new Dictionary<string, JsonElement> {
        ["Question"] = Localized(faqItem[0]),
        ["Answer"] = Localized(faqItem[1]),
        ["Position"] = JsonSerializer.SerializeToElement(position)
      }, cancellationToken);

      position += 10;
    }
  }

  private async Task CreateMembershipsAsync(CancellationToken cancellationToken)
  {
    ((string En, string Uk) Name, (string En, string Uk) Description, decimal Price)[] memberships = [
      (("Single visit", "Разове відвідування"), ("Any group session.", "Будь-яке групове заняття."), 300),
      (("8 visits", "8 відвідувань"), ("Eight group sessions within a month.", "Вісім групових занять протягом місяця."), 1900),
      (("Unlimited", "Безліміт"), ("All the group sessions for a month.", "Усі групові заняття протягом місяця."), 2900),
      (("Personal training", "Персональне тренування"), ("A session with a trainer one-on-one.", "Заняття з тренером сам на сам."), 700)
    ];

    int position = 10;

    foreach (((string En, string Uk) Name, (string En, string Uk) Description, decimal Price) membership in memberships)
    {
      await this.CreateObjectAsync("Membership", new Dictionary<string, JsonElement> {
        ["Name"] = Localized(membership.Name),
        ["Description"] = Localized(membership.Description),
        ["Price"] = JsonSerializer.SerializeToElement(membership.Price),
        ["Position"] = JsonSerializer.SerializeToElement(position)
      }, cancellationToken);

      position += 10;
    }
  }

  private async Task CreateStudioInfoAsync(CancellationToken cancellationToken)
  {
    await this.CreateObjectAsync("StudioInfo", new Dictionary<string, JsonElement> {
      ["Name"] = Localized(("Pulse fitness studio", "Фітнес-студія «Пульс»")),
      ["Address"] = Localized(("1 Sportyvna Square, Kyiv", "Київ, Спортивна площа, 1")),
      ["Phone"] = JsonSerializer.SerializeToElement("+380 44 000 00 00"),
      ["Email"] = JsonSerializer.SerializeToElement("hello@pulse.example"),
      ["OpeningHours"] = Localized(("Mon–Fri: 7:00–22:00\nSat–Sun: 9:00–20:00", "Пн–Пт: 7:00–22:00\nСб–Нд: 9:00–20:00"))
    }, cancellationToken);
  }

  private async Task<Dictionary<string, Data.Entities.Activity>> CreateActivitiesAsync(CancellationToken cancellationToken)
  {
    Dictionary<string, Data.Entities.Activity> activities = new Dictionary<string, Data.Entities.Activity> {
      ["yoga"] = CreateActivity("#2E9E6B", 60, 10, ("Yoga", "Йога"), ("Hatha yoga for any level: the asanas, the breathing, and the relaxation.", "Хатха-йога для будь-якого рівня: асани, дихання та розслаблення.")),
      ["pilates"] = CreateActivity("#3A7BD5", 55, 20, ("Pilates", "Пілатес"), ("The deep muscles, the posture, and the flexibility.", "Глибокі м’язи, постава та гнучкість.")),
      ["hiit"] = CreateActivity("#E0533D", 45, 30, ("HIIT", "HIIT"), ("High-intensity interval training: short and intense.", "Високоінтенсивне інтервальне тренування: коротко та інтенсивно.")),
      ["cycling"] = CreateActivity("#F2A33A", 50, 40, ("Cycling", "Сайкл"), ("Indoor cycling to the music.", "Тренування на велотренажерах під музику.")),
      ["stretching"] = CreateActivity("#8E5BD0", 50, 50, ("Stretching", "Стретчинг"), ("A calm session for the flexibility and the recovery.", "Спокійне заняття для гнучкості та відновлення."))
    };

    this.dbContext.AddRange(activities.Values);
    await this.dbContext.SaveChangesAsync(cancellationToken);
    return activities;
  }

  // The trainers have no photos, they can be uploaded in the admin panel.
  private async Task<List<Data.Entities.Trainer>> CreateTrainersAsync(CancellationToken cancellationToken)
  {
    List<Data.Entities.Trainer> trainers = [
      CreateTrainer(10, ("Olena Kovalenko", "Олена Коваленко"), ("Yoga and stretching trainer, 8 years of practice.", "Тренерка з йоги та стретчингу, 8 років практики.")),
      CreateTrainer(20, ("Andrii Melnyk", "Андрій Мельник"), ("HIIT and cycling trainer, a former track and field athlete.", "Тренер з HIIT і сайклу, колишній легкоатлет.")),
      CreateTrainer(30, ("Iryna Bondar", "Ірина Бондар"), ("Pilates trainer, a physical therapist.", "Тренерка з пілатесу, фізична терапевтка."))
    ];

    this.dbContext.AddRange(trainers);
    await this.dbContext.SaveChangesAsync(cancellationToken);
    return trainers;
  }

  // The schedule of two weeks from yesterday (to have the past sessions too): three sessions a day, the times are in
  // UTC (7:00, 15:00, and 16:30 are 9:00, 17:00, and 18:30 in Kyiv in winter).
  private async Task<List<Data.Entities.Session>> CreateSessionsAsync(Dictionary<string, Data.Entities.Activity> activities, List<Data.Entities.Trainer> trainers, CancellationToken cancellationToken)
  {
    (TimeSpan Time, string Activity, int Trainer)[][] days = [
      [(new TimeSpan(7, 0, 0), "yoga", 0), (new TimeSpan(15, 0, 0), "pilates", 2), (new TimeSpan(16, 30, 0), "hiit", 1)],
      [(new TimeSpan(7, 0, 0), "stretching", 0), (new TimeSpan(15, 0, 0), "cycling", 1), (new TimeSpan(16, 30, 0), "pilates", 2)]
    ];

    List<Data.Entities.Session> sessions = [];
    DateTime today = DateTime.UtcNow.Date;

    for (int day = -1; day < 14; day++)
    {
      foreach ((TimeSpan Time, string Activity, int Trainer) slot in days[(day + 2) % 2])
      {
        Data.Entities.Activity activity = activities[slot.Activity];

        sessions.Add(new Data.Entities.Session {
          ActivityId = activity.Id,
          TrainerId = trainers[slot.Trainer].Id,
          Starts = DateTime.SpecifyKind(today.AddDays(day) + slot.Time, DateTimeKind.Utc),
          Duration = activity.Duration,
          Capacity = slot.Activity == "cycling" ? 12 : 15
        });
      }
    }

    this.dbContext.AddRange(sessions);
    await this.dbContext.SaveChangesAsync(cancellationToken);
    return sessions;
  }

  // A member to try the API of the app (see the .http file), with a past booking and two upcoming ones.
  private async Task CreateMemberAsync(List<Data.Entities.Session> sessions, CancellationToken cancellationToken)
  {
    Role role = await this.dbContext.Set<Role>().FirstAsync(r => r.Code == Members.Members.RoleCode, cancellationToken);
    User user = new User {
      Name = "Maria",
      Created = DateTime.UtcNow,
      Credentials = [new Credential { CredentialTypeId = CredentialTypes.EmailAndPassword, Identifier = MemberEmail, Secret = this.passwordHasher.Hash(MemberPassword) }],
      UserRoles = [new UserRole { RoleId = role.Id }]
    };

    this.dbContext.Add(user);
    await this.dbContext.SaveChangesAsync(cancellationToken);

    Data.Entities.Session[] bookedSessions = [
      sessions.First(),
      .. sessions.Where(s => s.Starts > DateTime.UtcNow.AddDays(1)).Take(2)
    ];

    foreach (Data.Entities.Session session in bookedSessions)
    {
      this.dbContext.Add(new Data.Entities.Booking { SessionId = session.Id, UserId = user.Id, Created = DateTime.UtcNow });
      session.BookingCount++;
    }

    await this.dbContext.SaveChangesAsync(cancellationToken);
  }

  private async Task CreateObjectAsync(string classCode, Dictionary<string, JsonElement> values, CancellationToken cancellationToken)
  {
    Platformus.Content.Domain.Models.Class @class = (await this.classCache.GetAsync(new ClassFilter { Code = new StringFilter { Equals = classCode } }, cancellationToken))!;

    await this.objectService.CreateAsync(@class, values, ObjectService.AllCultures, isPublished: true, cancellationToken);
  }

  private static Data.Entities.Activity CreateActivity(string color, int duration, int position, (string En, string Uk) name, (string En, string Uk) description)
  {
    return new Data.Entities.Activity {
      Color = color,
      Duration = duration,
      Position = position,
      LocalizedActivities = [
        new Data.Entities.LocalizedActivity { CultureId = "en", Name = name.En, Description = description.En },
        new Data.Entities.LocalizedActivity { CultureId = "uk", Name = name.Uk, Description = description.Uk }
      ]
    };
  }

  private static Data.Entities.Trainer CreateTrainer(int position, (string En, string Uk) name, (string En, string Uk) bio)
  {
    return new Data.Entities.Trainer {
      Position = position,
      LocalizedTrainers = [
        new Data.Entities.LocalizedTrainer { CultureId = "en", Name = name.En, Bio = bio.En },
        new Data.Entities.LocalizedTrainer { CultureId = "uk", Name = name.Uk, Bio = bio.Uk }
      ]
    };
  }

  private static Member CreateMember(string code, string name, string memberTypeId, int position, bool isLocalizable = false, bool isTitle = false, bool isShownInList = false, bool isFilterable = false, string? parameters = null)
  {
    return new Member {
      Name = name,
      Code = code,
      MemberTypeId = memberTypeId,
      IsTitle = isTitle,
      IsShownInList = isShownInList,
      IsFilterable = isFilterable,
      Parameters = parameters,
      IsLocalizable = isLocalizable,
      Position = position
    };
  }

  private static string? Parameters(bool isRequired = false, int? maxLength = null)
  {
    Dictionary<string, object> parameters = [];

    if (isRequired)
      parameters[MemberTypeParameters.IsRequired] = true;

    if (maxLength != null)
      parameters[MemberTypeParameters.MaxLength] = maxLength;

    return parameters.Count == 0 ? null : JsonSerializer.Serialize(parameters);
  }

  private static JsonElement Localized((string En, string Uk) value)
  {
    return JsonSerializer.SerializeToElement(new Dictionary<string, string> { ["en"] = value.En, ["uk"] = value.Uk });
  }
}
