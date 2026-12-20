using BugRoom.Enums;

namespace BugRoom.Models;

public class Attempt
{
    public int Id { get; private set; }

    public required int RunId { get; init; }

    public required AttemptStep Step { get; init; }

    public required int HintsUsed { get; init; }

    public required bool IsCorrect { get; init; }
}