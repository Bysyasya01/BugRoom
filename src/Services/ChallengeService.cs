using System.Text.Json;
using BugRoom.Data;
using BugRoom.DTOs;
using BugRoom.Enums;
using BugRoom.Models.Challenges;
using Microsoft.EntityFrameworkCore;

namespace BugRoom.Services;

public class ChallengeService
{
    private readonly IDbContextFactory<BugRoomDbContext> _dbFactory;

    public ChallengeService(IDbContextFactory<BugRoomDbContext> dbFactory)
    {
        _dbFactory = dbFactory;
    }

    public async Task<List<ChallengeDto>?> GetChallengesAsync(int profileId)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();

        bool profileExists = await db.Profiles
            .AnyAsync(profile => profile.Id == profileId);

        if (!profileExists)
        {
            return null;
        }

        var runs = db.Runs
            .Where(run => run.ProfileId == profileId);

        return await db.Challenges
            .OrderBy(challenge => challenge.Code)
            .Select(challenge => new ChallengeDto
            {
                Code = challenge.Code,
                Title = challenge.Title,
                Category = challenge.Category,
                Kind = challenge.Kind,
                Difficulty = challenge.Difficulty,
                BaseXp = challenge.BaseXp,

                BestXp = runs
                    .Where(run => run.ChallengeCode == challenge.Code)
                    .Max(run => run.ScoreXp),

                HasActiveRun = runs.Any(run =>
                    run.ChallengeCode == challenge.Code &&
                    run.ScoreXp == null)
            })
            .ToListAsync();
    }

    public ChallengeContent ReadContent(ChallengeEntity entity)
    {
        return JsonSerializer.Deserialize<ChallengeContent>(entity.Content)
            ?? throw new JsonException(
                $"Отсутствует содержимое задания {entity.Code}."
            );
    }

    public Challenge CreateChallenge(
        ChallengeType kind,
        ChallengeContent content)
    {
        return kind switch
        {
            ChallengeType.ConfigurationFix => new ConfigurationFix(content),
            ChallengeType.CodeReview => new CodeReview(content),
            ChallengeType.LogAnalysis => new LogAnalysis(content),

            _ => throw new ArgumentOutOfRangeException(nameof(kind))
        };
    }
}