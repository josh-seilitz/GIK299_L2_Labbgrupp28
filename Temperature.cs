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
        int highTemp = MayTemperature[0];
        int highDag = 1;

        for (int i = 0; i < Days ; i++)
        {
            if (MayTemperature[i] > highTemp)
            {
                highTemp = MayTemperature[i];
                highDag = i;
                highDag++;
            }
        }
        Console.WriteLine("Högsta tempraturen som mäts är: " + highTemp + "C");
        Console.WriteLine("På dag" + highDag);
    }

    public void FindLowestTemperature()
    {
        int lowTemp = MayTemperature[0];
        int lowDag = 1;
        
        for (int i = 0; i < Days ; i++)
        {
            if (MayTemperature[i] < lowTemp)
            {
                lowTemp = MayTemperature[i];
                lowDag = i;
                lowDag++;
            }
        }
        Console.WriteLine("Lägsta tempraturen som mäts är: " + lowTemp + "C");
        Console.WriteLine("På dag " + lowDag);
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
        int[] mayTemp = new int[MayTemperature.Length];
        Array.Copy(MayTemperature, mayTemp, MayTemperature.Length);
        
        mayTemp.Sort();
        foreach (int temp in mayTemp)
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
        int mostCommon = MayTemperature[0];
        int mostAnt = 0;

        for (int i = 0; i < MayTemperature.Length; i++)
        {
            int antal = 0;

            for (int j = 0; j < MayTemperature.Length; j++)
            {
                if (MayTemperature[j] == MayTemperature[i])
                {
                    antal++;
                }
            }

            if (antal > mostAnt)
            {
                mostAnt = antal;
                mostCommon = MayTemperature[i];
            }
        }
        Console.WriteLine("Detta är den vanligaste tempraturen: " + mostCommon + "C");
        Console.WriteLine("Den framkommer " + mostAnt + " gånger");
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