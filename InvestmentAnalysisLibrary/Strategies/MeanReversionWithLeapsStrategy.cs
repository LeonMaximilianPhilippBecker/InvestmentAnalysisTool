using InvestmentAnalysisLibrary.Datatypes;
using InvestmentAnalysisLibrary.Datatypes.InvestmentVehicles;

namespace InvestmentAnalysisLibrary.Strategies;

public class MeanReversionWithLeapsStrategy : Strategy
{
    public uint Delta { private get; set; }
    public List<double> RelativeLeapsExposures { private get; set; }
    public int ExposurePointer { private get; set; }
    
    public MeanReversionWithLeapsStrategy(SingleSimulation simulationValues, OptionsUtil optionsUtil, uint delta, List<double> relativeLeapsExposures)
    {
        _simulationValues = simulationValues;
        _optionsUtil = optionsUtil;
        Delta = delta;
        RelativeLeapsExposures = relativeLeapsExposures;
        ExposurePointer = 0;
    }
    
    protected override void PerformCoreStrategyLogic(int i, ref double currentMoney,
        InvestmentVehicleCollection investmentVehicleCollection)
    {
        PerformCoreStrategyLogic(i, ref currentMoney, (LeapsCollection) investmentVehicleCollection);
    }
    
    private void PerformCoreStrategyLogic(int i, ref double currentMoney, LeapsCollection leapsCollection)
    {
        if (i % 360 == 0 && i != 0)
        {
            if (_simulationValues.dailyPrices[i] - _simulationValues.dailyPrices[i - 360] < 0)
            {
                ExposurePointer = Math.Min(ExposurePointer + 1, RelativeLeapsExposures.Count - 1);
            }
            else
            {
                ExposurePointer = Math.Max(ExposurePointer - 1, 0);
            }
        }
        currentMoney += InitialMonthlySavings;
        var leapsToRollOver = leapsCollection.Leaps.Where(option => option.DaysToExpire <= 180).ToList();
        leapsCollection.Leaps.RemoveAll(option => option.DaysToExpire <= 180);
        var pastLeapsPrice = leapsToRollOver.Count == 0 ? 0 : 100 * _optionsUtil.CalculateCallOptionPrice(_simulationValues.dailyPrices[i], _simulationValues.dailyVolatility[i], leapsToRollOver[0].StrikePrice, (double)leapsToRollOver[0].DaysToExpire/360);
        currentMoney += pastLeapsPrice * leapsToRollOver.Count;
        var (currentLeapsPrice, strikePrice) = _optionsUtil.CalculateCallOptionPriceGivenDelta(_simulationValues.dailyPrices[i], _simulationValues.dailyVolatility[i], 1.5, Delta);
        currentLeapsPrice *= 100;
        var currentTotalLeapsValue = leapsCollection.GetTotalValue(_simulationValues, _optionsUtil, i);
        while (currentTotalLeapsValue < RelativeLeapsExposures[ExposurePointer] * (currentMoney + currentTotalLeapsValue))
        {
            if (currentMoney < currentLeapsPrice)
            {
                break;
            }
            leapsCollection.AddLeaps(new Option(strikePrice, 540));
            currentMoney -= currentLeapsPrice;
            currentTotalLeapsValue += currentLeapsPrice;
        }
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
            var optionPrice = 100 * _optionsUtil.CalculateCallOptionPrice(simulationValues.dailyPrices[i], simulationValues.dailyVolatility[i], optionToSell.StrikePrice, (double)optionToSell.DaysToExpire/360);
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
}