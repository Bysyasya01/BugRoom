using BugRoom.Data;
using Microsoft.EntityFrameworkCore;
using BugRoom.DTOs;
using BugRoom.Models;

namespace BugRoom.Services;

public class ProfileService
{
    private readonly IDbContextFactory<BugRoomDbContext> _dbFactory;
    private readonly ExperienceService _experienceService;
    private readonly RankService _rankService;

    public ProfileService(
        IDbContextFactory<BugRoomDbContext> dbFactory,
        ExperienceService experienceService,
        RankService rankService)
    {
        _dbFactory = dbFactory;
        _experienceService = experienceService;
        _rankService = rankService;
    }

    public async Task<List<ProfileDto>> GetProfilesAsync()
    {
        await using var db = await _dbFactory.CreateDbContextAsync();

        List<Profile> profiles = await db.Profiles
            .AsNoTracking()
            .OrderBy(profile => profile.Id)
            .ToListAsync();

        if (profiles.Count == 0)
        {
            return [];
        }

        List<Run> completedRuns = await db.Runs
            .AsNoTracking()
            .Where(run => run.ScoreXp != null)
            .ToListAsync();

        return profiles
            .Select(profile => CreateProfileDto(profile, completedRuns))
            .ToList();
    }

    public async Task<ProfileDto?> GetProfileAsync(int profileId)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();

        Profile? profile = await db.Profiles
            .AsNoTracking()
            .SingleOrDefaultAsync(profile => profile.Id == profileId);

        if (profile == null)
        {
            return null;
        }

        List<Run> completedRuns = await db.Runs
            .AsNoTracking()
            .Where(run => run.ProfileId == profileId && run.ScoreXp != null)
            .ToListAsync();

        return CreateProfileDto(profile, completedRuns);
    }

    public async Task<ProfileDto> CreateProfileAsync(string name, string avatar)
    {
        Profile profile = new Profile(name, avatar);

        await using var db = await _dbFactory.CreateDbContextAsync();

        db.Profiles.Add(profile);

        await db.SaveChangesAsync();

        return CreateProfileDto(profile, []);
    }

    public async Task<bool> UpdateProfileAsync(
        int profileId,
        string name,
        string avatar)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();

        Profile? profile = await db.Profiles
            .SingleOrDefaultAsync(profile => profile.Id == profileId);

        if (profile == null)
        {
            return false;
        }

        profile.Update(name, avatar);

        await db.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteProfileAsync(int profileId)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();

        Profile? profile = await db.Profiles
            .SingleOrDefaultAsync(profile => profile.Id == profileId);

        if (profile == null)
        {
            return false;
        }

        db.Profiles.Remove(profile);

        await db.SaveChangesAsync();

        return true;
    }

    public async Task<StatisticsDto?> GetStatisticsAsync(int profileId)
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

        var runIds = runs
            .Select(run => run.Id);

        var attempts = db.Attempts
            .Where(attempt => runIds.Contains(attempt.RunId));

        int totalChallenges = await db.Challenges.CountAsync();

        int solvedChallenges = await runs
            .Where(run => run.ScoreXp != null)
            .Select(run => run.ChallengeCode)
            .Distinct()
            .CountAsync();

        int totalAttempts = await attempts.CountAsync();

        int correctAttempts = await attempts
            .Where(attempt => attempt.IsCorrect)
            .CountAsync();

        int hintsUsed = await runs
            .SumAsync(run => run.HintsUsed);

        return new StatisticsDto
        {
            TotalChallenges = totalChallenges,
            SolvedChallenges = solvedChallenges,
            TotalAttempts = totalAttempts,
            CorrectAttempts = correctAttempts,
            HintsUsed = hintsUsed
        };
    }

    private ProfileDto CreateProfileDto(Profile profile, List<Run> completedRuns)
    {
        int totalXp = _experienceService.CalculateProfileXp(
            profile.Id,
            completedRuns
        );

        string rank = _rankService.GetRank(totalXp);

        return new ProfileDto
        {
            Id = profile.Id,
            Name = profile.Name,
            Avatar = profile.Avatar,
            TotalXp = totalXp,
            Rank = rank
        };
    }

}