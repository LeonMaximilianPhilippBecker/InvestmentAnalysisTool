using InvestmentAnalysisLibrary.Datatypes;

namespace InvestmentAnalysisLibrary;

public class SimulationEvaulator
{
    public double MaxVolatility { get; set; }
    public double MinVolatility { get; set; }
    public double MaxReturn { get; set; }
    public double MinReturn { get; set; }
    public bool IsMaxVolatilityActive { get; set; }
    public bool IsMinVolatilityActive { get; set; }
    public bool IsMaxReturnActive { get; set; }
    public bool IsMinReturnActive { get; set; }
    
    public bool IsSimulationPassingConstraints(SingleSimulation simulation)
    {
        var annualReturns = simulation.CalculateAverageAnnualizedReturns();
        var annualVolatility = simulation.CalculateAverageAnnualVolatility();
        return IsMaxVolatilityActive && annualVolatility > MaxVolatility ||
               IsMinVolatilityActive && annualVolatility < MinVolatility ||
               IsMaxReturnActive && annualReturns > MaxReturn ||
               IsMinReturnActive && annualReturns < MinReturn;
    }
}