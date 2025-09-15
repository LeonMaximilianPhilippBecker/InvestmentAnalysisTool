using InvestmentAnalysisLibrary.Datatypes;

namespace InvestmentAnalysisLibrary.Strategies;

public interface IStrategy
{
    public List<double> GetMonthlyPortfolioValue();
    public List<double> GetMonthlyRetirementSavings();
    public double GetFinalValue();
    public uint GetTimeToReachGoal(double goal);
    public bool IsGoalReached(double goal);
    public bool IsGoalReachedInTime(double goal, int time);
    public void PerformStrategy();
    public bool HasRetirementSucceded(RetirementParameters parameters);
    public double GetChangeInRetitrementPortfolioValue(RetirementParameters parameters);
    public (uint numberOf50PercentDrops, uint numberOf75PercentDrops) GetNumberOfDrops();
    public void PerformStrategyInRetirement(RetirementParameters parameters);
}