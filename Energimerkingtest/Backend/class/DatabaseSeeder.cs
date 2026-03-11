using EnovaEnergimerkeTest;
using Bogus;
using EFCore.BulkExtensions;

namespace EnovaEnergimerkeTest;

public static class DatabaseSeeder
{
    public static async Task Seed(AppDbContext db, int antallEiendommer = 260000)
    {
        if (db.Eiendom.Any())
        {
            Console.WriteLine("Database allerede seedet");
            return;
        }

        try
        {
            var Oslo = new Kommune
            {
                Kommunenummer = "0301",
                Navn = "Oslo"
            };

            db.Kommune.Add(Oslo);
            db.SaveChanges();

            var EiendomFaker = new Faker<Eiendom>()
                .RuleFor(e => e.Kommunenummer, "0301")
                .RuleFor(e => e.Gaardsnummer, f => f.Random.Int(1, 305))
                .RuleFor(e => e.Bruksnummer, f => f.Random.Int(1, 1000))
                .RuleFor(e => e.Festenummer, f => f.Random.Int(0))
                .RuleFor(e => e.Seksjonsnummer, f => f.Random.Int(0))
                .RuleFor(e => e.Andelsnummer, f => f.Random.Int(0))
                .RuleFor(e => e.Adresse, f => f.Address.StreetAddress())
                .RuleFor(e => e.Postnummer, f => f.PickRandom("0001", "0150", "0170", "0170", "0350", "0450", "0550", "0660"))
                .RuleFor(e => e.Poststed, "Oslo");

            var Eiendom = EiendomFaker.Generate(antallEiendommer);
            db.BulkInsert(Eiendom);

            var BygningFaker = new Faker<Bygning>()
                .RuleFor(b => b.Bygningsnummer, f => f.Random.Replace("#########"))
                .RuleFor(b => b.EiendomId, f => f.Random.Int(antallEiendommer))
                .RuleFor(b => b.Seksjonsnummer, f => f.Random.Int(0))
                .RuleFor(b => b.Bygningskategori, f => f.PickRandom("Barnehager", "Boligblokker", "Forretningsbygg", "Hotell", "Idrettsbygg", "Kontorbygg", "Kulturbygg", "Lett Industri,Verksted", "Skolebygg", "Småhus", "Sykehjem", "Sykehus", "Universitet,Høgskole"))
                .RuleFor(b => b.Byggeaar, f => f.Random.Int(1920, 2025))
                .RuleFor(b => b.Materialvalg, f => f.PickRandom("Betong", "MurTeglstein", "Stål", "Tre"));

            var Bygninger = BygningFaker.Generate(antallEiendommer * 3);
            db.BulkInsert(Bygninger);

            var ek = new[]
            {
                new Energikarakter { Bokstav = "A", Beskrivelse = "Svært energieffektiv" },
                new Energikarakter { Bokstav = "B", Beskrivelse = "God energieffektivitet" },
                new Energikarakter { Bokstav = "C", Beskrivelse = "Middels" },
                new Energikarakter { Bokstav = "D", Beskrivelse = "Under middels effektivt" },
                new Energikarakter { Bokstav = "E", Beskrivelse = "Dårlig effektivitet" },
                new Energikarakter { Bokstav = "F", Beskrivelse = "Svært ineffektivt" },
                new Energikarakter { Bokstav = "G", Beskrivelse = "Ekstremt ineffektivt" }
            };

            await db.BulkInsertAsync(ek);

            var ok = new[]
            {
                new Oppvarmingskarakter { Kode = "1", Beskrivelse = "Lav miljøpåvirkning" },
                new Oppvarmingskarakter { Kode = "2", Beskrivelse = "Under middels miljøpåvirkning" },
                new Oppvarmingskarakter { Kode = "3", Beskrivelse = "Høy miljøpåvirkning" }
            };

            await db.BulkInsertAsync(ok);

            var emFaker = new Faker<Energimerke>()
                .RuleFor(em => em.Attestnummer, f => $"ATT-{f.Random.AlphaNumeric(10).ToUpper()}")
                .RuleFor(em => em.Bygningsnummer, f => f.PickRandom(Bygninger).Bygningsnummer)
                .RuleFor(em => em.Utstedelsesdato, f => f.Date.Past(10))
                .RuleFor(em => em.TypeRegistrering, f => f.PickRandom("Advanced", "Schema", "Simple"))
                .RuleFor(em => em.Energikarakter, f => f.PickRandom(ek).Bokstav)
                .RuleFor(em => em.Oppvarmingskarakter, f => f.PickRandom(ok).Kode)
                .RuleFor(em => em.BeregnetLevertEnergiTotaltKwhM2, f => Math.Round((decimal)f.Random.Double(1, 1000), 2))
                .RuleFor(em => em.BeregnetFossilandel, f => Math.Round((decimal)f.Random.Double(0, 1), 1))
                .RuleFor(em => em.HarEnergiVurdering, f => f.Random.Bool())
                .RuleFor(em => em.EnergiVurderingDato, f => f.Random.Bool() ? f.Date.Past(2) : null);

            var Energimerker = emFaker.Generate(antallEiendommer * 10);
            db.BulkInsert(Energimerker);

            Console.WriteLine($"Database seedet med {antallEiendommer} eiendommer i Oslo!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Feil: {ex.Message}");
        }
    }
}
