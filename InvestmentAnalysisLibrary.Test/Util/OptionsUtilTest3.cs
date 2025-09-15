using InvestmentAnalysisLibrary.Datatypes;
using InvestmentAnalysisLibrary.Util;
using Moq;

namespace InvestmentAnalysisLibrary.Test.Util;

using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;

public class OptionsUtilTest3
{
    private Dictionary<string, Dictionary<string, double>> AverageCorrelationMatrices(List<Dictionary<string, Dictionary<string, double>>> correlationMatrices)
    {
        Dictionary<string, Dictionary<string, double>> averagedMatrix = new Dictionary<string, Dictionary<string, double>>();

        foreach (var matrix in correlationMatrices)
        {
            foreach (var asset1 in matrix.Keys)
            {
                if (!averagedMatrix.ContainsKey(asset1))
                    averagedMatrix[asset1] = new Dictionary<string, double>();

                foreach (var asset2 in matrix[asset1].Keys)
                {
                    if (!averagedMatrix[asset1].ContainsKey(asset2))
                        averagedMatrix[asset1][asset2] = 0.0;

                    averagedMatrix[asset1][asset2] += matrix[asset1][asset2];
                }
            }
        }

        // Divide each value by the number of matrices to get the average
        int matrixCount = correlationMatrices.Count;

        foreach (var asset1 in averagedMatrix.Keys)
        {
            foreach (var asset2 in averagedMatrix[asset1].Keys)
            {
                averagedMatrix[asset1][asset2] /= matrixCount;
            }
        }

        return averagedMatrix;
    }
    
    
    private Dictionary<string, Dictionary<string, double>> CalculateCorrelationMatrix(Dictionary<string, SingleSimulation> priceData)
    {

        var assetNames = priceData.Keys.ToList();
        int assetCount = assetNames.Count;

        Dictionary<string, Dictionary<string, double>> correlationMatrix = new Dictionary<string, Dictionary<string, double>>();

        foreach (var asset1 in assetNames)
        {
            correlationMatrix[asset1] = new Dictionary<string, double>();

            foreach (var asset2 in assetNames)
            {
                if (asset1 == asset2)
                {
                    correlationMatrix[asset1][asset2] = 1.0; // Correlation with itself is always 1
                }
                else
                {
                    double correlation = CalculateCorrelation(priceData[asset1].dailyPrices, priceData[asset2].dailyPrices);
                    correlationMatrix[asset1][asset2] = correlation;
                }
            }
        }

        return correlationMatrix;
    }
    
    private List<List<double>> CalculateCorrelationMatrix(List<List<double>> priceData)
    {
        int assetCount = priceData.Count;
        List<List<double>> correlationMatrix = new List<List<double>>();
        
        for (int i = 0; i < assetCount; i++)
        {
            List<double> row = new List<double>();
            for (int j = 0; j < assetCount; j++)
            {
                if (i == j)
                {
                    row.Add(1.0); // Correlation with itself is always 1
                }
                else
                {
                    double correlation = CalculateCorrelation(priceData[i], priceData[j]);
                    row.Add(correlation);
                }
            }
            correlationMatrix.Add(row);
        }

        return correlationMatrix;
    }

    private double CalculateCorrelation(List<double> series1, List<double> series2)
    {

        int n = series1.Count;

        double mean1 = series1.Average();
        double mean2 = series2.Average();

        double covariance = 0.0;
        double variance1 = 0.0;
        double variance2 = 0.0;

        for (int i = 0; i < n; i++)
        {
            double diff1 = series1[i] - mean1;
            double diff2 = series2[i] - mean2;

            covariance += diff1 * diff2;
            variance1 += diff1 * diff1;
            variance2 += diff2 * diff2;
        }

        covariance /= n;
        variance1 /= n;
        variance2 /= n;

        double standardDeviation1 = Math.Sqrt(variance1);
        double standardDeviation2 = Math.Sqrt(variance2);

        if (standardDeviation1 == 0 || standardDeviation2 == 0)
            return 0.0; // No variation in one of the series, correlation is undefined (return 0)

        return covariance / (standardDeviation1 * standardDeviation2);
    }
    
    private Dictionary<string, HestonParameters> GetHestonParameters(int t)
    {
        var parameters = new Dictionary<string, HestonParameters>();
        var hestonParameters1 = new HestonParameters(S0: 100, V0: 0.03, Rho: -0.75, Kappa: 1.5, Theta: 0.0324,
            Sigma: 0.4, Mu: 0.1, R: 0.05, T: t, N: t * 360, Epsilon:0.0025);
        var hestonParameters2 = new HestonParameters(S0: 200, V0: 0.07, Rho: -0.5, Kappa: 0.5, Theta: 0.0324,
            Sigma: 0.2, Mu: 0.05, R: 0.05, T: t, N: t * 360, Epsilon:0.0025);
        var hestonParameters3 = new HestonParameters(S0: 300, V0: 0.05, Rho: -0.66, Kappa: 2.5, Theta: 0.0324,
            Sigma: 0.3, Mu: 0.07, R: 0.05, T: t, N: t * 360, Epsilon:0.0025);
        var hestonParameters4 = new HestonParameters(S0: 400, V0: 0.09, Rho: -0.25, Kappa: 0.25, Theta: 0.0324,
            Sigma: 0.1, Mu: 0.15, R: 0.05, T: t, N: t * 360, Epsilon:0.0025);
        var hestonParameters5 = new HestonParameters(S0: 500, V0: 0.11, Rho: -0.1, Kappa: 0.1, Theta: 0.0324,
            Sigma: 0.5, Mu: 0.02, R: 0.05, T: t, N: t * 360, Epsilon:0.0025);
       parameters.Add("A", hestonParameters1);
       parameters.Add("B", hestonParameters2);
       parameters.Add("C", hestonParameters3);
       parameters.Add("D", hestonParameters4);
       parameters.Add("E", hestonParameters5);
       return parameters;
    }
    
    private Dictionary<string, Dictionary<string, double>> GetCorrelationMatrix()
    {
        var correlationMatrix = new Dictionary<string, Dictionary<string, double>>();
        correlationMatrix.Add("A", new Dictionary<string, double> { { "A", 1.0 }, { "B", 0.7 }, { "C", 0.5 }, { "D", 0.3 }, { "E", 0.1 } });
        correlationMatrix.Add("B", new Dictionary<string, double> { { "A", 0.7 }, { "B", 1.0 }, { "C", 0.7 }, { "D", 0.5 }, { "E", 0.3 } });
        correlationMatrix.Add("C", new Dictionary<string, double> { { "A", 0.5 }, { "B", 0.7 }, { "C", 1.0 }, { "D", 0.7 }, { "E", 0.5 } });
        correlationMatrix.Add("D", new Dictionary<string, double> { { "A", 0.3 }, { "B", 0.5 }, { "C", 0.7 }, { "D", 1.0 }, { "E", 0.7 } });
        correlationMatrix.Add("E", new Dictionary<string, double> { { "A", 0.1 }, { "B", 0.3 }, { "C", 0.5 }, { "D", 0.7 }, { "E", 1.0 } });
        return correlationMatrix;
    }
    
    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(5)]
    [InlineData(6)]
    [InlineData(7)]
    [InlineData(8)]
    [InlineData(9)]
    [InlineData(10)]
    public void GenerateSimulationsWithCorrelation_TargetCorrelationIsAchieved(int t)
    {
        var mockParameters = new Mock<HestonParameters>();
        var util = new MathUtil();
        var optionsUtil = new OptionsUtil(mockParameters.Object, util);
        int numSimulations = 1000;
        var parameters = GetHestonParameters(t);
        var correlationMatrix = GetCorrelationMatrix();
        var listOfSimulationsPerIndex = Enumerable.Range(0, numSimulations)
            .Select(_ =>
            {
                var simulationsPerIndex = optionsUtil.GenerateSimulationsWithCorrelation(parameters, correlationMatrix);
                return simulationsPerIndex;
            })
            .ToList();

        var simulationMatrixList = listOfSimulationsPerIndex
            .Select(simulationsPerIndex => CalculateCorrelationMatrix(simulationsPerIndex))
            .ToList();
        
        var averageCorrelationMatrix = AverageCorrelationMatrices(simulationMatrixList);

        foreach (var asset1 in averageCorrelationMatrix.Keys)
        {
            foreach (var asset2 in averageCorrelationMatrix[asset1].Keys)
            {
                Assert.InRange(averageCorrelationMatrix[asset1][asset2], correlationMatrix[asset1][asset2] - 0.02, correlationMatrix[asset1][asset2] + 0.02);
            }
        }
    }
    
    
    
    [Theory]
    [InlineData(2, 504)]
    [InlineData(3, 756)]
    [InlineData(4, 1008)]
    [InlineData(5, 1260)]
    [InlineData(6, 1512)]
    [InlineData(7, 1764)]
    [InlineData(8, 2016)]
    [InlineData(9, 2268)]
    [InlineData(10, 2520)]
    public void GenerateSimulationsWithCorrelatio_AnnualizedReturnsWithinExpectedRange(int t, int n)
    {
        // Arrange
        var mockParameters = new Mock<HestonParameters>();
        var util = new MathUtil();
        var optionsUtil = new OptionsUtil(mockParameters.Object, util);
        int numSimulations = 1000;
        var parameters = GetHestonParameters(t);
        var correlationMatrix = GetCorrelationMatrix();
        var listOfSimulationsPerIndex = Enumerable.Range(0, numSimulations)
            .Select(_ =>
            {
                var simulationsPerIndex = optionsUtil.GenerateSimulationsWithCorrelation(parameters, correlationMatrix);
                return simulationsPerIndex;
            })
            .ToList();
        
        var annualizedReturns = Enumerable.Range(0, numSimulations)
            .Select(_ =>
            {
                var simulationsPerIndex = optionsUtil.GenerateSimulationsWithCorrelation(parameters, correlationMatrix);
                return simulationsPerIndex["A"].CalculateAverageAnnualizedReturns();
            })
            .ToList(); ;

        double variance = 0.02;

        Assert.InRange(annualizedReturns.Average(), 0.1-variance, 0.1+variance);
        if (t >= 5)
        {
            Assert.Equal(annualizedReturns.Count(x => x>0.5 || x<-0.5), 0);
        }
    }
    /*
    [Theory]
    [InlineData(1.0)] // Perfect positive correlation
    [InlineData(0.0)] // No correlation
    [InlineData(-1.0)] // Perfect negative correlation
    public void GenerateSimulationsWithCorrelation_EdgeCaseCorrelations(double targetCorrelation)
    {
        // Arrange
        int numSimulations = 1000;
        var random = new Random(12345);
        var generator = new SimulationGenerator();

        // Act
        var simulations = generator.GenerateSimulationsWithCorrelation(numSimulations, targetCorrelation, random);

        // Extract two series to test correlation
        var series1 = simulations.Select(s => s.DailyPrices.First()).ToList();
        var series2 = simulations.Select(s => s.DailyVolatility.First()).ToList();

        // Calculate empirical correlation
        double actualCorrelation = CalculateCorrelation(series1, series2);

        // Assert: The actual correlation is close to the target correlation
        Assert.InRange(actualCorrelation, targetCorrelation - 0.05, targetCorrelation + 0.05);
    }

    [Fact]
    public void GenerateSimulationsWithCorrelation_HandlesZeroSimulations()
    {
        // Arrange
        int numSimulations = 0;
        double targetCorrelation = 0.7;
        var random = new Random(12345);
        var generator = new SimulationGenerator();

        // Act
        var simulations = generator.GenerateSimulationsWithCorrelation(numSimulations, targetCorrelation, random);

        // Assert: No simulations are generated
        Assert.Empty(simulations);
    }

    [Fact]
    public void GenerateSimulationsWithCorrelation_ThrowsExceptionForInvalidCorrelation()
    {
        // Arrange
        int numSimulations = 1000;
        double invalidCorrelation = 1.5; // Invalid correlation (out of [-1, 1] range)
        var random = new Random(12345);
        var generator = new SimulationGenerator();

        // Act & Assert: Should throw an exception
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            generator.GenerateSimulationsWithCorrelation(numSimulations, invalidCorrelation, random));
    } */
}
