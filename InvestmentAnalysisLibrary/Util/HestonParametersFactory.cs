using InvestmentAnalysisLibrary.Datatypes;

namespace InvestmentAnalysisLibrary.Util;

public class HestonParametersFactory
{
    
    public static Dictionary<string, Dictionary<string, double>> GetCorrelationMatrix(){
        // Example correlation matrix data
        var correlationMatrix = new Dictionary<string, Dictionary<string, double>>
        {
            { "SPY", new Dictionary<string, double>
                {
                    { "SPY", 1.000000 },
                    { "QQQ", 0.927160 },
                    { "^DJI", 0.954718 },
                    { "INDY", 0.614871 },
                    { "URTH", 0.908993 },
                    { "EEM", 0.747369 },
                    { "IVV", 0.998838 },
                    { "^GDAXI", 0.555707 },
                    { "^N225", 0.185705 },
                    { "^STOXX50E", 0.566400 }
                }
            },
            { "QQQ", new Dictionary<string, double>
                {
                    { "SPY", 0.927160 },
                    { "QQQ", 1.000000 },
                    { "^DJI", 0.814360 },
                    { "INDY", 0.537386 },
                    { "URTH", 0.837249 },
                    { "EEM", 0.706425 },
                    { "IVV", 0.926168 },
                    { "^GDAXI", 0.475009 },
                    { "^N225", 0.154756 },
                    { "^STOXX50E", 0.480837 }
                }
            },
            { "^DJI", new Dictionary<string, double>
                {
                    { "SPY", 0.954718 },
                    { "QQQ", 0.814360 },
                    { "^DJI", 1.000000 },
                    { "INDY", 0.602315 },
                    { "URTH", 0.871926 },
                    { "EEM", 0.711839 },
                    { "IVV", 0.954485 },
                    { "^GDAXI", 0.566452 },
                    { "^N225", 0.192245 },
                    { "^STOXX50E", 0.574030 }
                }
            },
            { "INDY", new Dictionary<string, double>
                {
                    { "SPY", 0.614871 },
                    { "QQQ", 0.537386 },
                    { "^DJI", 0.602315 },
                    { "INDY", 1.000000 },
                    { "URTH", 0.603219 },
                    { "EEM", 0.722582 },
                    { "IVV", 0.615139 },
                    { "^GDAXI", 0.473552 },
                    { "^N225", 0.146626 },
                    { "^STOXX50E", 0.488596 }
                }
            },
            { "URTH", new Dictionary<string, double>
                {
                    { "SPY", 0.908993 },
                    { "QQQ", 0.837249 },
                    { "^DJI", 0.871926 },
                    { "INDY", 0.603219 },
                    { "URTH", 1.000000 },
                    { "EEM", 0.747175 },
                    { "IVV", 0.909374 },
                    { "^GDAXI", 0.596109 },
                    { "^N225", 0.216930 },
                    { "^STOXX50E", 0.609614 }
                }
            },
            { "EEM", new Dictionary<string, double>
                {
                    { "SPY", 0.747369 },
                    { "QQQ", 0.706425 },
                    { "^DJI", 0.711839 },
                    { "INDY", 0.722582 },
                    { "URTH", 0.747175 },
                    { "EEM", 1.000000 },
                    { "IVV", 0.747707 },
                    { "^GDAXI", 0.541628 },
                    { "^N225", 0.200797 },
                    { "^STOXX50E", 0.565800 }
                }
            },
            { "IVV", new Dictionary<string, double>
                {
                    { "SPY", 0.998838 },
                    { "QQQ", 0.926168 },
                    { "^DJI", 0.954485 },
                    { "INDY", 0.615139 },
                    { "URTH", 0.909374 },
                    { "EEM", 0.747707 },
                    { "IVV", 1.000000 },
                    { "^GDAXI", 0.555766 },
                    { "^N225", 0.188409 },
                    { "^STOXX50E", 0.566902 }
                }
            },
            { "^GDAXI", new Dictionary<string, double>
                {
                    { "SPY", 0.555707 },
                    { "QQQ", 0.475009 },
                    { "^DJI", 0.566452 },
                    { "INDY", 0.473552 },
                    { "URTH", 0.596109 },
                    { "EEM", 0.541628 },
                    { "IVV", 0.555766 },
                    { "^GDAXI", 1.000000 },
                    { "^N225", 0.281815 },
                    { "^STOXX50E", 0.955627 }
                }
            },
            { "^N225", new Dictionary<string, double>
                {
                    { "SPY", 0.185705 },
                    { "QQQ", 0.154756 },
                    { "^DJI", 0.192245 },
                    { "INDY", 0.146626 },
                    { "URTH", 0.216930 },
                    { "EEM", 0.200797 },
                    { "IVV", 0.188409 },
                    { "^GDAXI", 0.281815 },
                    { "^N225", 1.000000 },
                    { "^STOXX50E", 0.291994 }
                }
            },
            { "^STOXX50E", new Dictionary<string, double>
                {
                    { "SPY", 0.566400 },
                    { "QQQ", 0.480837 },
                    { "^DJI", 0.574030 },
                    { "INDY", 0.488596 },
                    { "URTH", 0.609614 },
                    { "EEM", 0.565800 },
                    { "IVV", 0.566902 },
                    { "^GDAXI", 0.955627 },
                    { "^N225", 0.291994 },
                    { "^STOXX50E", 1.000000 }
                }
            }
        };

        return correlationMatrix;
    }

    public static Dictionary<string, HestonParameters> GetAllIndices()
    {
        var indices = new List<(string index, HestonParameters parameters)>
        {
            GetSPY(),
            GetQQQ(),
            GetDJI(),
            GetDax(),
            GetN225(),
            GetWorld(),
            GetEEM(),
            GetIndy(),
            GetIVV(),
            GetStoxx50E()
        };
        var dictionary = new Dictionary<string, HestonParameters>();
        foreach (var (index, parameters) in indices)
        {
            dictionary.Add(index, parameters);
        }

        return dictionary;
    }
    
    public static (string index, HestonParameters parameters) GetSPY()
    {
        
        var parameters = new HestonParameters(S0: 534, V0: 0.03, Rho: -0.5, Kappa: 2, Theta: 0.0324,
            Sigma: 0.4, Mu: 0.1, R: 0.03, T: 10, N: 3600, Epsilon:0.0025);
        return ("SPY", parameters);
    }
    
    public static (string index, HestonParameters parameters) GetIVV()
    {
        var parameters = new HestonParameters(S0: 534, V0: 0.03, Rho: -0.5, Kappa: 2, Theta: 0.0324,
            Sigma: 0.4, Mu: 0.1, R: 0.03, T: 10, N: 3600, Epsilon:0.0025);
        return ("IVV", parameters);
    }
    
    public static (string index, HestonParameters parameters) GetIndy()
    {
        var parameters = new HestonParameters(S0: 534, V0: 0.03, Rho: -0.5, Kappa: 2, Theta: 0.0324,
            Sigma: 0.4, Mu: 0.1, R: 0.03, T: 10, N: 3600, Epsilon:0.0025);
        return ("INDY", parameters);
    }
    
    public static (string index, HestonParameters parameters) GetStoxx50E()
    {
        var parameters = new HestonParameters(S0: 534, V0: 0.03, Rho: -0.5, Kappa: 2, Theta: 0.0324,
            Sigma: 0.4, Mu: 0.1, R: 0.03, T: 10, N: 3600, Epsilon:0.0025);
        return ("^STOXX50E", parameters);
    }
    
    public static (string index, HestonParameters parameters) GetQQQ()
    {
        var parameters = new HestonParameters(S0: 534, V0: 0.03, Rho: -0.5, Kappa: 2, Theta: 0.0324,
            Sigma: 0.4, Mu: 0.1, R: 0.03, T: 10, N: 3600, Epsilon:0.0025);
        return ("QQQ", parameters);
    }
    
    public static (string index, HestonParameters parameters) GetDJI()
    {
        var parameters = new HestonParameters(S0: 534, V0: 0.03, Rho: -0.5, Kappa: 2, Theta: 0.0324,
            Sigma: 0.4, Mu: 0.1, R: 0.03, T: 10, N: 300, Epsilon:0.0025);
        return ("^DJI", parameters);
    }
    
    public static (string index, HestonParameters parameters) GetDax()
    {
        var parameters = new HestonParameters(S0: 534, V0: 0.03, Rho: -0.5, Kappa: 2, Theta: 0.0324,
            Sigma: 0.4, Mu: 0.1, R: 0.03, T: 10, N: 3600, Epsilon:0.0025);
        return ("^GDAXI", parameters);
    }
    
    public static (string index, HestonParameters parameters) GetN225()
    {
        var parameters = new HestonParameters(S0: 534, V0: 0.03, Rho: -0.5, Kappa: 2, Theta: 0.0324,
            Sigma: 0.4, Mu: 0.1, R: 0.03, T: 10, N: 3600, Epsilon:0.0025);
        return ("^N225", parameters);
    }
    
    public static (string index, HestonParameters parameters) GetWorld()
    {
        var parameters = new HestonParameters(S0: 534, V0: 0.03, Rho: -0.5, Kappa: 2, Theta: 0.0324,
            Sigma: 0.4, Mu: 0.1, R: 0.03, T: 10, N: 3600, Epsilon:0.0025);
        return ("URTH", parameters);
    }
    
    public static (string index, HestonParameters parameters) GetEEM()
    {
        var parameters = new HestonParameters(S0: 534, V0: 0.03, Rho: -0.5, Kappa: 2, Theta: 0.0324,
            Sigma: 0.4, Mu: 0.1, R: 0.03, T: 10, N: 3600, Epsilon:0.0025);
        return ("EEM", parameters);
    }
}