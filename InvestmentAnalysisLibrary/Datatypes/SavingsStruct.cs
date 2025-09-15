namespace InvestmentAnalysisLibrary.Datatypes;

public class SavingsStruct
{
    public int InitialMonthlySavings { get; set; }
    public int MonthlySavingsIncrease { get; set; }
    public int IncrementRythmInMonths { get; set; }
    public int DecrementPerIteration { get; set; }
    public int InitialInvestment { get; set; }

    public SavingsStruct(int initialMonthlySavings, int monthlySavingsIncrease, int incrementRythmInMonths, int decrementPerIteration, int initialInvestment)
    {
        InitialMonthlySavings = initialMonthlySavings;
        MonthlySavingsIncrease = monthlySavingsIncrease;
        IncrementRythmInMonths = incrementRythmInMonths;
        DecrementPerIteration = decrementPerIteration;
        InitialInvestment = initialInvestment;
    }

    public SavingsStruct GetFractionalSavingsStruct(double fraction)
    {
        return new SavingsStruct((int)(InitialMonthlySavings * fraction), (int)(MonthlySavingsIncrease * fraction), IncrementRythmInMonths, (int)(DecrementPerIteration * fraction), (int)(InitialInvestment * fraction));
    }
}