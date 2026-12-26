using Microsoft.EntityFrameworkCore;
using StoreServices.Api.Book.Persistence;
using StoreServices.Shared.DependencyInjection;
using StoreServices.Shared.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddApplication(typeof(Program).Assembly);
builder.Services.AddDbContext<LibraryContext>(options =>
    options.UseSqlServer(builder.Configuration.GetDatabaseConnection()));

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    await app.MigrateDatabaseAsync<LibraryContext>();
}

app.MapControllers();

await app.RunAsync();
