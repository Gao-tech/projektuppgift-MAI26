# Holiday Maker

Ett konsolprogram i C# för en resebyrå. Operatören kan lägga in kunder, söka lediga rum, boka, ändra och avboka. All data sparas i en SQLite-databas.



## Det här behövs

- .NET SDK 10
- sqlite3 (finns redan på Mac, annars ladda ner från sqlite.org)

## Skapa databasen

Stå i projektmappen (där README ligger) och kör:

```bash
sqlite3 holiday.db < sql/01_tabeller.sql
sqlite3 holiday.db < sql/02_testdata.sql
```

Då skapas filen `holiday.db` med alla tabeller och testdata.
Vill du börja om från början kör du samma två rader igen (tabellerna tas bort och skapas igen).

## Köra programmet

Fortfarande i projektmappen:

```bash
dotnet run --project HolidayMaker
```

## Menyn

```
1. Ny kund
2. Välj kund
3. Sök lediga rum och boka
4. Visa kundens bokningar
5. Ändra antal personer i en bokning
6. Avboka
0. Avsluta
```

Börja med att välja en kund (1 eller 2). Sen kan man söka rum och boka direkt från sökresultatet.
Datum skrivs som `2026-12-10`. Det går bara att boka i december 2026.

Tips för att testa:
- Sök **Ystad**, 2026-12-10 till 2026-12-13, 2 personer → rum 102 syns inte (det är bokat).
- Sök **Malmö**, 2026-12-08 till 2026-12-10, 6 personer → inga lediga rum.

Alla tester med inmatning och resultat står i [TESTER.md](TESTER.md).

## Filer

```
REFLEKTION.md         reflektion över datamodell, säkerhet, resultat och AI
TESTER.md             testdokumentation
er-diagram.png        E/R-diagrammet som bild
er-diagram.pdf        E/R-diagrammet som PDF
er-diagram.md         E/R-diagrammet (Mermaid-källa)
sql/01_tabeller.sql   skapar tabellerna
sql/02_testdata.sql   testdata (3 orter, 5 boenden, 20 rum, 5 kunder, 25 bokningar)
sql/03_fragor.sql     SQL-frågorna som jag testade i sqlite3 innan jag använde dem i C#
HolidayMaker/         C#-programmet
  Program.cs          menyn
  Kunder.cs           ny kund och välja kund
  Sok.cs              sökning efter lediga rum
  Bokningar.cs        boka, visa, ändra och avboka
  Inmatning.cs        läsa in text, tal, datum och j/n
  Databas.cs          öppnar kopplingen till databasen
```
