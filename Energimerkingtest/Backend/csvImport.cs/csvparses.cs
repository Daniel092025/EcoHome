using EnovaEnergimerkeTest;
using CsvHelper;
using CsvHelper.Configuration;
using System.Globalization;
using EFCore.BulkExtensions;


public class EnovaImport
{
    private readonly AppDbContext _db;

    public EnovaImport(AppDbContext db)

    {
        _db = db;
    }

    public async Task ImportEnovaAsync(string csvPath, int batchsize = 5000)
    {
        var config = new CsvConfiguration(CultureInfo.InvariantCulture)
        { 
        Delimiter = ";",
        HasHeaderRecord = true,
        MissingFieldFound= null,
        BadDataFound = null,
        
    };

    var batch = new List<Energimerke>(batchsize);
    int total = 0;

    using var reader = new StreamReader(csvPath);
    using var csv = new CsvReader(reader, config);

    await foreach(var r in csv.GetRecordsAsync<EnovaCsv>())
    {
            
    var entity = new Energimerke
    {
       Attestnummer = r.Attestnummer,
       Bygningsnummer = r.Bygningsnummer,
       Utstedelsesdato = r.Utstedelsesdato,
       TypeRegistrering = r.TypeRegistrering,
       Energikarakter = r.Energikarakter,
       Oppvarmingskarakter = r.Oppvarmingskarakter,
       BeregnetLevertEnergiTotaltKwhM2 = r.BeregnetLevertEnergiTotaltKwhM2,
       BeregnetFossilandel = r.BeregnetFossilandel,
       HarEnergiVurdering = r.HarEnergiVurdering,
       EnergiVurderingDato = r.EnergiVurderingDato,
        

    };
        batch.Add(entity);
        total++;

        if (batch.Count >= batchsize)
            {
                await _db.BulkInsertAsync(batch);
            }

            Console.WriteLine($"Importert {total} energimerker.");
    }
    }

    }