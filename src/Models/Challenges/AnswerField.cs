namespace BugRoom.Models.Challenges;

public class AnswerField
{
    public required string Key { get; init; }

    public required string Label { get; init; }

    public required string CorrectValue { get; init; }

    public List<AnswerOption> Options { get; init; } = [];
}