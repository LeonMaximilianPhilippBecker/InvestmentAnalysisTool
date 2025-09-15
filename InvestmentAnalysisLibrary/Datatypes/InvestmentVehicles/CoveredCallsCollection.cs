namespace InvestmentAnalysisLibrary.Datatypes.InvestmentVehicles;

public class CoveredCallsCollection : InvestmentVehicleCollection
{
    public int NumberOfShares { get; set; } = 0;
    
    public List <Option> ShortTermCalls { get; set; } = new List<Option>();
    
    public void AddShortTermCall(Option option)
    {
        ShortTermCalls.Add(option);
    }
    
    public void RemoveShortTermCall(Option option)
    {
        ShortTermCalls.Remove(option);
    }
    
    public double GetTotalValue(SingleSimulation simulationValues, OptionsUtil util, int i)
    {
        var sharesValue = NumberOfShares * simulationValues.dailyPrices[i];
        var shortTermCallsValue = ShortTermCalls.Sum(option => 100 * util.CalculateCallOptionPrice(simulationValues.dailyPrices[i], simulationValues.dailyVolatility[i], option.StrikePrice, (double)option.DaysToExpire/360));
        return sharesValue + shortTermCallsValue;
    }
}