using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using StoreServices.Api.Book.Persistence;

namespace StoreServices.Api.Book.Tests._Shared;

/// <summary>Arranca la API completa y sustituye solo la base de datos.</summary>
public class BookApiFactory : WebApplicationFactory<Program>
{
    private readonly string _databaseName = Guid.NewGuid().ToString();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        // Fuera de Development no se aplican las migraciones, que necesitan la base real.
        builder.UseEnvironment("Testing");
        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<IDbContextOptionsConfiguration<LibraryContext>>();
            services.AddDbContext<LibraryContext>(options => options.UseInMemoryDatabase(_databaseName));
        });
    }
}
