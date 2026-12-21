using System.Text.Json;
using Microsoft.EntityFrameworkCore;

namespace BugRoom.Data.Seed;

public static class DatabaseSeeder
{
    public static async Task<int> SeedAsync(
        IDbContextFactory<BugRoomDbContext> dbFactory,
        string contentRootPath)
    {
        string filePath = Path.Combine(
            contentRootPath,
            "Data",
            "Seed",
            "challenges.json"
        );

        string json = await File.ReadAllTextAsync(filePath);

        List<ChallengeSeed> challenges =
            JsonSerializer.Deserialize<List<ChallengeSeed>>(json)
            ?? throw new JsonException(
                "Не удалось загрузить список заданий."
            );

        await using var db = await dbFactory.CreateDbContextAsync();

        HashSet<string> knownCodes = await db.Challenges
            .Select(challenge => challenge.Code)
            .ToHashSetAsync();

        foreach (ChallengeSeed seed in challenges)
        {
            if (knownCodes.Add(seed.Code))
            {
                ChallengeEntity entity = seed.ToEntity();

                db.Challenges.Add(entity);
            }
        }

        return await db.SaveChangesAsync();
    }
}