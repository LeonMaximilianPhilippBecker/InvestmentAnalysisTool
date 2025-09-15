namespace InvestmentAnalysisLibrary.Datatypes;

public class HestonParametersWithRelativeWeight
{
    public HestonParameters Parameters { get; set; }
    public double RelativeWeight { get; set; }
    
    public HestonParametersWithRelativeWeight(HestonParameters parameters, double relativeWeight)
    {
        Parameters = parameters;
        RelativeWeight = relativeWeight;
    }
}