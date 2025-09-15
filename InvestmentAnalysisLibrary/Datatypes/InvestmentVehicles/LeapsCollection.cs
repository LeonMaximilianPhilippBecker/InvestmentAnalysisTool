using InvestmentAnalysisLibrary.Util;

namespace InvestmentAnalysisLibrary.Datatypes.InvestmentVehicles;

public class LeapsCollection : InvestmentVehicleCollection
{
    public List<Option> Leaps { get; set; } = new List<Option>();
    
    public void AddLeaps(Option option)
    {
        Leaps.Add(option);
    }
    
    public void RemoveLeaps(Option option)
    {
        Leaps.Remove(option);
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
                    CurrentPrice: util.CalculateCallOptionPrice(simulationValues.dailyPrices[i],
                        simulationValues.dailyVolatility[i],
                        group.ElementAt(random.Next(group.Count())).StrikePrice,
                        group.ElementAt(random.Next(group.Count())).DaysToExpire))
            ).ToOptionGroupList();
    }
    
    /*
    public double GetTotalValue(SingleSimulation simulationValues, OptionsUtil util, int i)
    {
        return Leaps.Sum(option => 100 * util.CalculateCallOptionPrice(simulationValues.dailyPrices[i], simulationValues.dailyVolatility[i], option.StrikePrice, option.DaysToExpire));
    } */
    
    /*
     * Group the leaps by DTE
     * Calculate the value of each group
     * Return the sum of the values of each group
     */
    public double GetTotalValue(SingleSimulation simulationValues, OptionsUtil util, int i)
    {
        return Leaps
            .GroupBy(option => option.DaysToExpire)
            .Sum(group => group.Count() * 100 * util.CalculateCallOptionPrice(simulationValues.dailyPrices[i], simulationValues.dailyVolatility[i], group.First().StrikePrice, ((double)group.Key)/360.0));
    }
}