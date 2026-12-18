using GIK299_L2_Labbgrupp28.UserInput;

namespace GIK299_L2_Labbgrupp28;

class Program
{
    static void Main(string[] args)
    {
        Temperature tempObj = new Temperature(); // skapar objektet

        bool beActive = true;
        Console.WriteLine(
            "Välkommen! Detta program är till för att analysera temperatur data från maj månad. Välj gärna några" +
            "av valen nedan:\n"
            );
        string guideList = // definerar detta som en sträng för att kunna användas senare
            "1. Skriv ut temperaturen.\n" +
            "2. Skriv ut högsta temperaturen.\n" +
            "3. Skriv ut lägsta temperaturen.\n" +
            "4. Skriv ut mediantemperaturen.\n" +
            "5. Skriv ut medeltemperaturen.\n" +
            "6. Sortera högsta temperaturen först.\n" +
            "7. Sortera lägsta temperaturen först.\n" +
            "8. Visa alla dagar över en viss temperatur.\n" +
            "9. Valfri dags temperatur.\n" +
            "10. Skriv ut vanligaste number.\n" +
            "11. Se denna lista igen.\n" +
            "12. Avsluta programmet.";
        Console.WriteLine(guideList); // men den skall såklart använads nu direkt också innan while()-loopen
        while (beActive)
        {
            string? userInput = Console.ReadLine();
            UserChoice userOption = Input.HandleUserInput(userInput); // Låter en extern metod hantera input
            
            switch (userOption)
            {
                /*
                 * Vi använder en enkel switch() meny här för att låta användaren välja mellan flera val medans man
                 * också kan hantera ogiltiga inputs enkelt (genom default). Alla vall använder en enum för att enklare
                 * kunna programmera och se vad man berör vid varje val. Det skulle bli väldigt rörigt om man fick lov
                 * att hålla reda på vad int 3 är och kunna updatera listan ovan från det. Mycket enklare att använda en
                 * enum för detta jobb.
                 */
                case UserChoice.PrintTemperature: // 1
                    Console.WriteLine(tempObj); // En override på ToString() gör utskrivelsen enkel.
                    break;
                case UserChoice.Highest: // 2
                    tempObj.FindHighestTemperature(); // denna metod samt alla andra metoder nedan hanterar sig själva
                    break;
                case UserChoice.Lowest: // 3
                    tempObj.FindLowestTemperature(); // detta betyder att koden här i Main() är väldigt minimal
                    break;
                case UserChoice.Median: // 4
                    tempObj.GetMedianTemperature(); // då den bara behöver hantera vilken metod som skall kallas.
                    break;
                case UserChoice.Average: // 5
                    tempObj.GetAverageTemperature(); 
                    break;
                case UserChoice.SortHighestFirst: // 6
                    tempObj.SortTemperatureHighestFirst();
                    break;
                case UserChoice.SortLowestFirst: // 7
                    tempObj.SortTemperatureLowestFirst();
                    break;
                case UserChoice.FilterHighestFirst: // 8
                    tempObj.FilterTemperature(); // vid behov har alla metoder egna Console.ReadLine():s, utan att störa
                    break;                       // här i Main()
                case UserChoice.ShowDayTemperature: // 9
                    tempObj.FindNearestTemperature();
                    break;
                case UserChoice.MostCommon: // 10
                    tempObj.FindMostCommonTemperature();
                    break;
                case UserChoice.ViewListAgain: // 11
                    Console.WriteLine(guideList); // använder den tidigare guideList :)
                    break;
                case UserChoice.ExitProgram: // 12
                    beActive = false; // detta bryter while()-loopen vilken stänger ner programmet nedan
                    break;
                default:
                    Console.WriteLine("Nummer inte tillåtet!");
                    continue; // vid fel nummer / input avslutar denna switch, vilket börjar om while()-loopen
            }
        }
        Console.WriteLine("Tack för att du använt detta program.");
    }
}