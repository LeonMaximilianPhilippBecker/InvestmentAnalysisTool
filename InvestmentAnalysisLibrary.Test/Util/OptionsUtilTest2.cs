using System;
using System.Collections.Generic;
using System.Linq;
using InvestmentAnalysisLibrary;
using InvestmentAnalysisLibrary.Datatypes;
using InvestmentAnalysisLibrary.Util;
using Xunit;

public class OptionsUtilTests
{
    [Theory]
    [InlineData(2, 720)]
    [InlineData(3, 1080)]
    [InlineData(4, 1440)]
    [InlineData(5, 1800)]
    [InlineData(6, 2160)]
    [InlineData(7, 2520)]
    [InlineData(8, 2880)]
    [InlineData(9, 3240)]
    [InlineData(10, 3600)]
    public void HestonSingleSimulation_AnnualizedVolatilityWithinExpectedRange(double t, int n)
    {
        // Arrange
        var parameters = new HestonParameters
        {
            S0 = 100,
            V0 = 0.04,
            T = t,
            N = n, // Daily steps in a year
            Kappa = 2,
            Theta = 0.04,
            Sigma = 0.2,
            Rho = -0.7,
            Mu = 0.05,
            Epsilon = 0.0001
        };

        var util = new MathUtil();
        var optionsUtil = new OptionsUtil(parameters, util);
        int numSimulations = 1000;

        var simulations = Enumerable.Range(0, numSimulations)
            .Select(_ => optionsUtil.HestonSingleSimulation(parameters))
            .ToList();
        var annualizedVolatilities = simulations
            .Select(simulation => simulation.CalculateAverageAnnualVolatility())
            .ToList();
        
        double variance = 0.02;
        Assert.InRange(annualizedVolatilities.Average(), 0.2-variance, 0.2+variance);
        if (t >= 5)
        {
            Assert.Equal(annualizedVolatilities.Count(x => x>0.5 || x<-0.5), 0);
        }
    }

    [Theory]
    [InlineData(2, 720)]
    [InlineData(3, 1080)]
    [InlineData(4, 1440)]
    [InlineData(5, 1800)]
    [InlineData(6, 2160)]
    [InlineData(7, 2520)]
    [InlineData(8, 2880)]
    [InlineData(9, 3240)]
    [InlineData(10, 3600)]
    public void HestonSingleSimulation_FractionOfNegativeYearsInExpectedRange(double t, int n)
    {
        var parameters = new HestonParameters(S0: 534, V0: 0.03, Rho: -0.5, Kappa: 2, Theta: 0.0324,
            Sigma: 0.4, Mu: 0.1, R: 0.03, T: 10, N: 3600, Epsilon:0.0025);
        var util = new MathUtil();
        var optionsUtil = new OptionsUtil(parameters, util);
        int numSimulations = 10000;
        var simulations = Enumerable.Range(0, numSimulations)
            .Select(_ => optionsUtil.HestonSingleSimulation(parameters))
            .ToList();
        var fractionOfNegativeYearsPerSimulation = simulations
            .Select(simulation => simulation.GetFractionOfYearsWithNegativeReturns())
            .ToList();
        
        double expectedFraction = 0.3;
        double variance = 0.1;
        Assert.InRange(fractionOfNegativeYearsPerSimulation.Average(), expectedFraction-variance, expectedFraction+variance);
        if (t >= 8)
        {
            Assert.True(fractionOfNegativeYearsPerSimulation.Count(x => x>0.8) < 100);
        }
    }

    [Theory]
    [InlineData(2, 720)]
    [InlineData(3, 1080)]
    [InlineData(4, 1440)]
    [InlineData(5, 1800)]
    [InlineData(6, 2160)]
    [InlineData(7, 2520)]
    [InlineData(8, 2880)]
    [InlineData(9, 3240)]
    [InlineData(10, 3600)]
    public void HestonSingleSimulation_AnnualizedReturnsWithinExpectedRange(double t, int n)
    {
        // Arrange
        var parameters = new HestonParameters
        {
            S0 = 100,
            V0 = 0.04,
            T = t,
            N = n, // Daily steps in a year
            Kappa = 2,
            Theta = 0.04,
            Sigma = 0.2,
            Rho = -0.7,
            Mu = 0.1,
            R = 0.05,
            Epsilon = 0.0001
        };

        var util = new MathUtil();
        var optionsUtil = new OptionsUtil(parameters, util);
        int numSimulations = 10000;
        
        var annualizedReturns = Enumerable.Range(0, numSimulations)
            .Select(_ =>
            {
                var simulation = optionsUtil.HestonSingleSimulation(parameters);
                return simulation.CalculateAverageAnnualizedReturns();
            })
            .ToList(); ;

        double variance = 0.02;

        Assert.InRange(annualizedReturns.Average(), 0.1-variance, 0.1+variance);
        if (t >= 5)
        {
            Assert.Equal(annualizedReturns.Count(x => x>0.5 || x<-0.5), 0);
        }
    }

    [Fact]
    public void HestonSingleSimulation_NaturalVariabilityInVolatility()
    {
        // Arrange
        var parameters = new HestonParameters
        {
            S0 = 100,
            V0 = 0.04,
            T = 1,
            N = 360,
            Kappa = 2,
            Theta = 0.04,
            Sigma = 0.2,
            Rho = -0.7,
            Mu = 0.05,
            Epsilon = 0.0001
        };

        var util = new MathUtil();
        var optionsUtil = new OptionsUtil(parameters, util);
        int numSimulations = 1000;

        // Act
        var annualizedVolatilities = Enumerable.Range(0, numSimulations)
            .Select(_ =>
            {
                var simulation = optionsUtil.HestonSingleSimulation(parameters);
                return Math.Sqrt(360) * simulation.dailyVolatility.Average();
            })
            .ToList();

        double stdDev = annualizedVolatilities.StandardDeviation(); // Calculate standard deviation

        // Assert
        double expectedMinStdDev = 0.005; // Expected minimum variability
        Assert.InRange(stdDev, expectedMinStdDev, double.MaxValue);
    }

    [Fact]
    public void HestonSingleSimulation_NaturalVariabilityInReturns()
    {
        // Arrange
        var parameters = new HestonParameters
        {
            S0 = 100,
            V0 = 0.04,
            T = 1,
            N = 360,
            Kappa = 2,
            Theta = 0.04,
            Sigma = 0.2,
            Rho = -0.7,
            Mu = 0.05,
            Epsilon = 0.0001
        };

        var util = new MathUtil();
        var optionsUtil = new OptionsUtil(parameters, util);
        int numSimulations = 1000;

        // Act
        var annualizedReturns = Enumerable.Range(0, numSimulations)
            .Select(_ =>
            {
                var simulation = optionsUtil.HestonSingleSimulation(parameters);
                double finalPrice = simulation.dailyPrices.Last();
                double initialPrice = simulation.dailyPrices.First();
                return Math.Log(finalPrice / initialPrice);
            })
            .ToList();

        double stdDev = annualizedReturns.StandardDeviation(); // Calculate standard deviation

        // Assert
        double expectedMinStdDev = 0.01; // Expected minimum variability
        Assert.InRange(stdDev, expectedMinStdDev, double.MaxValue);
    }

    [Fact]
    public void HestonSingleSimulation_VarianceNeverDropsBelowEpsilon()
    {
        // Arrange
        var parameters = new HestonParameters
        {
            S0 = 100,
            V0 = 0.04,
            T = 1,
            N = 360,
            Kappa = 2,
            Theta = 0.04,
            Sigma = 0.2,
            Rho = -0.7,
            Mu = 0.05,
            Epsilon = 0.0001
        };

        var util = new MathUtil();
        var optionsUtil = new OptionsUtil(parameters, util);

        // Act
        var simulation = optionsUtil.HestonSingleSimulation(parameters);

        // Assert
        Assert.All(simulation.dailyVolatility, vol =>
            Assert.True(vol >= Math.Sqrt(parameters.Epsilon), "Volatility dropped below epsilon!"));
    }
}

// Helper extensions
public static class StatisticsExtensions
{
    public static double StandardDeviation(this IEnumerable<double> values)
    {
        var avg = values.Average();
        return Math.Sqrt(values.Average(v => Math.Pow(v - avg, 2)));
    }
}
