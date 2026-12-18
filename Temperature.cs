using System.ComponentModel;

namespace GIK299_L2_Labbgrupp28;

public class Temperature
{
    private int[] MayTemperature { get; }
    private const int Days = 31; // För att dynamiskt kunna ändra hur mycket data man tittar på
    private const int MinValue = 10; // Minimum temperatur
    private const int MaxValue = 26; // max temperatur -1 (eftersom Random kr en under max värde)

    public Temperature()
    { // initisaliserar klassen genom att ge MayTemperature massa värden
        MayTemperature = GenerateTemperatureData();
    } 
    
    private int[] GenerateTemperatureData()
    {
        List<int> temporaryTemperature = [];
        Random rnd = new Random(); // initisaliserar ett Random() object
        for (int i = 0; i < Days; i++)
        {
            temporaryTemperature.Add(rnd.Next(MinValue, MaxValue));
        } // använder Random objectet för att lägga till temperatur värden för varje dag i Days (vilket är satt ovan)

        int[] temp = temporaryTemperature.ToArray(); // förvandlar listan till en Array
        
        return temp;
    }

    public void FindHighestTemperature()
    {
        // samma kod som Find Lowest Temp men andra variabler.
        int highTemp = MayTemperature[0];

        for (int i = 0; i < Days ; i++)
        {
            if (MayTemperature[i] > highTemp) // går bara vidare om man hittar en högre temperatur
            {
                highTemp = MayTemperature[i];
            }
        }
        
        Console.WriteLine($"Högsta temperuren funnen är {highTemp}°C. Detta förekommer på följande dagar:");

        for (int i = 0; i < Days ; i++) // skriver ut alla dagar då temperaturen är lika som det högsta
        {                               // vi vet att detta kommer stämma p.g.a. highTemp for()-loopen sedan innan
            if (MayTemperature[i] == highTemp)
            {
                Console.WriteLine($"Dag {i+1}");
            }
        }
    }

    public void FindLowestTemperature()
    {
        int lowTemp = MayTemperature[0];
        
        // for loop som itererar för varje värde i arrayen Days (31 ggr) 
        // i = variabel för räkning. i < Days = fortsätter till i = 31. i++ = plus 1 för varje varv
        for (int i = 0; i < Days ; i++)
        {
            // if sats som sparar det lägsta värdet i variabeln lowTemp samt dagen den uppmäts.
            // Om tempraturen för varvet är högre än lowTemp hoppar programmet if satsen och fortsätter
            if (MayTemperature[i] < lowTemp)
            {
                lowTemp = MayTemperature[i];
            }
        }
        
        Console.WriteLine($"Högsta temperuren funnen är {lowTemp}°C. Detta förekommer på följande dagar:");

        for (int i = 0; i < Days ; i++)
        {
            if (MayTemperature[i] == lowTemp)
            {
                Console.WriteLine($"Dag {i+1}");
            }
        }
    }
    
    public void GetAverageTemperature()
    {
        double allDays = 0; 
        foreach (int day in MayTemperature) // lägger till alla temperaturer med varandra till allDays
        {
            allDays += day;
        }

        double averageTemperature = allDays / Days; // vilket delas med antal dagar för att få medel.
        Console.WriteLine($"Medeltempraturen för maj månad är {averageTemperature.ToString("F2")}°C");
    }

    public void GetMedianTemperature()
    {
        int[] mayTemp = CreateArrayCopy();
        mayTemp.Sort();
        
        //Delar mayTemp med två och ger värdet till medianTemp
        //Efter detta så hittas medianen genom att ta värdet i medianTemp och matcha det i mayTemp
        int medianTemp = mayTemp.Length / 2;
        int median =  mayTemp[medianTemp];
        
        Console.WriteLine("Mediantempraturen i maj är: " + median + "°C");
    }
    
    public void SortTemperatureHighestFirst()
    {
        // Samma kod som SortTemperatureLowestFirst
        int[] mayTemp = CreateArrayCopy();
        // Denna kod jämför alla värden med varandra och rangordnar dessa från högst till lägst
        mayTemp.Sort((a, b) => b.CompareTo(a)); 
        
        foreach (int temp in mayTemp)
        {
            Console.WriteLine(temp + "°C");
        }
    }
    
    public void SortTemperatureLowestFirst()
    {
        // Skapar en kopia av vår array och sorterar den lägst till högst
        // Kopia behövs för att inte permanent sortera arrayen för resten av körandet
        int[] mayTemp = CreateArrayCopy();
        mayTemp.Sort(); 
        
        // Skriver ut varje värde i mayTemp i konsolen i ordningen som bestämdes ovan
        foreach (int temp in mayTemp)
        {
            Console.WriteLine(temp + "°C");
        }
    }
    
    /// <summary>
    /// Use an INT value to filter away all data below the cutof value
    /// </summary>
    public void FilterTemperature()
    {
        while (true)
        {
            Console.WriteLine("Skriv tröskeltemperaturen: ");
            int cutoff = HandleUserInput();
            // if sats som hindrar användaren att skriva ett tröskelvärde över högsta möjliga tempratur.
            // Om detta sker skrivs ett felmeddelande och användaren får försöka igen.
            if (cutoff > MaxValue)
            {
                Console.WriteLine("Försök igen.");
                continue;
            }
            // en for loop som varvar igenom alla tempraturer och initierar if satsen nedan om den är större eller lika med "cutoff"
            // Om den är större eller lika med "cutoff" så skrivs dag och tempratur ut i konsolen
            for (int i = 0; i < MayTemperature.Length; i++)
            {
                if (MayTemperature[i] >= cutoff)
                {
                    Console.WriteLine("Dag " + (i + 1) + ": " + MayTemperature[i] + "°C");
                }
            }
            break;
        }
    }

    public void FindNearestTemperature()
    {
        string message = ""; // Initsialiserar message eftersom den är olik p.g.a. scenario
        bool beActive = true;
        while (beActive)
        {
            Console.WriteLine("Skriv vilken dag du vill undersöka");
            int day = HandleUserInput();
            try
            {
                if (day == 1) // första dagen i månaden har ej en dag innan
                {
                    message += $"Dag {day}: {MayTemperature[day - 1]}°C\n" +
                               $"Dag {day + 1}: {MayTemperature[day]}°C";
                }
                else if (day == MayTemperature.Length) // sista dagen i månaden har ej en dag efter
                {
                    message += $"Dag {day - 1}: {MayTemperature[day - 2]}°C\n" +
                               $"Dag {day}: {MayTemperature[day - 1]}°C";
                }
                else // men annars finns det data före och efter en vald dag.
                {
                    message += $"Dag {day - 1}: {MayTemperature[day - 2]}°C\n" +
                               $"Dag {day}: {MayTemperature[day - 1]}°C\n" +
                               $"Dag {day + 1}: {MayTemperature[day]}°C";
                }
                Console.WriteLine(message); // skriver ut medelandet vi byggt.
                beActive = false; // stänger ner while()-loopen
            }
            catch (IndexOutOfRangeException) // om man skriver in en dag som ej finns med i MayTemperature[]
            {
                Console.WriteLine($"Dag {day} finns tyvärr ej i listan. Försök igen.");
            } 
        }
    }

    public void FindMostCommonTemperature()
    {
        int mostCommon = MayTemperature[0];
        int mostAnt = 0;
        
        // Detta är en for loop som itererar alla värden i vår array.
        // i är då den första dagens tempratur och fortsätter genom hela arrayen.
        for (int i = 0; i < MayTemperature.Length; i++)
        {
            int antal = 0;

            // Här utförs uträkningen genom att jämföra i med resten av arrayens värden, j.
            // Om samma värde upptäcks sparas det genom variabeln antal och 1 läggs till.
            // Detta kallas för en nested loop
            for (int j = 0; j < MayTemperature.Length; j++)
            {
                if (MayTemperature[j] == MayTemperature[i])
                {
                    antal++;
                }
            }
            
            // Detta jämför resultatet från loopen och uppdaterar mostAnt och mostCommon om det är högre antal än förgående.
            // Denna ändras bara om loopen får ett högre antal annars hoppar den över och fortsätter.
            if (antal > mostAnt)
            {
                mostAnt = antal;
                mostCommon = MayTemperature[i];
            }
        }

        string times; // detta gör så att times alltid är gramatiskt rätt.
        if (mostAnt == 1) times = " gång";
        else times = " gånger";
        
        Console.WriteLine("Detta är den vanligaste tempraturen: " + mostCommon + "°C");
        Console.WriteLine("Den framkommer " + mostAnt + times);
    }

    private int[] CreateArrayCopy() // Creats an array copy for methods who need to directily manipulate the main array.
    {
        int[] mayTemp = new int[MayTemperature.Length];
        Array.Copy(MayTemperature, mayTemp, MayTemperature.Length);
        return mayTemp;
    }

    private int HandleUserInput() // hanterar input värden från användaren och tittar om det är riktigt eller inte
    {                             // är till skillnad från en normal TryParse eftersom detta låter oss fråga en ny input
        int value = 0;
        bool run = true;
        while (run)
        {
            bool isValid = int.TryParse(Console.ReadLine(), out value);
            if (!isValid)
            {
                Console.WriteLine("Detta värde är ej accepterat, försök igen.");
                continue;
            }
            run = false;
        }
        return value;
    }

    public override string ToString() // gör så om man skriver ut objektet får man alla dagar med sin egen temperatur.
    {
        string message = "";
        int i = 1;
        foreach (int dayTemp in MayTemperature)
        {
            message += $"Day {i}: {dayTemp}°C\n";
            i++;
        }
        return message;
    }
}