using Microsoft.EntityFrameworkCore;
using StoreServices.Api.Author.Persistence;
using StoreServices.Shared.DependencyInjection;
using StoreServices.Shared.Persistence;

// Conserva las fechas sin zona horaria, como el resto de servicios.
AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddApplication(typeof(Program).Assembly);
builder.Services.AddDbContext<AuthorContext>(options =>
    options.UseNpgsql(builder.Configuration.GetDatabaseConnection()));

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    await app.MigrateDatabaseAsync<AuthorContext>();
}

app.MapControllers();

await app.RunAsync();
