using Microsoft.Data.Sqlite;

static class Kunder
{
  
    public static int NyKund()
    {
        Console.WriteLine("\n--- Ny kund ---");
        string fornamn = Inmatning.LasText("Förnamn: ");
        string efternamn = Inmatning.LasText("Efternamn: ");
        string telefon = Inmatning.LasText("Telefon: ");
        string epost = Inmatning.LasText("E-post: ");

        if (!epost.Contains("@"))
        {
            Console.WriteLine("E-posten måste innehålla @. Kunden sparades inte.");
            return 0;
        }

        using SqliteConnection conn = Databas.Oppna();
        SqliteCommand cmd = conn.CreateCommand();
        cmd.CommandText = @"INSERT INTO kund (fornamn, efternamn, telefon, epost)
                            VALUES (@fornamn, @efternamn, @telefon, @epost);
                            SELECT last_insert_rowid();";
        cmd.Parameters.AddWithValue("@fornamn", fornamn);
        cmd.Parameters.AddWithValue("@efternamn", efternamn);
        cmd.Parameters.AddWithValue("@telefon", telefon);
        cmd.Parameters.AddWithValue("@epost", epost);

        try
        {
            long id = (long)cmd.ExecuteScalar()!;
            Console.WriteLine("Kunden är sparad med kundnummer " + id + " och är nu vald.");
            return (int)id;
        }
        catch (SqliteException)
        {
           
            Console.WriteLine("Det finns redan en kund med den e-posten.");
            return 0;
        }
    }

   
    public static int ValjKund()
    {
        Console.WriteLine("\n--- Välj kund ---");
        Console.Write("Sök på namn (Enter = visa alla): ");
        string sok = Console.ReadLine() ?? "";

        using SqliteConnection conn = Databas.Oppna();
        SqliteCommand cmd = conn.CreateCommand();
        cmd.CommandText = @"SELECT id, fornamn, efternamn, telefon, epost
                            FROM kund
                            WHERE fornamn || ' ' || efternamn LIKE @sok
                            ORDER BY efternamn, fornamn";
        cmd.Parameters.AddWithValue("@sok", "%" + sok.Trim() + "%");

        List<int> kundIdn = new List<int>();
        using (SqliteDataReader reader = cmd.ExecuteReader())
        {
            while (reader.Read())
            {
                int id = reader.GetInt32(0);
                kundIdn.Add(id);
                Console.WriteLine(id + ". " + reader.GetString(1) + " " + reader.GetString(2)
                    + "  tel: " + reader.GetString(3) + "  " + reader.GetString(4));
            }
        }

        if (kundIdn.Count == 0)
        {
            Console.WriteLine("Hittade ingen kund.");
            return 0;
        }

        int valt = Inmatning.LasTal("Skriv kundnummer (0 = tillbaka): ", 0, int.MaxValue);
        if (valt == 0)
        {
            return 0;
        }
        if (!kundIdn.Contains(valt))
        {
            Console.WriteLine("Det kundnumret finns inte i listan.");
            return 0;
        }
        return valt;
    }

    public static string HamtaNamn(int kundId)
    {
        using SqliteConnection conn = Databas.Oppna();
        SqliteCommand cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT fornamn || ' ' || efternamn FROM kund WHERE id = @id";
        cmd.Parameters.AddWithValue("@id", kundId);
        object? namn = cmd.ExecuteScalar();
        if (namn == null)
        {
            return "";
        }
        return (string)namn;
    }
}
