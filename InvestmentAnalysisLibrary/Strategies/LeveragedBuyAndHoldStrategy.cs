using InvestmentAnalysisLibrary.Datatypes;
using InvestmentAnalysisLibrary.Datatypes.InvestmentVehicles;

namespace InvestmentAnalysisLibrary.Strategies;

public class LeveragedBuyAndHoldStrategy : Strategy
{
    private short _leverage;
    public LeveragedBuyAndHoldStrategy(SingleSimulation simulationValues, OptionsUtil optionsUtil, short leverage)
    {
        _simulationValues = new SingleSimulation(optionsUtil.SimulateLeveragedEtf(simulationValues.dailyPrices, leverage), simulationValues.dailyVolatility);
        _optionsUtil = optionsUtil;
        _leverage = leverage;
    }
    
    protected override void PerformCoreStrategyLogic(int i, ref double currentMoney,
        InvestmentVehicleCollection investmentVehicleCollection)
    {
        PerformCoreStrategyLogic(i, ref currentMoney, (StockCollection) investmentVehicleCollection);
    }

    private void PerformCoreStrategyLogic(int i, ref double currentMoney, StockCollection stockCollection)
    {
        currentMoney += InitialMonthlySavings;
        var numberOfSharesToBuy = (int) (currentMoney / _simulationValues.dailyPrices[i]);
        currentMoney -= numberOfSharesToBuy * _simulationValues.dailyPrices[i];
        stockCollection.NumberOfShares += numberOfSharesToBuy;
    }

    protected override void PerformCoreSellingLogic(int i, ref double currentMoney, double deficit,
        InvestmentVehicleCollection investmentVehicleCollection, SingleSimulation simulationValues)
    {
        var numberOfSharesToSell = (int) Math.Ceiling(deficit / simulationValues.dailyPrices[i]);
        currentMoney += numberOfSharesToSell * simulationValues.dailyPrices[i];
        ((StockCollection) investmentVehicleCollection).NumberOfShares -= numberOfSharesToSell;
    }

    protected override InvestmentVehicleCollection getInvestmentVehicleCollection()
    {
        return new StockCollection();
    }

    protected override InvestmentVehicleCollection getInvestmentVehicleCollection(double savings, SingleSimulation simulationValues)
    {
       var numberOfSharesToBuy = (int) (savings / simulationValues.dailyPrices[0]);
       return new StockCollection {NumberOfShares = numberOfSharesToBuy};
    }
    
    public override string ToString()
    {
        return "LeveragedBuyAndHoldStrategy" + _leverage;
    }
}