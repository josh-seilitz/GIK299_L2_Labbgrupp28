namespace GIK299_L2_Labbgrupp28.UserInput;

public enum UserChoice
{
    PrintTemperature,
    Highest,
    Lowest,
    Median,
    Average,
    SortHighestFirst,
    SortLowestFirst,
    FilterHighestFirst, // requires providing an additional value of what that limit would be
    ShowDayTemperature, // i.e. give the code a day, and you'll get data for the surrounding days when applicable
    MostCommon,
    ViewListAgain,
    ExitProgram
}

// detta skapar enun objektet som används i Program.cs.