using InvestmentAnalysisLibrary.Datatypes;
using InvestmentAnalysisLibrary.Datatypes.InvestmentVehicles;
using InvestmentAnalysisLibrary.Strategies;
using InvestmentAnalysisLibrary.Util;
using Moq;

namespace InvestmentAnalysisLibrary.Test.Strategies;

public class LeapsRollOverStrategyTest
{
    private double GetDailyIncrement(double yearlyIncrement, int numTimeSteps)
    {
        return Math.Pow(yearlyIncrement, 1.0 / numTimeSteps);
    }
    
    private RetirementParameters GetRetirementParameters()
    {
        return null;
    }
    
    private HestonParameters getMockParameters()
    {
        var mockParameters = new Mock<HestonParameters>();
        mockParameters.SetupGet(p => p.R).Returns(0.05);
        return mockParameters.Object;
    }

    private SingleSimulation GetSingleSimulation()
    {
        var dailyPrices = new List<double>(); 
        var dailyIncrement = GetDailyIncrement(1.5, 360);
        dailyPrices.Add(100);
        for (int i = 1; i < 3600; i++)
        {
            dailyPrices.Add(dailyPrices[i - 1] * dailyIncrement);
        }
        var dailyVolatility = new List<double>();
        for (int i = 0; i < 3600; i++)
        {
            dailyVolatility.Add(0.1);
        }

        return new SingleSimulation(dailyPrices, dailyVolatility);
    }
    
    private LeapsRollOverStrategy GetLeapsRollOverStrategy()
    {
        MathUtil util = new();
        OptionsUtil optionsUtil = new(getMockParameters(), util);
        return new LeapsRollOverStrategy(GetSingleSimulation(), optionsUtil, 70, 540)
        {
            InitialMonthlySavings = 1000,
            MonthlySavingsIncrease = 0,
            IncrementRythmInMonths = 12,
            DecrementPerIteration = 0,
            InitialInvestment = 0,
            RetirementParameters = null
        };
    }

    [Fact]
    public void LeapsRollOverStrategy_BehavesAsExpected()
    {
        var leapsRollOverStrategy = GetLeapsRollOverStrategy();
        var dailyPrices = GetSingleSimulation().dailyPrices;
        var dailyVolatility = GetSingleSimulation().dailyVolatility;
        leapsRollOverStrategy.PerformStrategy();
        var portfolioValues = leapsRollOverStrategy.GetMonthlyPortfolioValue();
        var delta = 20000;
        var optionsUtil = new OptionsUtil(getMockParameters(), new MathUtil());
        var dailyOptionsPrices = new List<double>();
        var dailyStrikePrices = new List<double>();
        var monthlyPotfolioValues = new List<double>();
        var dailyOptionsRollOverPrices = new List<double>();
        var money = 0.0;
        var monthlyValues = new List<double>();
        var optionsGroups = new List<OptionGroup>();
        for(int i=0; i<dailyPrices.Count; i++)
        {
            var (price, k) = optionsUtil.CalculateCallOptionPriceGivenDelta(dailyPrices[i], dailyVolatility[i], 1.5, 70);
            dailyOptionsPrices.Add(price);
            dailyStrikePrices.Add(k);
        }
        for(int i = 0; i<dailyPrices.Count; i+=30)
        {
           optionsGroups.ForEach(o => o.DaysToExpire-=30);
           var incVal = optionsGroups.Sum(o => o.DaysToExpire > 180 ? 0 : o.Count * optionsUtil.CalculateCallOptionPrice(dailyPrices[i], dailyVolatility[i], o.StrikePrice, (double)o.DaysToExpire/360));
           optionsGroups.RemoveAll(o => o.DaysToExpire <= 180);
           money += 1000;
           money += incVal;
           uint numOptions = (uint)(money / dailyOptionsPrices[i]);
           money -= numOptions * dailyOptionsPrices[i];
           var optionGroup = new OptionGroup( 540, numOptions, dailyStrikePrices[i], dailyOptionsPrices[i] );
           optionsGroups.Add(optionGroup);
           var portfolioValue = money + optionsGroups.Sum(o => o.Count * optionsUtil.CalculateCallOptionPrice(dailyPrices[i], dailyVolatility[i], o.StrikePrice, (double)o.DaysToExpire/360));
           monthlyPotfolioValues.Add(portfolioValue);
        }
        
        for(int i = 0; i<portfolioValues.Count; i++)
        {
            Assert.InRange(portfolioValues[i], monthlyPotfolioValues[i]-delta, monthlyPotfolioValues[i]+delta);
        }
        var (numberOf50PercentDrops, numberOf75PercentDrops) = leapsRollOverStrategy.GetNumberOfDrops();
        Assert.Equal((uint)0, numberOf50PercentDrops);
        Assert.Equal((uint)0, numberOf75PercentDrops);
    }
}