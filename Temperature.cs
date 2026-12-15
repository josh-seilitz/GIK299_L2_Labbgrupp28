namespace GIK299_L2_Labbgrupp28;

public class Temperature
{
    private int[] MayTemperature { get; set; }
    public readonly int Days = 31;
    private readonly int _minValue = 10;
    private readonly int _maxValue = 25;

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
            temporaryTemperature.Add(rnd.Next(_minValue, _maxValue));
        }

        int[] temp = temporaryTemperature.ToArray();
        
        return temp;
    }

    public void FindHighestTemperature()
    {
        int Htemp = MayTemperature[0];
        int Hdag = 1;

        for (int i = 0; i < Days ; i++)
        {
            if (MayTemperature[i] > Htemp)
            {
                Htemp = MayTemperature[i];
                Hdag = i;
            }
        }
        Console.WriteLine("Högsta tempraturen som mäts är: " + Htemp + "C");
        Console.WriteLine("På dag" + Hdag);
    }

    public void FindLowestTemperature()
    {
        int Ltemp = MayTemperature[0];
        int Ldag = 1;

        for (int i = 0; i < Days ; i++)
        {
            if (MayTemperature[i] < Ltemp)
            {
                Ltemp = MayTemperature[i];
                Ldag = i;
            }
        }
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

    public void SortTemperature()
    {
        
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