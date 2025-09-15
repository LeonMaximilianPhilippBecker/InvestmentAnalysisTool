using InvestmentAnalysisLibrary.Datatypes;
using InvestmentAnalysisLibrary.Datatypes.InvestmentVehicles;

namespace InvestmentAnalysisLibrary.Strategies;

public class CombinedStrategy : Strategy
{
    public List<IStrategy> Strategies { get; set; }

    private List<double> _combinedPortfolioValue = null;
    private List<double> _combinedRetirementSavings = null;
    
    public CombinedStrategy(List<IStrategy> strategies)
    {
        Strategies = strategies;
    }
    
    private List<double> GetCombinedPortfolioValue()
    {
        if (_combinedPortfolioValue != null)
        {
            return _combinedPortfolioValue;
        }
        
        var combinedPortfolioValue = new List<double>();
        for (int i = 0; i < Strategies[0].GetMonthlyPortfolioValue().Count; i++)
        {
            combinedPortfolioValue.Add(Strategies.Sum(strategy => strategy.GetMonthlyPortfolioValue()[i]));
        }
        _combinedPortfolioValue = combinedPortfolioValue;
        return combinedPortfolioValue;
    }
    
    private List<double> GetCombinedRetirementSavings()
    {
        if (_combinedRetirementSavings != null)
        {
            return _combinedRetirementSavings;
        }
        
        var combinedRetirementSavings = new List<double>();
        int longestRetirement = Strategies.Max(strategy => strategy.GetMonthlyRetirementSavings().Count);
        int longestRetirementIndex = Strategies.FindIndex(strategy => strategy.GetMonthlyRetirementSavings().Count == longestRetirement);
        for (int i = 0; i < Strategies[longestRetirementIndex].GetMonthlyRetirementSavings().Count; i++)
        {
            combinedRetirementSavings.Add(Strategies.Sum(strategy => strategy.GetMonthlyRetirementSavings().Count > i ? strategy.GetMonthlyRetirementSavings()[i] : 0));
        }
        _combinedRetirementSavings = combinedRetirementSavings;
        return combinedRetirementSavings;
    }
    
    public override double GetFinalValue()
    {
        return Strategies.Sum(strategy => strategy.GetFinalValue());
    }
    
    public override uint GetTimeToReachGoal(double goal)
    {
       var combinedPortfolioValue = GetCombinedPortfolioValue();
       foreach (var value in combinedPortfolioValue)
       {
           if (value >= goal)
           {
               return 30 * ((uint)combinedPortfolioValue.IndexOf(value) +1);
           }
       }
       return (uint)combinedPortfolioValue.Count * 30;
    }
    
    public override bool IsGoalReached(double goal)
    {
        var combinedPortfolioValue = GetCombinedPortfolioValue();
        return combinedPortfolioValue.Exists(value => value >= goal);
    }
    
    public override bool IsGoalReachedInTime(double goal, int time)
    {
        var combinedPortfolioValue = GetCombinedPortfolioValue();
        return combinedPortfolioValue.GetRange(0, time / 30).Exists(value => value >= goal);
    }
    
    public override void PerformStrategy()
    {
        foreach (var strategy in Strategies)
        {
            strategy.PerformStrategy();
        }
    }
    
    public override (uint numberOf50PercentDrops, uint numberOf75PercentDrops) GetNumberOfDrops()
    {
        var numberOf50PercentDrops = 0u;
        var numberOf75PercentDrops = 0u;
        double maxValue = 0;
        List<double> combinedPortfolioValue = GetCombinedPortfolioValue();
        foreach (var value in combinedPortfolioValue)
        {
            if (value < maxValue * 0.5)
            {
                numberOf50PercentDrops++;
                maxValue = value;
            }
            maxValue = Math.Max(maxValue, value);
        }
        maxValue = 0;
        foreach (var value in combinedPortfolioValue)
        {
            if (value < maxValue * 0.25)
            {
                numberOf75PercentDrops++;
                maxValue = value;
            }
            maxValue = Math.Max(maxValue, value);
        }
        return (numberOf50PercentDrops, numberOf75PercentDrops);
    }
    
    public override bool HasRetirementSucceded(RetirementParameters parameters)
    {
        return Strategies.Any(strategy => strategy.HasRetirementSucceded(parameters));
    }
    
    public override double GetChangeInRetitrementPortfolioValue(RetirementParameters parameters)
    {
        if (!HasRetirementSucceded(parameters))
        {
            return 0;
        }

        var cumulativeRetirementSavings = GetCombinedRetirementSavings();
        return cumulativeRetirementSavings[^1] / parameters.RetirementSavings;
    }
    
    public override void PerformStrategyInRetirement(RetirementParameters parameters)
    {
        foreach (var strategy in Strategies)
        {
            strategy.PerformStrategyInRetirement(parameters);
        }
    }
    
    protected override void PerformCoreStrategyLogic(int i, ref double currentMoney,
        InvestmentVehicleCollection investmentVehicleCollection)
    {
        throw new NotSupportedException();
    }

    protected override void PerformCoreSellingLogic(int i, ref double currentMoney, double deficit,
        InvestmentVehicleCollection investmentVehicleCollection, SingleSimulation simulationValues)
    {
        throw new NotSupportedException();
    }

    protected override InvestmentVehicleCollection getInvestmentVehicleCollection()
    {
        throw new NotSupportedException();
    }

    protected override InvestmentVehicleCollection getInvestmentVehicleCollection(double savings,
        SingleSimulation simulationValues)
    {
        throw new NotSupportedException();
    }
    
    public override string ToString()
    {
        return Strategies[0].ToString();
    }
}