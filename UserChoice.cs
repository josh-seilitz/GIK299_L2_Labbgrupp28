namespace GIK299_L2_Labbgrupp28;

public enum UserChoice
{
    Highest,
    Lowest,
    Median,
    Average,
    SortHighestFirst,
    SortLowestFirst,
    FilterWithLimit, // requires providing an additional value of what that limit would be
    ShowDayTemperature, // i.e. give the code a day, and you'll get data for the surrounding days when applicable
    MostCommon
}