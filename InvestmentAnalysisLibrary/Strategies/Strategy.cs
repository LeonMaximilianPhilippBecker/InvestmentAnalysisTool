using InvestmentAnalysisLibrary.Datatypes;
using InvestmentAnalysisLibrary.Datatypes.InvestmentVehicles;

namespace InvestmentAnalysisLibrary.Strategies;

public abstract class Strategy : IStrategy
{
    protected List<double> _monthlyPortfolioValue = new();
    protected List<double> _monthlyRetirementSavings = new();
    protected OptionsUtil _optionsUtil;
    protected SingleSimulation _simulationValues;
    protected bool _strategyOccruedDebt = false;
    
    public int InitialMonthlySavings { protected get; set; }
    public int MonthlySavingsIncrease { protected get; set; }
    public int IncrementRythmInMonths { protected get; set; }
    public int DecrementPerIteration { protected get; set; }
    public int InitialInvestment { protected get; set; }
    public RetirementParameters RetirementParameters { protected get; set; }

    public List<double> GetMonthlyPortfolioValue()
    {
        return _monthlyPortfolioValue;
    }
    
    public List<double> GetMonthlyRetirementSavings()
    {
        return _monthlyRetirementSavings;
    }
    
    public virtual double GetFinalValue()
    {
        return _monthlyPortfolioValue[^1];
    }
    
    public virtual uint GetTimeToReachGoal(double goal)
    {
        foreach (var value in _monthlyPortfolioValue)
        {
            if (value >= goal)
            {
                return 30 * ((uint)_monthlyPortfolioValue.IndexOf(value) +1);
            }
        }
        return (uint)_monthlyPortfolioValue.Count * 30;
    }
    
    public virtual bool IsGoalReached(double goal)
    {
        return _monthlyPortfolioValue.Exists(value => value >= goal);
    }
    
    public bool IsDebtOccured()
    {
        return _strategyOccruedDebt;
    }
    
    public virtual bool IsGoalReachedInTime(double goal, int time)
    {
        var upperBound = Math.Min(time / 30, _monthlyPortfolioValue.Count);
        return _monthlyPortfolioValue.GetRange(0, upperBound).Exists(value => value >= goal);
    }

    //TODO: replace 30 with 21 or replace 252 with 360
    public virtual void PerformStrategy()
    {
        double currentMoney = InitialInvestment;
        var investmentVehicleCollection = getInvestmentVehicleCollection();

        for (int i = 0; i < _simulationValues.dailyPrices.Count; i += 30)
        {
            if (i % IncrementRythmInDays == 0 && i != 0 && MonthlySavingsIncrease > 0)
            {
                InitialMonthlySavings += MonthlySavingsIncrease;
                MonthlySavingsIncrease -= DecrementPerIteration;
            }

            try
            { 
                PerformCoreStrategyLogic(i, ref currentMoney, investmentVehicleCollection);
            } catch (DebtException)
            {
                _strategyOccruedDebt = true;
                break;
            }
            DocumentPortfolioValue(i, currentMoney, investmentVehicleCollection);
        }
    }
    
    public virtual bool HasRetirementSucceded(RetirementParameters parameters)
    {
        var lengthOfRetirmentInMonths = parameters.LengthOfRetirement / 30;
        return _monthlyRetirementSavings.Count >= lengthOfRetirmentInMonths;
    }

    public virtual double GetChangeInRetitrementPortfolioValue(RetirementParameters parameters)
    {
        if (!HasRetirementSucceded(parameters))
        {
            return 0;
        }
        return _monthlyRetirementSavings[^1] / parameters.RetirementSavings;
    }
    
    public virtual (uint numberOf50PercentDrops, uint numberOf75PercentDrops) GetNumberOfDrops()
    {
        uint numberOf50PercentDrops = 0;
        uint numberOf75PercentDrops = 0;
        double maxValue = 0;
        foreach (var value in _monthlyPortfolioValue)
        {
            if (value <= maxValue * 0.5)
            {
                numberOf50PercentDrops++;
                maxValue = value;
            }
            maxValue = Math.Max(maxValue, value);
        }
        maxValue = 0;
        foreach (var value in _monthlyPortfolioValue)
        {
            if (value <= maxValue * 0.25)
            {
                numberOf75PercentDrops++;
                maxValue = value;
            }
            maxValue = Math.Max(maxValue, value);
        }
        return (numberOf50PercentDrops, numberOf75PercentDrops);
    }

    public virtual void PerformStrategyInRetirement(RetirementParameters parameters)
    {
        InitialMonthlySavings = 0;
        var monthlyCosts = parameters.AnualTakeOut / 12;
        var pensionReached = false;
        var investmentVehicleCollection = getInvestmentVehicleCollection(parameters.RetirementSavings, parameters.SimulationValues);
        var currentMoney =
            parameters.RetirementSavings -
            investmentVehicleCollection.GetTotalValue(parameters.SimulationValues, _optionsUtil, 0);
        
        for (int i = 0; i < parameters.LengthOfRetirement; i += 30)
        {
            if (i > 0 && i % 360 == 0)
            {
                monthlyCosts *= 1 + parameters.AnualInflation;
            }
            if (i >= parameters.DaysToPension) pensionReached = true;
            if (pensionReached)
            {
                currentMoney += (double)parameters.Pension;
            }
            if (currentMoney < monthlyCosts)
            {
                if (currentMoney + investmentVehicleCollection.GetTotalValue(parameters.SimulationValues, _optionsUtil, i) < monthlyCosts)
                {
                    break;
                }
                PerformCoreSellingLogic(i, ref currentMoney, monthlyCosts - currentMoney, investmentVehicleCollection, parameters.SimulationValues);
                
            }
            currentMoney -= monthlyCosts;
            //TODO Add a criterion by which I dont reinvest access money if my current money is below a certain sum
            PerformCoreStrategyLogic(i, ref currentMoney, investmentVehicleCollection);
            DocumentPortfolioValue(i, currentMoney, investmentVehicleCollection, true);
        }
    }
    
    protected abstract void PerformCoreStrategyLogic(int i, ref double currentMoney,
        InvestmentVehicleCollection investmentVehicleCollection);

    protected virtual void DocumentPortfolioValue(int i, double currentMoney,
        InvestmentVehicleCollection investmentVehicleCollection, bool inRetirement = false)
    {
        var currentPortfolioValue = currentMoney + investmentVehicleCollection.GetTotalValue(_simulationValues, _optionsUtil, i);
        if (inRetirement)
        {
            _monthlyRetirementSavings.Add(currentPortfolioValue);
            return;
        }
        _monthlyPortfolioValue.Add(currentPortfolioValue);
    }
    
    protected abstract void PerformCoreSellingLogic(int i, ref double currentMoney, double deficit,
        InvestmentVehicleCollection investmentVehicleCollection, SingleSimulation simulationValues);
    
    protected abstract InvestmentVehicleCollection getInvestmentVehicleCollection();
    
    protected abstract InvestmentVehicleCollection getInvestmentVehicleCollection(double savings, SingleSimulation simulationValues);
    
    private int IncrementRythmInDays => IncrementRythmInMonths * 30;

    
}