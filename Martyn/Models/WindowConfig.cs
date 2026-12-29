public class WindowConfig
{
    public int Id { get; set; }

    public int SystemItemId { get; set; }
    public SystemItem? SystemItem { get; set; }

    public int FamilyItemId { get; set; }
    public FamilyItem? FamilyItem { get; set; }

    public int? ZamekItemId { get; set; }
    public ZamekItem? ZamekItem { get; set; }

    public List<ColorItem> Colors { get; set; } = new();

    // Nowe
    public int? TypItemId { get; set; }
    public TypItem? TypItem { get; set; }

    public int? KierunekItemId { get; set; }
    public KierunekItem? KierunekItem { get; set; }

    public int? RodzajItemId { get; set; }
    public RodzajItem? RodzajItem { get; set; }

    public int? ListwaItemId { get; set; }
    public ListwaItem? ListwaItem { get; set; }

    // Pola binarne (tak/nie) — wskazują na BinaryOption
    public int? EKasetaId { get; set; }
    public int? CzujRygielId { get; set; }
    public int? CzujZakluczId { get; set; }
    public int? SztywnyLancuchId { get; set; }
    public int? BarylkaId { get; set; }
    public int? EZaczepId { get; set; }
    public int? PrzedluzkaId { get; set; }
    public int? SztywnyDokrecanyId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}