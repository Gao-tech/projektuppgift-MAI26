
static class Inmatning
{
    public static string LasText(string fraga)
    {
        while (true)
        {
            Console.Write(fraga);
            string? text = Console.ReadLine();
            if (text == null)
            {
                return "";
            }
            text = text.Trim();
            if (text != "")
            {
                return text;
            }
            Console.WriteLine("Du måste skriva något.");
        }
    }

    public static int LasTal(string fraga, int min, int max)
    {
        while (true)
        {
            Console.Write(fraga);
            string? text = Console.ReadLine();
            if (text == null)
            {
                return min;
            }
            int tal;
            if (int.TryParse(text, out tal) && tal >= min && tal <= max)
            {
                return tal;
            }
            Console.WriteLine("Skriv ett tal mellan " + min + " och " + max + ".");
        }
    }

   
    public static int LasTalEllerTomt(string fraga)
    {
        while (true)
        {
            Console.Write(fraga);
            string? text = Console.ReadLine();
            if (text == null || text.Trim() == "")
            {
                return -1;
            }
            int tal;
            if (int.TryParse(text, out tal) && tal >= 0)
            {
                return tal;
            }
            Console.WriteLine("Skriv ett tal (meter) eller tryck bara Enter.");
        }
    }

    public static DateTime LasDatum(string fraga)
    {
        while (true)
        {
            Console.Write(fraga);
            string? text = Console.ReadLine();
            if (text == null)
            {
                Environment.Exit(0);
            }
            DateTime datum;
            if (DateTime.TryParseExact(text, "yyyy-MM-dd", null, System.Globalization.DateTimeStyles.None, out datum))
            {
                return datum;
            }
            Console.WriteLine("Fel datum. Skriv som 2026-12-10.");
        }
    }

    public static bool LasJaNej(string fraga)
    {
        while (true)
        {
            Console.Write(fraga + " (j/n): ");
            string? svar = Console.ReadLine();
            if (svar == null)
            {
                return false;
            }
            svar = svar.Trim().ToLower();
            if (svar == "j")
            {
                return true;
            }
            if (svar == "n")
            {
                return false;
            }
            Console.WriteLine("Skriv j eller n.");
        }
    }
}
