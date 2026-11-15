using Microsoft.Data.Sqlite;

static class Bokningar
{
    public static void Boka(int kundId, int rumId, string incheckning, string utcheckning, int antal)
    {
        using SqliteConnection conn = Databas.Oppna();

       
        SqliteCommand kolla = conn.CreateCommand();
        kolla.CommandText = @"SELECT COUNT(*) FROM bokning
                              WHERE rum_id = @rum
                                AND incheckning < @ut
                                AND utcheckning > @in";
        kolla.Parameters.AddWithValue("@rum", rumId);
        kolla.Parameters.AddWithValue("@in", incheckning);
        kolla.Parameters.AddWithValue("@ut", utcheckning);
        long krockar = (long)kolla.ExecuteScalar()!;
        if (krockar > 0)
        {
            Console.WriteLine("Rummet är redan bokat under de datumen. Ingen bokning gjordes.");
            return;
        }

     
        SqliteCommand rumCmd = conn.CreateCommand();
        rumCmd.CommandText = "SELECT max_personer, pris_per_natt FROM rum WHERE id = @rum";
        rumCmd.Parameters.AddWithValue("@rum", rumId);
        int maxPersoner = 0;
        int pris = 0;
        using (SqliteDataReader reader = rumCmd.ExecuteReader())
        {
            if (!reader.Read())
            {
                Console.WriteLine("Rummet finns inte.");
                return;
            }
            maxPersoner = reader.GetInt32(0);
            pris = reader.GetInt32(1);
        }

        if (antal > maxPersoner)
        {
            Console.WriteLine("Rummet har bara plats för " + maxPersoner + " personer.");
            return;
        }

        SqliteCommand cmd = conn.CreateCommand();
        cmd.CommandText = @"INSERT INTO bokning (kund_id, rum_id, incheckning, utcheckning, antal_personer)
                            VALUES (@kund, @rum, @in, @ut, @antal);
                            SELECT last_insert_rowid();";
        cmd.Parameters.AddWithValue("@kund", kundId);
        cmd.Parameters.AddWithValue("@rum", rumId);
        cmd.Parameters.AddWithValue("@in", incheckning);
        cmd.Parameters.AddWithValue("@ut", utcheckning);
        cmd.Parameters.AddWithValue("@antal", antal);
        long bokningsnummer = (long)cmd.ExecuteScalar()!;

        int natter = (DateTime.Parse(utcheckning) - DateTime.Parse(incheckning)).Days;
        int totalpris = natter * pris;

        Console.WriteLine();
        Console.WriteLine("*** Bokningen är klar ***");
        Console.WriteLine("Bokningsnummer: " + bokningsnummer);
        Console.WriteLine("Datum: " + incheckning + " till " + utcheckning + " (" + natter + " nätter)");
        Console.WriteLine("Antal personer: " + antal);
        Console.WriteLine("Totalpris: " + natter + " x " + pris + " kr = " + totalpris + " kr");
    }

    
    public static List<int> VisaBokningar(int kundId)
    {
        using SqliteConnection conn = Databas.Oppna();
        SqliteCommand cmd = conn.CreateCommand();
        cmd.CommandText = @"SELECT bo.id, b.namn, r.rumsnummer, bo.incheckning, bo.utcheckning, bo.antal_personer,
                                   CAST(julianday(bo.utcheckning) - julianday(bo.incheckning) AS INTEGER) * r.pris_per_natt
                            FROM bokning bo
                            JOIN rum r ON r.id = bo.rum_id
                            JOIN boende b ON b.id = r.boende_id
                            WHERE bo.kund_id = @kund
                            ORDER BY bo.incheckning";
        cmd.Parameters.AddWithValue("@kund", kundId);

        List<int> bokningsnummer = new List<int>();
        Console.WriteLine();
        Console.WriteLine("Nr".PadRight(5) + "Boende".PadRight(22) + "Rum".PadRight(6) + "Datum".PadRight(26)
            + "Pers".PadRight(6) + "Totalpris");
        Console.WriteLine(new string('-', 75));

        using (SqliteDataReader reader = cmd.ExecuteReader())
        {
            while (reader.Read())
            {
                bokningsnummer.Add(reader.GetInt32(0));
                Console.WriteLine(reader.GetInt32(0).ToString().PadRight(5)
                    + reader.GetString(1).PadRight(22)
                    + reader.GetString(2).PadRight(6)
                    + (reader.GetString(3) + " - " + reader.GetString(4)).PadRight(26)
                    + reader.GetInt32(5).ToString().PadRight(6)
                    + reader.GetInt32(6) + " kr");
            }
        }

        if (bokningsnummer.Count == 0)
        {
            Console.WriteLine("Kunden har inga bokningar.");
        }
        return bokningsnummer;
    }

    public static void AndraAntal(int kundId)
    {
        List<int> bokningar = VisaBokningar(kundId);
        if (bokningar.Count == 0)
        {
            return;
        }

        int bokningId = Inmatning.LasTal("\nVilken bokning vill du ändra? (0 = tillbaka): ", 0, int.MaxValue);
        if (bokningId == 0)
        {
            return;
        }
        if (!bokningar.Contains(bokningId))
        {
            Console.WriteLine("Den bokningen finns inte för den här kunden.");
            return;
        }

        using SqliteConnection conn = Databas.Oppna();
        SqliteCommand maxCmd = conn.CreateCommand();
        maxCmd.CommandText = @"SELECT r.max_personer FROM bokning bo
                               JOIN rum r ON r.id = bo.rum_id
                               WHERE bo.id = @id";
        maxCmd.Parameters.AddWithValue("@id", bokningId);
        long maxPersoner = (long)maxCmd.ExecuteScalar()!;

        int nyttAntal = Inmatning.LasTal("Nytt antal personer (max " + maxPersoner + "): ", 1, 50);
        if (nyttAntal > maxPersoner)
        {
            Console.WriteLine("Det får inte plats. Rummet har bara plats för " + maxPersoner + " personer.");
            return;
        }

        SqliteCommand cmd = conn.CreateCommand();
        cmd.CommandText = "UPDATE bokning SET antal_personer = @antal WHERE id = @id AND kund_id = @kund";
        cmd.Parameters.AddWithValue("@antal", nyttAntal);
        cmd.Parameters.AddWithValue("@id", bokningId);
        cmd.Parameters.AddWithValue("@kund", kundId);
        cmd.ExecuteNonQuery();
        Console.WriteLine("Bokning " + bokningId + " har nu " + nyttAntal + " personer.");
    }

    public static void Avboka(int kundId)
    {
        List<int> bokningar = VisaBokningar(kundId);
        if (bokningar.Count == 0)
        {
            return;
        }

        int bokningId = Inmatning.LasTal("\nVilken bokning vill du avboka? (0 = tillbaka): ", 0, int.MaxValue);
        if (bokningId == 0)
        {
            return;
        }
        if (!bokningar.Contains(bokningId))
        {
            Console.WriteLine("Den bokningen finns inte för den här kunden.");
            return;
        }
        if (!Inmatning.LasJaNej("Är du säker på att du vill avboka nr " + bokningId + "?"))
        {
            Console.WriteLine("Ingen avbokning gjordes.");
            return;
        }

        using SqliteConnection conn = Databas.Oppna();
        SqliteCommand cmd = conn.CreateCommand();
        cmd.CommandText = "DELETE FROM bokning WHERE id = @id AND kund_id = @kund";
        cmd.Parameters.AddWithValue("@id", bokningId);
        cmd.Parameters.AddWithValue("@kund", kundId);
        cmd.ExecuteNonQuery();
        Console.WriteLine("Bokning " + bokningId + " är avbokad.");
    }
}
