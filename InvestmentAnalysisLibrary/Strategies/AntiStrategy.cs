using InvestmentAnalysisLibrary.Datatypes;
using InvestmentAnalysisLibrary.Datatypes.InvestmentVehicles;

namespace InvestmentAnalysisLibrary.Strategies;

public class AntiStrategy : Strategy
{
    public AntiStrategy(SingleSimulation simulationValues, OptionsUtil optionsUtil)
    {
        _simulationValues = simulationValues;
        _optionsUtil = optionsUtil;
    }

    protected override void PerformCoreStrategyLogic(int i, ref double currentMoney,
        InvestmentVehicleCollection investmentVehicleCollection)
    {
        currentMoney += InitialMonthlySavings;
    }
    

    protected override void PerformCoreSellingLogic(int i, ref double currentMoney, double deficit,
        InvestmentVehicleCollection investmentVehicleCollection, SingleSimulation simulationValues)
    {
        throw new InvalidOperationException("AntiStrategy does not sell");
    }

    protected override InvestmentVehicleCollection getInvestmentVehicleCollection() => new None();
    protected override InvestmentVehicleCollection getInvestmentVehicleCollection(double savings, SingleSimulation simulationValues)
    {
        return new None();
    }

    public override string ToString()
    {
        return "AntiStrategy";
    }
}