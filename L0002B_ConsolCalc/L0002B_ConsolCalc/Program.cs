
// Huvudprogrammet som hanterar växelberäkning
class L0002B_ConsolCalc
{
    static void Main(string[] args)
    {
        // Huvudloop som låter användaren göra flera beräkningar
        while (true)
        {
            // Läs in pris från användaren med felhantering
            Console.WriteLine("Ange pris: ");
            if (!int.TryParse(Console.ReadLine(), out int pris))
            {
                Console.WriteLine("Ogiltigt pris. Försök igen.");
                continue;
            }

            // Läs in betalt belopp från användaren med felhantering
            Console.WriteLine("Betalt: ");
            if (!int.TryParse(Console.ReadLine(), out int betalt))
            {
                Console.WriteLine("Ogiltigt belopp. Försök igen.");
                continue;
            }

            // Kontrollera om kunden betalat tillräckligt
            if (betalt < pris)
            {
                Console.WriteLine($"För lite betalt! Det fattas {pris - betalt} kr.");
                continue;
            }

            // Beräkna växelbeloppet
            int växel = betalt - pris;
            if (växel == 0)
            {
                Console.WriteLine("Ingen växel behövs.");
                continue;
            }

            // Visa växeln och beräkna valörerna
            Console.WriteLine("\nVäxel tillbaka:");
            BeräknaVäxel(växel);

            // Fråga om användaren vill göra en ny beräkning
            Console.WriteLine("\nVill du göra en ny beräkning? (j/n)");
            if (Console.ReadLine()?.ToLower() != "j")
                break;
        }
    }

    // Metod som beräknar och visar växel i olika valörer
    static void BeräknaVäxel(int växel)
    {
        // Definiera alla tillgängliga valörer
        int[] valörer = { 500, 200, 100, 50, 20, 10, 5, 1 };
        
        // Definiera namn för enskilda valörer
        string[] valörNamn = { "femhundralapp", "tvåhundralapp", "hundralapp", "femtiolapp", 
                              "tjuga", "tiokrona", "femkrona", "enkrona" };
        
        // Definiera namn för flera av samma valör
        string[] valörNamnPlural = { "femhundralappar", "tvåhundralappar", "hundralappar", "femtiolappar", 
                                    "tjugor", "tiokronor", "femkronor", "enkronor" };

        // Gå igenom alla valörer från största till minsta
        for (int i = 0; i < valörer.Length; i++)
        {
            // Beräkna hur många av den aktuella valören som behövs
            int antal = växel / valörer[i];
            if (antal > 0)
            {
                // Välj rätt form av namnet (singular/plural) beroende på antalet
                string namn = antal == 1 ? valörNamn[i] : valörNamnPlural[i];
                Console.WriteLine($"{antal} {namn}");
                // Uppdatera återstående växelbelopp
                växel %= valörer[i];
            }
        }
    }
}
