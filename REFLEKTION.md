# Min reflektion över Holiday Maker

Kan jag boka rum 102 på Hotell Solsidan från den 13 december? Anna checkar ut den dagen, så hennes bokning är inget hinder. Ändå ska rummet inte dyka upp i sökningen. I [testdatan](sql/02_testdata.sql) checkar Erik in samma dag.

## Hur jag avgör om ett rum är ledigt

Jag utgår från vilka nätter kunden ska sova i rummet. Anna har bokat 10–13 december. Hennes sista natt är den mellan den 12 och den 13. I [Sok.cs](HolidayMaker/Sok.cs) jämför jag varje bokning med den önskade incheckningen (`@in`) och utcheckningen (`@ut`).

```sql
bo.incheckning < @ut AND bo.utcheckning > @in
```

En bokning krockar om den börjar före den nya utcheckningen och slutar efter den nya incheckningen. Om jag bara hade kontrollerat om något av de sökta datumen låg inom Annas vistelse hade jag missat krocken den 9–16 december. Den perioden börjar före hennes bokning och slutar efter den, men omfattar alla hennes tre nätter.

Med `NOT EXISTS` visar jag bara rum där ingen bokning uppfyller båda villkoren. Därför går det att boka rum 102 den 7–10 december och igen den 16–18 december, när Erik har checkat ut. Med `<=` och `>=` hade jag i onödan spärrat båda perioderna.

## Mina val i datamodellen

### Varför orten har en egen tabell

Hotell Solsidan och Pensionat Måsen ligger båda i Ystad. Om jag skrev ”Ystadd” på pensionatet skulle det försvinna ur sökningen på Ystad. Nu pekar båda boendena på samma rad i `ort` via `boende.ort_id`. Jag tycker att en extra `JOIN` i sökningen är värd det eftersom jag bara behöver skriva och underhålla ortnamnet på ett ställe.

Den främmande nyckeln kräver att orten finns. Jag aktiverar kontrollen både i tabellskriptet med `PRAGMA foreign_keys = ON` och för programmets anslutningar med `Foreign Keys=True` i [Program.cs](HolidayMaker/Program.cs). `UNIQUE` hindrar två identiska ortnamn, men den som registrerar orter kan fortfarande lägga in en felstavning som en egen ort.

Jag skulle också använda ortstabellen för att ge operatören en lista att välja ur. I [testerna](TESTER.md) gav `malmö` träffar men `MALMÖ` gav noll. Med en lista skulle sökningen fungera även för den som brukar skriva med stora bokstäver.

### Varför decemberregeln finns både i C# och i databasen

I C# kan jag ge operatören ett tydligt felmeddelande och en chans att skriva in datumen igen. Den kontrollen hjälper däremot inte om jag själv skriver fel i ett SQL-skript eller om ett annat program sparar en bokning. Därför har jag också lagt ett villkor på `bokning` i [01_tabeller.sql](sql/01_tabeller.sql).

```sql
CHECK (incheckning >= '2026-12-01' AND utcheckning <= '2027-01-01')
```

Den som sover i rummet på nyårsafton måste kunna checka ut den 1 januari. Vid ett test direkt i SQLite gick den utcheckningen igenom, medan den 2 januari stoppades. Om bokningsperioden förlängs måste jag komma ihåg att ändra regeln på båda ställena.

Testet visade också en begränsning. Datumen lagras som text, så det påhittade datumet `2026-12-40` gick igenom som utcheckning. [LasDatum](HolidayMaker/Inmatning.cs) fångar det i programmet. Jag skulle komplettera databasen med en kontroll av att båda värdena är giltiga datum i formatet ÅÅÅÅ-MM-DD.

### Varför jag kontrollerar antalet personer i C#

På bokningen kan jag enkelt kräva `antal_personer > 0`. För den övre gränsen behöver jag hämta `max_personer` från rätt rad i `rum`. SQLite [tillåter inga underfrågor i ett CHECK-villkor](https://www.sqlite.org/lang_createtable.html#check_constraints). Därför filtrerar jag bort för små rum i sökningen och kontrollerar kapaciteten i [Boka och AndraAntal](HolidayMaker/Bokningar.cs).

Här syns skillnaden mot decemberregeln. Programmet nekade tre personer i Annas tvåbäddsrum, men samma ändring direkt i SQLite gick igenom. Den sista frågan i [03_fragor.sql](sql/03_fragor.sql) hittade felet först efteråt.

För att stoppa felet direkt skulle jag använda [triggers](https://www.sqlite.org/lang_createtrigger.html) som jämför antalet gäster med rummets kapacitet och avbryter med `RAISE(ABORT, ...)`. De behöver köras när någon skapar en bokning, ändrar antalet gäster eller byter rum. Jag skulle också kontrollera befintliga bokningar innan någon får sänka kapaciteten på ett rum.

### Varför jag räknar ut totalpriset

Annas tre nätter kostar 3 × 950 kr = 2 850 kr. När antalet gäster ändrades från två till en i testet låg summan kvar, eftersom priset gäller per rum och natt. Vid bokningen gör C# beräkningen och i bokningslistan räknar SQL ut antalet nätter med `julianday`. Om datumen ändras behöver jag aldrig uppdatera en separat totalsumma.

Men vad händer om hotellet höjer priset efter att Anna har fått sin bekräftelse? När priset i testdatabasen höjdes till 1 050 kr per natt visade hennes gamla bokning plötsligt 3 150 kr. Jag skulle därför spara det avtalade nattpriset på bokningen och fortsätta räkna ut totalen. Då kan hotellet ändra priset för nya kunder utan att påverka Annas avtal.

## Säkerhet

Jag använder [parametrar](https://learn.microsoft.com/en-us/dotnet/standard/data/sqlite/parameters) för alla värden som operatören anger i sökningen och när programmet sparar eller ändrar uppgifter. I sökfrågan står det `WHERE o.namn = @ort COLLATE NOCASE`. Jag skickar ortnamnet separat med `AddWithValue`. Då behandlar SQLite hela inmatningen som ett ortnamn, även om den innehåller apostrofer eller SQL-kod.

Om jag hade klistrat in ortnamnet direkt mellan apostrofer hade någon kunnat avsluta texten och lägga till ett villkor som alltid är sant. I just min fråga hade försöket `' OR 1=1 --` gjort att orten inte längre begränsade resultatet. Kommentaren [slutar vid radbrytningen](https://www.sqlite.org/lang_comment.html), så kraven på bland annat kapacitet och lediga datum hade fortfarande gällt. För två personer den 10–13 december ger det nio rum från tre orter. En vanlig sökning på Ystad ger fyra. Med `@ort` ger försöket noll träffar eftersom ingen ort heter så.

För sorteringen behöver jag ange ett kolumnnamn. Om jag skickade texten `r.pris_per_natt` till `ORDER BY @kolumn` skulle varje rad få samma text som sorteringsvärde. Därför låter jag operatören välja 1 eller 2. Programmet lägger till en av två fasta SQL-strängar som sorterar på lägst pris eller högst omdöme. Fri text efter `ORDER BY` hade låtit någon ändra själva frågan och i värsta fall lägga till ett kommando som raderar bokningar. [Microsoft.Data.Sqlite kan köra flera satser i samma kommando](https://learn.microsoft.com/en-us/dotnet/standard/data/sqlite/batching). I ett test av den varianten på en kopia av databasen, med indatat `r.pris_per_natt; DELETE FROM bokning`, visades tillgängliga rum som vanligt – helt utan felmeddelanden – och därefter raderades samtliga 25 bokningar.

Vid ändring och avbokning kontrollerar jag både bokningsnummer och `kund_id`. När Anna är vald går det därför inte att av misstag avboka Eriks rum genom att skriva hans bokningsnummer. Däremot kan vem som helst som startar programmet välja Erik. En resebyrå skulle behöva inloggning och behörighetskontroller för att skydda kunduppgifterna.

## Resultat och vad jag skulle förbättra först

I [test 2c](TESTER.md#2-utcheckningsdagen-är-ledig) gick det att boka rum 102 den 16–18 december för 1 900 kr. Vid nästa sökning var rummet borta och efter omstart fanns bokningen kvar hos Anna. De två kontrollfrågorna i `03_fragor.sql` hittade varken överlapp eller för många gäster i de 25 ursprungliga bokningarna.

Det första jag skulle åtgärda är risken för dubbelbokning. `Boka` kontrollerar ledigheten en gång till, men kontrollen och `INSERT` är två separata satser utan transaktion. I ett nytt test fick två anslutningar kontrollera rum 102 den 16–18 december innan någon av dem sparade. Båda fick svaret att rummet var ledigt och båda bokningarna gick att spara. Kontrollfrågan för överlapp hittade bokning 26 och 27 på samma rum.

Det jag tar med mig är att en sökning kan ge helt rätt svar och att jag ändå kan lova två kunder samma rum. Sökningen visar vad som är ledigt just då. Därför vill jag låta databasen pröva överlappsvillkoret när bokningen sparas, med triggers för både nya och ändrade bokningar. Vid en ändring måste kontrollen hoppa över bokningens egen rad.

## Hur jag använde AI och kontrollerade resultatet

I originalinlämningen i november använde jag AI för databasdesignen och uppkopplingen mot databasen. På så sätt kunde jag fokusera enbart på programmeringen. Inför inlämningen provkörde jag SQL-frågorna i `sqlite3` innan jag använde dem i C#. Ett exempel i [03_fragor.sql](sql/03_fragor.sql) är sökningen i Ystad för två personer den 10–13 december. Med krav på pool, restaurang och högst 500 meter till stranden återstår bara rum 103. Svaret går att kontrollera för hand. Pensionat Måsen saknar pool och restaurang. På Solsidan har rum 101 bara en plats och rum 102 och 104 är bokade.

I december använde jag Claude Code för att provköra programmet, dokumentera testerna, exportera [E/R-diagrammet](er-diagram.md) och skriva ett första utkast till reflektionen. Jag använde sedan Codex för att granska utkastet mot lärarens återkoppling, C#-koden och SQL-skripten och för att bearbeta texten. Codex byggde programmet och upprepade flera tester med separata testdatabaser. Jag utförde en manuell omtestning för att verifiera resultatet.

Den första AI-förklaringen av SQL-injektionen utgick från att resten av sökfrågan skulle försvinna. Då borde alla tjugo rum ha visats. Testet av varianten med textinfogning gav bara nio. Förklaringen fanns i radbrytningen i `Sok.cs`. För mig visar det värdet av att först säga vilket resultat jag förväntar mig. Annars hade nio rader lätt kunnat se ut som ett lyckat test.
