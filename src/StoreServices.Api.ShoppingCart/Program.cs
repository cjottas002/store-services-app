using Microsoft.EntityFrameworkCore;
using StoreServices.Api.ShoppingCart.Application.Features.ShoppingCarts.Interfaces;
using StoreServices.Api.ShoppingCart.Persistence;
using StoreServices.Api.ShoppingCart.RemoteServices;
using StoreServices.Shared.DependencyInjection;
using StoreServices.Shared.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddApplication(typeof(Program).Assembly);
builder.Services.AddDbContext<CartContext>(options =>
    options.UseMySql(builder.Configuration.GetDatabaseConnection(), new MariaDbServerVersion(new Version(11, 0))));

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddHttpClient<IBooksService, BooksService>(client =>
{
    client.BaseAddress = builder.Configuration.GetValue<Uri>("Services:Books")
                         ?? throw new InvalidOperationException("Services:Books is not configured.");
    client.Timeout = TimeSpan.FromSeconds(10);
});

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    await app.MigrateDatabaseAsync<CartContext>();
}

app.MapControllers();

await app.RunAsync();
