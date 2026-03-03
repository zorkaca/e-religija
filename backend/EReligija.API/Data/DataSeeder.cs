using EReligija.API.Models;
using Microsoft.EntityFrameworkCore;

namespace EReligija.API.Data;

public static class DataSeeder
{
    public static async Task SeedAsync(AppDbContext context)
    {
        await context.Database.MigrateAsync();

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
                },
                new() {
                    Name = "Hrišćanstvo",
                    Code = "hrischanstvo",
                    Description = "Opšte hrišćanstvo",
                    ColorPrimary = "#4a235a",
                    ColorSecondary = "#d4af37",
                    ColorAccent = "#8b4513",
                    IconSymbol = "✝",
                    BackgroundGradient = "linear-gradient(135deg, #4a235a 0%, #7b3f8c 100%)"
                }
            };
            await context.Religions.AddRangeAsync(religions);
            await context.SaveChangesAsync();
        }

        var pravRelId = (await context.Religions.FirstAsync(r => r.Code == "pravoslavlje")).Id;
        var katRelId = (await context.Religions.FirstAsync(r => r.Code == "katolicanstvo")).Id;
        var islRelId = (await context.Religions.FirstAsync(r => r.Code == "islam")).Id;
        var hriRelId = (await context.Religions.FirstAsync(r => r.Code == "hrischanstvo")).Id;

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
                new() { Name = "Krizme", Description = "Sakrament potvrde", DurationMinutes = 60, IconName = "star", ReligionId = katRelId },
                new() { Name = "Blagoslov doma", Description = "Blagoslov kuće ili stana", DurationMinutes = 60, IconName = "home", ReligionId = katRelId },
                new() { Name = "Vjerska pouka", Description = "Vjeronauka i kateheza", DurationMinutes = 60, IconName = "menu_book", ReligionId = katRelId },

                new() { Name = "Nikah (vjenčanje)", Description = "Islamsko vjenčanje", DurationMinutes = 60, IconName = "favorite", ReligionId = islRelId },
                new() { Name = "Dženaza (sahrana)", Description = "Islamska sahrana", DurationMinutes = 45, IconName = "mosque", ReligionId = islRelId },
                new() { Name = "Hatma", Description = "Hatma - učenje Kur'ana", DurationMinutes = 90, IconName = "menu_book", ReligionId = islRelId },
                new() { Name = "Mevlud", Description = "Mevlud - proslava Poslanikovog rođendana", DurationMinutes = 90, IconName = "celebration", ReligionId = islRelId },
                new() { Name = "Tevhid", Description = "Tevhid - dova za pokojnike", DurationMinutes = 60, IconName = "light_mode", ReligionId = islRelId },
                new() { Name = "Sunnet (obrezivanje)", Description = "Islamski obred obrezivanja", DurationMinutes = 30, IconName = "child_care", ReligionId = islRelId },
                new() { Name = "Vjerska pouka", Description = "Vjerska pouka i mekteb", DurationMinutes = 60, IconName = "school", ReligionId = islRelId },

                new() { Name = "Vjenčanje", Description = "Hrišćansko vjenčanje", DurationMinutes = 90, IconName = "favorite", ReligionId = hriRelId },
                new() { Name = "Krštenje", Description = "Sveto krštenje", DurationMinutes = 60, IconName = "water_drop", ReligionId = hriRelId },
                new() { Name = "Sahrana", Description = "Sahranjivanje pokojnika", DurationMinutes = 60, IconName = "church", ReligionId = hriRelId },
                new() { Name = "Blagoslov doma", Description = "Blagoslov kuće", DurationMinutes = 60, IconName = "home", ReligionId = hriRelId },
                new() { Name = "Vjerska pouka", Description = "Vjeronauka", DurationMinutes = 60, IconName = "menu_book", ReligionId = hriRelId },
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
                new() { Name = "Saborni hram Hristovog Vaskrsenja", Address = "Ulica Slobode 1", City = "Sarajevo", ObjectType = ReligiousObjectType.OrthodoxChurch, WorkingHours = "08:00 - 18:00", ReligionId = pravId, Description = "Pravoslavna sabornica u Sarajevu", PhoneNumber = "+387 33 100 100" },
                new() { Name = "Manastir Tvrdoš", Address = "Tvrdoš bb", City = "Trebinje", ObjectType = ReligiousObjectType.Monastery, WorkingHours = "07:00 - 19:00", ReligionId = pravId, Description = "Manastir iz 16. vijeka", PhoneNumber = "+387 59 200 200" },
                new() { Name = "Crkva Svetog Ante", Address = "Franjina 1", City = "Sarajevo", ObjectType = ReligiousObjectType.CatholicChurch, WorkingHours = "07:00 - 20:00", ReligionId = katId, Description = "Franjevačka crkva u centru Sarajeva", PhoneNumber = "+387 33 300 300" },
                new() { Name = "Katedrala Srca Isusova", Address = "Ferhadija 2", City = "Sarajevo", ObjectType = ReligiousObjectType.CatholicChurch, WorkingHours = "07:00 - 19:00", ReligionId = katId, Description = "Rimokatolička katedrala", PhoneNumber = "+387 33 400 400" },
                new() { Name = "Begova džamija", Address = "Sarači 8", City = "Sarajevo", ObjectType = ReligiousObjectType.Mosque, WorkingHours = "05:00 - 22:00", ReligionId = islId, Description = "Najpoznatija džamija u BiH", PhoneNumber = "+387 33 500 500" },
                new() { Name = "Džamija Ferhat-paše Sokolovića", Address = "Ferhadija 1", City = "Banja Luka", ObjectType = ReligiousObjectType.Mosque, WorkingHours = "05:00 - 21:00", ReligionId = islId, Description = "Historijska džamija u Banja Luci", PhoneNumber = "+387 51 600 600" },
                new() { Name = "Mesdžid Kovači", Address = "Kovači 1", City = "Sarajevo", ObjectType = ReligiousObjectType.Mesdzhid, WorkingHours = "06:00 - 20:00", ReligionId = islId, Description = "Lokalni mesdžid u Kovačima", PhoneNumber = "+387 33 700 700" },
            };
            await context.ReligiousObjects.AddRangeAsync(objects);
            await context.SaveChangesAsync();
        }
    }
}
