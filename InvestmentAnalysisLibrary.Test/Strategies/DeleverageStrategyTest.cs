using InvestmentAnalysisLibrary.Datatypes;
using InvestmentAnalysisLibrary.Strategies;
using InvestmentAnalysisLibrary.Util;
using Moq;

namespace InvestmentAnalysisLibrary.Test.Strategies;

public class DeleverageStrategyTest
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

    private SingleSimulation GetSingleSimulation(bool staysFlat, double mu)
    {
        var dailyPrices = new List<double>();
        var dailyVolatility = new List<double>();
        if (staysFlat)
        {
            for (int i = 0; i < 1800; i++)
            {
                dailyPrices.Add(100);
                dailyVolatility.Add(0.1);
            }
            return new SingleSimulation(dailyPrices, dailyVolatility);
        }
        
        var dailyIncrement = GetDailyIncrement(1+mu, 360);
        dailyPrices.Add(100);
        for (int i = 1; i < 1800; i++)
        {
            dailyPrices.Add(dailyPrices[i - 1] * dailyIncrement);
        }
        for (int i = 0; i < 1800; i++)
        {
            dailyVolatility.Add(0.1);
        }

        return new SingleSimulation(dailyPrices, dailyVolatility);
    }
    
    private DeleverageStrategy GetDeleverageStrategy(bool staysFlat, double mu)
    {
        var simulationValues = GetSingleSimulation(staysFlat, mu);
        var optionsUtil = new OptionsUtil(getMockParameters(), new MathUtil());
        var parameters = getMockParameters();
        return new DeleverageStrategy(simulationValues, optionsUtil, 5, 1, 200000)
        {
            InitialMonthlySavings = 1000,
            MonthlySavingsIncrease = 0,
            IncrementRythmInMonths = 12,
            DecrementPerIteration = 0,
            InitialInvestment = 0,
            RetirementParameters = null,
        };
    }
    
    [Theory]
    [InlineData(true, 0)]
    [InlineData(false, 0.1)]
    [InlineData(false, 0.2)]
    [InlineData(false, 0.3)]
    [InlineData(false, 0.4)]
    [InlineData(false, 0.5)]
    [InlineData(false, 0.6)]
    public void DeleverageStrategy_BehavesAsExpected(bool staysFlat, double mu)
    {
        var strategy = GetDeleverageStrategy(staysFlat, mu);
        strategy.PerformStrategy();
        var portfolioValues = strategy.GetMonthlyPortfolioValue();
        ;
    }
}