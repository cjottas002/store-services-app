using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Moq;
using StoreServices.Api.ShoppingCart.Application.Features.ShoppingCarts.Interfaces;
using StoreServices.Api.ShoppingCart.Persistence;

namespace StoreServices.Api.ShoppingCart.Tests._Shared;

/// <summary>Arranca la API completa y sustituye solo la base de datos y Book API.</summary>
public class ShoppingCartApiFactory : WebApplicationFactory<Program>
{
    private readonly string _databaseName = Guid.NewGuid().ToString();

    public Mock<IBooksService> BooksService { get; } = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        // Fuera de Development no se aplican las migraciones, que necesitan la base real.
        builder.UseEnvironment("Testing");
        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<IDbContextOptionsConfiguration<CartContext>>();
            services.AddDbContext<CartContext>(options => options.UseInMemoryDatabase(_databaseName));
            services.AddSingleton(BooksService.Object);
        });
    }
}
