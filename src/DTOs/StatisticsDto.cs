namespace BugRoom.DTOs;

public class StatisticsDto
{
    public required int TotalChallenges { get; init; }

    public required int SolvedChallenges { get; init; }

    public required int TotalAttempts { get; init; }

    public required int CorrectAttempts { get; init; }

    public required int HintsUsed { get; init; }
}