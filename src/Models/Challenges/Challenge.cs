using BugRoom.DTOs;
using BugRoom.Enums;
using BugRoom.Exceptions;

namespace BugRoom.Models.Challenges;

public abstract class Challenge
{
    protected ChallengeContent Content { get; }

    protected Challenge(ChallengeContent content)
    {
        Content = content;
    }

    public CheckStatus CheckSolution(SolutionDto solution)
    {
        if (string.IsNullOrWhiteSpace(solution.SelectedFile)
            || solution.SelectedLine == null)
        {
            return CheckStatus.Incomplete;
        }

        ValidateLine(solution);

        return CheckAnswer(solution);
    }

    private void ValidateLine(SolutionDto solution)
    {
        if (solution.SelectedFile != Content.CorrectFile)
        {
            throw new IncorrectLineException(
                "Выбран неверный файл."
            );
        }

        if (solution.SelectedLine != Content.CorrectLine)
        {
            throw new IncorrectLineException(
                "Выбрана неверная строка."
            );
        }
    }

    protected abstract CheckStatus CheckAnswer(SolutionDto solution);

    protected virtual string NormalizeAnswer(string answer)
    {
        return answer.TrimEnd();
    }
}