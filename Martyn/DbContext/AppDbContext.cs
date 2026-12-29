using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<SystemItem> Systems { get; set; }
    public DbSet<FamilyItem> Families { get; set; }
    public DbSet<ColorItem> Colors { get; set; }
    public DbSet<ZamekItem> Zamki { get; set; }
    public DbSet<WindowConfig> WindowConfigs { get; set; }

    public DbSet<TypItem> Typ { get; set; }
    public DbSet<KierunekItem> Kierunk { get; set; }
    public DbSet<RodzajItem> Rodzaj { get; set; }
    public DbSet<ListwaItem> Listwa { get; set; }

}