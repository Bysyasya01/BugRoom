using System.Text.RegularExpressions;
using BugRoom.DTOs;
using BugRoom.Enums;

namespace BugRoom.Models.Challenges;

public class CodeReview : Challenge
{
    public CodeReview(ChallengeContent content)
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

        string[] parts = actual.Split(" = ", 2);

        if (parts.Length != 2
            || string.IsNullOrWhiteSpace(parts[0])
            || string.IsNullOrWhiteSpace(parts[1]))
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
        string line = Regex.Replace(
            answer,
            @"(==|!=|>=|<=|=|<|>)",
            " $1 "
        );

        return Regex.Replace(line, @"[ \t]+", " ").Trim();
    }
}