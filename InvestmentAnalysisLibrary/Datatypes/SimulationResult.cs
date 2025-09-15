namespace InvestmentAnalysisLibrary.Datatypes;

public class SimulationResult
{
    public double? LongTermResult { get; set; }
    public uint? TimeToReachGoal { get; set; }
    public bool?  LongTermResultMet { get; set; }
    public bool? TimeToReachGoalMet { get; set; }
    public uint? NumberOf50PercentDrops { get; set; }
    public uint? NumberOf75PercentDrops { get; set; }
    public bool? RetirementSucceded { get; set; }
    public double? RetirementResult { get; set; }
    
}