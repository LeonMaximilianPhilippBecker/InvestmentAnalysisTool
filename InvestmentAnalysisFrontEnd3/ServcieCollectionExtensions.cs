using InvestmentAnalysisLibrary;
using InvestmentAnalysisLibrary.Datatypes;

namespace InvestmentAnalysisFrontEnd3;

public static class ServcieCollectionExtensions
{
    public static IServiceCollection AddMonteCarloSimulator(this IServiceCollection services)
    {
        var retirementParameters = new RetirementParameters();
        var savingsStruct = new SavingsStruct(0,0,0,0,0);
        var monteCarloSimulator = new MonteCarloSimulator()
        {
            TestForLongTermGrowth = false,
            TestForTimeToReachGoal = false,
            TestForRetirement = false,
            TestForDips = false,
            NumeberOfIterations = 0,
            SavingsStruct = savingsStruct,
            LonTermGoal = 0,
            TimeToReachGoal = 0,
        }; 
        services.AddSingleton(monteCarloSimulator);
        return services;
    }
}