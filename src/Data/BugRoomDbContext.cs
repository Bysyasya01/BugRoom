using BugRoom.Models;
using Microsoft.EntityFrameworkCore;

namespace BugRoom.Data;

public class BugRoomDbContext : DbContext
{
    public BugRoomDbContext(DbContextOptions<BugRoomDbContext> options)
        : base(options)
    {
    }

    public DbSet<Profile> Profiles => Set<Profile>();
    public DbSet<ChallengeEntity> Challenges => Set<ChallengeEntity>();
    public DbSet<Run> Runs => Set<Run>();
    public DbSet<Attempt> Attempts => Set<Attempt>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var profile = modelBuilder.Entity<Profile>();

        profile.ToTable("profiles");

        profile.HasKey(p => p.Id);

        profile.Property(p => p.Id)
            .HasColumnName("id");

        profile.Property(p => p.Name)
            .HasColumnName("name")
            .IsRequired();

        profile.Property(p => p.Avatar)
            .HasColumnName("avatar")
            .IsRequired();

        profile.Property(p => p.CreatedAt)
            .HasColumnName("created_at")
            .HasColumnType("timestamp with time zone");
        

        var challenge = modelBuilder.Entity<ChallengeEntity>();

        challenge.ToTable("challenges");

        challenge.HasKey(c => c.Code);

        challenge.Property(c => c.Code)
            .HasColumnName("code");

        challenge.Property(c => c.Title)
            .HasColumnName("title")
            .IsRequired();

        challenge.Property(c => c.Category)
            .HasColumnName("category")
            .IsRequired();

        challenge.Property(c => c.Kind)
            .HasColumnName("kind")
            .HasConversion<string>()
            .IsRequired();

        challenge.Property(c => c.Difficulty)
            .HasColumnName("difficulty")
            .HasConversion<string>()
            .IsRequired();

        challenge.Property(c => c.BaseXp)
            .HasColumnName("base_xp")
            .IsRequired();

        challenge.Property(c => c.Content)
            .HasColumnName("content")
            .HasColumnType("jsonb")
            .IsRequired();

        
        var run = modelBuilder.Entity<Run>();

        run.ToTable("runs", table =>
        {
            table.HasCheckConstraint(
                "ck_runs_hints_used",
                "hints_used BETWEEN 0 AND 3"
            );

            table.HasCheckConstraint(
                "ck_runs_score_xp",
                "score_xp IS NULL OR score_xp >= 0"
            );
        });

        run.HasKey(r => r.Id);

        run.Property(r => r.Id)
            .HasColumnName("id");

        run.Property(r => r.ProfileId)
            .HasColumnName("profile_id")
            .IsRequired();

        run.Property(r => r.ChallengeCode)
            .HasColumnName("challenge_code")
            .IsRequired();

        run.Property(r => r.HintsUsed)
            .HasColumnName("hints_used")
            .IsRequired();

        run.Property(r => r.ScoreXp)
            .HasColumnName("score_xp");

        run.Ignore(r => r.IsCompleted);

        run.HasOne<Profile>()
            .WithMany()
            .HasForeignKey(r => r.ProfileId)
            .OnDelete(DeleteBehavior.Cascade);

        run.HasOne<ChallengeEntity>()
            .WithMany()
            .HasForeignKey(r => r.ChallengeCode)
            .OnDelete(DeleteBehavior.Restrict);

        run.HasIndex(r => new { r.ProfileId, r.ChallengeCode })
            .IsUnique()
            .HasFilter("score_xp IS NULL");

        
        var attempt = modelBuilder.Entity<Attempt>();

        attempt.ToTable("attempts", table =>
        {
            table.HasCheckConstraint(
                "ck_attempts_hints_used",
                "hints_used BETWEEN 0 AND 3"
            );
        });

        attempt.HasKey(a => a.Id);

        attempt.Property(a => a.Id)
            .HasColumnName("id");

        attempt.Property(a => a.RunId)
            .HasColumnName("run_id")
            .IsRequired();

        attempt.Property(a => a.Step)
            .HasColumnName("step")
            .HasConversion<string>()
            .IsRequired();

        attempt.Property(a => a.HintsUsed)
            .HasColumnName("hints_used")
            .IsRequired();

        attempt.Property(a => a.IsCorrect)
            .HasColumnName("is_correct")
            .IsRequired();

        attempt.HasOne<Run>()
            .WithMany()
            .HasForeignKey(a => a.RunId)
            .OnDelete(DeleteBehavior.Cascade);
    }


}