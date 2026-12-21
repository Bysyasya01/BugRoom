using BugRoom.Components;
using DotNetEnv;
using Npgsql;
using BugRoom.Data;
using Microsoft.EntityFrameworkCore;
using BugRoom.Services;
using BugRoom.Data.Seed;

var builder = WebApplication.CreateBuilder(args);

var envPath = Path.Combine(
    builder.Environment.ContentRootPath, "..", ".env"
);

Env.NoClobber().Load(envPath);

var dbSettings = new NpgsqlConnectionStringBuilder
{
    Host = Env.GetString("POSTGRES_HOST"),
    Port = Env.GetInt("POSTGRES_PORT"),
    Username = Env.GetString("POSTGRES_USER"),
    Password = Env.GetString("POSTGRES_PASSWORD"),
    Database = Env.GetString("POSTGRES_DB")
};

var connectionString = dbSettings.ConnectionString;

builder.Services.AddDbContextFactory<BugRoomDbContext>(
    options => options.UseNpgsql(connectionString)
);

// Регистрация сервисов приложения
builder.Services.AddScoped<ExperienceService>();
builder.Services.AddScoped<RankService>();
builder.Services.AddScoped<ProfileService>();
builder.Services.AddScoped<ChallengeService>();
builder.Services.AddScoped<RunService>();

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

// Первоначальное наполнение базы данных
var dbFactory = app.Services
    .GetRequiredService<IDbContextFactory<BugRoomDbContext>>();

int addedCount = await DatabaseSeeder.SeedAsync(
    dbFactory,
    app.Environment.ContentRootPath
);

Console.WriteLine($"Добавлено новых заданий: {addedCount}");

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

Console.WriteLine("Начинаем запуск BugRoom");

app.Run();

Console.WriteLine("Приложение BugRoom остановлено");