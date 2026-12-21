using BugRoom.Enums;

namespace BugRoom.DTOs;

public class ChallengeDto
{
    public required string Code { get; init; }

    public required string Title { get; init; }

    public required string Category { get; init; }

    public required ChallengeType Kind { get; init; }

    public required Difficulty Difficulty { get; init; }

    public required int BaseXp { get; init; }

    public int? BestXp { get; init; }

    public bool HasActiveRun { get; init; }

    public bool IsSolved => BestXp.HasValue;
}