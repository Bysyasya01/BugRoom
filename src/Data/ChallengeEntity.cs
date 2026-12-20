using BugRoom.Enums;

namespace BugRoom.Data;

public class ChallengeEntity
{
    public required string Code { get; init; }

    public required string Title { get; init; }

    public required string Category { get; init; }

    public required ChallengeType Kind { get; init; }

    public required Difficulty Difficulty { get; init; }

    public required int BaseXp { get; init; }

    public required string Content { get; init; }
}