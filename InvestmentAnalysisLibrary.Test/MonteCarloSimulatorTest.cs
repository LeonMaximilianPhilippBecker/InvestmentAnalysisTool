using InvestmentAnalysisLibrary.Datatypes;

namespace InvestmentAnalysisLibrary.Test;

public class MonteCarloSimulatorTest
{
    private MonteCarloSimulator GetMonteCarloSimualtor()
    {
        var savingsStructure = new SavingsStruct(1000, 0, 12, 0, 0);
        var retirementParameters = new RetirementParameters()
        {
            RetirementSavings = 1000000,
            AnualTakeOut = 0.03,
            AnualInflation = 0.01,
            Pension = 0,
            LengthOfRetirement = 18000,
            DaysToPension = 0,
            SimulationValues = new SingleSimulation(new List<double>(), new List<double>())
        };

        var simulator = new MonteCarloSimulator()
        {
            TestForLongTermGrowth = true,
            TestForTimeToReachGoal = true,
            TestForRetirement = false,
            TestForDips = true,
            NumeberOfIterations = 1000,
            SavingsStruct = savingsStructure,
            LonTermGoal = 10000000,
            TimeToReachGoal = 1800
        };
        simulator.FractionalAllocationPerIndex["SPY"] = 1.0;
        return simulator;
    }
    
    [Fact]
    public void TestMonteCarloSimulator()
    {
        //TODO SOMETHING IS WRONG WITH MEAN REVERSION
        var monteCarloSimulator = GetMonteCarloSimualtor();
        monteCarloSimulator.RunSimulation();
        var stats = monteCarloSimulator.EvaluateResults();
        ;
    }
}