// OptionsUtil.cs
using InvestmentAnalysisLibrary.Datatypes;
using InvestmentAnalysisLibrary.Util;

namespace InvestmentAnalysisLibrary;

using System;

//TODO: Currently we only use one HestonParameters instance, to get the simulation values.
// We should be able to pass diferent sets parameters alongside the correlation matrix to get the simulation values for each asset
public class OptionsUtil(HestonParameters parameters, MathUtil util)
{
    public SingleSimulation HestonSingleSimulation(HestonParameters parameters)
    {
        var dt = parameters.T / parameters.N;
        var st = new double[parameters.N];
        var vt = new double[parameters.N];

        st[0] = parameters.S0;
        vt[0] = parameters.V0;

        Random rand = new Random();

        for (int i = 1; i < parameters.N; i++)
        {
            var zv = util.GaussianRandom(rand);
            var zs = parameters.Rho * zv + Math.Sqrt(1 - parameters.Rho * parameters.Rho) * util.GaussianRandom(rand);

            var vNext = vt[i - 1] + parameters.Kappa * (parameters.Theta - vt[i - 1]) * dt + parameters.Sigma * Math.Sqrt(vt[i - 1] * dt) * zv;
            vt[i] = Math.Max(vNext, parameters.Epsilon);

            st[i] = st[i - 1] * Math.Exp((parameters.Mu - 0.5 * vt[i - 1]) * dt + Math.Sqrt(vt[i - 1] * dt) * zs);
        }

        double[] volatilities = new double[parameters.N];
        for (int i = 0; i < parameters.N; i++)
        {
            volatilities[i] = Math.Sqrt(vt[i]);
        }

        return new SingleSimulation(st.ToList(), volatilities.ToList());
    }
    
    
     public Dictionary<string, SingleSimulation> GenerateSimulationsWithCorrelation(
        Dictionary<string, HestonParameters> indexParameters,
        Dictionary<string, Dictionary<string, double>> correlationMatrix)
    {
        var indexNames = indexParameters.Keys.ToList();
        int numIndices = indexNames.Count;

        // Validate input sizes
        if (numIndices == 0 || correlationMatrix.Count != numIndices)
        {
            throw new ArgumentException("The size of indexParameters and correlationMatrix must match and be non-empty.");
        }

        // Extract the correlation matrix in numeric form
        double[,] corrMatrix = new double[numIndices, numIndices];
        for (int i = 0; i < numIndices; i++)
        {
            for (int j = 0; j < numIndices; j++)
            {
                corrMatrix[i, j] = correlationMatrix[indexNames[i]][indexNames[j]];
            }
        }

        // Perform Cholesky decomposition for correlation matrix
        var L = util.CholeskyDecomposition(corrMatrix);
        Random rand = new Random();

        // Initialize results container
        var simulations = new Dictionary<string, SingleSimulation>();
        var numSteps = indexParameters.First().Value.N;
        var dt = indexParameters.First().Value.T / numSteps;

        // Prepare for correlated random variables
        var zMatrix = new double[numIndices][]; // Array to store Z samples for each index
        for (int i = 0; i < numIndices; i++)
        {
            zMatrix[i] = new double[numSteps];
        }

        // Generate Z samples (independent Gaussians) and correlate them
        for (int step = 0; step < numSteps; step++)
        {
            double[] independentZ = new double[numIndices];
            for (int i = 0; i < numIndices; i++)
            {
                independentZ[i] = util.GaussianRandom(rand);
            }

            // Correlate the Z samples using Cholesky matrix
            for (int i = 0; i < numIndices; i++)
            {
                zMatrix[i][step] = 0;
                for (int j = 0; j < numIndices; j++)
                {
                    zMatrix[i][step] += L[i, j] * independentZ[j];
                }
            }
        }

        // Perform simulations for each index
        for (int idx = 0; idx < numIndices; idx++)
        {
            var parameters = indexParameters[indexNames[idx]];

            // Arrays for storing S and V values
            var st = new double[parameters.N];
            var vt = new double[parameters.N];
            st[0] = parameters.S0;
            vt[0] = parameters.V0;

            for (int step = 1; step < parameters.N; step++)
            {
                var zv = zMatrix[idx][step];
                var zs = parameters.Rho * zv + Math.Sqrt(1 - parameters.Rho * parameters.Rho) * util.GaussianRandom(rand);

                var vNext = vt[step - 1] + parameters.Kappa * (parameters.Theta - vt[step - 1]) * dt +
                            parameters.Sigma * Math.Sqrt(vt[step - 1] * dt) * zv;
                vt[step] = Math.Max(vNext, parameters.Epsilon);

                st[step] = st[step - 1] * Math.Exp((parameters.Mu - 0.5 * vt[step - 1]) * dt +
                                                  Math.Sqrt(vt[step - 1] * dt) * zs);
            }

            // Calculate volatilities
            double[] volatilities = new double[parameters.N];
            for (int i = 0; i < parameters.N; i++)
            {
                volatilities[i] = Math.Sqrt(vt[i]);
            }

            // Store the simulation result
            simulations[indexNames[idx]] = new SingleSimulation(st.ToList(), volatilities.ToList());
        }

        return simulations;
    }
    
    /**
     * Perform multiple simulations of the Heston model
     * @param parametersList The list of Heston parameters for each asset
     * @param correlationMatrix The correlation matrix of the assets.
     * @param T The time to maturity
     * @param N The number of time steps
     * @return A list of single simulations for each asset
     */
    public List<SingleSimulation> HestonMultipleSimulation(List<HestonParameters> parametersList, double[,] correlationMatrix, double T, int N)
    {
        int nAssets = parametersList.Count;
        double dt = T / N;

        double[,] S = new double[N + 1, nAssets];
        double[,] v = new double[N + 1, nAssets];

        for (int i = 0; i < nAssets; i++)
        {
            S[0, i] = parametersList[i].S0;
            v[0, i] = parametersList[i].V0;
        }

        var L = util.CholeskyDecomposition(correlationMatrix);
        Random rand = new Random();

        for (int t = 1; t <= N; t++)
        {
            double[] Z = new double[nAssets];
            for (int i = 0; i < nAssets; i++)
            {
                Z[i] = util.GaussianRandom(rand);
            }

            Z = util.MultiplyMatrixVector(L, Z);
            double[] dW = new double[nAssets];
            for (int i = 0; i < nAssets; i++)
            {
                dW[i] = Math.Sqrt(dt) * Z[i];
            }

            for (int i = 0; i < nAssets; i++)
            {
                var dWv = parametersList[i].Rho * dW[i] + 
                             Math.Sqrt(1 - parametersList[i].Rho * parametersList[i].Rho) * Math.Sqrt(dt) * util.GaussianRandom(rand);

                v[t, i] = Math.Max(v[t - 1, i] + parametersList[i].Kappa * (parametersList[i].Theta - v[t - 1, i]) * dt +
                                   parametersList[i].Sigma * Math.Sqrt(v[t - 1, i]) * dWv, 0.0025);

                S[t, i] = S[t - 1, i] * Math.Exp((parametersList[i].Mu - 0.5 * v[t - 1, i]) * dt + 
                                                 Math.Sqrt(v[t - 1, i]) * dW[i]);
            }
        }

        return Enumerable.Range(0, N + 1)
            .Select(i => new SingleSimulation(Enumerable.Range(0, nAssets).Select(j => S[i, j]).ToList(),
                                              Enumerable.Range(0, nAssets).Select(j => Math.Sqrt(v[i, j])).ToList()))
            .ToList();
    }
    
    /**
     * Calculate the call option price using the Black-Scholes formula
     * @param S The current stock price
     * @param sigma The volatility of the stock
     * @param K The strike price
     * @param T The time to maturity
     * @return The call option price
     */
    public double CalculateCallOptionPrice(double S, double sigma, double K, double T)
    {
        double d1 = (Math.Log(S / K) + (parameters.R + 0.5 * sigma * sigma) * T) / (sigma * Math.Sqrt(T));
        double d2 = d1 - sigma * Math.Sqrt(T);
        double callPrice = S * util.NormalCdf(d1) - K * Math.Exp(-parameters.R * T) * util.NormalCdf(d2);

        return callPrice;
    }
    
    /**
     * Calculate the call and strike price given a certain delta with Black-Scholes
     * @param S The current stock price
     * @param sigma The volatility of the stock
     * @param T The time to maturity
     * @param delta The delta of the option
     * @return A tuple containing the call option price and the strike price
     */
    public (double callPrice, double K) CalculateCallOptionPriceGivenDelta(double S, double sigma, double T, double delta)
    {
        delta = delta > 1 ? 0.01*delta : delta;
        double d1 = util.InverseNormalCdf(delta);
        double K = S * Math.Exp(-d1 * sigma * Math.Sqrt(T) + (parameters.R + 0.5 * sigma * sigma) * T);

        double d2 = d1 - sigma * Math.Sqrt(T);
        double callPrice = S * util.NormalCdf(d1) - K * Math.Exp(-parameters.R * T) * util.NormalCdf(d2);

        return (callPrice, K);
    }
    
    /**
     * Calculate the put option price using the Black-Scholes formula
     * @param S The current stock price
     * @param sigma The volatility of the stock
     * @param K The strike price
     * @param T The time to maturity
     * @return The put option price
     */
    public double CalculatePutOptionPrice(double S, double sigma, double K, double T)
    {
        double d1 = (Math.Log(S / K) + (parameters.R + 0.5 * sigma * sigma) * T) / (sigma * Math.Sqrt(T));
        double d2 = d1 - sigma * Math.Sqrt(T);
        double putPrice = K * Math.Exp(-parameters.R * T) * util.NormalCdf(-d2) - S * util.NormalCdf(-d1);

        return putPrice;
    }
    
    /**
     * Calculate the dqily prices of an ETN, that tracks the daily returns of an ETF with a certain leverage factor
     * @param etfPrices The daily prices of the underlying
     * @param leverageFactor The leverage factor of the ETN
     * @return The daily prices of the ETN
     */
    public List<double> SimulateLeveragedEtf(List<double> etfPrices, short leverageFactor)
    {
        double[] dailyReturns = new double[etfPrices.Count - 1];
        for (int i = 0; i < etfPrices.Count - 1; i++)
        {
            dailyReturns[i] = (etfPrices[i + 1] / etfPrices[i] - 1);
        }

        double[] leveragedReturns = new double[dailyReturns.Length];
        for (int i = 0; i < dailyReturns.Length; i++)
        {
            leveragedReturns[i] = leverageFactor * dailyReturns[i];
        }

        double[] leveragedEtfPrices = new double[etfPrices.Count];
        leveragedEtfPrices[0] = etfPrices[0];

        for (int i = 1; i < leveragedReturns.Length + 1; i++)
        {
            leveragedEtfPrices[i] = leveragedEtfPrices[i - 1] * (1 + leveragedReturns[i - 1]);
        }

        return leveragedEtfPrices.ToList();
    }

}
