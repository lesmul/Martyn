using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<A_system> A_system { get; set; }
    public DbSet<A_rodzina> A_rodzina { get; set; }
    public DbSet<A_kolor> A_kolor { get; set; }
    public DbSet<A_zamek> A_zamek { get; set; }
    public DbSet<WindowConfig> WindowConfigs { get; set; }

    public DbSet<A_typ> A_typ { get; set; }
    public DbSet<A_kierunek> A_kierunek { get; set; }
    public DbSet<A_rodzaj> A_rodzaj { get; set; }
    public DbSet<A_listwa> A_listwa { get; set; }


    public DbSet<A_e_kaseta> A_e_kaseta { get; set; }
    public DbSet<A_czuj_rygiel> A_czuj_rygiel { get; set; }
    public DbSet<A_czuj_zaklucz> A_czuj_zaklucz { get; set; }
    public DbSet<A_sztywny_lancuch> A_sztywny_lancuch { get; set; }
    public DbSet<A_barylka> A_barylka { get; set; }
    public DbSet<A_e_zaczep> A_e_zaczep { get; set; }
    public DbSet<A_przedluzka> A_przedluzka { get; set; }
    public DbSet<A_sztywny_dokrecany> A_sztywny_dokrecany { get; set; }

}