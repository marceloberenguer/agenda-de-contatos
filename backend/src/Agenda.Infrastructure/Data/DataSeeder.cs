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

        var contacts = new List<Contact>
        {
            // ── DDD 11 — São Paulo (20) ───────────────────────────
            new("Ana",         "Silva",        "+55 11 99001-0001", "ana.silva@email.com"),
            new("Bruno",       "Santos",       "+55 11 99001-0002", "bruno.santos@gmail.com"),
            new("Camila",      "Oliveira",     "+55 11 99001-0003", null),
            new("Daniel",      "Costa",        "+55 11 99001-0004", "daniel.costa@empresa.com.br"),
            new("Eduarda",     "Souza",        "+55 11 99001-0005", null),
            new("Felipe",      "Lima",         "+55 11 99001-0006", "felipe.lima@email.com"),
            new("Gabriela",    "Ferreira",     "+55 11 99001-0007", null),
            new("Henrique",    "Alves",        "+55 11 99001-0008", "henrique.alves@gmail.com"),
            new("Isabela",     "Rodrigues",    "+55 11 99001-0009", null),
            new("João",        "Pereira",      "+55 11 99001-0010", "joao.pereira@email.com.br"),
            new("Karina",      "Barbosa",      "+55 11 99001-0011", null),
            new("Leonardo",    "Martins",      "+55 11 99001-0012", "leo.martins@empresa.com"),
            new("Mariana",     "Carvalho",     "+55 11 99001-0013", null),
            new("Nicolas",     "Fernandes",    "+55 11 99001-0014", "nicolas.f@email.com"),
            new("Olivia",      "Gomes",        "+55 11 99001-0015", null),
            new("Paulo",       "Ribeiro",      "+55 11 99001-0016", "paulo.ribeiro@email.com.br"),
            new("Quezia",      "Mendes",       "+55 11 99001-0017", null),
            new("Rafael",      "Cardoso",      "+55 11 99001-0018", "rafael.cardoso@email.com"),
            new("Sara",        "Teixeira",     "+55 11 99001-0019", null),
            new("Thiago",      "Nascimento",   "+55 11 99001-0020", "thiago.nascimento@gmail.com"),

            // ── DDD 21 — Rio de Janeiro (20) ─────────────────────
            new("Ursula",      "Vieira",       "+55 21 98001-0001", null),
            new("Victor",      "Lopes",        "+55 21 98001-0002", "victor.lopes@email.com"),
            new("Wanderley",   "Araujo",       "+55 21 98001-0003", null),
            new("Xavier",      "Monteiro",     "+55 21 98001-0004", "xavier.monteiro@hotmail.com"),
            new("Yasmin",      "Castro",       "+55 21 98001-0005", "yasmin.castro@email.com"),
            new("Aline",       "Nunes",        "+55 21 98001-0006", null),
            new("Bernardo",    "Moreira",      "+55 21 98001-0007", "bernardo.moreira@gmail.com"),
            new("Claudia",     "Correia",      "+55 21 98001-0008", null),
            new("Diego",       "Dias",         "+55 21 98001-0009", "diego.dias@email.com"),
            new("Elisa",       "Freitas",      "+55 21 98001-0010", null),
            new("Fabio",       "Azevedo",      "+55 21 98001-0011", "fabio.azevedo@outlook.com"),
            new("Giovanna",    "Melo",         "+55 21 98001-0012", null),
            new("Hugo",        "Pires",        "+55 21 98001-0013", "hugo.pires@email.com"),
            new("Ingrid",      "Campos",       "+55 21 98001-0014", null),
            new("Jose",        "Medeiros",     "+55 21 98001-0015", "jose.medeiros@gmail.com"),
            new("Kelly",       "Reis",         "+55 21 98001-0016", null),
            new("Luciano",     "Santana",      "+55 21 98001-0017", "luciano.santana@email.com"),
            new("Monica",      "Ramos",        "+55 21 98001-0018", null),
            new("Nadia",       "Cavalcante",   "+55 21 98001-0019", "nadia.cavalcante@gmail.com"),
            new("Osvaldo",     "Cunha",        "+55 21 98001-0020", null),

            // ── DDD 31 — Belo Horizonte (15) ─────────────────────
            new("Patricia",    "Torres",       "+55 31 97001-0001", "patricia.torres@email.com"),
            new("Renato",      "Borges",       "+55 31 97001-0002", null),
            new("Silvia",      "Macedo",       "+55 31 97001-0003", "silvia.macedo@gmail.com"),
            new("Tiago",       "Matos",        "+55 31 97001-0004", null),
            new("Vanessa",     "Braga",        "+55 31 97001-0005", "vanessa.braga@email.com"),
            new("Wagner",      "Pinto",        "+55 31 97001-0006", null),
            new("Beatriz",     "Moura",        "+55 31 97001-0007", "beatriz.moura@outlook.com"),
            new("Caio",        "Rocha",        "+55 31 97001-0008", null),
            new("Debora",      "Coelho",       "+55 31 97001-0009", "debora.coelho@email.com"),
            new("Enzo",        "Xavier",       "+55 31 97001-0010", null),
            new("Flavia",      "Machado",      "+55 31 97001-0011", "flavia.machado@gmail.com"),
            new("Guilherme",   "Andrade",      "+55 31 97001-0012", null),
            new("Helena",      "Mendes",       "+55 31 97001-0013", "helena.mendes@empresa.com.br"),
            new("Ivan",        "Batista",      "+55 31 97001-0014", null),
            new("Jade",        "Leite",        "+55 31 97001-0015", "jade.leite@gmail.com"),

            // ── DDD 41 — Curitiba (15) ───────────────────────────
            new("Klaus",       "Siqueira",     "+55 41 96001-0001", null),
            new("Larissa",     "Pinheiro",     "+55 41 96001-0002", "larissa.pinheiro@email.com"),
            new("Marco",       "Brito",        "+55 41 96001-0003", null),
            new("Natalia",     "Paiva",        "+55 41 96001-0004", "natalia.paiva@gmail.com"),
            new("Otavio",      "Guimaraes",    "+55 41 96001-0005", null),
            new("Paula",       "Farias",       "+55 41 96001-0006", "paula.farias@hotmail.com"),
            new("Ricardo",     "Miranda",      "+55 41 96001-0007", null),
            new("Sabrina",     "Queiroz",      "+55 41 96001-0008", "sabrina.queiroz@email.com"),
            new("Tatiana",     "Bezerra",      "+55 41 96001-0009", null),
            new("Vitor",       "Tavares",      "+55 41 96001-0010", "vitor.tavares@gmail.com"),
            new("William",     "Duarte",       "+55 41 96001-0011", null),
            new("Alex",        "Barros",       "+55 41 96001-0012", "alex.barros@email.com"),
            new("Bianca",      "Morais",       "+55 41 96001-0013", null),
            new("Carlos",      "Mota",         "+55 41 96001-0014", "carlos.mota@empresa.com.br"),
            new("Diana",       "Almeida",      "+55 41 96001-0015", null),

            // ── DDD 51 — Porto Alegre (15) ───────────────────────
            new("Eduardo",     "Bastos",       "+55 51 95001-0001", "eduardo.bastos@email.com"),
            new("Fernanda",    "Nogueira",     "+55 51 95001-0002", null),
            new("Gustavo",     "Sampaio",      "+55 51 95001-0003", "gustavo.sampaio@gmail.com"),
            new("Helena",      "Luz",          "+55 51 95001-0004", null),
            new("Igor",        "Pimentel",     "+55 51 95001-0005", "igor.pimentel@email.com"),
            new("Juliana",     "Magalhaes",    "+55 51 95001-0006", null),
            new("Leticia",     "Marques",      "+55 51 95001-0007", "leticia.marques@outlook.com"),
            new("Marcos",      "Soares",       "+55 51 95001-0008", null),
            new("Nayara",      "Fonseca",      "+55 51 95001-0009", "nayara.fonseca@email.com"),
            new("Pedro",       "Basilio",      "+55 51 95001-0010", null),
            new("Regina",      "Vaz",          "+55 51 95001-0011", "regina.vaz@gmail.com"),
            new("Sergio",      "Lacerda",      "+55 51 95001-0012", null),
            new("Thais",       "Menezes",      "+55 51 95001-0013", "thais.menezes@email.com"),
            new("Ulisses",     "Abreu",        "+55 51 95001-0014", null),
            new("Vera",        "Carmo",        "+55 51 95001-0015", "vera.carmo@gmail.com"),

            // ── DDD 61 — Brasília (15) ───────────────────────────
            new("Wanda",       "Carneiro",     "+55 61 94001-0001", null),
            new("Yuri",        "Fonseca",      "+55 61 94001-0002", "yuri.fonseca@email.com"),
            new("Amanda",      "Rezende",      "+55 61 94001-0003", null),
            new("Adriano",     "Monteiro",     "+55 61 94001-0004", "adriano.monteiro@gmail.com"),
            new("Cecilia",     "Sousa",        "+55 61 94001-0005", null),
            new("Denis",       "Cavalcanti",   "+55 61 94001-0006", "denis.cavalcanti@email.com"),
            new("Elaine",      "Vilaca",       "+55 61 94001-0007", null),
            new("Fabian",      "Goncalves",    "+55 61 94001-0008", "fabian.goncalves@outlook.com"),
            new("Graciela",    "Matos",        "+55 61 94001-0009", null),
            new("Hercilio",    "Ferreira",     "+55 61 94001-0010", "hercilio.ferreira@email.com"),
            new("Ieda",        "Cunha",        "+55 61 94001-0011", null),
            new("Jamile",      "Barbosa",      "+55 61 94001-0012", "jamile.barbosa@gmail.com"),
            new("Kleberson",   "Lima",         "+55 61 94001-0013", null),
            new("Lorena",      "Santos",       "+55 61 94001-0014", "lorena.santos@email.com"),
            new("Murilo",      "Costa",        "+55 61 94001-0015", null),

            // ── DDD 71 — Salvador (10) ───────────────────────────
            new("Nathalie",    "Silva",        "+55 71 93001-0001", "nathalie.silva@gmail.com"),
            new("Omar",        "Pereira",      "+55 71 93001-0002", null),
            new("Priscila",    "Rodrigues",    "+55 71 93001-0003", "priscila.rodrigues@email.com"),
            new("Quintino",    "Alves",        "+55 71 93001-0004", null),
            new("Roberta",     "Oliveira",     "+55 71 93001-0005", "roberta.oliveira@hotmail.com"),
            new("Samuel",      "Souza",        "+55 71 93001-0006", null),
            new("Telma",       "Nascimento",   "+55 71 93001-0007", "telma.nascimento@email.com"),
            new("Ubiratan",    "Gomes",        "+55 71 93001-0008", null),
            new("Veronica",    "Carvalho",     "+55 71 93001-0009", "veronica.carvalho@gmail.com"),
            new("Weverton",    "Ribeiro",      "+55 71 93001-0010", null),

            // ── DDD 81 — Recife (10) ─────────────────────────────
            new("Xenia",       "Martins",      "+55 81 92001-0001", "xenia.martins@email.com"),
            new("Zoraide",     "Costa",        "+55 81 92001-0002", null),
            new("Augusto",     "Fernandes",    "+55 81 92001-0003", "augusto.fernandes@gmail.com"),
            new("Brenda",      "Mendes",       "+55 81 92001-0004", null),
            new("Claudio",     "Cardoso",      "+55 81 92001-0005", "claudio.cardoso@email.com"),
            new("Dirceu",      "Teixeira",     "+55 81 92001-0006", null),
            new("Edineide",    "Barbosa",      "+55 81 92001-0007", "edineide.barbosa@hotmail.com"),
            new("Francisco",   "Lopes",        "+55 81 92001-0008", null),
            new("Gisele",      "Araujo",       "+55 81 92001-0009", "gisele.araujo@email.com"),
            new("Hilton",      "Monteiro",     "+55 81 92001-0010", null),

            // ── DDD 85 — Fortaleza (10) ──────────────────────────
            new("Idalia",      "Nunes",        "+55 85 91001-0001", "idalia.nunes@gmail.com"),
            new("Jefferson",   "Moreira",      "+55 85 91001-0002", null),
            new("Kezia",       "Correia",      "+55 85 91001-0003", "kezia.correia@email.com"),
            new("Lenilson",    "Dias",         "+55 85 91001-0004", null),
            new("Marta",       "Freitas",      "+55 85 91001-0005", "marta.freitas@gmail.com"),
            new("Nelson",      "Azevedo",      "+55 85 91001-0006", null),
            new("Onelia",      "Melo",         "+55 85 91001-0007", "onelia.melo@email.com"),
            new("Poliane",     "Pires",        "+55 85 91001-0008", null),
            new("Quede",       "Campos",       "+55 85 91001-0009", "quede.campos@hotmail.com"),
            new("Ramires",     "Medeiros",     "+55 85 91001-0010", null),

            // ── DDD 27 — Vitória (8) ─────────────────────────────
            new("Sheila",      "Reis",         "+55 27 98001-0001", "sheila.reis@email.com"),
            new("Telesforo",   "Santana",      "+55 27 98001-0002", null),
            new("Uelton",      "Ramos",        "+55 27 98001-0003", "uelton.ramos@gmail.com"),
            new("Valeria",     "Cavalcante",   "+55 27 98001-0004", null),
            new("Wilton",      "Cunha",        "+55 27 98001-0005", "wilton.cunha@email.com"),
            new("Zilma",       "Torres",       "+55 27 98001-0006", null),
            new("Abilio",      "Borges",       "+55 27 98001-0007", "abilio.borges@gmail.com"),
            new("Benedita",    "Macedo",       "+55 27 98001-0008", null),

            // ── DDD 48 — Florianópolis (7) ───────────────────────
            new("Celso",       "Matos",        "+55 48 97001-0001", "celso.matos@email.com"),
            new("Damaris",     "Braga",        "+55 48 97001-0002", null),
            new("Elcio",       "Pinto",        "+55 48 97001-0003", "elcio.pinto@gmail.com"),
            new("Fatima",      "Moura",        "+55 48 97001-0004", null),
            new("Gilmar",      "Rocha",        "+55 48 97001-0005", "gilmar.rocha@email.com"),
            new("Hebe",        "Coelho",       "+55 48 97001-0006", null),
            new("Ilma",        "Xavier",       "+55 48 97001-0007", "ilma.xavier@gmail.com"),

            // ── DDD 62 — Goiânia (8) ─────────────────────────────
            new("Janio",       "Machado",      "+55 62 96001-0001", null),
            new("Katia",       "Andrade",      "+55 62 96001-0002", "katia.andrade@email.com"),
            new("Laercio",     "Mendes",       "+55 62 96001-0003", null),
            new("Marilene",    "Batista",      "+55 62 96001-0004", "marilene.batista@gmail.com"),
            new("Nazarete",    "Leite",        "+55 62 96001-0005", null),
            new("Olmiro",      "Siqueira",     "+55 62 96001-0006", "olmiro.siqueira@email.com"),
            new("Paola",       "Pinheiro",     "+55 62 96001-0007", null),
            new("Quintiliano", "Brito",        "+55 62 96001-0008", "quintiliano.brito@gmail.com"),

            // ── Outros DDDs (7) ───────────────────────────────────
            new("Rosa",        "Paiva",        "+55 83 98001-0001", null),
            new("Salomao",     "Guimaraes",    "+55 84 98001-0001", "salomao.guimaraes@email.com"),
            new("Tereza",      "Farias",       "+55 86 98001-0001", null),
            new("Ubaldo",      "Miranda",      "+55 91 98001-0001", "ubaldo.miranda@gmail.com"),
            new("Valquiria",   "Queiroz",      "+55 92 98001-0001", null),
            new("Wendell",     "Bezerra",      "+55 98 98001-0001", "wendell.bezerra@email.com"),
            new("Xenofonte",   "Tavares",      "+55 79 98001-0001", null),
        };

        db.Contacts.AddRange(contacts);
        await db.SaveChangesAsync();

        logger.LogInformation("Seed complete: {Count} contacts added.", contacts.Count);
    }
}
