namespace InvestmentAnalysisLibrary.Datatypes;

public class StrategyComparisonMatrixCollection
{
    public Dictionary<string, Dictionary<string, double>> RelativeWinRatesPerStrategyPerMetric
    {
        get;
        set;
    } = new();

    public void SetWinRatesPerStrategyPerMetric(Dictionary<string, List<SimulationResult>> resultsPerStrategy)
    {
        var numberOfIteration = resultsPerStrategy.First().Value.Count;
        RelativeWinRatesPerStrategyPerMetric["longtermresult"] = new Dictionary<string, double>();
        RelativeWinRatesPerStrategyPerMetric["timetoreachgoal"] = new Dictionary<string, double>();
        RelativeWinRatesPerStrategyPerMetric["numberof50percentdrops"] = new Dictionary<string, double>();
        RelativeWinRatesPerStrategyPerMetric["numberof75percentdrops"] = new Dictionary<string, double>();
        for (int i = 0; i < numberOfIteration; i++)
        {
            var winningStrategyLongTermResult = "";
            var winningStrategyTimeToReachGoal = "";
            var winningStrategyNumberOf50PercentDrops = "";
            var winningStrategyNumberOf75PercentDrops = "";
            double bestLongTermResult = 0;
            uint bestTimeToReachGoal = UInt32.MaxValue;
            uint bestNumberOf50PercentDrops = UInt32.MaxValue;
            uint bestNumberOf75PercentDrops = UInt32.MaxValue;
            foreach (var strategyAndIthResult in resultsPerStrategy)
            {
              var longtermResult = strategyAndIthResult.Value[i].LongTermResult;
                if (longtermResult is not null && longtermResult > bestLongTermResult)
                {
                    bestLongTermResult = (double) longtermResult;
                    winningStrategyLongTermResult = strategyAndIthResult.Key;
                }
                var timeToReachGoal = strategyAndIthResult.Value[i].TimeToReachGoal;
                if (timeToReachGoal is not null && timeToReachGoal < bestTimeToReachGoal)
                {
                    bestTimeToReachGoal = (uint) timeToReachGoal;
                    winningStrategyTimeToReachGoal = strategyAndIthResult.Key;
                }
                var numberOf50PercentDrops = strategyAndIthResult.Value[i].NumberOf50PercentDrops;
                if (numberOf50PercentDrops is not null && numberOf50PercentDrops < bestNumberOf50PercentDrops)
                {
                    bestNumberOf50PercentDrops = (uint) numberOf50PercentDrops;
                    winningStrategyNumberOf50PercentDrops = strategyAndIthResult.Key;
                }
                var numberOf75PercentDrops = strategyAndIthResult.Value[i].NumberOf75PercentDrops;
                if (numberOf75PercentDrops is not null && numberOf75PercentDrops < bestNumberOf75PercentDrops)
                {
                    bestNumberOf75PercentDrops = (uint) numberOf75PercentDrops;
                    winningStrategyNumberOf75PercentDrops = strategyAndIthResult.Key;
                }
            }
            if (RelativeWinRatesPerStrategyPerMetric["longtermresult"].ContainsKey(winningStrategyLongTermResult))
            {
                RelativeWinRatesPerStrategyPerMetric["longtermresult"][winningStrategyLongTermResult] += 1.0;
            }
            else
            {
                RelativeWinRatesPerStrategyPerMetric["longtermresult"][winningStrategyLongTermResult] = 1.0;
            }
            
            if (RelativeWinRatesPerStrategyPerMetric["timetoreachgoal"].ContainsKey(winningStrategyTimeToReachGoal))
            {
                RelativeWinRatesPerStrategyPerMetric["timetoreachgoal"][winningStrategyTimeToReachGoal] += 1.0;
            }
            else
            {
                RelativeWinRatesPerStrategyPerMetric["timetoreachgoal"][winningStrategyTimeToReachGoal] = 1.0;
            }
            
            if (RelativeWinRatesPerStrategyPerMetric["numberof50percentdrops"].ContainsKey(winningStrategyNumberOf50PercentDrops))
            {
                RelativeWinRatesPerStrategyPerMetric["numberof50percentdrops"][winningStrategyNumberOf50PercentDrops] += 1.0;
            }
            else
            {
                RelativeWinRatesPerStrategyPerMetric["numberof50percentdrops"][winningStrategyNumberOf50PercentDrops] = 1.0;
            }
            
            if (RelativeWinRatesPerStrategyPerMetric["numberof75percentdrops"].ContainsKey(winningStrategyNumberOf75PercentDrops))
            {
                RelativeWinRatesPerStrategyPerMetric["numberof75percentdrops"][winningStrategyNumberOf75PercentDrops] += 1.0;
            }
            else
            {
                RelativeWinRatesPerStrategyPerMetric["numberof75percentdrops"][winningStrategyNumberOf75PercentDrops] = 1.0;
            }
        } 
        RelativeWinRatesPerStrategyPerMetric["longtermresult"] = RelativeWinRatesPerStrategyPerMetric["longtermresult"].ToDictionary(kvp => kvp.Key, kvp => kvp.Value / numberOfIteration);
        RelativeWinRatesPerStrategyPerMetric["timetoreachgoal"] = RelativeWinRatesPerStrategyPerMetric["timetoreachgoal"].ToDictionary(kvp => kvp.Key, kvp => kvp.Value / numberOfIteration);
        RelativeWinRatesPerStrategyPerMetric["numberof50percentdrops"] = RelativeWinRatesPerStrategyPerMetric["numberof50percentdrops"].ToDictionary(kvp => kvp.Key, kvp => kvp.Value / numberOfIteration);
        RelativeWinRatesPerStrategyPerMetric["numberof75percentdrops"] = RelativeWinRatesPerStrategyPerMetric["numberof75percentdrops"].ToDictionary(kvp => kvp.Key, kvp => kvp.Value / numberOfIteration);
    }
}