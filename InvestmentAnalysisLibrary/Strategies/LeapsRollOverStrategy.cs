using InvestmentAnalysisLibrary.Datatypes;
using InvestmentAnalysisLibrary.Datatypes.InvestmentVehicles;
using OptionGroup = InvestmentAnalysisLibrary.Datatypes.InvestmentVehicles.OptionGroup;

namespace InvestmentAnalysisLibrary.Strategies;

public class LeapsRollOverStrategy : Strategy
{
    public uint Delta { private get; set; }
    public uint DTE { private get; set; } = 540;
    
    public 
        LeapsRollOverStrategy(SingleSimulation simulationValues, OptionsUtil optionsUtil, uint delta, uint dte)
    {
        _simulationValues = simulationValues;
        _optionsUtil = optionsUtil;
        Delta = delta;
        DTE = dte; 
    }
    
    protected override void PerformCoreStrategyLogic(int i, ref double currentMoney,
        InvestmentVehicleCollection investmentVehicleCollection)
    {
        PerformCoreStrategyLogic(i, ref currentMoney, (LeapsCollection) investmentVehicleCollection);
    }

    protected override void PerformCoreSellingLogic(int i, ref double currentMoney, double deficit,
        InvestmentVehicleCollection investmentVehicleCollection, SingleSimulation simulationValues)
    {
        PerformCoreSellingLogic(i, ref currentMoney, deficit, (LeapsCollection) investmentVehicleCollection, simulationValues);
    }
    
    private void PerformCoreSellingLogic(int i, ref double currentMoney, double deficit,
        LeapsCollection leapsCollection, SingleSimulation simulationValues)
    {
        var orderedLeaps = leapsCollection.Leaps.OrderBy(option => option.DaysToExpire).ToList();
        while (deficit > 0)
        {
            var optionToSell = orderedLeaps.First();
            leapsCollection.Leaps.Remove(optionToSell);
            orderedLeaps.Remove(optionToSell);
            var optionPrice = 100 * _optionsUtil.CalculateCallOptionPrice(simulationValues.dailyPrices[i], simulationValues.dailyVolatility[i], optionToSell.StrikePrice, optionToSell.DaysToExpire);
            deficit -= optionPrice;
        }
    }

    protected override InvestmentVehicleCollection getInvestmentVehicleCollection()
    {
        return new LeapsCollection();
    }

    protected override InvestmentVehicleCollection getInvestmentVehicleCollection(double savings, SingleSimulation simulationValues)
    {
        var (currentLeapsPrice, strikePrice) = _optionsUtil.CalculateCallOptionPriceGivenDelta(simulationValues.dailyPrices[0], simulationValues.dailyVolatility[0], 1.5, Delta);
        var numberOfLeapsToBuy = (int) Math.Floor(savings / 100 * currentLeapsPrice);
        //return new LeapsCollection {Leaps = Enumerable.Repeat(new Option(strikePrice, 540), numberOfLeapsToBuy).ToList()};
        return new LeapsCollection {Leaps = Enumerable.Range(0, numberOfLeapsToBuy).Select(_ => new Option(strikePrice, 540)).ToList()};
    }

    private void PerformCoreStrategyLogic(int i, ref double currentMoney, LeapsCollection leapsCollection)
    {
        currentMoney += InitialMonthlySavings;
        leapsCollection.Leaps.ForEach(option => option.DaysToExpire-=30);
        var leapsToRollOver = leapsCollection.Leaps.Where(option => option.DaysToExpire <= 180).ToList();
        leapsCollection.Leaps.RemoveAll(option => option.DaysToExpire <= 180);
        var pastLeapsPrice = leapsToRollOver.Count == 0 ? 0 :  100 * _optionsUtil.CalculateCallOptionPrice(_simulationValues.dailyPrices[i], _simulationValues.dailyVolatility[i], leapsToRollOver[0].StrikePrice, (double)leapsToRollOver[0].DaysToExpire/360);
        currentMoney += pastLeapsPrice * leapsToRollOver.Count;
        //TODO: Verify, that a time to maturity of 1.5 years corresponds to 540 days
        var (currentLeapsPrice, strikePrice) = _optionsUtil.CalculateCallOptionPriceGivenDelta(_simulationValues.dailyPrices[i], _simulationValues.dailyVolatility[i], 1.5, Delta);
        currentLeapsPrice *= 100;
        var numberOfLeapsToBuy = (int) (currentMoney / currentLeapsPrice);
        currentMoney -= numberOfLeapsToBuy * currentLeapsPrice;
        //TODO FIX THIS instantiation shit of identical objects in the other classes
        leapsCollection.Leaps.AddRange(
            Enumerable.Range(0, numberOfLeapsToBuy)
                .Select(_ => new Option(strikePrice, 540)));
    }
    
    public override string ToString()
    {
        return "LeapsRollOverStrategy" + Delta + "_" + DTE;
    }
}