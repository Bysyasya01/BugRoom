using BugRoom.Models.Challenges;

namespace BugRoom.DTOs;

public class FieldDto
{
    public required string Key { get; init; }

    public required string Label { get; init; }

    public List<AnswerOption> Options { get; init; } = [];
}