namespace InvestmentAnalysisLibrary.Datatypes.InvestmentVehicles;

public class Option(double strikePrice, uint daysToExpire)
{
    public double StrikePrice { get; set;} = strikePrice;
    public uint DaysToExpire { get; set;} = daysToExpire;
}