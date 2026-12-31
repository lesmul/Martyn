// 1. Przepływ zależności bez zapętlenia:
// Krok 01: a_system
// Krok 02: a_rodzina (NazwaTabeli = "A_system", IdOpcji = selectedSystemId)
// Krok 03: a_kolor, a_typ, a_kierunek, a_rodzaj, a_listwa (pełne listy)
// Krok 04: a_e_kaseta, a_czuj_rygiel, a_czuj_zaklucz, a_sztywny_lancuch,
//          a_barylka, a_e_zaczep, a_przedluzka (warunkowo), a_sztywny_dokrecany
// Krok 05: a_zamek (filtrowany po a_e_kaseta, a_barylka, a_e_zaczep + bez powiązania)

// 2. Klasa WindowConfig z nowym polem IndeksyMaterialowe:
public class WindowConfig
{
    public int Id { get; set; }

    public int A_systemId { get; set; }
    public A_system? A_system { get; set; }
    public int A_rodzinaId { get; set; }
    public A_rodzina? A_rodzina { get; set; }
    public int? A_zamekId { get; set; }
    public A_zamek? A_zamek { get; set; }
    public List<A_kolor> Colors { get; set; } = new();

    public int? TypItemId { get; set; }
    public A_typ? TypItem { get; set; }
    public int? A_kierunekId { get; set; }
    public A_kierunek? A_kierunek { get; set; }
    public int? A_rodzajId { get; set; }
    public A_rodzaj? A_rodzaj { get; set; }
    public int? A_listwaId { get; set; }
    public A_listwa? A_listwa { get; set; }

    // 8 osobnych relacji
    public int? EKasetaId { get; set; }
    public A_e_kaseta? EKaseta { get; set; }
    public int? CzujRygielId { get; set; }
    public A_czuj_rygiel? CzujRygiel { get; set; }
    public int? CzujZakluczId { get; set; }
    public A_czuj_zaklucz? CzujZaklucz { get; set; }
    public int? SztywnyLancuchId { get; set; }
    public A_sztywny_lancuch? SztywnyLancuch { get; set; }
    public int? BarylkaId { get; set; }
    public A_barylka? Barylka { get; set; }
    public int? EZaczepId { get; set; }
    public A_e_zaczep? EZaczep { get; set; }
    public int? PrzedluzkaId { get; set; }
    public A_przedluzka? Przedluzka { get; set; }
    public int? SztywnyDokrecanyId { get; set; }
    public A_sztywny_dokrecany? SztywnyDokrecany { get; set; }

    // NOWE POLE — same indeksy materiałowe (edytowane na stronie /historia)
    public string? IndeksyMaterialowe { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

// 3. Migracja EF Core po dodaniu pola IndeksyMaterialowe:
/*
dotnet ef migrations add AddIndeksyMaterialoweToWindowConfig
dotnet ef database update

// Lub w Package Manager Console (Visual Studio):
Add-Migration AddIndeksyMaterialoweToWindowConfig
Update-Database
*/

// 4. Przykładowy SQL dla kroku 05 (a_zamek):
/*
SELECT [Id], [Name], [NazwaTabeli], [IdOpcji]
FROM [A_zamek]
WHERE NULLIF(LTRIM(RTRIM([NazwaTabeli])), '') IS NULL
   OR [IdOpcji] <= 0
   OR (LOWER([NazwaTabeli]) = 'a_e_kaseta' AND [IdOpcji] = @selectedEKasetaId)
   OR (LOWER([NazwaTabeli]) = 'a_e_zaczep' AND [IdOpcji] = @selectedEZaczepId)
   OR (LOWER([NazwaTabeli]) = 'a_barylka'  AND [IdOpcji] = @selectedBarylkaId)
ORDER BY [Id];
*/