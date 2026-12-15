using GIK299_L2_Labbgrupp28.UserInput;

namespace GIK299_L2_Labbgrupp28.UserInput;

public static class Input
{
    public static void HandleFilterTemperature(Temperature tempObj)
    {
        while (true)
        {
            bool isValid = int.TryParse(Console.ReadLine(), out int cutoffValue);
            if (!isValid)
            {
                Console.WriteLine("Try again!");
                continue;
            }
            tempObj.FilterTemperature(cutoffValue);

        }
    }

    public static void HandleDayTemperature()
    {
        
    }

    public static UserChoice HandleUserInput(string? input)
    {
        UserChoice.TryParse(input, out UserChoice chosenEnumValue);
        chosenEnumValue -= 1; // for some reason +1 made it work in reverse??
        return chosenEnumValue;
    }
}