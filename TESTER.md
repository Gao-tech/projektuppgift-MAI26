# Testdokumentation

Testerna kördes 2026-12-21 mot en nyskapad databas:

```bash
sqlite3 holiday.db < sql/01_tabeller.sql
sqlite3 holiday.db < sql/02_testdata.sql
dotnet run --project HolidayMaker
```

Test 1–5 är bara sökningar och ändrar ingenting. Test 2c och 6–8 ändrar databasen och kördes i den ordning de står.
Om inget annat står är svaren i sökningen: pool **n**, restaurang **n**, Enter på båda avstånden, sortering **1**.

Bokningar i testdatan som testerna använder:

| Bokning | Rum (id) | Datum | Kund |
|---|---|---|---|
| 1 | Hotell Solsidan 102 (2) | 10–13 dec | Anna |
| 2 | Hotell Solsidan 102 (2) | 13–16 dec | Erik |
| 3 | Hotell Solsidan 104 (4) | 5–12 dec | Sara |
| 25 | Hotell Solsidan 104 (4) | 12–19 dec | Lisa |
| 6 | Pensionat Måsen 2 (6) | 8–10 dec | Anna |

## 1. Överlapp – alla fallen

**a) Samma datum som en bokning.** Sökning: Ystad, 2026-12-10 till 2026-12-13, 2 personer.
Förväntat: rum 102 syns inte (bokning 1), rum 104 syns inte (bokning 3 och 25).

```
Id   Boende                Ort       Rum   Max pers  Pris/natt  Omdöme
----------------------------------------------------------------------
6    Pensionat Måsen       Ystad     2     2         700 kr     3/5
7    Pensionat Måsen       Ystad     3     2         700 kr     3/5
3    Hotell Solsidan       Ystad     103   2         1050 kr    4/5
8    Pensionat Måsen       Ystad     4     4         1100 kr    3/5
```

Stämmer. Måsen rum 2 syns eftersom bokning 6 checkar ut den 10:e, samma dag som sökningen börjar.

**b) Sökningen omsluter en bokning.** Sökning: Ystad, 2026-12-07 till 2026-12-11, 2 personer.
Förväntat: tre rum ska bort, av tre olika skäl:

- Måsen rum 2: bokning 6 (8–10) ligger helt inuti sökningen (omslutande fallet).
- Solsidan 104: sökningen ligger helt inuti bokning 3 (5–12).
- Solsidan 102: sökningen går in i början av bokning 1 (10–13).

```
Id   Boende                Ort       Rum   Max pers  Pris/natt  Omdöme
----------------------------------------------------------------------
7    Pensionat Måsen       Ystad     3     2         700 kr     3/5
3    Hotell Solsidan       Ystad     103   2         1050 kr    4/5
8    Pensionat Måsen       Ystad     4     4         1100 kr    3/5
```

Stämmer, alla tre är borta.

**c) Delvis överlapp i båda ändar.** Sökning: Ystad, 2026-12-09 till 2026-12-11, 2 personer.
Förväntat: Måsen rum 2 bort (sökningen börjar mitt i bokning 6), Solsidan 102 bort (sökningen slutar mitt i bokning 1).
Resultat: samma tre rum som i b (id 7, 3, 8). Stämmer.

## 2. Utcheckningsdagen är ledig

**a) Sökning som börjar på en utcheckningsdag.** Sökning: Ystad, 2026-12-16 till 2026-12-19, 2 personer.
Förväntat: rum 102 syns, bokning 2 checkar ut den 16:e.

```
Id   Boende                Ort       Rum   Max pers  Pris/natt  Omdöme
----------------------------------------------------------------------
6    Pensionat Måsen       Ystad     2     2         700 kr     3/5
7    Pensionat Måsen       Ystad     3     2         700 kr     3/5
2    Hotell Solsidan       Ystad     102   2         950 kr     4/5
3    Hotell Solsidan       Ystad     103   2         1050 kr    4/5
```

Stämmer. (Måsen rum 4 och Solsidan 104 saknas för att de är bokade 15–22 och 12–19.)

**b) Sökning som slutar på en incheckningsdag.** Sökning: Ystad, 2026-12-07 till 2026-12-10, 2 personer.
Förväntat: rum 102 syns (bokning 1 börjar den 10:e), Måsen rum 2 syns inte (bokad 8–10).
Resultat: id 7, 2, 3, 8. Stämmer.

**c) Boka på utcheckningsdagen.** Valde kund Anna (val 2, Enter, 1). Sökning: Ystad, 2026-12-16 till 2026-12-18, 2 personer. Skrev rum-id 2.

```
*** Bokningen är klar ***
Bokningsnummer: 26
Datum: 2026-12-16 till 2026-12-18 (2 nätter)
Antal personer: 2
Totalpris: 2 x 950 kr = 1900 kr
```

Samma sökning en gång till: rum 102 är borta ur listan (id 6, 7, 3 kvar). Skrev då rum-id 4, som inte fanns i listan:

```
Det rummet fanns inte i sökresultatet.
```

## 3. Kapacitet

**a)** Sökning: Malmö, 2026-12-08 till 2026-12-10, 6 personer.
Förväntat: inget. Malmö har två rum för 6 personer och båda är bokade (Strandhotellet B2 6–13 dec, Vandrarhemmet rum 14 8–11 dec). Mindre rum får inte visas.

```
Inga lediga rum hittades.
```

**b)** Sökning: Malmö, 2026-12-14 till 2026-12-16, 6 personer.
Förväntat: bara de två 6-personersrummen.

```
Id   Boende                Ort       Rum   Max pers  Pris/natt  Omdöme
----------------------------------------------------------------------
16   Malmö Vandrarhem      Malmö     14    6         1000 kr    2/5
12   Strandhotellet        Malmö     B2    6         3400 kr    5/5
```

**c)** Sökning: Ystad, 2026-12-20 till 2026-12-22, 5 personer.
Förväntat: inget, största rummet i Ystad har 4 platser. Resultat: `Inga lediga rum hittades.`

Kapaciteten vid ändring av en bokning testas i punkt 6.

## 4. Kombinerade filter

Alla med 2 personer. Utan filter ger Ystad 10–13 dec fyra rum (se 1a).

| Sökning | Filter | Förväntat | Resultat |
|---|---|---|---|
| Ystad 10–13 dec | pool j, restaurang j, strand max 500 | Bara Solsidan (Måsen har varken pool eller restaurang och 600 m till strand). 102 och 104 är bokade, kvar blir 103. | Id 3 (Solsidan 103) |
| Ystad 10–13 dec | centrum max 500 | Bara Måsen (300 m). Solsidan har 800 m. | Id 6, 7, 8 (alla Måsen) |
| Malmö 20–22 dec | pool j, restaurang j, centrum max 500 | Inget. Strandhotellet har 1500 m till centrum, Vandrarhemmet har ingen pool. | Inga lediga rum hittades. |
| Malmö 20–22 dec | restaurang j, strand max 100 | Bara Strandhotellet (50 m), utom B1 som är bokat 20–24 dec. | Id 9, 10, 12 (A1, A2, B2) |

Alla fyra stämmer. Filtren fungerar ihop med varandra och med ledighetskontrollen.

## 5. Båda sorteringarna

Sökning: Ystad, 2026-12-28 till 2026-12-30, 1 person.

**Sortering 1, pris (lägst först):**

```
Id   Boende                Ort       Rum   Max pers  Pris/natt  Omdöme
----------------------------------------------------------------------
5    Pensionat Måsen       Ystad     1     1         450 kr     3/5
1    Hotell Solsidan       Ystad     101   1         650 kr     4/5
6    Pensionat Måsen       Ystad     2     2         700 kr     3/5
2    Hotell Solsidan       Ystad     102   2         950 kr     4/5
3    Hotell Solsidan       Ystad     103   2         1050 kr    4/5
8    Pensionat Måsen       Ystad     4     4         1100 kr    3/5
4    Hotell Solsidan       Ystad     104   4         1600 kr    4/5
```

**Sortering 2, omdöme (högst först):**

```
Id   Boende                Ort       Rum   Max pers  Pris/natt  Omdöme
----------------------------------------------------------------------
1    Hotell Solsidan       Ystad     101   1         650 kr     4/5
2    Hotell Solsidan       Ystad     102   2         950 kr     4/5
3    Hotell Solsidan       Ystad     103   2         1050 kr    4/5
4    Hotell Solsidan       Ystad     104   4         1600 kr    4/5
5    Pensionat Måsen       Ystad     1     1         450 kr     3/5
6    Pensionat Måsen       Ystad     2     2         700 kr     3/5
8    Pensionat Måsen       Ystad     4     4         1100 kr    3/5
```

Stämmer. Samma sju rum i båda, olika ordning. Vid samma omdöme sorteras de på pris. (Måsen rum 3 saknas, det är bokat 26–31 dec.)

## 6. Ändra antal personer

Vald kund: Anna. Hennes bokning 1 gäller rum 102 som har 2 platser.

| Inmatning | Förväntat | Resultat |
|---|---|---|
| Val 5, bokning 1, nytt antal 3 | Nekas, rummet har 2 platser | `Det får inte plats. Rummet har bara plats för 2 personer.` |
| Val 5, bokning 1, nytt antal 1 | Ändras | `Bokning 1 har nu 1 personer.` |
| Val 5, bokning 2 (Eriks bokning) | Nekas, inte Annas bokning | `Den bokningen finns inte för den här kunden.` |

Listan efteråt visar bokning 1 med 1 person. Totalpriset är oförändrat 2850 kr, det beror på nätter och rum, inte på antal personer.

## 7. Avboka

Vald kund: Anna. Val 6, bokning 6 (Måsen rum 2, 8–10 dec), svarade j på frågan.

```
Bokning 6 är avbokad.
```

Val 4 efteråt:

```
Nr   Boende                Rum   Datum                     Pers  Totalpris
---------------------------------------------------------------------------
21   Visby Gästhus         4     2026-12-03 - 2026-12-05   2     1800 kr
1    Hotell Solsidan       102   2026-12-10 - 2026-12-13   1     2850 kr
26   Hotell Solsidan       102   2026-12-16 - 2026-12-18   2     1900 kr
11   Strandhotellet        B2    2026-12-23 - 2026-12-30   5     23800 kr
16   Malmö Vandrarhem      11    2026-12-28 - 2027-01-01   1     1400 kr
```

Bokning 6 är borta. Att rummet blev ledigt igen syns i punkt 8.

## 8. Omstart

Avslutade programmet med 0 och startade det igen med `dotnet run --project HolidayMaker`. Valde Anna och val 4.

Förväntat: allt från punkt 2c, 6 och 7 finns kvar.
Resultat: exakt samma lista som i punkt 7. Bokning 26 finns, bokning 1 har 1 person, bokning 6 är borta.

Sökning efter omstarten: Ystad, 2026-12-08 till 2026-12-10, 2 personer.

```
Id   Boende                Ort       Rum   Max pers  Pris/natt  Omdöme
----------------------------------------------------------------------
6    Pensionat Måsen       Ystad     2     2         700 kr     3/5
7    Pensionat Måsen       Ystad     3     2         700 kr     3/5
2    Hotell Solsidan       Ystad     102   2         950 kr     4/5
3    Hotell Solsidan       Ystad     103   2         1050 kr    4/5
8    Pensionat Måsen       Ystad     4     4         1100 kr    3/5
```

Måsen rum 2 (id 6) är ledigt igen efter avbokningen. Före avbokningen var det bokat just de datumen.

En ny kund som lades in före omstarten (Test Testsson, kundnummer 6) fanns också kvar i kundlistan.

## Övrigt som testades

**Decemberregeln i programmet.** I sökningen:

| Datum | Resultat |
|---|---|
| 2026-11-30 till 2026-12-02 | `Man kan bara boka i december 2026 (sista utcheckning 2027-01-01).` |
| 2026-12-30 till 2027-01-02 | Samma meddelande |
| 2026-12-12 till 2026-12-10 | `Utcheckning måste vara efter incheckning.` |

Programmet frågar om datumen tills de är giltiga.

**Samma regler direkt i databasen**, förbi programmet, med `sqlite3 holiday.db`:

| INSERT i bokning med | Resultat |
|---|---|
| 2026-12-30 till 2027-01-02 | `CHECK constraint failed: incheckning >= '2026-12-01' AND utcheckning <= '2027-01-01'` |
| 2026-11-29 till 2026-12-02 | Samma fel |
| 2026-12-12 till 2026-12-10 | `CHECK constraint failed: utcheckning > incheckning` |
| rum_id 999 (finns inte) | `FOREIGN KEY constraint failed` |

**Dubbel e-post.** Ny kund med `anna.svensson@exempel.se`: `Det finns redan en kund med den e-posten.`

**Integritetskontrollerna** sist i `sql/03_fragor.sql` (överlappande bokningar på samma rum, fler personer än rummet har plats för) kördes efter alla tester. Båda gav noll rader.

**Fel som testerna hittade.** Sökning på `malmö` hittar Malmö, men `MALMÖ` ger inga träffar. `COLLATE NOCASE` i SQLite gör bara om A–Z, inte Å, Ä och Ö. Det är inte åtgärdat, se reflektionen.

## Tester som reflektionen hänvisar till

De här testerna kördes med `sqlite3` direkt mot en nyskapad databas, förbi programmet. De visar vad databasen själv stoppar och inte stoppar.

| Test | Vad som gjordes | Resultat |
|---|---|---|
| Utcheckning 1 januari | INSERT i bokning, 2026-12-30 till 2027-01-01 | Gick igenom. Nyårsnatten går att boka. |
| Datum i fel format | INSERT i bokning, 2026-12-20 till `2026-12-40` | Gick igenom. Databasen kontrollerar inte att texten är ett riktigt datum. |
| För många gäster | `UPDATE bokning SET antal_personer = 3 WHERE id = 1` (rum 102 har 2 platser) | Gick igenom. Kontrollfrågan sist i `03_fragor.sql` hittade sedan bokning 1. |
| Prishöjning | `UPDATE rum SET pris_per_natt = 1050 WHERE id = 2`, sedan samma prisberäkning som i bokningslistan | Bokning 1 gick från 2850 kr till 3150 kr, fast den redan var bekräftad. |
| Kontrollfrågorna på ursprunglig data | De två sista frågorna i `03_fragor.sql` på de 25 bokningarna i testdatan | Noll rader från båda. |

**Två som bokar samtidigt.** Två anslutningar öppnades mot samma databas. Båda körde samma kontroll som `Boka` gör för rum 102 (id 2) den 16–18 december, och först därefter sparade båda sin bokning.

```
kontroll A: 0 krockar    kontroll B: 0 krockar
A fick bokningsnummer 26, B fick bokningsnummer 27
överlappsfrågan i 03_fragor.sql: bokning 26 och 27, rum 2
```

Båda bokningarna sparades på samma rum och samma nätter. Databasen har ingen regel som stoppar det.
