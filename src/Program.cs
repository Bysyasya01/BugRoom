using BugRoom.Components;
using DotNetEnv;
using Npgsql;
using BugRoom.Data;
using Microsoft.EntityFrameworkCore;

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

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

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