using System.Text.Json;
using System.Text.Json.Serialization;
using BugRoom.Enums;
using BugRoom.Models.Challenges;

namespace BugRoom.Data.Seed;

public class ChallengeSeed
{
    public required string Code { get; init; }

    public required string Title { get; init; }

    public required string Category { get; init; }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public required ChallengeType Kind { get; init; }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public required Difficulty Difficulty { get; init; }

    public required int BaseXp { get; init; }

    public required ChallengeContent Content { get; init; }

    public ChallengeEntity ToEntity()
    {
        return new ChallengeEntity
        {
            Code = this.Code,
            Title = this.Title,
            Category = this.Category,
            Kind = this.Kind,
            Difficulty = this.Difficulty,
            BaseXp = this.BaseXp,
            Content = JsonSerializer.Serialize(this.Content)
        };
    }
}