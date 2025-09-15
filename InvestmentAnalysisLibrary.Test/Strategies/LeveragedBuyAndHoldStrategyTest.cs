using InvestmentAnalysisLibrary.Datatypes;
using InvestmentAnalysisLibrary.Strategies;
using InvestmentAnalysisLibrary.Util;

namespace InvestmentAnalysisLibrary.Test.Strategies;

public class LeveragedBuyAndHoldStrategyTest
{
    private double GetDailyIncrement(double yearlyIncrement, int numTimeSteps)
    {
        return Math.Pow(yearlyIncrement, 1.0 / numTimeSteps);
    }

    private RetirementParameters getRetirementParameters()
    {
        return null;
    }

    private SingleSimulation GetSingleSimulation()
    {
        var dailyPrices = new List<double>(); 
        var dailyIncrement = GetDailyIncrement(1.1, 360);
        dailyPrices.Add(100);
        for (int i = 1; i < 3600; i++)
        {
            dailyPrices.Add(dailyPrices[i - 1] * dailyIncrement);
        }

        return new SingleSimulation(dailyPrices, dailyPrices);
    }

    private LeveragedBuyAndHoldStrategy GetLeveragedBuyAndHoldStrategy()
    {
        MathUtil util = new MathUtil();
        OptionsUtil optionsUtil = new OptionsUtil(null, util);
        return new LeveragedBuyAndHoldStrategy(GetSingleSimulation(), optionsUtil, 1)
        {
            InitialMonthlySavings = 1000,
            MonthlySavingsIncrease = 0,
            IncrementRythmInMonths = 12,
            DecrementPerIteration = 0,
            RetirementParameters = null,
            InitialInvestment = 0
        }; 
    }


    [Fact]
    public void BuyAndHoldStrategy_BehavesAsExpected()
    {
        var buyAndHoldStrategy = GetLeveragedBuyAndHoldStrategy();
        var dailyPrices = GetSingleSimulation().dailyPrices;
        buyAndHoldStrategy.PerformStrategy();
        var portfolioValues = buyAndHoldStrategy.GetMonthlyPortfolioValue();
        var delta = 3000;
        var stockCount = new List<uint>();
        stockCount.Add(0);
        var moneyValues = new List<double>();
        var money = 0.0;
        for(int i = 0; i < dailyPrices.Count; i+=30)
        {
            money += 1000;
            var last = stockCount.Last();
            stockCount.Add(last + (uint)(money / dailyPrices[i]));
            money -= (stockCount.Last() - last) * dailyPrices[i];
            moneyValues.Add(money);
        }
        for (int i = 1; i < portfolioValues.Count; i++)
        {
            Assert.InRange(stockCount[i] * dailyPrices[i * 30] + moneyValues[i], portfolioValues[i] - delta, portfolioValues[i] + delta);
        }

        var finalValue = stockCount.Last() * dailyPrices.Last() + moneyValues.Last();
        Assert.InRange(finalValue, buyAndHoldStrategy.GetFinalValue() - delta, buyAndHoldStrategy.GetFinalValue() + delta);
        Assert.True(buyAndHoldStrategy.IsGoalReached(finalValue-delta));
        Assert.True(buyAndHoldStrategy.IsGoalReachedInTime(finalValue-delta, 3600));
        var (numberOf50PercentDrops, numberOf75PercentDrops) = buyAndHoldStrategy.GetNumberOfDrops();
        Assert.Equal((uint)0, numberOf50PercentDrops);
        Assert.Equal((uint)0, numberOf75PercentDrops);
        
    }
}