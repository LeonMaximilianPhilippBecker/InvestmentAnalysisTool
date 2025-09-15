namespace InvestmentAnalysisLibrary.Datatypes.InvestmentVehicles;

public interface InvestmentVehicleCollection
{
    public double GetTotalValue(SingleSimulation simulationValues, OptionsUtil util, int i);
}