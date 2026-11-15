using Microsoft.Data.Sqlite;


string dbFil = "holiday.db";
if (!File.Exists(dbFil))
{
    dbFil = "../holiday.db";
}
if (!File.Exists(dbFil))
{
    Console.WriteLine("Hittar inte holiday.db. Skapa databasen först (läs README).");
    return;
}
Databas.Anslutning = "Data Source=" + dbFil + ";Foreign Keys=True";

int valdKundId = 0;
string valdKundNamn = "";
bool kor = true;

while (kor)
{
    Console.WriteLine();
    Console.WriteLine("===== HOLIDAY MAKER =====");
    if (valdKundId == 0)
    {
        Console.WriteLine("Ingen kund vald");
    }
    else
    {
        Console.WriteLine("Vald kund: " + valdKundNamn);
    }
    Console.WriteLine();
    Console.WriteLine("1. Ny kund");
    Console.WriteLine("2. Välj kund");
    Console.WriteLine("3. Sök lediga rum och boka");
    Console.WriteLine("4. Visa kundens bokningar");
    Console.WriteLine("5. Ändra antal personer i en bokning");
    Console.WriteLine("6. Avboka");
    Console.WriteLine("0. Avsluta");
    Console.Write("\nVälj: ");
    string? val = Console.ReadLine();


    try
    {
        if (val == "0" || val == null)
        {
            kor = false;
        }
        else if (val == "1")
        {
            int nyId = Kunder.NyKund();
            if (nyId != 0)
            {
                valdKundId = nyId;
                valdKundNamn = Kunder.HamtaNamn(nyId);
            }
        }
        else if (val == "2")
        {
            int id = Kunder.ValjKund();
            if (id != 0)
            {
                valdKundId = id;
                valdKundNamn = Kunder.HamtaNamn(id);
                Console.WriteLine("Du valde " + valdKundNamn);
            }
        }
        else if (val == "3")
        {
            Sok.SokLedigaRum(valdKundId);
        }
        else if (val == "4" || val == "5" || val == "6")
        {
            if (valdKundId == 0)
            {
                Console.WriteLine("Välj en kund först (val 1 eller 2).");
            }
            else if (val == "4")
            {
                Bokningar.VisaBokningar(valdKundId);
            }
            else if (val == "5")
            {
                Bokningar.AndraAntal(valdKundId);
            }
            else
            {
                Bokningar.Avboka(valdKundId);
            }
        }
        else
        {
            Console.WriteLine("Fel val, försök igen.");
        }
    }
    catch (SqliteException fel)
    {
        Console.WriteLine("Något gick fel med databasen: " + fel.Message);
    }
}

Console.WriteLine("Hej då!");
