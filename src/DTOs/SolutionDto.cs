namespace BugRoom.DTOs;

public class SolutionDto
{
    public string? SelectedFile { get; init; }

    public int? SelectedLine { get; init; }

    public Dictionary<string, string> Answers { get; init; } = new Dictionary<string, string>();
}