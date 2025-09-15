namespace InvestmentAnalysisLibrary.Datatypes;

public class ResultStatistics
{
    //TODO ADD a list with a few samples, that show how our the monthly values of our portfolio (while active and in retirement)
    public double MedianResultOfResultsThatDidntReachLongTermGoal { get; set; }
    public double MeanLongTermResultOfResultsThatDidntReachLongTermGoal { get; set; }
    public double MedianLongTermResult { get; set; }
    public double MeanLongTermResult { get; set; }
    public double GeometricMeanLongTermResult { get; set; }
    public double StandardDeviationLongTermResult { get; set; }
    public double MedianTimeToReachGoal { get; set; }
    public double MeanTimeToReachGoal { get; set; }
    public double GeometricMeanTimeToReachGoal { get; set; }
    public double StandardDeviationTimeToReachGoal { get; set; }
    public double MeanNumberOf50PercentDrops { get; set; }
    public double MeanNumberOf75PercentDrops { get; set; }
    public double RiskOfRuinInRetirement { get; set; }
    public double MeanRetirementResult { get; set; }
    public double FractionOfSuccessInReachingMoneyGoal { get; set; }
    public double FractionOfSuccessInReachingTimeGoal { get; set; }
    public List<double> DecilesLongTermResult { get; set; }
    public List<double> DecilesTimeToReachGoal { get; set; }
    
    public void SetMedianResultOfResultsThatDidntReachLongTermGoal(List<SimulationResult> results)
    {
        var orderedResults = results.Where(result => result.LongTermResultMet == false).OrderBy(result => result.LongTermResult).ToList();
        if (orderedResults.Count == 0)
        {
            MedianResultOfResultsThatDidntReachLongTermGoal = 0;
            return;
        }
        MedianResultOfResultsThatDidntReachLongTermGoal = orderedResults[orderedResults.Count / 2].LongTermResult ?? 0;
    }
    
    public void SetMeanLongTermResultOfResultsThatDidntReachLongTermGoal(List<SimulationResult> results)
    {
        if (!results.Where(result => result.LongTermResultMet == false).ToList().Any())
        {
            MeanLongTermResultOfResultsThatDidntReachLongTermGoal = 0;
            return;
        }
        MeanLongTermResultOfResultsThatDidntReachLongTermGoal = results.Where(result => result.LongTermResultMet == false).Average(result => result.LongTermResult ?? 0);
    }
    
    public void SetMedianLongTermResult(List<SimulationResult> results)
    {
        var orderedResults = results.OrderBy(result => result.LongTermResult).ToList();
        MedianLongTermResult = orderedResults[results.Count / 2].LongTermResult ?? 0;
    }
    
    public void SetMeanLongTermResult(List<SimulationResult> results)
    {
        MeanLongTermResult = results.Average(result => result.LongTermResult ?? 0);
    }
    
    public void SetGeometricMeanLongTermResult(List<SimulationResult> results)
    {
        GeometricMeanLongTermResult = Math.Pow(results.Select(result => result.LongTermResult ?? 1).Aggregate((a, b) => a * b), 1.0 / results.Count);
    }
    
    public void SetStandardDeviationLongTermResult(List<SimulationResult> results)
    {
        StandardDeviationLongTermResult = Math.Sqrt(results.Select(result => result.LongTermResult ?? 0).Select(result => Math.Pow(result - MeanLongTermResult, 2)).Average());
    }
    
    public void SetMedianTimeToReachGoal(List<SimulationResult> results)
    {
        var orderedResults = results.OrderBy(result => result.TimeToReachGoal).ToList();
        MedianTimeToReachGoal = orderedResults[results.Count / 2].TimeToReachGoal ?? 0;
    }
    
    public void SetMeanTimeToReachGoal(List<SimulationResult> results)
    {
        MeanTimeToReachGoal = results.Average(result => result.TimeToReachGoal ?? 0);
    }
    
    public void SetGeometricMeanTimeToReachGoal(List<SimulationResult> results)
    {
        GeometricMeanTimeToReachGoal = Math.Pow(results.Select(result => result.TimeToReachGoal ?? 1).Aggregate((a, b) => a * b), 1.0 / results.Count);
    }
    
    public void SetStandardDeviationTimeToReachGoal(List<SimulationResult> results)
    {
        StandardDeviationTimeToReachGoal = Math.Sqrt(results.Select(result => result.TimeToReachGoal ?? 0).Select(result => Math.Pow(result - MeanTimeToReachGoal, 2)).Average());
    }
    
    public void SetMeanNumberOf50PercentDrops(List<SimulationResult> results)
    {
        MeanNumberOf50PercentDrops = results.Average(result => result.NumberOf50PercentDrops ?? 0);
    }
    
    public void SetMeanNumberOf75PercentDrops(List<SimulationResult > results)
    {
        MeanNumberOf75PercentDrops = results.Average(result => result.NumberOf75PercentDrops ?? 0);
    }
    
    public void SetRiskOfRuinInRetirement(List<SimulationResult> results)
    {
        RiskOfRuinInRetirement = (double) results.Count(result => result.RetirementSucceded == false) / results.Count;
    }
    
    public void SetMeanRetirementResult(List<SimulationResult> results)
    {
        MeanRetirementResult = (double) results.Average(result => result.RetirementResult ?? 0);
    }
    
    public void SetFractionOfSuccessInReachingMoneyGoal(List<SimulationResult> results)
    {
        FractionOfSuccessInReachingMoneyGoal = (double) results.Count(result => result.LongTermResultMet == true) / results.Count;
    }
    
    public void SetFractionOfSuccessInReachingTimeGoal(List<SimulationResult> results)
    {
        FractionOfSuccessInReachingTimeGoal = (double) results.Count(result => result.TimeToReachGoalMet == true) / results.Count;
    }
    
    public void SetDecilesLongTermResult(List<SimulationResult> results)
    {
        DecilesLongTermResult = new List<double>();
        var orderedResults = results.OrderBy(result => result.LongTermResult).ToList();
        for (int i = 1; i < 10; i++)
        {
            DecilesLongTermResult.Add(orderedResults[results.Count * i / 10].LongTermResult ?? 0);
        }
    }
    
    public void SetDecilesTimeToReachGoal(List<SimulationResult> results)
    {
        DecilesTimeToReachGoal = new List<double>();
        var orderedResults = results.OrderBy(result => result.TimeToReachGoal).ToList();
        for (int i = 1; i < 10; i++)
        {
            DecilesTimeToReachGoal.Add(orderedResults[results.Count * i / 10].TimeToReachGoal ?? 0);
        }
    }
}