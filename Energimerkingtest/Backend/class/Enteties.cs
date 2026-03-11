using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using Bogus;

namespace EnovaEnergimerkeTest
{
    public class Kommune
    {
        [Key]
        [Required]
        [StringLength(4, MinimumLength = 4)]  
        public required string Kommunenummer { get; set; }

        [Required]
        public required string Navn { get; set; }

        public ICollection<Eiendom> Eiendommer { get; set; } = new List<Eiendom>();
    }

    public class Eiendom
    {
        [Key]
        public int EiendomId { get; set; }  // Auto-increment PK

        [Required]
        [StringLength(4, MinimumLength = 4)]
        public required string Kommunenummer { get; set; }

        [Required]
        public required int Gaardsnummer { get; set; }

        [Required]
        public required int Bruksnummer { get; set; }

                                             //  NOT NULL i SQL → required i C#
        public int Festenummer { get; set; }

        
        public  int Seksjonsnummer { get; set; }

       
        public  int Andelsnummer { get; set; }

        public string? Adresse { get; set; }
        public string? Postnummer { get; set; }
        public string? Poststed { get; set; }

        public Kommune Kommune { get; set; } = null!;
        public ICollection<Bygning> Bygninger { get; set; } = new List<Bygning>();
    }

    public class Bygning
    {
        [Key]
        [Required]
        public required string Bygningsnummer { get; set; }

        [Required]
        public required int EiendomId { get; set; }

        public int? Seksjonsnummer { get; set; }  

        public string? Bygningskategori { get; set; }
        public int? Byggeaar { get; set; }
        public string? Materialvalg { get; set; }

        public Eiendom Eiendom { get; set; } = null!;
        public ICollection<Energimerke> Energimerker { get; set; } = new List<Energimerke>();
    }

    public class Energimerke
    {
        [Key]
        [Required]
        public required string Attestnummer { get; set; }

        [Required]
        public required string Bygningsnummer { get; set; }

        public DateTime? Utstedelsesdato { get; set; }
        public string? TypeRegistrering { get; set; }

        [Required]
        public required string Energikarakter { get; set; }

        [Required]
        public required string Oppvarmingskarakter { get; set; }

        public decimal BeregnetLevertEnergiTotaltKwhM2 { get; set; }
        public decimal? BeregnetFossilandel { get; set; }

        public bool HarEnergiVurdering { get; set; }  

        public DateTime? EnergiVurderingDato { get; set; }

        public Bygning Bygning { get; set; } = null!;
        public Energikarakter EnergikarakterObj { get; set; } = null!;
        public Oppvarmingskarakter OppvarmingskarakterObj { get; set; } = null!;
    }

    public class Energikarakter
    {
        [Key]
        [Required]
        [StringLength(1, MinimumLength = 1)]
        public required string Bokstav { get; set; }

        [Required]
        public required string Beskrivelse { get; set; }
    }

    public class Oppvarmingskarakter
    {
        [Key]
        [Required]
        [StringLength(10, MinimumLength = 1)]
        public required string Kode { get; set; }

        [Required]
        public required string Beskrivelse { get; set; }
    }
}