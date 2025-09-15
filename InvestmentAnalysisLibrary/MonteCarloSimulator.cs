using InvestmentAnalysisLibrary.Datatypes;
using InvestmentAnalysisLibrary.Util;

namespace InvestmentAnalysisLibrary;

public class MonteCarloSimulator
{
    //TODO: Add a new class, that gets instantiated during evaluation from those resultsperstrategy
    // It will have a dictionary. The keys will be the names of the metrics from the simulationresults class
    // The values will be other dictionaries. Those keys will be the names of the strategies. Its values will
    // be the relative number of times where the observed value for the metric from that strategy was higher than the observed value from the other strategies
    private Dictionary<string, List<SimulationResult>> _resultsPerStrategy = new();
    private HestonParametersFactory _hestonParametersFactory = new();

    public HestonParameters Parameters { get; set; } = HestonParametersFactory.GetSPY().parameters;
    
    public Dictionary<string, HestonParameters> ParametersPerIndex { get; set; } = HestonParametersFactory.GetAllIndices();
    
    public Dictionary<string, double> FractionalAllocationPerIndex { get; set; } = HestonParametersFactory.GetAllIndices().Keys.ToDictionary(index => index, _ => 0.0);
    
    public Dictionary<string, Dictionary<string, double>> CorrelationMatrix { get; set; } = HestonParametersFactory.GetCorrelationMatrix();

    public List<List<double>> DailyAssetPricesPerSimulation { get; set; } = new();
    
    public bool TestForLongTermGrowth { get; set; }
    public bool TestForTimeToReachGoal { get; set; }
    public bool TestForRetirement { get; set; }
    public bool TestForDips { get; set; }
    public uint NumeberOfIterations { get; set; }
    public SavingsStruct SavingsStruct { get; set; }
    public double LonTermGoal { get; set; }
    public int TimeToReachGoal { get; set; }
    public RetirementParameters RetirementParameters { get; set; } = new();
    
    public SimulationEvaulator SimulationEvaulator { get; set; } = new();
    
    public StrategyFactory StrategyFactory = new();
    
    private SingleSimulation GetSimulationValues(HestonParameters parameters)
    {
        var optionsUtil = new OptionsUtil(parameters, new MathUtil());
        return optionsUtil.HestonSingleSimulation(Parameters);
    }
    
    /*
     *  Use a single instance of hestonparameters to create a single simulation
     *  Use these parameters to instantiate all strategies with instacnes of retiementsimulation parameters
     *  
     */
    public void RunSimulation()
    {
        _resultsPerStrategy = new();
        for(int i = 0; i< NumeberOfIterations; i++)
        {
            var optionsUtil = new OptionsUtil(Parameters, new MathUtil());
            Dictionary<string, SingleSimulation> simulationsPerIndex = new();
            if (FractionalAllocationPerIndex.Values.Count(v => v > 0) == 1)
            {
                var strategyName = FractionalAllocationPerIndex.Keys.First(k => FractionalAllocationPerIndex[k] > 0);
                var parameters = ParametersPerIndex[strategyName];
                simulationsPerIndex = new();
                do
                {
                    simulationsPerIndex[strategyName] =
                        optionsUtil.HestonSingleSimulation(parameters);
                } while (SimulationEvaulator.IsSimulationPassingConstraints(
                             simulationsPerIndex[strategyName]));
                DailyAssetPricesPerSimulation.Add(simulationsPerIndex[strategyName].dailyPrices);
            }
            else
            {
                simulationsPerIndex =
                    optionsUtil.GenerateSimulationsWithCorrelation(ParametersPerIndex,
                        CorrelationMatrix);
            }
            var strategies = StrategyFactory.GetAllStrategies(this, simulationsPerIndex, FractionalAllocationPerIndex, optionsUtil, SavingsStruct);
            foreach (var strategy in strategies)
            {
                var simulationResult = new SimulationResult();
                strategy.PerformStrategy();
                if (TestForLongTermGrowth)
                {
                    simulationResult.LongTermResult = strategy.GetFinalValue();
                    simulationResult.LongTermResultMet = strategy.IsGoalReached(LonTermGoal);
                }
                if (TestForTimeToReachGoal)
                {
                    simulationResult.TimeToReachGoal = strategy.GetTimeToReachGoal(LonTermGoal);
                    simulationResult.TimeToReachGoalMet = strategy.IsGoalReachedInTime(LonTermGoal, TimeToReachGoal);
                }
                if (TestForRetirement)
                {
                    strategy.PerformStrategyInRetirement(RetirementParameters);
                    simulationResult.RetirementResult = strategy.GetChangeInRetitrementPortfolioValue(RetirementParameters);
                    simulationResult.RetirementSucceded = strategy.HasRetirementSucceded(RetirementParameters);
                }

                if (TestForDips)
                {
                    simulationResult.NumberOf50PercentDrops = strategy.GetNumberOfDrops().numberOf50PercentDrops;
                    simulationResult.NumberOf75PercentDrops = strategy.GetNumberOfDrops().numberOf75PercentDrops;
                }
                if (!_resultsPerStrategy.ContainsKey(strategy.ToString()))
                {
                    _resultsPerStrategy[strategy.ToString()] = new List<SimulationResult>();
                }
                _resultsPerStrategy[strategy.ToString()].Add(simulationResult);
            }
        }
    }

    public Dictionary<string, ResultStatistics> EvaluateResults()
    {
        var resultStatistics = new Dictionary<string, ResultStatistics>();
        foreach (var strategy in _resultsPerStrategy.Keys)
        {
            var statistics = new ResultStatistics();
            statistics.SetMeanLongTermResultOfResultsThatDidntReachLongTermGoal(_resultsPerStrategy[strategy]);
            statistics.SetMedianResultOfResultsThatDidntReachLongTermGoal(_resultsPerStrategy[strategy]);
            statistics.SetMedianLongTermResult(_resultsPerStrategy[strategy]);
            statistics.SetMeanLongTermResult(_resultsPerStrategy[strategy]);
            statistics.SetGeometricMeanLongTermResult(_resultsPerStrategy[strategy]);
            statistics.SetStandardDeviationLongTermResult(_resultsPerStrategy[strategy]);
            statistics.SetMedianTimeToReachGoal(_resultsPerStrategy[strategy]);
            statistics.SetMeanTimeToReachGoal(_resultsPerStrategy[strategy]);
            statistics.SetGeometricMeanTimeToReachGoal(_resultsPerStrategy[strategy]);
            statistics.SetStandardDeviationTimeToReachGoal(_resultsPerStrategy[strategy]);
            statistics.SetMeanNumberOf50PercentDrops(_resultsPerStrategy[strategy]);
            statistics.SetMeanNumberOf75PercentDrops(_resultsPerStrategy[strategy]);
            statistics.SetRiskOfRuinInRetirement(_resultsPerStrategy[strategy]);
            statistics.SetMeanRetirementResult(_resultsPerStrategy[strategy]);
            statistics.SetFractionOfSuccessInReachingMoneyGoal(_resultsPerStrategy[strategy]);
            statistics.SetFractionOfSuccessInReachingTimeGoal(_resultsPerStrategy[strategy]);
            statistics.SetDecilesLongTermResult(_resultsPerStrategy[strategy]);
            statistics.SetDecilesTimeToReachGoal(_resultsPerStrategy[strategy]);
            resultStatistics[strategy] = statistics;
        }
        return resultStatistics;
    }
    
}