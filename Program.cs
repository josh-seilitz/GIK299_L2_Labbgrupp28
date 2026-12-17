using GIK299_L2_Labbgrupp28.UserInput;

namespace GIK299_L2_Labbgrupp28;

class Program
{
    static void Main(string[] args)
    {
        Temperature tempObj = new Temperature();

        bool beActive = true;
        Console.WriteLine(
            "Välkommen! Detta program är till för att analysera temperatur data från maj månad. Välj gärna några" +
            "av valen nedan:\n"
            );
        string guideList = 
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
        Console.WriteLine(guideList);
        while (beActive)
        {
            string? userInput = Console.ReadLine();
            UserChoice userOption = Input.HandleUserInput(userInput);
            
            switch (userOption)
            {
                case UserChoice.PrintTemperature: // 1
                    Console.WriteLine(tempObj);
                    break;
                case UserChoice.Highest: // 2
                    tempObj.FindHighestTemperature();
                    break;
                case UserChoice.Lowest: // 3
                    tempObj.FindLowestTemperature();
                    break;
                case UserChoice.Median: // 4
                    tempObj.GetMedianTemperature();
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
                    Input.HandleFilterTemperature(tempObj);
                    break;
                case UserChoice.ShowDayTemperature: // 9
                    tempObj.FindNearestTemperature();
                    break;
                case UserChoice.MostCommon: // 10
                    tempObj.FindMostCommonTemperature();
                    break;
                case UserChoice.ViewListAgain: // 11
                    Console.WriteLine(guideList);
                    break;
                case UserChoice.ExitProgram: // 12
                    beActive = false;
                    break;
                default:
                    Console.WriteLine("Nummer inte tillåtet!");
                    continue;
            }
        }
        Console.WriteLine("Tack för att du använt detta program.");
    }
}

/*
What needs to be done:

Som meteorolog vill jag kunna …

… få en lista över temperaturdata för varje dag i maj.
… få medeltemperaturen för maj, för en överblick över månadens genomsnitt.
… hitta den dag i maj som hade den högsta temperaturen, och veta vilken temperaturen var.
… hitta den dag i maj som hade den lägsta temperaturen, och veta vilken temperaturen var.
… få mediantemperaturen för maj, för att förstå temperaturfördelningen.
… sortera temperaturerna i stigande eller fallande ordning, för att analysera variationerna.
… filtrera temperaturdata så att bara de dagar då temperaturen överstiger ett angivet tröskelvärde visas.
… mata in en dag i maj och få dagens temperatur samt temperaturen dagen före och dagen efter.
… få den vanligast förekommande temperaturen i maj.
Förtydliganden
Följande gäller för user stories ovan:

Temperaturernas format: Ni väljer själva om temperaturerna lagras som heltal eller decimaltal. Använder ni decimaltal 
ska ni avrunda till hela grader när ni räknar fram den vanligast förekommande temperaturen (user story 9) – annars blir 
nästan alla värden unika.

Flera dagar med samma värde (user story 3 och 4): Om flera dagar delar högsta respektive lägsta temperatur ska samtliga 
dessa dagar visas.

Sortering (user story 6): Den sorterade listan ska fortfarande visa vilken dag varje temperatur hör till. Övriga 
funktioner, till exempel user story 1 och 8, ska fungera korrekt även efter att meteorologen har sorterat.

Dagen före och efter (user story 8): Den 1 maj saknar dag före och den 31 maj saknar dag efter. Programmet ska hantera 
detta och tala om det för meteorologen i stället för att krascha. Matar meteorologen in något som inte är en dag mellan 
1 och 31 ska programmet säga till och be om en ny inmatning. Felhantering med try-catch krävs inte – det räcker med till
exempel int.TryParse och en kontroll av att värdet ligger inom intervallet.

Vanligast förekommande temperatur (user story 9): Om flera temperaturer förekommer lika många gånger ska samtliga visas.
Om ingen temperatur förekommer mer än en gång ska programmet tala om det.
*/

/*
Krav på er lösning
Hur ni strukturerar koden bestämmer ni själva, men följande ska (minst) finnas med i det ni lämnar in:

En egen klass. Minst en egendefinierad klass, med fält och/eller egenskaper (properties) och metoder som ni själva har 
designat, som ansvarar för temperaturdatan och de analyser som user stories kräver. Ni bestämmer klassens namn, dess 
fält/egenskaper och dess metoder – det är en central del av det som bedöms. Tänk på namngivningen: klasser benämns som 
substantiv/objekt och metoder som verb.

En array. Arrayen ska rymma en temperatur per dag i maj. Varje element motsvarar en dag (1–31).

Kod som fyller arrayen med temperaturdata för maj. Ni avgör själva hur datan tas fram (t.ex. genererad eller inläst) – 
välj en rimlig metod och motivera kort ert val i en kommentar i koden.

Ett objekt av er klass som instansieras i Main. Metoderna ska anropas via objektet.

Lösningar som uppfyller samtliga nio user stories, inklusive förtydligandena ovan.

Lämpliga loopar där det behövs.

Utskrifter som visar både dagen och temperaturen, på ett sätt som är begripligt för meteorologen.

Kommentarer i koden som förklarar vad som sker och motiverar era designval.

Ingen LINQ. Ni får inte använda LINQ (System.Linq). Analyserna ska ni skriva själva med loopar och egna metoder. 
Observera att LINQ-metoder som .Average(), .Max(), .Min(), .OrderBy() och .Where() föreslås automatiskt i nya C#-projekt
 – de får ändå inte användas. Andra klasser ur .NET:s bibliotek, till exempel Random, Math, DateTime och Array, får ni 
 använda.
 
En reflektionsfil (se rutan nedan) som en .txt- eller .md-fil i kodprojektet, i samma mapp som Program.cs.

 */