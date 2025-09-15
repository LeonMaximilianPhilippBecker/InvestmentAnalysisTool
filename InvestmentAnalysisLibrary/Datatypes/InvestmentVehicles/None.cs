namespace InvestmentAnalysisLibrary.Datatypes.InvestmentVehicles;

public class None : InvestmentVehicleCollection
{
    public double GetTotalValue(SingleSimulation simulationValues, OptionsUtil util, int i)
    {
        return 0;
    }
}