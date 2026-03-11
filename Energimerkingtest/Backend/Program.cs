using EnovaEnergimerkeTest;
using Microsoft.EntityFrameworkCore;

namespace EnovaEnergimerkeTest;

class Program
{
    static async Task Main(string[] args)
    {
        using var db = new AppDbContext();

        await DatabaseSeeder.Seed(db, antallEiendommer: 2600);

        var samples = db.Energimerke
            .Include(em => em.Bygning)
            .ThenInclude(b => b.Eiendom)
            .ThenInclude(e => e.Kommune)
            .Include(em => em.EnergikarakterObj)
            .Include(em => em.OppvarmingskarakterObj)
            .Take(10)
            .ToList();

        Console.WriteLine("Eksempel fra database\n");
        Console.WriteLine("==================\n");

        foreach (var em in samples)
        {
            var Eiendom = em.Bygning.Eiendom;

            Console.WriteLine($"Matrikkel        {Eiendom.Kommunenummer}-{Eiendom.Gaardsnummer}-{Eiendom.Bruksnummer}-{Eiendom.Festenummer}-{Eiendom.Seksjonsnummer}-{Eiendom.Andelsnummer}");
            Console.WriteLine($"EiendomID        {Eiendom.EiendomId}");
            Console.WriteLine($"Adresse          {Eiendom.Adresse ?? "ukjent"}");
            Console.WriteLine($"Bygning          {em.Bygningsnummer} Kategori: {em.Bygning.Bygningskategori ?? "?"} - {em.Bygning.Byggeaar ?? 0}");
            Console.WriteLine($"Energi           {em.EnergikarakterObj?.Bokstav ?? "??"} - {em.EnergikarakterObj?.Beskrivelse ?? "Ukjent"}");
            Console.WriteLine($"Oppvarming       {em.OppvarmingskarakterObj?.Kode ?? "??"} - {em.OppvarmingskarakterObj?.Beskrivelse ?? "Ukjent"}");
            Console.WriteLine($"Energibehov      {em.BeregnetLevertEnergiTotaltKwhM2:N1} kWh/m²/år\n");
        }

        Console.WriteLine("Ferdig. Trykk enter for å avslutte.");
        Console.ReadLine();
    }
}
