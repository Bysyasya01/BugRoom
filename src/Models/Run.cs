namespace BugRoom.Models;

public class Run
{
    internal const int MaxHints = 3;

    public int Id { get; private set; }

    public int ProfileId { get; private set; }

    public string ChallengeCode { get; private set; }

    public int HintsUsed { get; private set; }

    public int? ScoreXp { get; private set; }

    public bool IsCompleted => ScoreXp.HasValue;

    public Run(int profileId, string challengeCode)
    {
        ProfileId = profileId;
        ChallengeCode = challengeCode;
    }

    public bool TryUseHint(int totalHints)
    {
        if (IsCompleted || HintsUsed >= MaxHints || HintsUsed >= totalHints)
        {
            return false;
        }

        HintsUsed++;

        return true;
    }

    public void Complete(int scoreXp)
    {
        if (IsCompleted)
        {
            throw new InvalidOperationException(
                "Прохождение уже завершено."
            );
        }

        if (scoreXp < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(scoreXp),
                "Количество опыта не может быть отрицательным."
            );
        }

        ScoreXp = scoreXp;
    }
}