using BugRoom.DTOs;
using BugRoom.Enums;

namespace BugRoom.Models.Challenges;

public class ConfigurationFix : Challenge
{
    public ConfigurationFix(ChallengeContent content)
        : base(content)
    {
    }

    protected override CheckStatus CheckAnswer(SolutionDto solution)
    {
        var field = Content.Fields.Single();

        string? answer = solution.Answers.GetValueOrDefault(field.Key);

        if (string.IsNullOrWhiteSpace(answer))
        {
            return CheckStatus.Incomplete;
        }

        if (answer.Contains('\n') || answer.Contains('\r'))
        {
            return CheckStatus.Incomplete;
        }

        string actual = NormalizeAnswer(answer);
        string expected = NormalizeAnswer(field.CorrectValue);

        if (expected.Contains(' ') && !actual.Contains(' '))
        {
            return CheckStatus.Incomplete;
        }

        if (actual == expected)
        {
            return CheckStatus.Correct;
        }

        return CheckStatus.Incorrect;
    }

    protected override string NormalizeAnswer(string answer)
    {
        string[] parts = answer.Trim().Split(
            new[] { ' ', '\t' },
            2,
            StringSplitOptions.TrimEntries
        );

        return string.Join(" ", parts);
    }
}