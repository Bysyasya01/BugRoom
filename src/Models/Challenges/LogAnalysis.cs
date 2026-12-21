using BugRoom.DTOs;
using BugRoom.Enums;

namespace BugRoom.Models.Challenges;

public class LogAnalysis : Challenge
{
    public LogAnalysis(ChallengeContent content) : base(content)
    {
        if (content.Fields.Count == 0)
        {
            throw new InvalidOperationException(
                "В задании отсутствуют поля ответа."
            );
        }
    }

    protected override CheckStatus CheckAnswer(SolutionDto solution)
    {
        bool isCorrect = true;

        foreach (var field in Content.Fields)
        {
            string? answer = solution.Answers.GetValueOrDefault(field.Key);

            if (string.IsNullOrWhiteSpace(answer))
            {
                return CheckStatus.Incomplete;
            }

            if (answer != field.CorrectValue)
            {
                isCorrect = false;
            }
        }

        return isCorrect
            ? CheckStatus.Correct
            : CheckStatus.Incorrect;
    }
}