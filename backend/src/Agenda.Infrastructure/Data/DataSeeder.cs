using Agenda.Application.Interfaces;
using Agenda.Domain.Entities;
using Agenda.Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Agenda.Infrastructure.Data;

public static class DataSeeder
{
    public static async Task SeedAsync(AgendaDbContext db, IPasswordHasher hasher, ILogger logger)
    {
        // ── Demo user (idempotent) ─────────────────────────────────
        bool demoExists = await db.Users.AnyAsync(u => u.Email == "demo@agenda.com");
        if (!demoExists)
        {
            logger.LogInformation("Creating demo user...");
            var demoUser = new User("demo", "demo@agenda.com", hasher.Hash("Demo@123"));
            db.Users.Add(demoUser);
            await db.SaveChangesAsync();
            logger.LogInformation("Demo user created.");
        }

        // ── Fictional contacts (only when table is empty) ─────────
        if (await db.Contacts.IgnoreQueryFilters().AnyAsync())
            return;

        logger.LogInformation("Seeding demo contacts...");

        // ── Fictional contacts (25) ───────────────────────────────
        var contacts = new List<Contact>
        {
            new("Ana",        "Silva",        "+55 81 99871-2345", "ana.silva@email.com"),
            new("Bruno",      "Santos",       "+55 11 98765-4321", "bruno.santos@gmail.com"),
            new("Carla",      "Oliveira",     "+55 21 97654-3210", "carla.oliveira@hotmail.com"),
            new("Daniel",     "Costa",        "+55 31 96543-2109", "daniel.costa@empresa.com.br"),
            new("Eduarda",    "Souza",        "+55 41 95432-1098", "eduarda.souza@email.com"),
            new("Felipe",     "Lima",         "+55 51 94321-0987", null),
            new("Gabriela",   "Ferreira",     "+55 61 93210-9876", "gabi.ferreira@gmail.com"),
            new("Henrique",   "Alves",        "+55 71 92109-8765", null),
            new("Isabela",    "Rodrigues",    "+55 85 91098-7654", "isabela.rodrigues@outlook.com"),
            new("João",       "Pereira",      "+55 92 90987-6543", "joao.pereira@email.com.br"),
            new("Karina",     "Barbosa",      "+55 11 99876-5432", "karina.barbosa@gmail.com"),
            new("Leonardo",   "Martins",      "+55 21 98765-4320", "leo.martins@empresa.com"),
            new("Mariana",    "Carvalho",     "+55 31 97654-3211", "mariana.c@email.com"),
            new("Nicolas",    "Fernandes",    "+55 41 96543-2108", null),
            new("Olivia",     "Gomes",        "+55 51 95432-1097", "olivia.gomes@hotmail.com"),
            new("Paulo",      "Ribeiro",      "+55 61 94321-0988", "paulo.ribeiro@email.com.br"),
            new("Quezia",     "Mendes",       "+55 71 93210-9875", null),
            new("Rafael",     "Cardoso",      "+55 85 92109-8766", "rafael.cardoso@email.com"),
            new("Sara",       "Teixeira",     "+55 92 91098-7653", "sara.teixeira@empresa.com.br"),
            new("Thiago",     "Nascimento",   "+55 81 90987-6544", null),
            new("Ursula",     "Vieira",       "+55 11 99765-4321", "ursula.vieira@email.com"),
            new("Victor",     "Lopes",        "+55 21 98654-3208", "victor.lopes@gmail.com"),
            new("Wanderley",  "Araujo",       "+55 31 97543-2107", "wanderley.a@hotmail.com"),
            new("Xavier",     "Monteiro",     "+55 41 96432-1096", null),
            new("Yasmin",     "Castro",       "+55 51 95321-0985", "yasmin.castro@email.com"),
        };

        db.Contacts.AddRange(contacts);
        await db.SaveChangesAsync();

        logger.LogInformation("Seed complete: {Count} contacts added.", contacts.Count);
    }
}
