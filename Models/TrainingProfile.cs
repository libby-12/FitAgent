namespace FitAgent.Models;

public class TrainingProfile
{
    public int Age { get; init; }
    public required string Experience { get; init; }
    public required string MainGoal { get; init; }
    public string[] Limitations { get; init; } = [];
    public string? OtherDetails { get; init; }
    public decimal? WeightKg { get; init; }
}
