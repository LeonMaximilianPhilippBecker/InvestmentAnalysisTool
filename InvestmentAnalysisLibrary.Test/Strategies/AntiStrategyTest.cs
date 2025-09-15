using InvestmentAnalysisLibrary.Datatypes;
using InvestmentAnalysisLibrary.Strategies;
using InvestmentAnalysisLibrary.Util;
using Xunit;
using Moq;

namespace InvestmentAnalysisLibrary.Test.Strategies;

public class AntiStrategyTest
{
    private SingleSimulation GetSingleSimulation()
    {
        // instantiate an arbitrary list<double> with 252 elements
        var dailyPrices = new List<double>();
        for (int i = 0; i < 3600; i++)
        {
            dailyPrices.Add(i);
        }

        var sim = new SingleSimulation(dailyPrices, dailyPrices);
        return sim;
    }

    private RetirementParameters GetRetirementParameters(bool success)
    {
        if (success)
        {
            return new RetirementParameters()
            {
                RetirementSavings = 228000,
                AnualTakeOut = 1200,
                AnualInflation = 0.01,
                Pension = 500,
                LengthOfRetirement = 18000,
                DaysToPension = 7200,
                SimulationValues = GetSingleSimulation()
            };
        }
        return new RetirementParameters()
        {
            RetirementSavings = 228000,
            AnualTakeOut = 12000,
            AnualInflation = 0,
            Pension = 500,
            LengthOfRetirement = 18000,
            DaysToPension = 7200,
            SimulationValues = GetSingleSimulation()
        };
    }
    
    private AntiStrategy GetAntiStrategy()
    {
        MathUtil util = new MathUtil();
        OptionsUtil optionsUtil = new OptionsUtil(null, util);
        return new AntiStrategy(GetSingleSimulation(), optionsUtil)
        {
            InitialMonthlySavings = 1000,
            MonthlySavingsIncrease = 1000,
            IncrementRythmInMonths = 12,
            DecrementPerIteration = 1000,
            RetirementParameters = null,
            InitialInvestment = 0
        };
    }
    
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void AntiStrategy_BehavesAsExpectedBeforeRetirement(bool success)
    {
        var antiStrategy = GetAntiStrategy();
        var retirementParameters = GetRetirementParameters(success);
        antiStrategy.PerformStrategy();
        var portfolioValues = antiStrategy.GetMonthlyPortfolioValue();
        for (int i = 1; i<portfolioValues.Count; i++)
        {
            Assert.True(portfolioValues[i] == portfolioValues[i-1] + 1000 || portfolioValues[i] == portfolioValues[i-1] + 2000);
        }
        
        var finalPortfolioValue = (12 * 1000) +  (9 * 12 * 2000);
        Assert.Equal(finalPortfolioValue, antiStrategy.GetFinalValue());
        var goal = 100000;
        var timeToReachGoal = (12 + 44) * 30;
        Assert.Equal((uint)timeToReachGoal, antiStrategy.GetTimeToReachGoal(goal));
        Assert.True(antiStrategy.IsGoalReached(goal));
        Assert.True(antiStrategy.IsGoalReachedInTime(goal, 60*30));
        var (numberOf50PercentDrops, numberOf75PercentDrops) = antiStrategy.GetNumberOfDrops();
        Assert.Equal((uint)0, numberOf50PercentDrops);
        Assert.Equal((uint)0, numberOf75PercentDrops);
        
        antiStrategy.PerformStrategyInRetirement(retirementParameters);
        var retirementSavings = antiStrategy.GetMonthlyRetirementSavings();
        if (!success)
        {
            for (int i = 1; i<retirementSavings.Count; i++)
            {
                Assert.True(retirementSavings[i] == retirementSavings[i-1] - 1000 || retirementSavings[i] == retirementSavings[i-1] - 500);
            }
            Assert.False(antiStrategy.HasRetirementSucceded(retirementParameters));
            Assert.Equal(0, antiStrategy.GetChangeInRetitrementPortfolioValue(retirementParameters));
        }

        if (success)
        {
            var totalInflation = 1.0;
            var totalCost = 0.0;
            for (int i = 1; i<retirementSavings.Count; i+=12)
            {
                if (i > 1)
                {
                    totalInflation *= (retirementParameters.AnualInflation + 1);
                }
                for (int j = 0; j<12; j++)
                {
                    totalCost += totalInflation * 1000;
                    if ((i+j) * 30 > retirementParameters.DaysToPension + 30)
                    {
                        totalCost -= 500;
                        if ((i + j) < retirementSavings.Count)
                        { 
                            Assert.InRange(retirementSavings[i+j],  retirementSavings[i+j-1] - 100*totalInflation + 500 -5, retirementSavings[i+j-1] - 100*totalInflation + 500 + 5);
                        }
                    }
                    
                }
            }
            Assert.True(antiStrategy.HasRetirementSucceded(retirementParameters));
            var expectedChange = (228000 - totalCost) / 228000;
            //Assert.Equal(expectedChange, antiStrategy.GetChangeInRetitrementPortfolioValue(retirementParameters));
        }
    }
}