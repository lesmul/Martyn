using Microsoft.EntityFrameworkCore;

public class DictionaryTableInfo
{
    public string TableName { get; set; } = "";      // nazwa logiczna (wyświetlana)
    public Func<AppDbContext, Task<List<(int Id, string Name)>>> LoadOptions { get; set; } = default!;
}

public static class DictionaryRegistry
{
    public static readonly List<DictionaryTableInfo> Tables = new()
    {
        new() { TableName = "A_system", LoadOptions = async db => (await db.A_system.OrderBy(x => x.Id).ToListAsync()).Select(x => (x.Id, x.Name)).ToList() },
        new() { TableName = "A_rodzina", LoadOptions = async db => (await db.A_rodzina.OrderBy(x => x.Id).ToListAsync()).Select(x => (x.Id, x.Name)).ToList() },
        new() { TableName = "A_kolor", LoadOptions = async db => (await db.A_kolor.OrderBy(x => x.Id).ToListAsync()).Select(x => (x.Id, x.Name)).ToList() },
        new() { TableName = "A_zamek", LoadOptions = async db => (await db.A_zamek.OrderBy(x => x.Id).ToListAsync()).Select(x => (x.Id, x.Name)).ToList() },
        new() { TableName = "A_typ", LoadOptions = async db => (await db.A_typ.OrderBy(x => x.Id).ToListAsync()).Select(x => (x.Id, x.Name)).ToList() },
        new() { TableName = "A_kierunek", LoadOptions = async db => (await db.A_kierunek.OrderBy(x => x.Id).ToListAsync()).Select(x => (x.Id, x.Name)).ToList() },
        new() { TableName = "A_rodzaj", LoadOptions = async db => (await db.A_rodzaj.OrderBy(x => x.Id).ToListAsync()).Select(x => (x.Id, x.Name)).ToList() },
        new() { TableName = "A_listwa", LoadOptions = async db => (await db.A_listwa.OrderBy(x => x.Id).ToListAsync()).Select(x => (x.Id, x.Name)).ToList() },
        new() { TableName = "A_e_kaseta", LoadOptions = async db => (await db.A_e_kaseta.OrderBy(x => x.Id).ToListAsync()).Select(x => (x.Id, x.Name)).ToList() },
        new() { TableName = "A_czuj_rygiel", LoadOptions = async db => (await db.A_czuj_rygiel.OrderBy(x => x.Id).ToListAsync()).Select(x => (x.Id, x.Name)).ToList() },
        new() { TableName = "A_czuj_zaklucz", LoadOptions = async db => (await db.A_czuj_zaklucz.OrderBy(x => x.Id).ToListAsync()).Select(x => (x.Id, x.Name)).ToList() },
        new() { TableName = "A_sztywny_lancuch", LoadOptions = async db => (await db.A_sztywny_lancuch.OrderBy(x => x.Id).ToListAsync()).Select(x => (x.Id, x.Name)).ToList() },
        new() { TableName = "A_barylka", LoadOptions = async db => (await db.A_barylka.OrderBy(x => x.Id).ToListAsync()).Select(x => (x.Id, x.Name)).ToList() },
        new() { TableName = "A_e_zaczep", LoadOptions = async db => (await db.A_e_zaczep.OrderBy(x => x.Id).ToListAsync()).Select(x => (x.Id, x.Name)).ToList() },
        new() { TableName = "A_przedluzka", LoadOptions = async db => (await db.A_przedluzka.OrderBy(x => x.Id).ToListAsync()).Select(x => (x.Id, x.Name)).ToList() },
        new() { TableName = "A_sztywny_dokrecany", LoadOptions = async db => (await db.A_sztywny_dokrecany.OrderBy(x => x.Id).ToListAsync()).Select(x => (x.Id, x.Name)).ToList() }
    };

    public static DictionaryTableInfo? Find(string tableName) =>
        Tables.FirstOrDefault(t => string.Equals(t.TableName, tableName, StringComparison.OrdinalIgnoreCase));
}