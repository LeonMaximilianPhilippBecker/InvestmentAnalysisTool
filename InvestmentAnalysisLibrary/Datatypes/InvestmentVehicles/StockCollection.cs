namespace InvestmentAnalysisLibrary.Datatypes.InvestmentVehicles;

public class StockCollection : InvestmentVehicleCollection
{
    public int NumberOfShares { get; set; } = 0;
    
    public double GetTotalValue(SingleSimulation simulationValues, OptionsUtil util, int i)
    {
        return NumberOfShares * simulationValues.dailyPrices[i];
    }
}