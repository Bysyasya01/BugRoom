namespace BugRoom.Models.Challenges;

public class ChallengeContent
{
    public required string Description { get; init; }

    public required string Instruction { get; init; }

    public required List<ChallengeFile> Files { get; init; }

    public required string CorrectFile { get; init; }

    public required int CorrectLine { get; init; }

    public required List<AnswerField> Fields { get; init; }

    public List<string> Hints { get; init; } = [];

    public required string Explanation { get; init; }
}