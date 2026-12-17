using GIK299_L2_Labbgrupp28.UserInput;

namespace GIK299_L2_Labbgrupp28.UserInput;

public static class Input
{
    public static void HandleFilterTemperature(Temperature tempObj)
    {
        Console.WriteLine("Vad för tröskel vill du använda?");
        int cutoffValue = ValidateUserInput();
        tempObj.FilterTemperature(cutoffValue);
    }

    public static UserChoice HandleUserInput(string? input)
    {
        UserChoice.TryParse(input, out UserChoice chosenEnumValue);
        chosenEnumValue -= 1; // for some reason +1 made it work in reverse??
        return chosenEnumValue;
    }

    public static int ValidateUserInput()
    {
        while (true)
        {
            bool isValid = int.TryParse(Console.ReadLine(), out int validatedValue);
            if (!isValid)
            {
                Console.WriteLine("Försök igen!");
                continue;
            }

            return validatedValue;
        }
    }
}