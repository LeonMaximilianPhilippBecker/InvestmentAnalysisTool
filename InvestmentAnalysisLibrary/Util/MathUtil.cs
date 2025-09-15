namespace InvestmentAnalysisLibrary.Util;

public class MathUtil
{
    /**
     * Generate a random number from a Gaussian distribution
     * @param rand The random number generator
     * @return A random number from a Gaussian distribution
     */
    public double GaussianRandom(Random rand)
    {
        double u1 = rand.NextDouble();
        double u2 = rand.NextDouble();
        return Math.Sqrt(-2.0 * Math.Log(u1)) * Math.Sin(2.0 * Math.PI * u2);
    }
    
    /**
     * Calculate the Cholesky decomposition of a matrix
     * @param matrix The matrix to decompose
     * @return The lower triangular matrix of the Cholesky decomposition
     */
    public double[,] CholeskyDecomposition(double[,] matrix)
    {
        int n = matrix.GetLength(0);
        double[,] l = new double[n, n];

        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j <= i; j++)
            {
                double sum = 0;

                if (j == i)
                {
                    for (int k = 0; k < j; k++)
                    {
                        sum += l[j, k] * l[j, k];
                    }
                    l[j, j] = Math.Sqrt(matrix[j, j] - sum);
                }
                else
                {
                    for (int k = 0; k < j; k++)
                    {
                        sum += l[i, k] * l[j, k];
                    }
                    l[i, j] = (matrix[i, j] - sum) / l[j, j];
                }
            }
        }

        return l;
    }
  
    /**
     * Calculate the cumulative distribution function of the standard normal distribution
     * @param x The value to calculate the CDF for
     * @return The CDF of the standard normal distribution
     */
    public double NormalCdf(double x)
    {
        return 0.5 * (1.0 + Erf(x / Math.Sqrt(2.0)));
    }
    
   private double Erf(double x)
    {
        // Coefficients for approximation (Abramowitz and Stegun, formula 7.1.26)
        double a1 = 0.254829592;
        double a2 = -0.284496736;
        double a3 = 1.421413741;
        double a4 = -1.453152027;
        double a5 = 1.061405429;
        double p = 0.3275911;

        // Save the sign of x
        int sign = x < 0 ? -1 : 1;
        x = Math.Abs(x);

        // Compute the approximation
        double t = 1.0 / (1.0 + p * x);
        double y = 1.0 - (((((a5 * t + a4) * t) + a3) * t + a2) * t + a1) * t * Math.Exp(-x * x);

        return sign * y; // Restore the sign
    }

    /**
     * Calculate the inverse of the cumulative distribution function of the standard normal distribution
     * @param p The probability to calculate the inverse CDF for
     * @return The inverse CDF of the standard normal distribution
     */
    private double Erf2(double x)
    {
        // Approximation of the error function (Erf)
        double t = 1.0 / (1.0 + 0.5 * Math.Abs(x));
        double tau = t * Math.Exp(-x * x - 1.26551223 +
                                  t * (1.00002368 +
                                       t * (0.37409196 +
                                            t * (0.09678418 +
                                                 t * (-0.18628806 +
                                                      t * (0.27886807 +
                                                           t * (-1.13520398 +
                                                                t * (1.48851587 +
                                                                    t * (-0.82215223 +
                                                                        t * 0.17087277)))))))));
        return x >= 0 ? 1 - tau : tau - 1;
    }

    /**
     * Calculate the inverse of the cumulative distribution function of the standard normal distribution
     * @param p The probability to calculate the inverse CDF for
     * @return The inverse CDF of the standard normal distribution
     */
    public double InverseNormalCdf(double p)
    {
        if (p <= 0.0 || p >= 1.0)
        {
            throw new ArgumentException("p must be in range (0,1)");
        }

        // Coefficients in rational approximations
        double[] a = { -3.969683028665376e+01,  2.209460984245205e+02,
            -2.759285104469687e+02,  1.383577518672690e+02,
            -3.066479806614716e+01,  2.506628277459239e+00 };

        double[] b = { -5.447609879822406e+01,  1.615858368580409e+02,
            -1.556989798598866e+02,  6.680131188771972e+01,
            -1.328068155288572e+01 };

        double[] c = { -7.784894002430293e-03, -3.223964580411365e-01,
            -2.400758277161838e+00, -2.549732539343734e+00,
            4.374664141464968e+00,  2.938163982698783e+00 };

        double[] d = { 7.784695709041462e-03, 3.224671290700398e-01,
            2.445134137142996e+00,  3.754408661907416e+00 };

        double q, r;

        if (p < 0.02425)
        {
            q = Math.Sqrt(-2 * Math.Log(p));
            return (((((c[0] * q + c[1]) * q + c[2]) * q + c[3]) * q + c[4]) * q + c[5]) /
                   ((((d[0] * q + d[1]) * q + d[2]) * q + d[3]) * q + 1);
        }

        if (p > 1 - 0.02425)
        {
            q = Math.Sqrt(-2 * Math.Log(1 - p));
            return -(((((c[0] * q + c[1]) * q + c[2]) * q + c[3]) * q + c[4]) * q + c[5]) /
                   ((((d[0] * q + d[1]) * q + d[2]) * q + d[3]) * q + 1);
        }

        q = p - 0.5;
        r = q * q;
        return (((((a[0] * r + a[1]) * r + a[2]) * r + a[3]) * r + a[4]) * r + a[5]) * q /
               (((((b[0] * r + b[1]) * r + b[2]) * r + b[3]) * r + b[4]) * r + 1);
    }
    
    public double[] MultiplyMatrixVector(double[,] matrix, double[] vector)
    {
        int n = matrix.GetLength(0);
        double[] result = new double[n];

        for (int i = 0; i < n; i++)
        {
            result[i] = 0;
            for (int j = 0; j < n; j++)
            {
                result[i] += matrix[i, j] * vector[j];
            }
        }

        return result;
    }
}