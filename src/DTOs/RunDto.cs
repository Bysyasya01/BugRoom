using BugRoom.Models.Challenges;

namespace BugRoom.DTOs;

public class RunDto
{
    public required int RunId { get; init; }

    public required ChallengeDto Challenge { get; init; }

    public required string Description { get; init; }

    public required string Instruction { get; init; }

    public required List<ChallengeFile> Files { get; init; }

    public required List<FieldDto> Fields { get; init; }

    public List<string> OpenedHints { get; init; } = [];

    public required int HintLimit { get; init; }
}