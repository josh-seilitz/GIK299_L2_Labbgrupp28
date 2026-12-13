namespace GIK299_L2_Labbgrupp28;

public class Temperature
{
    private int[] _mayTemperature { get; set; }
    public readonly int Days = 31;
    private readonly int _minValue = 10;
    private readonly int _maxValue = 25;

    public Temperature()
    {
        _mayTemperature = GenerateTemperatureData();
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

    public override string ToString()
    {
        return String.Join(", ", _mayTemperature);
    }
}