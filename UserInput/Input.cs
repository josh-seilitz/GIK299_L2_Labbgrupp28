using GIK299_L2_Labbgrupp28.UserInput;

namespace GIK299_L2_Labbgrupp28.UserInput;

public static class Input
{
    public static UserChoice HandleUserInput(string? input)
    {
        UserChoice.TryParse(input, out UserChoice chosenEnumValue);
        chosenEnumValue -= 1; // for some reason +1 made it work in reverse??
        return chosenEnumValue;
    }
} // this function exists to avoid adding more stuff to Program.cs that isn't necessary.