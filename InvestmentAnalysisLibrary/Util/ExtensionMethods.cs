using InvestmentAnalysisLibrary.Datatypes.InvestmentVehicles;

namespace InvestmentAnalysisLibrary.Util;

public static class ExtensionMethods
{
    public static List<OptionGroup> ToOptionGroupList(this IEnumerable<(uint DaysToExpire, int Count, double StrikePrice, double CurrentPrice)> list)
    {
        return list.Select(tuple => new OptionGroup(tuple.DaysToExpire, (uint) tuple.Count, tuple.StrikePrice, tuple.CurrentPrice)).ToList();
    }
}