using InvestmentAnalysisLibrary.Datatypes;
using InvestmentAnalysisLibrary.Datatypes.InvestmentVehicles;

namespace InvestmentAnalysisLibrary.Strategies;

public class CoveredCallStrategy : Strategy
{
    
    public uint Delta { get; set; }
    public uint DTE { get; set; } = 30;
    private short _leverage;
    
    public CoveredCallStrategy(SingleSimulation simulationValues, OptionsUtil optionsUtil, uint delta, uint dte, short leverage)
    {
        _simulationValues = new SingleSimulation(optionsUtil.SimulateLeveragedEtf(simulationValues.dailyPrices, leverage), simulationValues.dailyVolatility);
        _optionsUtil = optionsUtil;
        Delta = delta;
        DTE = dte; 
        _leverage = leverage;
    }
    
    protected override void PerformCoreStrategyLogic(int i, ref double currentMoney,
        InvestmentVehicleCollection investmentVehicleCollection)
    {
        PerformCoreStrategyLogic(i, ref currentMoney, (CoveredCallsCollection) investmentVehicleCollection);
    }

    private void PerformCoreStrategyLogic(int i, ref double currentMoney,
        CoveredCallsCollection coveredCallsCollection)
    {
        currentMoney += InitialMonthlySavings;
        coveredCallsCollection.ShortTermCalls.ForEach(option => option.DaysToExpire-=30);
        var callsAtExpiry = coveredCallsCollection.ShortTermCalls.Where(option => option.DaysToExpire == 0 && option.StrikePrice <= _simulationValues.dailyPrices[i]).ToList();
        coveredCallsCollection.ShortTermCalls.RemoveAll(option => option.DaysToExpire <= 0);
        var rollOverCosts = callsAtExpiry.Count == 0 ? 0 : 100 * callsAtExpiry.Count * _optionsUtil.CalculateCallOptionPrice(_simulationValues.dailyPrices[i], _leverage * _simulationValues.dailyVolatility[i], callsAtExpiry[0].StrikePrice, (double)0.5/360);
        if (currentMoney < rollOverCosts)
        {
            var numberOfSharesToSell = 1 + ((rollOverCosts - currentMoney) / _simulationValues.dailyPrices[i]);
            if (numberOfSharesToSell > coveredCallsCollection.NumberOfShares)
            {
                throw new DebtException();
            }
            coveredCallsCollection.NumberOfShares -= (int) numberOfSharesToSell;
            currentMoney += numberOfSharesToSell * _simulationValues.dailyPrices[i];
        }
        currentMoney -= rollOverCosts;
        var numberOfCallsToSell = (coveredCallsCollection.NumberOfShares / 100) - coveredCallsCollection.ShortTermCalls.Count;
        if (numberOfCallsToSell > 0)
        {
            var (premiumPerOption, callStrikePrice) = _optionsUtil.CalculateCallOptionPriceGivenDelta(_simulationValues.dailyPrices[i], _leverage * _simulationValues.dailyVolatility[i], (double)DTE/360, Delta);
            var totalPremium = 100 * numberOfCallsToSell * premiumPerOption;
            currentMoney += totalPremium;
            for (var j = 0; j < numberOfCallsToSell; j++)
            {
                coveredCallsCollection.ShortTermCalls.Add(new Option(callStrikePrice, DTE));
            }
        }
        var nuumberOfSharesToBuy = (int) Math.Floor(currentMoney / _simulationValues.dailyPrices[i]);
        coveredCallsCollection.NumberOfShares += nuumberOfSharesToBuy;
        currentMoney -= nuumberOfSharesToBuy * _simulationValues.dailyPrices[i];
    }

    protected override void PerformCoreSellingLogic(int i, ref double currentMoney, double deficit,
        InvestmentVehicleCollection investmentVehicleCollection, SingleSimulation simulationValues)
    {
        throw new NotImplementedException();
    }

    protected override InvestmentVehicleCollection getInvestmentVehicleCollection()
    {
        return new CoveredCallsCollection();
    }

    protected override InvestmentVehicleCollection getInvestmentVehicleCollection(double savings,
        SingleSimulation simulationValues)
    {
        var numberOfSharesToBuy = (int) Math.Floor(savings / simulationValues.dailyPrices[0]);
        var (shortTermCallPrice, callStrikePrice) = _optionsUtil.CalculateCallOptionPriceGivenDelta(simulationValues.dailyPrices[0], simulationValues.dailyVolatility[0], (double)DTE/360, Delta);
        return new CoveredCallsCollection
        {
            NumberOfShares = numberOfSharesToBuy,
            ShortTermCalls = Enumerable.Range(0, numberOfSharesToBuy / 100)
                .Select(_ => new Option(callStrikePrice, DTE)).ToList()
        };
    }
    
    public override string ToString()
    {
        return "CoveredCallStrategy" + Delta + DTE + _leverage; 
    }
}