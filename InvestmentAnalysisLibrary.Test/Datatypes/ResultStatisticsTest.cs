namespace InvestmentAnalysisLibrary.Test.Datatypes;


using InvestmentAnalysisLibrary.Datatypes;
using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;

public class ResultStatisticsTests
{
    [Theory]
    [InlineData(new double[] { 50, 30, 40, 20, 10 }, 30)]
    [InlineData(new double[] { 10, 20, 30, 40, 50 }, 30)]
    [InlineData(new double[] { 1 }, 1)]
    public void SetMedianLongTermResult_ShouldCalculateCorrectly(double[] values, double expectedMedian)
    {
        // Arrange
        var results = CreateSimulationResults(values);
        var statistics = new ResultStatistics();

        // Act
        statistics.SetMedianLongTermResult(results);

        // Assert
        Assert.Equal(expectedMedian, statistics.MedianLongTermResult);
    }

    [Fact]
    public void SetMedianLongTermResult_ShouldThrowException_ForEmptyList()
    {
        // Arrange
        var results = new List<SimulationResult>();
        var statistics = new ResultStatistics();
        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => statistics.SetMedianLongTermResult(results));
    }

    [Theory]
    [InlineData(new double[] { 50, 30, 40 }, 40)]
    [InlineData(new double[] { 10, 20, 30, 40 }, 25)]
    [InlineData(new double[] { 1 }, 1)]
    public void SetMeanLongTermResult_ShouldCalculateCorrectly(double[] values, double expectedMean)
    {
        // Arrange
        var results = CreateSimulationResults(values);
        var statistics = new ResultStatistics();

        // Act
        statistics.SetMeanLongTermResult(results);

        // Assert
        Assert.Equal(expectedMean, statistics.MeanLongTermResult);
    }

    [Fact]
    public void SetMeanLongTermResult_ShouldThrowException_ForEmptyList()
    {
        // Arrange
        var results = new List<SimulationResult>();
        var statistics = new ResultStatistics();

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => statistics.SetMeanLongTermResult(results));
    }

    [Theory]
    [InlineData(new double[] { 4, 1, 16 }, 4)]
    [InlineData(new double[] { 10, 100, 1000 }, 100)]
    public void SetGeometricMeanLongTermResult_ShouldCalculateCorrectly(double[] values, double expectedGeometricMean)
    {
        // Arrange
        var results = CreateSimulationResults(values);
        var statistics = new ResultStatistics();

        // Act
        statistics.SetGeometricMeanLongTermResult(results);

        // Assert
        Assert.Equal(expectedGeometricMean, statistics.GeometricMeanLongTermResult, precision: 2);
    }

    [Theory]
    [InlineData(new double[] { 10, 20, 30 }, 8.16)]
    [InlineData(new double[] { 1, 1, 1 }, 0)]
    public void SetStandardDeviationLongTermResult_ShouldCalculateCorrectly(double[] values, double expectedStdDev)
    {
        // Arrange
        var results = CreateSimulationResults(values);
        var statistics = new ResultStatistics();
        statistics.SetMeanLongTermResult(results);

        // Act
        statistics.SetStandardDeviationLongTermResult(results);

        // Assert
        Assert.Equal(expectedStdDev, statistics.StandardDeviationLongTermResult, precision: 2);
    }

    [Theory]
    [InlineData(new uint[] { 50, 30, 40, 20, 10 }, 30)]
    [InlineData(new uint[] { 10, 20, 30, 40, 50 }, 30)]
    [InlineData(new uint[] { 1 }, 1)]
    public void SetMedianTimeToReachGoal_ShouldCalculateCorrectly(uint[] values, uint expectedMedian)
    {
        // Arrange
        var results = CreateSimulationResults(timeToGoalValues: values);
        var statistics = new ResultStatistics();

        // Act
        statistics.SetMedianTimeToReachGoal(results);

        // Assert
        Assert.Equal(expectedMedian, statistics.MedianTimeToReachGoal);
    }

    [Theory]
    [InlineData(new uint[] { 50, 30, 40 }, 40)]
    [InlineData(new uint[] { 10, 20, 30, 40 }, 25)]
    [InlineData(new uint[] { 1 }, 1)]
    public void SetMeanTimeToReachGoal_ShouldCalculateCorrectly(uint[] values, double expectedMean)
    {
        // Arrange
        var results = CreateSimulationResults(timeToGoalValues: values);
        var statistics = new ResultStatistics();

        // Act
        statistics.SetMeanTimeToReachGoal(results);

        // Assert
        Assert.Equal(expectedMean, statistics.MeanTimeToReachGoal);
    }

    [Theory]
    [InlineData(new bool[] { true, false, true }, 0.6667)]
    [InlineData(new bool[] { false, false, false }, 0)]
    public void SetFractionOfSuccessInReachingMoneyGoal_ShouldCalculateCorrectly(bool[] values, double expectedFraction)
    {
        // Arrange
        var results = CreateSimulationResults(successMoneyGoalValues: values);
        var statistics = new ResultStatistics();

        // Act
        statistics.SetFractionOfSuccessInReachingMoneyGoal(results);

        // Assert
        Assert.Equal(expectedFraction, statistics.FractionOfSuccessInReachingMoneyGoal, precision: 4);
    }

    [Fact]
    public void SetRiskOfRuinInRetirement_ShouldCalculateCorrectly()
    {
        // Arrange
        var results = new List<SimulationResult>
        {
            new SimulationResult { RetirementSucceded = false },
            new SimulationResult { RetirementSucceded = true },
            new SimulationResult { RetirementSucceded = false }
        };
        var statistics = new ResultStatistics();

        // Act
        statistics.SetRiskOfRuinInRetirement(results);

        // Assert
        Assert.Equal(0.6667, statistics.RiskOfRuinInRetirement, precision: 4);
    }

    private List<SimulationResult> CreateSimulationResults(
        double[] longTermResults = null,
        uint[] timeToGoalValues = null,
        bool[] successMoneyGoalValues = null)
    {
        var results = new List<SimulationResult>();

        if (longTermResults != null)
        {
            results.AddRange(longTermResults.Select(value => new SimulationResult { LongTermResult = value }));
        }

        if (timeToGoalValues != null)
        {
            results.AddRange(timeToGoalValues.Select(value => new SimulationResult { TimeToReachGoal = value }));
        }

        if (successMoneyGoalValues != null)
        {
            results.AddRange(successMoneyGoalValues.Select(value => new SimulationResult { LongTermResultMet = value }));
        }

        return results;
    }
}

