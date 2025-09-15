using InvestmentAnalysisLibrary.Util;

namespace InvestmentAnalysisLibrary.Datatypes.InvestmentVehicles;

public class PoorMansCoveredCallsCollection : InvestmentVehicleCollection
{
    public List<Option> Leaps { get; set; } = new List<Option>();
    public List<Option> ShortTermCalls { get; set; } = new List<Option>();
    
    public void AddLeaps(Option option)
    {
        Leaps.Add(option);
    }
    
    public void RemoveLeaps(Option option)
    {
        Leaps.Remove(option);
    }
    
    public void AddShortTermCall(Option option)
    {
        ShortTermCalls.Add(option);
    }
    
    public void RemoveShortTermCall(Option option)
    {
        ShortTermCalls.Remove(option);
    }
    
    
    public List<OptionGroup> GroupLeaps(SingleSimulation simulationValues, OptionsUtil util, int i)
    {
        var random = new Random();
        return Leaps
            .GroupBy(option => option.DaysToExpire)
            .Select(group =>
                (
                    DaysToExpire: group.Key,
                    Count: group.Count(),
                    StrikePrice: group.ElementAt(random.Next(group.Count())).StrikePrice,
                    CurrentPrice: 100 * util.CalculateCallOptionPrice(simulationValues.dailyPrices[i],
                        simulationValues.dailyVolatility[i],
                        group.ElementAt(random.Next(group.Count())).StrikePrice,
                        group.ElementAt(random.Next(group.Count())).DaysToExpire))
            ).ToOptionGroupList();
    }
    
    public double GetTotalValue(SingleSimulation simulationValues, OptionsUtil util, int i)
    {
        var leapsValue = Leaps.Sum(option => 100 * util.CalculateCallOptionPrice(simulationValues.dailyPrices[i], simulationValues.dailyVolatility[i], option.StrikePrice, (double)option.DaysToExpire/360));
        var shortTermCallsValue = ShortTermCalls.Sum(option => 100 * util.CalculateCallOptionPrice(simulationValues.dailyPrices[i], simulationValues.dailyVolatility[i], option.StrikePrice, (double)option.DaysToExpire/360));
        return leapsValue - shortTermCallsValue;
    }
}