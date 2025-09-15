using InvestmentAnalysisLibrary.Datatypes;
using InvestmentAnalysisLibrary.Strategies;

namespace InvestmentAnalysisLibrary.Util;


public class StrategyFactory(/*int initialMonthlySavings, int monthlySavingsIncrease, int incrementRythmInMonths, int decrementPerIteration, int initialInvestment*/)
{
    /* There should be a new GetAllStrategies method. It takes 
        1. a dictionary with the index names and the simulationvalues
        2. a dictionary with the index name and its fraction of the portfolio
        3. The other things seen before.
        
        It should determine the monthly savings and so on, that will be allocated to each index
        And from, that make up multiple strategies, that then form a "combined strategy"
    */
    public HashSet<string> ViableStrategies { get; set; } = new();
    
    public List<IStrategy> GetAllStrategies(MonteCarloSimulator simulator, Dictionary<string, SingleSimulation> simulationValuesPerIndex, 
        Dictionary<string, double> fractionalAllocationPerIndex, OptionsUtil optionsUtil, SavingsStruct savingsStruct)
    {
        if (fractionalAllocationPerIndex.Values.Sum() != 1)
        {
            throw new ArgumentException("The sum of the fractional allocations must be 1");
        }

        if (fractionalAllocationPerIndex.Values.Count(v => v > 0) == 1)
        {
            var singleSimulation = simulationValuesPerIndex.Where(p => fractionalAllocationPerIndex[p.Key] > 0).Select(p => p.Value).First();
            return GetAllStrategies(simulator, singleSimulation, optionsUtil, savingsStruct);
        }
        
        List<(double, List<IStrategy>)> strategies = new();
        foreach (var pair in simulationValuesPerIndex.Where(p => fractionalAllocationPerIndex[p.Key] > 0))
        {
            var fractionalSavingsStruct = savingsStruct.GetFractionalSavingsStruct(fractionalAllocationPerIndex[pair.Key]);
            strategies.Add((fractionalAllocationPerIndex[pair.Key], GetAllStrategies(simulator, pair.Value, optionsUtil, fractionalSavingsStruct)));
        }

        List<IStrategy> combinedStrategies = new();
        for (int i = 0; i < strategies.First().Item2.Count; i++)
        {
            //List<(double, IStrategy)> combinedStrategy = 
            List<IStrategy> combinedStrategy = new();

            for (int j = 1; j < strategies.Count; j++)
            {
                //combinedStrategy.Add((strategies[j].Item1, strategies[j].Item2[i]));
                combinedStrategy.Add(strategies[j].Item2[i]);
            }
            combinedStrategies.Add(new CombinedStrategy(combinedStrategy));
        }

        return combinedStrategies.Where(s => ViableStrategies.Any(str => s.ToString().StartsWith(str))).ToList();
    }
    
    public List<IStrategy> GetAllStrategies(MonteCarloSimulator simulator, SingleSimulation simulationValues, OptionsUtil optionsUtil, SavingsStruct savingsStruct)
    {
        var strategies = new List<IStrategy>();
        strategies.AddRange(GetCoveredCallStrategies(simulator, simulationValues, optionsUtil, savingsStruct));
        strategies.Add(GetAntiStrategy(simulator, simulationValues, optionsUtil,savingsStruct));
        strategies.AddRange(GetLeveragedBuyAndHoldStrategies(simulator, simulationValues, optionsUtil, savingsStruct));
        strategies.AddRange(GetLeapsRollOverStrategies(simulator, simulationValues, optionsUtil, savingsStruct));
        strategies.Add(GetPoorMansCoveredCallStrategy(simulator, simulationValues, optionsUtil, savingsStruct));
        strategies.AddRange(GetMeanReversionWithLeapsStrategies(simulator, simulationValues, optionsUtil, savingsStruct));
        strategies.AddRange(GetDeleverageStrategies(simulator, simulationValues, optionsUtil, savingsStruct));
        return strategies.Where(s => ViableStrategies.Any(str => s.ToString().StartsWith(str))).ToList();
    }
    
    private List<DeleverageStrategy> GetDeleverageStrategies(MonteCarloSimulator simulator, SingleSimulation simulationValues, OptionsUtil optionsUtil, SavingsStruct savingsStruct)
    {
        var delveargeStrategies = new List<DeleverageStrategy>();
        delveargeStrategies.Add(
            new DeleverageStrategy(simulationValues, optionsUtil, 5, 1, simulator.LonTermGoal / 2)
            {
                InitialMonthlySavings = savingsStruct.InitialMonthlySavings,
                MonthlySavingsIncrease = savingsStruct.MonthlySavingsIncrease,
                IncrementRythmInMonths = savingsStruct.IncrementRythmInMonths,
                DecrementPerIteration = savingsStruct.DecrementPerIteration,
                InitialInvestment = savingsStruct.InitialInvestment,
                RetirementParameters = simulator.RetirementParameters
            });
        delveargeStrategies.Add(
            new DeleverageStrategy(simulationValues, optionsUtil, 5, 2, simulator.LonTermGoal / 2)
            {
                InitialMonthlySavings = savingsStruct.InitialMonthlySavings,
                MonthlySavingsIncrease = savingsStruct.MonthlySavingsIncrease,
                IncrementRythmInMonths = savingsStruct.IncrementRythmInMonths,
                DecrementPerIteration = savingsStruct.DecrementPerIteration,
                InitialInvestment = savingsStruct.InitialInvestment,
                RetirementParameters = simulator.RetirementParameters
            });
        delveargeStrategies.Add(
            new DeleverageStrategy(simulationValues, optionsUtil, 3, 1, simulator.LonTermGoal / 2)
            {
                InitialMonthlySavings = savingsStruct.InitialMonthlySavings,
                MonthlySavingsIncrease = savingsStruct.MonthlySavingsIncrease,
                IncrementRythmInMonths = savingsStruct.IncrementRythmInMonths,
                DecrementPerIteration = savingsStruct.DecrementPerIteration,
                InitialInvestment = savingsStruct.InitialInvestment,
                RetirementParameters = simulator.RetirementParameters
            });
        delveargeStrategies.Add(
            new DeleverageStrategy(simulationValues, optionsUtil, 5, 1, simulator.LonTermGoal * 0.666)
            {
                InitialMonthlySavings = savingsStruct.InitialMonthlySavings,
                MonthlySavingsIncrease = savingsStruct.MonthlySavingsIncrease,
                IncrementRythmInMonths = savingsStruct.IncrementRythmInMonths,
                DecrementPerIteration = savingsStruct.DecrementPerIteration,
                InitialInvestment = savingsStruct.InitialInvestment,
                RetirementParameters = simulator.RetirementParameters
            });
        delveargeStrategies.Add(
            new DeleverageStrategy(simulationValues, optionsUtil, 5, 1, simulator.LonTermGoal * 0.75)
            {
                InitialMonthlySavings = savingsStruct.InitialMonthlySavings,
                MonthlySavingsIncrease = savingsStruct.MonthlySavingsIncrease,
                IncrementRythmInMonths = savingsStruct.IncrementRythmInMonths,
                DecrementPerIteration = savingsStruct.DecrementPerIteration,
                InitialInvestment = savingsStruct.InitialInvestment,
                RetirementParameters = simulator.RetirementParameters
            });
        return delveargeStrategies;
    }
    
    private List<CoveredCallStrategy> GetCoveredCallStrategies(MonteCarloSimulator simulator, SingleSimulation simulationValues, OptionsUtil optionsUtil, SavingsStruct savingsStruct)
    {
        uint delta = 30;
        uint dte = 30;
        short leverage = 1;
        var coveredCallStrategies = new List<CoveredCallStrategy>();
        for (int i = 0; i < 1; i++)
        {
            for (int j = 0; j < 5; j++)
            {
                coveredCallStrategies.Add(
                        new CoveredCallStrategy(simulationValues, optionsUtil, delta + (uint)i*5, dte, (short) (leverage + j * 1))
                        {
                            InitialMonthlySavings = savingsStruct.InitialMonthlySavings,
                            MonthlySavingsIncrease = savingsStruct.MonthlySavingsIncrease,
                            IncrementRythmInMonths = savingsStruct.IncrementRythmInMonths,
                            DecrementPerIteration = savingsStruct.DecrementPerIteration,
                            InitialInvestment = savingsStruct.InitialInvestment,
                            RetirementParameters = simulator.RetirementParameters
                        }
                    );
            }
        }
        return coveredCallStrategies;
    }
    
    private List<MeanReversionWithLeapsStrategy> GetMeanReversionWithLeapsStrategies(MonteCarloSimulator simulator,
        SingleSimulation simulationValues, OptionsUtil optionsUtil, SavingsStruct savingsStruct)
    {
        var meanReversionWithLeapsStrategies = new List<MeanReversionWithLeapsStrategy>();
        var relativeLeapsExposures = new List<List<double>>
        {
            new(){0.2, 0.6, 1.0},
            new(){0.4, 0.7, 1.0},
            new(){0.4, 1.0},
            new(){0.6, 0.8, 1.0},
            new(){0.6, 1.0},
            new(){0.8, 0.9, 1.0}
        };
        uint delta = 70;
        foreach (var rLeapsExposures in relativeLeapsExposures)
        {
            var meanReversionWithLeapsStrategy = GetMeanReversionWithLeapsStrategy(simulator, simulationValues, delta, optionsUtil, rLeapsExposures,savingsStruct);
            meanReversionWithLeapsStrategies.Add(meanReversionWithLeapsStrategy);
        }

        return meanReversionWithLeapsStrategies;
    }
    
    private List<LeapsRollOverStrategy> GetLeapsRollOverStrategies(MonteCarloSimulator simulator,
        SingleSimulation simulationValues, OptionsUtil optionsUtil, SavingsStruct savingsStruct)
    {
        var leapsRollOverStrategies = new List<LeapsRollOverStrategy>();
        uint initialDelta = 60;
        uint initialDte = 540;
        while(initialDelta <= 90)
        {
            var leapsRollOverStrategy = GetLeapsRollOverStrategy(simulator, simulationValues, initialDelta, initialDelta, optionsUtil, savingsStruct);
            leapsRollOverStrategies.Add(leapsRollOverStrategy);
            initialDelta += 10;
        }
        leapsRollOverStrategies.Add(GetLeapsRollOverStrategy(simulator, simulationValues, 99, 540, optionsUtil, savingsStruct));
        return leapsRollOverStrategies;
    }
    
    private List<LeveragedBuyAndHoldStrategy> GetLeveragedBuyAndHoldStrategies(MonteCarloSimulator simulator,
        SingleSimulation simulationValues, OptionsUtil optionsUtil, SavingsStruct savingsStruct)
    {
        var leveragedBuyAndHoldStrategies = new List<LeveragedBuyAndHoldStrategy>();
        for(short i = 1; i <= 5; i++)
        {
            var leveragedBuyAndHoldStrategy = GetLeveragedBuyAndHoldStrategy(simulator, simulationValues, i, optionsUtil, savingsStruct);
            leveragedBuyAndHoldStrategies.Add(leveragedBuyAndHoldStrategy);
        }

        return leveragedBuyAndHoldStrategies;
    }
    
    private MeanReversionWithLeapsStrategy GetMeanReversionWithLeapsStrategy(MonteCarloSimulator simulator,
        SingleSimulation simulationValues, uint delta, OptionsUtil optionsUtil, List<double> relativeLeapsExposures, SavingsStruct savingsStruct)
    {
        var meanReversionWithLeapsStrategy = new MeanReversionWithLeapsStrategy(simulationValues, optionsUtil, delta, relativeLeapsExposures)
        {
            InitialMonthlySavings = savingsStruct.InitialMonthlySavings,
            MonthlySavingsIncrease = savingsStruct.MonthlySavingsIncrease,
            IncrementRythmInMonths = savingsStruct.IncrementRythmInMonths,
            DecrementPerIteration = savingsStruct.DecrementPerIteration,
            InitialInvestment = savingsStruct.InitialInvestment,
            RetirementParameters = simulator.RetirementParameters
        };
        return meanReversionWithLeapsStrategy;
    }
    
    private LeapsRollOverStrategy GetLeapsRollOverStrategy(MonteCarloSimulator simulator,
        SingleSimulation simulationValues, uint delta, uint dte, OptionsUtil optionsUtil, SavingsStruct savingsStruct)
    {
        var leapsRollOverStrategy = new LeapsRollOverStrategy(simulationValues, optionsUtil, delta, dte)
        {
            InitialMonthlySavings = savingsStruct.InitialMonthlySavings,
            MonthlySavingsIncrease = savingsStruct.MonthlySavingsIncrease,
            IncrementRythmInMonths = savingsStruct.IncrementRythmInMonths,
            DecrementPerIteration = savingsStruct.DecrementPerIteration,
            InitialInvestment = savingsStruct.InitialInvestment,
            RetirementParameters = simulator.RetirementParameters
        };
        return leapsRollOverStrategy;
    }
    
    private LeveragedBuyAndHoldStrategy GetLeveragedBuyAndHoldStrategy(MonteCarloSimulator simulator,
        SingleSimulation simulationValues, short leverage, OptionsUtil optionsUtil, SavingsStruct savingsStruct)
    {
        var leveragedBuyAndHoldStrategy =
            new LeveragedBuyAndHoldStrategy(simulationValues, optionsUtil, leverage)
            {
                InitialMonthlySavings = savingsStruct.InitialMonthlySavings,
                MonthlySavingsIncrease = savingsStruct.MonthlySavingsIncrease,
                IncrementRythmInMonths = savingsStruct.IncrementRythmInMonths,
                DecrementPerIteration = savingsStruct.DecrementPerIteration,
                InitialInvestment = savingsStruct.InitialInvestment,
                RetirementParameters = simulator.RetirementParameters
            };
        return leveragedBuyAndHoldStrategy;
    }
    
    private PoorMansCoveredCallStrategy GetPoorMansCoveredCallStrategy(MonteCarloSimulator simulator,
        SingleSimulation simulationValues,OptionsUtil optionsUtil, SavingsStruct savingsStruct)
    {
        uint delta = 80;
        uint dte = 540;
        var poorMansCoveredCallStrategy = new PoorMansCoveredCallStrategy(simulationValues, optionsUtil, delta, dte)
        {
            InitialMonthlySavings = savingsStruct.InitialMonthlySavings,
            MonthlySavingsIncrease = savingsStruct.MonthlySavingsIncrease,
            IncrementRythmInMonths = savingsStruct.IncrementRythmInMonths,
            DecrementPerIteration = savingsStruct.DecrementPerIteration,
            InitialInvestment = savingsStruct.InitialInvestment,
            RetirementParameters = simulator.RetirementParameters,
        };
        return poorMansCoveredCallStrategy;
    }

    private AntiStrategy GetAntiStrategy(MonteCarloSimulator simulator, SingleSimulation simulationValues, OptionsUtil optionsUtil, SavingsStruct savingsStruct)
    {
        var antiStrategy = new AntiStrategy(simulationValues, optionsUtil)
        {
            InitialMonthlySavings = savingsStruct.InitialMonthlySavings,
            MonthlySavingsIncrease = savingsStruct.MonthlySavingsIncrease,
            IncrementRythmInMonths = savingsStruct.IncrementRythmInMonths,
            DecrementPerIteration = savingsStruct.DecrementPerIteration,
            InitialInvestment = savingsStruct.InitialInvestment,
            RetirementParameters = simulator.RetirementParameters
        };
        return antiStrategy;
    }
}