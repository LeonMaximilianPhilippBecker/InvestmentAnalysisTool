namespace InvestmentAnalysisLibrary;

public class DebtException : Exception
{
    public DebtException(string message) : base(message)
    {
    }
    
    public DebtException(string message, Exception innerException) : base(message, innerException)
    {
    }
    
    public DebtException()
    {
    }
}