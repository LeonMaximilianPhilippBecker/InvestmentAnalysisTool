using InvestmentAnalysisLibrary.Datatypes;
using InvestmentAnalysisLibrary.Datatypes.InvestmentVehicles;

namespace InvestmentAnalysisLibrary.Strategies;

public class PoorMansCoveredCallStrategy : Strategy
{
    public uint Delta { private get; set; }
    public uint DTE { private get; set; }
    public uint CallsSold { private get; set; } = 0;
    public uint CallsExpiredITM { private get; set; } = 0;
    public uint LeapsBought { private get; set; } = 0;
    
    public PoorMansCoveredCallStrategy(SingleSimulation simulationValues, OptionsUtil optionsUtil , uint delta, uint dte)
    {
        _simulationValues = simulationValues;
        _optionsUtil = optionsUtil;
        Delta = delta;
        DTE = dte;
    }
    
    protected override void PerformCoreStrategyLogic(int i, ref double currentMoney,
        InvestmentVehicleCollection investmentVehicleCollection)
    {
        PerformCoreStrategyLogic(i, ref currentMoney, (PoorMansCoveredCallsCollection) investmentVehicleCollection);
    }

    private void PerformCoreStrategyLogic(int i, ref double currentMoney, PoorMansCoveredCallsCollection coveredCallCollection)
    {
        //we 1. increase our savings, 2. sell our leaps, 3 pay for short term calls at expriy 4. sell leaps if needed 5. buy leaps
        currentMoney += InitialMonthlySavings;
        coveredCallCollection.Leaps.ForEach(option => option.DaysToExpire-=30);
        var leapsToRollOver = coveredCallCollection.Leaps.Where(option => option.DaysToExpire <= 180).ToList();
        coveredCallCollection.Leaps.RemoveAll(option => option.DaysToExpire <= 180);
        var pastLeapsPrice = leapsToRollOver.Count == 0 ? 0 : 100 * _optionsUtil.CalculateCallOptionPrice(_simulationValues.dailyPrices[i], _simulationValues.dailyVolatility[i], leapsToRollOver[0].StrikePrice, (double)leapsToRollOver[0].DaysToExpire/360);
        currentMoney += pastLeapsPrice * leapsToRollOver.Count;
        coveredCallCollection.ShortTermCalls.ForEach(option => option.DaysToExpire-=30);
        var callsAtExpiry = coveredCallCollection.ShortTermCalls.Where(option => option.DaysToExpire == 0 && option.StrikePrice <= _simulationValues.dailyPrices[i]).ToList();
        coveredCallCollection.ShortTermCalls.RemoveAll(option => option.DaysToExpire <= 0);
        var rollOverCosts = callsAtExpiry.Count == 0 ? 0 : 100 * callsAtExpiry.Count * _optionsUtil.CalculateCallOptionPrice(_simulationValues.dailyPrices[i], _simulationValues.dailyVolatility[i], callsAtExpiry[0].StrikePrice, (double)0.5/360);
        if (callsAtExpiry.Count > 0)
        {
            if (callsAtExpiry[0].StrikePrice <= _simulationValues.dailyPrices[i])
            {
                CallsExpiredITM += (uint) callsAtExpiry.Count;
            }
        }
        if (currentMoney < rollOverCosts)
        {
            PrematurelySellLeaps(i, ref currentMoney, coveredCallCollection, ref rollOverCosts);
        }
        currentMoney -= rollOverCosts;
        var numberOfCallsToSell = coveredCallCollection.Leaps.Count - coveredCallCollection.ShortTermCalls.Count;
        CallsSold += (uint) numberOfCallsToSell;
        if (numberOfCallsToSell > 0)
        {
            var (premiumPerOption, callStrikePrice) = _optionsUtil.CalculateCallOptionPriceGivenDelta(_simulationValues.dailyPrices[i], _simulationValues.dailyVolatility[i], 0.0833, 0.35);
            var totalPremium = 100 * numberOfCallsToSell * premiumPerOption;
            currentMoney += totalPremium;
            for (var j = 0; j < numberOfCallsToSell; j++)
            {
                coveredCallCollection.ShortTermCalls.Add(new Option(callStrikePrice, 30));
            }
        }
        
        var (currentLeapsPrice, strikePrice) = _optionsUtil.CalculateCallOptionPriceGivenDelta(_simulationValues.dailyPrices[i], _simulationValues.dailyVolatility[i], 1.5, Delta);
        currentLeapsPrice *= 100;
        var numberOfLeapsToBuy = (int) (currentMoney / currentLeapsPrice);
        LeapsBought += (uint) numberOfLeapsToBuy;
        currentMoney -= numberOfLeapsToBuy * currentLeapsPrice;
        //coveredCallCollection.Leaps.AddRange(Enumerable.Repeat(new Option(strikePrice, 540), numberOfLeapsToBuy));
        coveredCallCollection.Leaps.AddRange(Enumerable.Range(0, numberOfLeapsToBuy).Select(_ => new Option(strikePrice, DTE)));
    }

    //TODO Somehow add an extra field, that tracks how many leaps needed to be prematurely sold
    /* private void PrematurelySellLeaps(int i, ref double currentMoney, PoorMansCoveredCallsCollection coveredCallCollection, ref double rollOverCosts)
    {
        var groupedLeaps = coveredCallCollection.GroupLeaps(_simulationValues, _optionsUtil, i);
        //TODO account for infinite loop
        while (currentMoney < rollOverCosts)
        {
            if (groupedLeaps.Count == 0)
            {
                throw new DebtException(); 
            }
            var difference = rollOverCosts - currentMoney;
            // find the optionsgroup whose value is closest to the difference
            var closestOptionGroup = groupedLeaps.Aggregate((x, y) => Math.Abs(x.TotalPrice - difference) < Math.Abs(y.TotalPrice - difference) ? x : y);
            if (closestOptionGroup.TotalPrice < difference)
            {
                currentMoney += closestOptionGroup.TotalPrice;
                groupedLeaps.Remove(closestOptionGroup);
                coveredCallCollection.Leaps.RemoveAll(option => option.DaysToExpire == closestOptionGroup.DaysToExpire && option.StrikePrice == closestOptionGroup.StrikePrice);
            }
            else
            {
                var optionsNeeded = (int) Math.Ceiling(difference / closestOptionGroup.CurrentPrice);
                currentMoney += optionsNeeded * closestOptionGroup.CurrentPrice;
                for (var j = 0; j < optionsNeeded; j++)
                {
                    coveredCallCollection.Leaps.Remove(coveredCallCollection.Leaps.First(option => option.DaysToExpire == closestOptionGroup.DaysToExpire && option.StrikePrice == closestOptionGroup.StrikePrice));
                }
                    
            }
        }
    } */
    
    private void PrematurelySellLeaps(int i, ref double currentMoney, PoorMansCoveredCallsCollection coveredCallCollection, ref double rollOverCosts)
    {
        var orderedLeaps = coveredCallCollection.Leaps.OrderBy(option => option.DaysToExpire).ToList();
        while (currentMoney < rollOverCosts)
        {
            if (orderedLeaps.Count == 0)
            {
                throw new DebtException();
            }
            var optionToSell = orderedLeaps.First();
            coveredCallCollection.Leaps.Remove(optionToSell);
            orderedLeaps.Remove(optionToSell);
            var optionPrice = 100 * _optionsUtil.CalculateCallOptionPrice(_simulationValues.dailyPrices[i], _simulationValues.dailyVolatility[i], optionToSell.StrikePrice, optionToSell.DaysToExpire);
            currentMoney += optionPrice;
        }
    }

    protected override void PerformCoreSellingLogic(int i, ref double currentMoney, double deficit,
        InvestmentVehicleCollection investmentVehicleCollection, SingleSimulation simulationValues)
    {
        throw new NotImplementedException();
    }
    
    private void PerformCoreSellingLogic(int i, ref double currentMoney, double deficit,
        PoorMansCoveredCallsCollection coveredCallCollection, SingleSimulation simulationValues)
    {
        var orderedLeaps = coveredCallCollection.Leaps.OrderBy(option => option.DaysToExpire).ToList();
        while (deficit > 0)
        {
            var optionToSell = orderedLeaps.First();
            coveredCallCollection.Leaps.Remove(optionToSell);
            orderedLeaps.Remove(optionToSell);
            var optionPrice = 100 * _optionsUtil.CalculateCallOptionPrice(simulationValues.dailyPrices[i], simulationValues.dailyVolatility[i], optionToSell.StrikePrice, optionToSell.DaysToExpire);
            deficit -= optionPrice;
        }
    }

    protected override InvestmentVehicleCollection getInvestmentVehicleCollection()
    {
        return new PoorMansCoveredCallsCollection();
    }

    protected override InvestmentVehicleCollection getInvestmentVehicleCollection(double savings,
        SingleSimulation simulationValues)
    {
        var (currentLeapsPrice, strikePrice) = _optionsUtil.CalculateCallOptionPriceGivenDelta(simulationValues.dailyPrices[0], simulationValues.dailyVolatility[0], 1.5, Delta);
        var (shortTermCallPrice, shortTermCallStrikePrice) = _optionsUtil.CalculateCallOptionPriceGivenDelta(simulationValues.dailyPrices[0], simulationValues.dailyVolatility[0], 0.0833, 0.35);
        var numberOfLeapsToBuy = (int) Math.Floor(savings / 100 * currentLeapsPrice);
        
        return new PoorMansCoveredCallsCollection
        {
            //Leaps = Enumerable.Repeat(new Option(strikePrice, 540), numberOfLeapsToBuy).ToList(),
            //ShortTermCalls = Enumerable.Repeat(new Option(shortTermCallStrikePrice, 30), numberOfLeapsToBuy).ToList()
            Leaps = Enumerable.Range(0, numberOfLeapsToBuy).Select(_ => new Option(strikePrice, DTE)).ToList(),
            ShortTermCalls = Enumerable.Range(0, numberOfLeapsToBuy).Select(_ => new Option(shortTermCallStrikePrice, 30)).ToList()
        };
    }
    
    public override string ToString()
    {
        return "PoorMansCoveredCallStrategy"+Delta + "_" + DTE;
    }
}



