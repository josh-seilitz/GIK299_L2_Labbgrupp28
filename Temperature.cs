namespace GIK299_L2_Labbgrupp28;

public class Temperature
{
    private int[] MayTemperature { get; set; }
    private const int Days = 31;
    private const int MinValue = 10;
    private const int MaxValue = 25;

    public Temperature()
    {
        MayTemperature = GenerateTemperatureData();
    }
    
    private int[] GenerateTemperatureData()
    {
        List<int> temporaryTemperature = [];
        Random rnd = new Random();
        for (int i = 0; i < Days; i++)
        {
            temporaryTemperature.Add(rnd.Next(MinValue, MaxValue));
        }

        int[] temp = temporaryTemperature.ToArray();
        
        return temp;
    }

    public void FindHighestTemperature()
    {
<<<<<<< Updated upstream
        int highTemp = MayTemperature[0];
        int highDag = 1;
=======
        int Htemp = MayTemperature[0];
        int Hdag = 0;
>>>>>>> Stashed changes

        for (int i = 0; i < Days ; i++)
        {
            if (MayTemperature[i] > highTemp)
            {
<<<<<<< Updated upstream
                highTemp = MayTemperature[i];
                highDag = i;
            }
        }
        Console.WriteLine("Högsta tempraturen som mäts är: " + highTemp + "C");
        Console.WriteLine("På dag" + highDag);
=======
                Htemp = MayTemperature[i];
                Hdag = i;
                Hdag++;
            }
        }
        Console.WriteLine("Högsta tempraturen som mäts är: " + Htemp + "C");
        Console.WriteLine("På dag " + Hdag);
>>>>>>> Stashed changes
    }

    public void FindLowestTemperature()
    {
<<<<<<< Updated upstream
        int lowTemp = MayTemperature[0];
        int lowDag = 1;
=======
        int Ltemp = MayTemperature[0];
        int Ldag = 0;
>>>>>>> Stashed changes

        for (int i = 0; i < Days ; i++)
        {
            if (MayTemperature[i] < lowTemp)
            {
<<<<<<< Updated upstream
                lowTemp = MayTemperature[i];
                lowDag = i;
=======
                Ltemp = MayTemperature[i];
                Ldag = i;
                Ldag++;
>>>>>>> Stashed changes
            }
        }
        Console.WriteLine("Lägsta tempraturen som mäts är: " + Ltemp + "C");
        Console.WriteLine("På dag " + Ldag);
    }
    
    public void GetAverageTemperature()
    {
        double allDays = 0; 
        foreach (int day in MayTemperature)
        {
            allDays += day;
        }

        double averageTemperature = allDays / Days;
        Console.WriteLine($"The average temperature for this month is {averageTemperature.ToString("F2")}°C");
    }

    public void GetMedianTemperature()
    {
        //
    }
    
    public void SortTemperatureHighestFirst()
    {
        
    }
    
    public void SortTemperatureLowestFirst()
    {
        MayTemperature.Sort();

        foreach (int temp in MayTemperature)
        {
            Console.WriteLine(temp);
        }
    }
    
    /// <summary>
    /// Use an INT value to filter away all data below the cutof value
    /// </summary>
    public void FilterTemperature(int cutoff)
    {
        
    }

    public void FindNearestTemperature(int day)
    {
        
    }

    public void FindMostCommonTemperature()
    {
        
    }

    public override string ToString()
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