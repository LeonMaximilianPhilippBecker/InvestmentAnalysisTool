using InvestmentAnalysisLibrary.Datatypes;
using InvestmentAnalysisLibrary.Util;

namespace InvestmentAnalysisLibrary.Test.Util;

public class StrategyFactoryTest
{
    private Dictionary<string, double> GetFractionalAllocationsPerIndex(bool isSplit)
    {
        var result =  HestonParametersFactory.GetAllIndices().Keys.ToDictionary(index => index, _ => 0.0);
        if (isSplit)
        {
            result["SPY"] = 0.5;
            result["AAPL"] = 0.5;
            return result;
        }
        result["SPY"] = 1.0;
        return result;
    }
    
    private Dictionary<string, SingleSimulation> GetSimulationValuesPerIndex()
    {
        var optionsUtil = new OptionsUtil(null, new MathUtil());
        var correlationMatrix = HestonParametersFactory.GetCorrelationMatrix();
        var indexParameters = HestonParametersFactory.GetAllIndices();
        var simulationValuesPerIndex = optionsUtil.GenerateSimulationsWithCorrelation(indexParameters, correlationMatrix);
        return simulationValuesPerIndex;
    }
    
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void TestStrategyFactory(bool isSplit)
    {
        // TODO FIX COMBINED STRATEGY
        var factory = new StrategyFactory();
        var fractionalAllocationsPerIndex = GetFractionalAllocationsPerIndex(isSplit);
        var monteCarloSimulator = new MonteCarloSimulator();
        var savingsStruct = new SavingsStruct(1000, 0, 12, 0, 0);
        var optionsUtil = new OptionsUtil(null, new MathUtil());
        var simulationValuesPerIndex = GetSimulationValuesPerIndex();
        var strategies = factory.GetAllStrategies(monteCarloSimulator, simulationValuesPerIndex,
            fractionalAllocationsPerIndex, optionsUtil, savingsStruct);
        ;
    }
}