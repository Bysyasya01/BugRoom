namespace BugRoom.DTOs;

public class ProfileDto
{
    public required int Id { get; init; }

    public required string Name { get; init; }

    public required string Avatar { get; init; }

    public required int TotalXp { get; init; }

    public required string Rank { get; init; }
}