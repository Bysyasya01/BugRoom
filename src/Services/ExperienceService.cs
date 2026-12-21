using BugRoom.Models;

namespace BugRoom.Services;

public class ExperienceService
{
    public int CalculateRunXp(int baseXp, int hintsUsed)
    {
        if (baseXp < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(baseXp));
        }

        long percent = hintsUsed switch
        {
            0 => 100,
            1 => 90,
            2 => 75,
            3 => 50,
            _ => throw new ArgumentOutOfRangeException(nameof(hintsUsed))
        };

        return (int)(baseXp * percent / 100);
    }

    public int CalculateProfileXp(int profileId, List<Run> runs)
    {
        return runs
            .Where(run => run.ProfileId == profileId && run.IsCompleted)
            .GroupBy(run => run.ChallengeCode)
            .Select(group => group.Max(run => run.ScoreXp ?? 0))
            .Sum();
    }
}