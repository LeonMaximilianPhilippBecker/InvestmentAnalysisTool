namespace InvestmentAnalysisLibrary.Datatypes;

/**
 * Represents a single simulation of a stock price and its volatility over time
 */
public record SingleSimulation(List<double> dailyPrices, List<double> dailyVolatility)
{
   // Method to calculate average annual volatility
    public double CalculateAverageAnnualVolatility()
    {
     return dailyVolatility.Average();
    }

    // Method to calculate average annualized returns
    public double CalculateAverageAnnualizedReturns()
    {
     const int tradingDaysPerYear = 360;

     // Calculate daily returns
     List<double> dailyReturns = new List<double>();
     for (int i = 1; i < dailyPrices.Count; i++)
     {
      double dailyReturn = (dailyPrices[i] - dailyPrices[i - 1]) / dailyPrices[i - 1];
      dailyReturns.Add(dailyReturn);
     }

     // Calculate the average daily return
     double averageDailyReturn = dailyReturns.Average();

     // Annualize the return
     double annualizedReturn = Math.Pow(1 + averageDailyReturn, tradingDaysPerYear) - 1;
     return annualizedReturn;
    }
    
    public uint GetNumberOfYearsWithNegativeReturns()
    {
        uint count = 0;
        for (int i = 360; i < dailyPrices.Count; i+=360)
        {
            if (dailyPrices[i-1] < dailyPrices[i - 360])
            {
                count++;
            }
        }
        return count;
    }
    
    public double GetFractionOfYearsWithNegativeReturns()
    {
        return (double)GetNumberOfYearsWithNegativeReturns() / (dailyPrices.Count / 360);
    }
}