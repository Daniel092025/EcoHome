using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Bogus;

namespace EnovaEnergimerkeTest;

public  class AppDbContext : DbContext

{
  public DbSet<Kommune> Kommune {get ; set ;}

  public DbSet<Eiendom> Eiendom {get ; set ;}

  public DbSet<Bygning> Bygning {get ; set ;}

  public DbSet<Energimerke> Energimerke {get ; set ;}

  public DbSet<Energikarakter> Energikarakter { get; set; }
 
 public DbSet<Oppvarmingskarakter> Oppvarmingkarakter {get ; set ;}

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
       optionsBuilder.UseSqlite("Data Source=./DatabaseEnova/energimerke.db");
    }
    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.Entity<Eiendom>()
        .HasIndex(e => new {e.Kommunenummer, e.Gaardsnummer, e.Bruksnummer, e.Festenummer, e.Seksjonsnummer, e.Andelsnummer})
        .IsUnique()
        .HasDatabaseName("uq_matrikkel");
        
        mb.Entity<Eiendom>()
        .HasOne(e => e.Kommune)
        .WithMany(k => k.Eiendommer)
        .HasForeignKey(e => e.Kommunenummer);


        mb.Entity<Bygning>()
        .HasOne(b => b.Eiendom)
        .WithMany(e => e.Bygninger)
        .HasForeignKey(b => b.EiendomId);

        mb.Entity<Energimerke>()
        .HasOne(em => em.Bygning)
        .WithMany(b => b.Energimerker)
        .HasForeignKey(em => em.Bygningsnummer);

        mb.Entity<Energimerke>()
        .HasOne(em => em.EnergikarakterObj)
        .WithMany()
        .HasForeignKey(em => em.Energikarakter);

        mb.Entity<Energimerke>()
        .HasOne(em => em.OppvarmingskarakterObj)
        .WithMany()
        .HasForeignKey(em => em.Oppvarmingskarakter);

      
       
        base.OnModelCreating(mb);

      
    
}



    





}