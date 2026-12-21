using BugRoom.Data;
using BugRoom.DTOs;
using BugRoom.Models;
using BugRoom.Models.Challenges;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using BugRoom.Enums;
using BugRoom.Exceptions;

namespace BugRoom.Services;

public class RunService
{
    private readonly IDbContextFactory<BugRoomDbContext> _dbFactory;
    private readonly ChallengeService _challengeService;
    private readonly ExperienceService _experienceService;

    public RunService(
        IDbContextFactory<BugRoomDbContext> dbFactory,
        ChallengeService challengeService,
        ExperienceService experienceService)
    {
        _dbFactory = dbFactory;
        _challengeService = challengeService;
        _experienceService = experienceService;
    }

    public async Task<RunDto?> OpenRunAsync(
        int profileId,
        string challengeCode)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();

        bool profileExists = await db.Profiles
            .AnyAsync(profile => profile.Id == profileId);

        if (!profileExists)
        {
            return null;
        }

        ChallengeEntity? entity = await db.Challenges
            .AsNoTracking()
            .SingleOrDefaultAsync(challenge =>
                challenge.Code == challengeCode);

        if (entity == null)
        {
            return null;
        }

        ChallengeContent content = _challengeService.ReadContent(entity);

        var runs = db.Runs
            .Where(run =>
                run.ProfileId == profileId &&
                run.ChallengeCode == challengeCode);

        int? bestXp = await runs.MaxAsync(run => run.ScoreXp);

        var activeRuns = runs
            .Where(run => run.ScoreXp == null);

        Run? run = await activeRuns.SingleOrDefaultAsync();

        if (run == null)
        {
            run = new Run(profileId, challengeCode);

            db.Runs.Add(run);

            try
            {
                await db.SaveChangesAsync();
            }
            catch (DbUpdateException ex) when (
                ex.InnerException is PostgresException pg &&
                pg.SqlState == PostgresErrorCodes.UniqueViolation &&
                pg.ConstraintName == "IX_runs_profile_id_challenge_code")
            {
                db.Entry(run).State = EntityState.Detached;

                run = await activeRuns.SingleAsync();
            }
        }

        return CreateRunDto(run, entity, content, bestXp);
    }

    public async Task<string?> UseHintAsync(int profileId, int runId)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();

        var activeRun = db.Runs
            .Where(run =>
                run.Id == runId &&
                run.ProfileId == profileId &&
                run.ScoreXp == null);

        Run? run = await activeRun
            .AsNoTracking()
            .SingleOrDefaultAsync();

        if (run == null)
        {
            return null;
        }

        ChallengeEntity entity = await db.Challenges
            .AsNoTracking()
            .SingleAsync(challenge =>
                challenge.Code == run.ChallengeCode);

        ChallengeContent content = _challengeService.ReadContent(entity);

        int hintIndex = run.HintsUsed;

        if (!run.TryUseHint(content.Hints.Count))
        {
            return null;
        }

        int updatedRows = await activeRun
            .Where(r => r.HintsUsed == hintIndex)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(r => r.HintsUsed, run.HintsUsed));

        if (updatedRows == 0)
        {
            return null;
        }

        return content.Hints[hintIndex];
    }

    public async Task<CheckResultDto?> SubmitSolutionAsync(
    int profileId,
    int runId,
    SolutionDto solution)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();

        await using var transaction =
            await db.Database.BeginTransactionAsync();

        // Получаем активное прохождение
        Run? run = await db.Runs
            .FromSql($"""
                SELECT * FROM runs
                WHERE id = {runId}
                AND profile_id = {profileId}
                AND score_xp IS NULL
                FOR UPDATE
                """)
            .SingleOrDefaultAsync();

        if (run == null)
            return null;

        // Получаем задание
        ChallengeEntity entity = await db.Challenges
            .AsNoTracking()
            .SingleAsync(c => c.Code == run.ChallengeCode);

        ChallengeContent content =
            _challengeService.ReadContent(entity);

        Challenge challenge =
            _challengeService.CreateChallenge(entity.Kind, content);

        // Проверяем решение
        CheckStatus status;
        AttemptStep step;
        string? lineError = null;

        bool isAnalysis = entity.Kind == ChallengeType.LogAnalysis;

        try
        {
            status = challenge.CheckSolution(solution);

            step = isAnalysis
                ? AttemptStep.Analysis
                : AttemptStep.Replacement;
        }
        catch (IncorrectLineException ex)
        {
            status = CheckStatus.IncorrectLine;
            step = AttemptStep.Line;
            lineError = ex.Message;
        }

        // Неполный ответ не считается попыткой
        if (status == CheckStatus.Incomplete)
        {
            return new CheckResultDto
            {
                Status = status,
                Message = isAnalysis
                    ? "Выбери файл, строку, причину ошибки и действие."
                    : "Выбери файл, строку и введи исправленную строку целиком."
            };
        }

        // Создаём попытку
        Attempt attempt = new Attempt
        {
            RunId = run.Id,
            Step = step,
            HintsUsed = run.HintsUsed,
            IsCorrect = status == CheckStatus.Correct
        };

        db.Attempts.Add(attempt);

        string message;
        int? addedXp = null;

        // Обрабатываем правильное решение
        if (status == CheckStatus.Correct)
        {
            int? bestXp = await db.Runs
                .Where(r => r.ProfileId == profileId
                    && r.ChallengeCode == run.ChallengeCode
                    && r.ScoreXp != null)
                .MaxAsync(r => r.ScoreXp);

            int scoreXp = _experienceService.CalculateRunXp(
                entity.BaseXp,
                run.HintsUsed
            );

            addedXp = Math.Max(0, scoreXp - (bestXp ?? 0));

            run.Complete(scoreXp);

            message = "Задание успешно решено!";
        }
        else if (lineError != null)
        {
            message = lineError;
        }
        else
        {
            message = isAnalysis
                ? "Строка выбрана верно. Проверь причину ошибки и действие."
                : "Строка выбрана верно. Проверь своё исправление.";
        }

        // Сохраняем изменения
        await db.SaveChangesAsync();
        await transaction.CommitAsync();

        return new CheckResultDto
        {
            Status = status,
            Message = message,
            ScoreXp = run.ScoreXp,
            AddedXp = addedXp,
            Explanation = status == CheckStatus.Correct
                ? content.Explanation
                : null
        };
    }

    private static RunDto CreateRunDto(
        Run run,
        ChallengeEntity entity,
        ChallengeContent content,
        int? bestXp)
    {
        return new RunDto
        {
            RunId = run.Id,

            Challenge = new ChallengeDto
            {
                Code = entity.Code,
                Title = entity.Title,
                Category = entity.Category,
                Kind = entity.Kind,
                Difficulty = entity.Difficulty,
                BaseXp = entity.BaseXp,
                BestXp = bestXp,
                HasActiveRun = true
            },

            Description = content.Description,
            Instruction = content.Instruction,
            Files = content.Files,

            Fields = content.Fields
                .Select(field => new FieldDto
                {
                    Key = field.Key,
                    Label = field.Label,
                    Options = field.Options
                })
                .ToList(),

            OpenedHints = content.Hints
                .Take(run.HintsUsed)
                .ToList(),

            HintLimit = Math.Min(Run.MaxHints, content.Hints.Count)
        };
    }
}