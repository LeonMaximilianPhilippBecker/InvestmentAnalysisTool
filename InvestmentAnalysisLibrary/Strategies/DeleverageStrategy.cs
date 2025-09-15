using InvestmentAnalysisLibrary.Datatypes;
using InvestmentAnalysisLibrary.Datatypes.InvestmentVehicles;

namespace InvestmentAnalysisLibrary.Strategies;

public class DeleverageStrategy : Strategy
{
    private List<double> _referenceStrategyMonthlyPortfolioValue = new();
    private SingleSimulation _referenceStrategySimulationValues;
    private StockCollection _referenceStrategyStockCollection = new();
    private double _refStrategyCurrentMoney = 0;
    public short InitialLeverage { get; set; }
    public short FinalLeverage { get; set; }
    public double DeleveragePoint { get; set; }
    private SingleSimulation _deleveragedSimulationValues;
    private bool _isDeleveraged = false;
    
    public DeleverageStrategy(SingleSimulation simulationValues, OptionsUtil optionsUtil, short initialLeverage, short finalLeverage, double deleveragePoint)
    {
        _referenceStrategySimulationValues = simulationValues;
        _simulationValues = new SingleSimulation(optionsUtil.SimulateLeveragedEtf(simulationValues.dailyPrices, initialLeverage), simulationValues.dailyVolatility);
        _deleveragedSimulationValues = new SingleSimulation(optionsUtil.SimulateLeveragedEtf(simulationValues.dailyPrices, finalLeverage), simulationValues.dailyVolatility);
        InitialLeverage = initialLeverage;
        FinalLeverage = finalLeverage;
        DeleveragePoint = deleveragePoint;
    }
    
    protected override void PerformCoreStrategyLogic(int i, ref double currentMoney,
        InvestmentVehicleCollection investmentVehicleCollection)
    {
        PerformCoreStrategyLogic(i, ref currentMoney, (StockCollection) investmentVehicleCollection);
    }
    
    private void PerformCoreStrategyLogic(int i, ref double currentMoney, StockCollection stockCollection)
    {
        _refStrategyCurrentMoney += InitialMonthlySavings; 
        var refStrategyNumberOfSharesToBuy = (int) (_refStrategyCurrentMoney / _referenceStrategySimulationValues.dailyPrices[i]);
        _refStrategyCurrentMoney -= refStrategyNumberOfSharesToBuy * _referenceStrategySimulationValues.dailyPrices[i];
        _referenceStrategyStockCollection.NumberOfShares += refStrategyNumberOfSharesToBuy;
        
        currentMoney += InitialMonthlySavings;
        if ( !_isDeleveraged && i > 0 && _monthlyPortfolioValue[(int) (i / 30) -1] >= DeleveragePoint && stockCollection.NumberOfShares * _simulationValues.dailyPrices[i] > _referenceStrategyStockCollection.NumberOfShares * _referenceStrategySimulationValues.dailyPrices[i]) 
        {
            _isDeleveraged = true;
            currentMoney += stockCollection.NumberOfShares * _simulationValues.dailyPrices[i];
            stockCollection.NumberOfShares = 0;
        }
        if (_isDeleveraged)
        {
            var numberOfSharesToBuy = (int) (currentMoney / _deleveragedSimulationValues.dailyPrices[i]);
            currentMoney -= numberOfSharesToBuy * _deleveragedSimulationValues.dailyPrices[i];
            stockCollection.NumberOfShares += numberOfSharesToBuy;
            return;
        }
        var numberOfSharesToBuy2 = (int) (currentMoney / _simulationValues.dailyPrices[i]);
        currentMoney -= numberOfSharesToBuy2 * _simulationValues.dailyPrices[i];
        stockCollection.NumberOfShares += numberOfSharesToBuy2;
    }
    
    protected override void DocumentPortfolioValue(int i, double currentMoney,
        InvestmentVehicleCollection investmentVehicleCollection, bool inRetirement = false)
    {
        var currentPortfolioValue = _isDeleveraged ? currentMoney + investmentVehicleCollection.GetTotalValue(_deleveragedSimulationValues, _optionsUtil, i) : currentMoney + investmentVehicleCollection.GetTotalValue(_simulationValues, _optionsUtil, i);
        var refStrategyPortfolioValue = _refStrategyCurrentMoney + _referenceStrategyStockCollection.GetTotalValue(_referenceStrategySimulationValues, _optionsUtil, i);
        if (inRetirement)
        {
            _monthlyRetirementSavings.Add(currentPortfolioValue);
            return;
        }
        _monthlyPortfolioValue.Add(currentPortfolioValue);
        _referenceStrategyMonthlyPortfolioValue.Add(refStrategyPortfolioValue);
        
    }
    protected override void PerformCoreSellingLogic(int i, ref double currentMoney, double deficit,
        InvestmentVehicleCollection investmentVehicleCollection, SingleSimulation simulationValues)
    {
        throw new NotImplementedException();
    }

    protected override InvestmentVehicleCollection getInvestmentVehicleCollection()
    {
        return new StockCollection();
    }

    protected override InvestmentVehicleCollection getInvestmentVehicleCollection(double savings,
        SingleSimulation simulationValues)
    {
        throw new NotImplementedException();
    }
    
    public override string ToString()
    {
        return "DeleverageStrategy" + InitialLeverage + FinalLeverage + DeleveragePoint;
    }
}