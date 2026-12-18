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
} 
// Hanterar enum input för en användare genom att ta användarens input -1. Detta gör så att man kan skriva "1" för att
// nå det första i enum listan istället för att få lov att skriva 0. Man skulle kunna lägga detta inom Program.cs men 
// det skapar en hel del metoder under Main() som verkligen inte behövs.