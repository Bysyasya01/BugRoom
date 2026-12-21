using BugRoom.Enums;

namespace BugRoom.DTOs;

public class CheckResultDto
{
    public required CheckStatus Status { get; init; }

    public required string Message { get; init; }

    public int? ScoreXp { get; init; }

    public int? AddedXp { get; init; }

    public string? Explanation { get; init; }
}