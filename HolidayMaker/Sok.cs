using Microsoft.Data.Sqlite;

static class Sok
{
    public static void SokLedigaRum(int kundId)
    {
        Console.WriteLine("\n--- Sök lediga rum ---");
        string ort = Inmatning.LasText("Ort: ");

        DateTime incheckning;
        DateTime utcheckning;
        while (true)
        {
            incheckning = Inmatning.LasDatum("Incheckning (ÅÅÅÅ-MM-DD): ");
            utcheckning = Inmatning.LasDatum("Utcheckning (ÅÅÅÅ-MM-DD): ");

            if (utcheckning <= incheckning)
            {
                Console.WriteLine("Utcheckning måste vara efter incheckning.");
            }
            else if (incheckning < new DateTime(2026, 12, 1) || utcheckning > new DateTime(2027, 1, 1))
            {
                Console.WriteLine("Man kan bara boka i december 2026 (sista utcheckning 2027-01-01).");
            }
            else
            {
                break;
            }
        }

        int antal = Inmatning.LasTal("Antal personer: ", 1, 50);

    
        bool pool = Inmatning.LasJaNej("Måste ha pool?");
        bool restaurang = Inmatning.LasJaNej("Måste ha restaurang?");
        int maxStrand = Inmatning.LasTalEllerTomt("Max avstånd till strand i meter (Enter = spelar ingen roll): ");
        int maxCentrum = Inmatning.LasTalEllerTomt("Max avstånd till centrum i meter (Enter = spelar ingen roll): ");

        Console.WriteLine("Sortera på:");
        Console.WriteLine("1. Pris (lägst först)");
        Console.WriteLine("2. Omdöme (högst först)");
        int sortering = Inmatning.LasTal("Välj: ", 1, 2);

  
        string sorteraSql = "ORDER BY r.pris_per_natt ASC, b.omdome DESC";
        if (sortering == 2)
        {
            sorteraSql = "ORDER BY b.omdome DESC, r.pris_per_natt ASC";
        }

        string inText = incheckning.ToString("yyyy-MM-dd");
        string utText = utcheckning.ToString("yyyy-MM-dd");

        using SqliteConnection conn = Databas.Oppna();
        SqliteCommand cmd = conn.CreateCommand();
      
        cmd.CommandText = @"SELECT r.id, b.namn, o.namn, r.rumsnummer, r.max_personer, r.pris_per_natt, b.omdome
                            FROM rum r
                            JOIN boende b ON b.id = r.boende_id
                            JOIN ort o ON o.id = b.ort_id
                            WHERE o.namn = @ort COLLATE NOCASE
                              AND r.max_personer >= @antal
                              AND (@pool = 0 OR b.pool = 1)
                              AND (@restaurang = 0 OR b.restaurang = 1)
                              AND (@maxStrand = -1 OR b.avstand_strand <= @maxStrand)
                              AND (@maxCentrum = -1 OR b.avstand_centrum <= @maxCentrum)
                              AND NOT EXISTS (
                                  SELECT 1 FROM bokning bo
                                  WHERE bo.rum_id = r.id
                                    AND bo.incheckning < @ut
                                    AND bo.utcheckning > @in
                              ) " + sorteraSql;
        cmd.Parameters.AddWithValue("@ort", ort);
        cmd.Parameters.AddWithValue("@antal", antal);
        cmd.Parameters.AddWithValue("@pool", pool ? 1 : 0);
        cmd.Parameters.AddWithValue("@restaurang", restaurang ? 1 : 0);
        cmd.Parameters.AddWithValue("@maxStrand", maxStrand);
        cmd.Parameters.AddWithValue("@maxCentrum", maxCentrum);
        cmd.Parameters.AddWithValue("@in", inText);
        cmd.Parameters.AddWithValue("@ut", utText);

        List<int> hittadeRum = new List<int>();
        Console.WriteLine();
        Console.WriteLine("Id".PadRight(5) + "Boende".PadRight(22) + "Ort".PadRight(10) + "Rum".PadRight(6)
            + "Max pers".PadRight(10) + "Pris/natt".PadRight(11) + "Omdöme");
        Console.WriteLine(new string('-', 70));

        using (SqliteDataReader reader = cmd.ExecuteReader())
        {
            while (reader.Read())
            {
                hittadeRum.Add(reader.GetInt32(0));
                Console.WriteLine(reader.GetInt32(0).ToString().PadRight(5)
                    + reader.GetString(1).PadRight(22)
                    + reader.GetString(2).PadRight(10)
                    + reader.GetString(3).PadRight(6)
                    + reader.GetInt32(4).ToString().PadRight(10)
                    + (reader.GetInt32(5) + " kr").PadRight(11)
                    + reader.GetInt32(6) + "/5");
            }
        }

        if (hittadeRum.Count == 0)
        {
            Console.WriteLine("Inga lediga rum hittades.");
            return;
        }

        if (kundId == 0)
        {
            Console.WriteLine("\nVälj en kund först om du vill boka (val 1 eller 2 i menyn).");
            return;
        }

        int rumId = Inmatning.LasTal("\nSkriv Id på rummet du vill boka (0 = boka inte): ", 0, int.MaxValue);
        if (rumId == 0)
        {
            return;
        }
        if (!hittadeRum.Contains(rumId))
        {
            Console.WriteLine("Det rummet fanns inte i sökresultatet.");
            return;
        }

        Bokningar.Boka(kundId, rumId, inText, utText, antal);
    }
}
