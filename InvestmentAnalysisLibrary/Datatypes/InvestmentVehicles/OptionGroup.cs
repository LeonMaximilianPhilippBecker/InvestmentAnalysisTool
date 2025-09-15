namespace InvestmentAnalysisLibrary.Datatypes.InvestmentVehicles;

/*
public record OptionGroup(uint DaysToExpire, uint Count, double StrikePrice, double CurrentPrice) : IComparable<OptionGroup>
{
    public double TotalPrice => Count * CurrentPrice;
    
    public int CompareTo(OptionGroup? other)
    {
        if (other == null) return 1;
        return TotalPrice.CompareTo(other.TotalPrice);
    }
} */

public class OptionGroup : IComparable<OptionGroup>
{
    public uint DaysToExpire { get; set; }
    public uint Count { get; set; }
    public double StrikePrice { get; set; }
    public double CurrentPrice { get; set; }
    
    public OptionGroup(uint daysToExpire, uint count, double strikePrice, double currentPrice)
    {
        DaysToExpire = daysToExpire;
        Count = count;
        StrikePrice = strikePrice;
        CurrentPrice = currentPrice;
    }
    
    public double TotalPrice => Count * CurrentPrice;
    
    public int CompareTo(OptionGroup? other)
    {
        if (other == null) return 1;
        return TotalPrice.CompareTo(other.TotalPrice);
    }
}