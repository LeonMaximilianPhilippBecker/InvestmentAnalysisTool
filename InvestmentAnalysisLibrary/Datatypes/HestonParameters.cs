namespace InvestmentAnalysisLibrary.Datatypes;

/**
 * Represents the parameters for the Heston model
 * @param S0 The initial stock price
 * @param V0 The initial volatility
 * @param Rho The correlation between the stock price and volatility
 * @param Kappa The mean reversion rate
 * @param Theta The long-term average volatility
 * @param Sigma The volatility of the volatility
 * @param Mu The drift of the stock price
 * @param R The risk-free rate
 * @param T The time to maturity
 * @param N The number of time steps
 * @param Epsilon The minimum volatility
 */
public class HestonParameters
{
    public virtual double S0 { get; set; } 
    public virtual double V0 { get; set; }
    public virtual double Rho { get; set; }
    public virtual double Kappa { get; set; }
    public virtual double Theta { get; set; }
    public virtual double Sigma { get; set; }
    public virtual double Mu { get; set; }
    public virtual double R { get; set; }
    public virtual double T { get; set; }
    public virtual int N { get; set; }
    public virtual double Epsilon { get; set; }

    public HestonParameters()
    {
        
    }
    
    public HestonParameters(double S0, double V0, double Rho, double Kappa, double Theta, double Sigma, double Mu, double R, double T, int N, double Epsilon)
    {
        this.S0 = S0;
        this.V0 = V0;
        this.Rho = Rho;
        this.Kappa = Kappa;
        this.Theta = Theta;
        this.Sigma = Sigma;
        this.Mu = Mu;
        this.R = R;
        this.T = T;
        this.N = N;
        this.Epsilon = Epsilon;
    }
}

public class HestonParametersBuilder
{
    private double _S0;
    private double _V0;
    private double _Rho;
    private double _Kappa;
    private double _Theta;
    private double _Sigma;
    private double _Mu;
    private double _R;
    private double _T;
    private int _N;
    private double _Epsilon;

    public HestonParametersBuilder SetS0(double S0)
    {
        _S0 = S0;
        return this;
    }

    public HestonParametersBuilder SetV0(double V0)
    {
        _V0 = V0;
        return this;
    }

    public HestonParametersBuilder SetRho(double Rho)
    {
        _Rho = Rho;
        return this;
    }

    public HestonParametersBuilder SetKappa(double Kappa)
    {
        _Kappa = Kappa;
        return this;
    }

    public HestonParametersBuilder SetTheta(double Theta)
    {
        _Theta = Theta;
        return this;
    }

    public HestonParametersBuilder SetSigma(double Sigma)
    {
        _Sigma = Sigma;
        return this;
    }

    public HestonParametersBuilder SetMu(double Mu)
    {
        _Mu = Mu;
        return this;
    }

    public HestonParametersBuilder SetR(double R)
    {
        _R = R;
        return this;
    }

    public HestonParametersBuilder SetT(double T)
    {
        _T = T;
        return this;
    }

    public HestonParametersBuilder SetN(int N)
    {
        _N = N;
        return this;
    }

    public HestonParametersBuilder SetEpsilon(double Epsilon)
    {
        _Epsilon = Epsilon;
        return this;
    }

    public HestonParameters Build()
    {
        return new HestonParameters(_S0, _V0, _Rho, _Kappa, _Theta, _Sigma, _Mu, _R, _T, _N, _Epsilon);
    }
}