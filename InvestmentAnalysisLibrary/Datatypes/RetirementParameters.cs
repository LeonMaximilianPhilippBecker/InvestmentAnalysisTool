namespace InvestmentAnalysisLibrary.Datatypes;



public class RetirementParameters
{
    //TODO: Maybe add a field with an absolute sum for monthly expenses. Calculating takeout from the total savings and a taekout rate seems flawd
    public double RetirementSavings { get; set; }
    public double AnualTakeOut { get; set; }
    public double AnualInflation { get; set; }
    public bool IncludePension { get; set; }
    public double? Pension { get; set; }
    public uint LengthOfRetirement { get; set; }
    public uint? DaysToPension { get; set; }
    public SingleSimulation SimulationValues { get; set; }
}