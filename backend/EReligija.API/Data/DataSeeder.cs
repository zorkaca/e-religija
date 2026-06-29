using EReligija.API.Models;
using Microsoft.EntityFrameworkCore;

namespace EReligija.API.Data;

public static class DataSeeder
{
    private const string DefaultClergyPassword = "Clergy123!";
    private const string FerhadijaAddress = "Kralja Petra I Karađorđevića, 78000";
    private const string FerhadijaCity = "Banja Luka";
    private const double FerhadijaLatitude = 44.767498;
    private const double FerhadijaLongitude = 17.187218;

    public static async Task SeedAsync(AppDbContext context)
    {
        await context.Database.MigrateAsync();
        await RemoveGenericChristianityAsync(context);

        if (!await context.Religions.AnyAsync())
        {
            var religions = new List<Religion>
            {
                new() {
                    Name = "Pravoslavlje",
                    Code = "pravoslavlje",
                    Description = "Pravoslavna hrišćanska vjera",
                    ColorPrimary = "#1a3a5c",
                    ColorSecondary = "#c9a84c",
                    ColorAccent = "#8b0000",
                    IconSymbol = "✝",
                    BackgroundGradient = "linear-gradient(135deg, #1a3a5c 0%, #2d6a9f 100%)"
                },
                new() {
                    Name = "Katoličanstvo",
                    Code = "katolicanstvo",
                    Description = "Rimokatolička hrišćanska vjera",
                    ColorPrimary = "#ffcc00",
                    ColorSecondary = "#ffffff",
                    ColorAccent = "#ffd700",
                    IconSymbol = "✝",
                    BackgroundGradient = "linear-gradient(135deg, #003399 0%, #ffcc00 100%)"
                },
                new() {
                    Name = "Islam",
                    Code = "islam",
                    Description = "Islamska vjera",
                    ColorPrimary = "#006633",
                    ColorSecondary = "#ffffff",
                    ColorAccent = "#c0a060",
                    IconSymbol = "☪",
                    BackgroundGradient = "linear-gradient(135deg, #004d26 0%, #006633 100%)"
                }
            };
            await context.Religions.AddRangeAsync(religions);
            await context.SaveChangesAsync();
        }

        var pravRelId = (await context.Religions.FirstAsync(r => r.Code == "pravoslavlje")).Id;
        var katRelId = (await context.Religions.FirstAsync(r => r.Code == "katolicanstvo")).Id;
        var islRelId = (await context.Religions.FirstAsync(r => r.Code == "islam")).Id;

        if (!await context.CeremonyTypes.AnyAsync())
        {
            var ceremonies = new List<CeremonyType>
            {
                new() { Name = "Vjenčanje", Description = "Crkveno vjenčanje", DurationMinutes = 90, IconName = "favorite", ReligionId = pravRelId },
                new() { Name = "Krštenje", Description = "Sveto krštenje", DurationMinutes = 60, IconName = "water_drop", ReligionId = pravRelId },
                new() { Name = "Sahrana", Description = "Sahranjivanje pokojnika", DurationMinutes = 60, IconName = "church", ReligionId = pravRelId },
                new() { Name = "Parastos", Description = "Parastos / pomen za pokojnike", DurationMinutes = 45, IconName = "light_mode", ReligionId = pravRelId },
                new() { Name = "Pričest", Description = "Sveta pričest", DurationMinutes = 30, IconName = "volunteer_activism", ReligionId = pravRelId },
                new() { Name = "Ispovijest", Description = "Sveta ispovijest", DurationMinutes = 30, IconName = "person", ReligionId = pravRelId },
                new() { Name = "Blagoslov doma", Description = "Blagoslov kuće ili stana", DurationMinutes = 60, IconName = "home", ReligionId = pravRelId },
                new() { Name = "Vjerska pouka", Description = "Vjeronauka i vjerska pouka", DurationMinutes = 60, IconName = "menu_book", ReligionId = pravRelId },

                new() { Name = "Vjenčanje", Description = "Crkveno vjenčanje", DurationMinutes = 90, IconName = "favorite", ReligionId = katRelId },
                new() { Name = "Krštenje", Description = "Sveto krštenje", DurationMinutes = 60, IconName = "water_drop", ReligionId = katRelId },
                new() { Name = "Sahrana", Description = "Sahranjivanje pokojnika", DurationMinutes = 60, IconName = "church", ReligionId = katRelId },
                new() { Name = "Pričest", Description = "Sveta pričest", DurationMinutes = 30, IconName = "volunteer_activism", ReligionId = katRelId },
                new() { Name = "Ispovijest", Description = "Sveta ispovijest (Sakrament pomirenja)", DurationMinutes = 30, IconName = "person", ReligionId = katRelId },
                new() { Name = "Krizma", Description = "Sakrament potvrde", DurationMinutes = 60, IconName = "star", ReligionId = katRelId },
                new() { Name = "Blagoslov doma", Description = "Blagoslov kuće ili stana", DurationMinutes = 60, IconName = "home", ReligionId = katRelId },
                new() { Name = "Vjerska pouka", Description = "Vjeronauka i kateheza", DurationMinutes = 60, IconName = "menu_book", ReligionId = katRelId },

                new() { Name = "Nikah (vjenčanje)", Description = "Islamsko vjenčanje", DurationMinutes = 60, IconName = "favorite", ReligionId = islRelId },
                new() { Name = "Dženaza (sahrana)", Description = "Islamska sahrana", DurationMinutes = 45, IconName = "mosque", ReligionId = islRelId },
                new() { Name = "Hatma", Description = "Hatma - učenje Kur'ana", DurationMinutes = 90, IconName = "menu_book", ReligionId = islRelId },
                new() { Name = "Mevlud", Description = "Mevlud - proslava Poslanikovog rođendana", DurationMinutes = 90, IconName = "celebration", ReligionId = islRelId },
                new() { Name = "Tevhid", Description = "Tevhid - dova za pokojnike", DurationMinutes = 60, IconName = "light_mode", ReligionId = islRelId },
                new() { Name = "Sunnet (obrezivanje)", Description = "Islamski obred obrezivanja", DurationMinutes = 30, IconName = "child_care", ReligionId = islRelId },
                new() { Name = "Vjerska pouka", Description = "Vjerska pouka i mekteb", DurationMinutes = 60, IconName = "school", ReligionId = islRelId },
            };
            await context.CeremonyTypes.AddRangeAsync(ceremonies);
            await context.SaveChangesAsync();
        }

        if (!await context.Users.AnyAsync(u => u.Role == UserRole.Admin))
        {
            var admin = new User
            {
                FirstName = "Admin",
                LastName = "System",
                Email = "admin@ereligija.ba",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!"),
                Role = UserRole.Admin,
                PhoneNumber = "+387 33 000 000"
            };
            await context.Users.AddAsync(admin);
            await context.SaveChangesAsync();
        }

        if (!await context.ReligiousObjects.AnyAsync())
        {
            var pravId = (await context.Religions.FirstAsync(r => r.Code == "pravoslavlje")).Id;
            var katId = (await context.Religions.FirstAsync(r => r.Code == "katolicanstvo")).Id;
            var islId = (await context.Religions.FirstAsync(r => r.Code == "islam")).Id;

            var objects = new List<ReligiousObject>
            {
                new() { Name = "Saborni hram Hristovog Vaskrsenja", Address = "Ulica Slobode 1", City = "Sarajevo", ObjectType = ReligiousObjectType.OrthodoxChurch, WorkingHours = "08:00 - 18:00", ReligionId = pravId, Description = "Pravoslavna sabornica u Sarajevu", PhoneNumber = "+387 33 100 100", Email = "saborni@ereligija.ba", Latitude = 43.857775, Longitude = 18.421843 },
                new() { Name = "Manastir Tvrdoš", Address = "Tvrdoš bb", City = "Trebinje", ObjectType = ReligiousObjectType.Monastery, WorkingHours = "07:00 - 19:00", ReligionId = pravId, Description = "Manastir iz 16. vijeka", PhoneNumber = "+387 59 200 200", Email = "tvrdos@ereligija.ba", Latitude = 42.709000, Longitude = 17.914000 },
                new() { Name = "Crkva Svetog Ante", Address = "Franjina 1", City = "Sarajevo", ObjectType = ReligiousObjectType.CatholicChurch, WorkingHours = "07:00 - 20:00", ReligionId = katId, Description = "Franjevačka crkva u centru Sarajeva", PhoneNumber = "+387 33 300 300", Email = "sveti.ante@ereligija.ba", Latitude = 43.859000, Longitude = 18.425000 },
                new() { Name = "Katedrala Srca Isusova", Address = "Ferhadija 2", City = "Sarajevo", ObjectType = ReligiousObjectType.CatholicChurch, WorkingHours = "07:00 - 19:00", ReligionId = katId, Description = "Rimokatolička katedrala", PhoneNumber = "+387 33 400 400", Email = "katedrala@ereligija.ba", Latitude = 43.859300, Longitude = 18.423300 },
                new() { Name = "Begova džamija", Address = "Sarači 8", City = "Sarajevo", ObjectType = ReligiousObjectType.Mosque, WorkingHours = "05:00 - 22:00", ReligionId = islId, Description = "Najpoznatija džamija u BiH", PhoneNumber = "+387 33 500 500", Email = "begova@ereligija.ba", Latitude = 43.859200, Longitude = 18.429200 },
                new() { Name = "Džamija Ferhat-paše Sokolovića", Address = FerhadijaAddress, City = FerhadijaCity, ObjectType = ReligiousObjectType.Mosque, WorkingHours = "05:00 - 21:00", ReligionId = islId, Description = "Historijska džamija Ferhadija u Banja Luci", PhoneNumber = "+387 51 600 600", Email = "ferhatpasa@ereligija.ba", Latitude = FerhadijaLatitude, Longitude = FerhadijaLongitude },
                new() { Name = "Mesdžid Kovači", Address = "Kovači 1", City = "Sarajevo", ObjectType = ReligiousObjectType.Mesdzhid, WorkingHours = "06:00 - 20:00", ReligionId = islId, Description = "Lokalni mesdžid u Kovačima", PhoneNumber = "+387 33 700 700", Email = "kovaci@ereligija.ba", Latitude = 43.860300, Longitude = 18.433300 },
            };
            await context.ReligiousObjects.AddRangeAsync(objects);
            await context.SaveChangesAsync();
        }

        await EnrichReligiousObjectsAsync(context);
        await ApplyLocationPatchesAsync(context);
        await SeedClergyUsersAsync(context);
    }

    private static async Task RemoveGenericChristianityAsync(AppDbContext context)
    {
        var genericChristianity = await context.Religions.FirstOrDefaultAsync(r => r.Code == "hrischanstvo");
        if (genericChristianity == null)
        {
            return;
        }

        var ceremonyIds = await context.CeremonyTypes
            .Where(c => c.ReligionId == genericChristianity.Id)
            .Select(c => c.Id)
            .ToListAsync();

        if (ceremonyIds.Count > 0)
        {
            var appointments = await context.Appointments
                .Where(a => ceremonyIds.Contains(a.CeremonyTypeId))
                .ToListAsync();
            context.Appointments.RemoveRange(appointments);
            context.CeremonyTypes.RemoveRange(await context.CeremonyTypes.Where(c => ceremonyIds.Contains(c.Id)).ToListAsync());
        }

        var usersWithReligion = await context.Users
            .Where(u => u.ReligionId == genericChristianity.Id)
            .ToListAsync();

        foreach (var user in usersWithReligion)
        {
            user.ReligionId = null;
        }

        context.Religions.Remove(genericChristianity);
        await context.SaveChangesAsync();
    }

    private static async Task EnrichReligiousObjectsAsync(AppDbContext context)
    {
        var enrichments = new Dictionary<string, (string Email, double Lat, double Lng)>(StringComparer.OrdinalIgnoreCase)
        {
            ["Saborni hram Hristovog Vaskrsenja"] = ("saborni@ereligija.ba", 43.857775, 18.421843),
            ["Manastir Tvrdoš"] = ("tvrdos@ereligija.ba", 42.709000, 17.914000),
            ["Crkva Svetog Ante"] = ("sveti.ante@ereligija.ba", 43.859000, 18.425000),
            ["Katedrala Srca Isusova"] = ("katedrala@ereligija.ba", 43.859300, 18.423300),
            ["Begova džamija"] = ("begova@ereligija.ba", 43.859200, 18.429200),
            ["Džamija Ferhat-paše Sokolovića"] = ("ferhatpasa@ereligija.ba", FerhadijaLatitude, FerhadijaLongitude),
            ["Mesdžid Kovači"] = ("kovaci@ereligija.ba", 43.860300, 18.433300),
        };

        var objects = await context.ReligiousObjects.ToListAsync();
        var changed = false;

        foreach (var obj in objects)
        {
            if (!enrichments.TryGetValue(obj.Name, out var data))
            {
                continue;
            }

            if (string.IsNullOrWhiteSpace(obj.Email))
            {
                obj.Email = data.Email;
                changed = true;
            }

            if (!obj.Latitude.HasValue || !obj.Longitude.HasValue)
            {
                obj.Latitude = data.Lat;
                obj.Longitude = data.Lng;
                changed = true;
            }
        }

        if (changed)
        {
            await context.SaveChangesAsync();
        }
    }

    private static async Task ApplyLocationPatchesAsync(AppDbContext context)
    {
        var ferhadija = await context.ReligiousObjects
            .FirstOrDefaultAsync(o => o.Name == "Džamija Ferhat-paše Sokolovića");

        if (ferhadija == null)
        {
            return;
        }

        ferhadija.Address = FerhadijaAddress;
        ferhadija.City = FerhadijaCity;
        ferhadija.Latitude = FerhadijaLatitude;
        ferhadija.Longitude = FerhadijaLongitude;

        await context.SaveChangesAsync();
    }

    private static async Task SeedClergyUsersAsync(AppDbContext context)
    {
        var pravId = (await context.Religions.FirstAsync(r => r.Code == "pravoslavlje")).Id;
        var katId = (await context.Religions.FirstAsync(r => r.Code == "katolicanstvo")).Id;
        var islId = (await context.Religions.FirstAsync(r => r.Code == "islam")).Id;

        var clergyDefinitions = new (string FirstName, string LastName, string Email, string Phone, int ReligionId)[]
        {
            ("Petar", "Popović", "pop.saborni@ereligija.ba", "+387 33 100 101", pravId),
            ("Vasilije", "Mitrović", "pop.tvrdos@ereligija.ba", "+387 59 200 201", pravId),
            ("Ante", "Babić", "pop.ante@ereligija.ba", "+387 33 300 301", katId),
            ("Marko", "Kovač", "pop.katedrala@ereligija.ba", "+387 33 400 401", katId),
            ("Ahmed", "Hadžić", "imam.begova@ereligija.ba", "+387 33 500 501", islId),
            ("Emir", "Salihović", "imam.ferhat@ereligija.ba", "+387 51 600 601", islId),
            ("Harun", "Imamović", "imam.kovaci@ereligija.ba", "+387 33 700 701", islId),
        };

        var changed = false;

        foreach (var clergy in clergyDefinitions)
        {
            var existing = await context.Users.FirstOrDefaultAsync(u => u.Email == clergy.Email);
            if (existing == null)
            {
                await context.Users.AddAsync(new User
                {
                    FirstName = clergy.FirstName,
                    LastName = clergy.LastName,
                    Email = clergy.Email,
                    PhoneNumber = clergy.Phone,
                    Role = UserRole.Clergy,
                    ReligionId = clergy.ReligionId,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(DefaultClergyPassword)
                });
                changed = true;
                continue;
            }

            if (existing.Role != UserRole.Clergy)
            {
                existing.Role = UserRole.Clergy;
                changed = true;
            }

            if (existing.ReligionId != clergy.ReligionId)
            {
                existing.ReligionId = clergy.ReligionId;
                changed = true;
            }

            if (string.IsNullOrWhiteSpace(existing.PhoneNumber))
            {
                existing.PhoneNumber = clergy.Phone;
                changed = true;
            }
        }

        if (changed)
        {
            await context.SaveChangesAsync();
        }

        await LinkClergyToObjectsAsync(context);
    }

    private static async Task LinkClergyToObjectsAsync(AppDbContext context)
    {
        var links = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["saborni@ereligija.ba"] = "pop.saborni@ereligija.ba",
            ["tvrdos@ereligija.ba"] = "pop.tvrdos@ereligija.ba",
            ["sveti.ante@ereligija.ba"] = "pop.ante@ereligija.ba",
            ["katedrala@ereligija.ba"] = "pop.katedrala@ereligija.ba",
            ["begova@ereligija.ba"] = "imam.begova@ereligija.ba",
            ["ferhatpasa@ereligija.ba"] = "imam.ferhat@ereligija.ba",
            ["kovaci@ereligija.ba"] = "imam.kovaci@ereligija.ba",
        };

        var clergyUsers = await context.Users
            .Where(u => u.Role == UserRole.Clergy)
            .ToListAsync();

        var objects = await context.ReligiousObjects.ToListAsync();
        var changed = false;

        foreach (var obj in objects)
        {
            if (string.IsNullOrWhiteSpace(obj.Email) ||
                !links.TryGetValue(obj.Email.Trim(), out var clergyEmail))
            {
                continue;
            }

            var clergy = clergyUsers.FirstOrDefault(u => u.Email.Equals(clergyEmail, StringComparison.OrdinalIgnoreCase));
            if (clergy == null)
            {
                continue;
            }

            if (obj.ClergypersonId != clergy.Id)
            {
                obj.ClergypersonId = clergy.Id;
                changed = true;
            }

            if (clergy.ReligiousObjectId != obj.Id)
            {
                clergy.ReligiousObjectId = obj.Id;
                changed = true;
            }
        }

        if (changed)
        {
            await context.SaveChangesAsync();
        }
    }
}
