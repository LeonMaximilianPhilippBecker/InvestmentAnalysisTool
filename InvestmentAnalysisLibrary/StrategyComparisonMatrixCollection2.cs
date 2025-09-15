using InvestmentAnalysisLibrary.Datatypes;

namespace InvestmentAnalysisLibrary;

//TODO: Come up with a "utility funvtion" that asses the personal value of more money beyond my goal
public class StrategyComparisonMatrixCollection2
{
    private Dictionary<string, Dictionary<string, Dictionary<string, double>>>
        pairWiseWinRateBteweenStrategiesAcrossMetrics = new();

    public void SetPairWiseWinRateBetweenStrategiesAcrossMetrics(
        Dictionary<string, List<SimulationResult>> resultsPerStrategy)
    {
        
    }
}