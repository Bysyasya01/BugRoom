namespace BugRoom.Models.Challenges;

public class ChallengeFile
{
    public required string Name { get; init; }

    public required List<string> Lines { get; init; }
}