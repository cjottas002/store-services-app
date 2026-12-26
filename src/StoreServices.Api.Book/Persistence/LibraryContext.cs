using Microsoft.EntityFrameworkCore;
using StoreServices.Api.Book.Models;

namespace StoreServices.Api.Book.Persistence;

public class LibraryContext(DbContextOptions<LibraryContext> options) : DbContext(options)
{
    public DbSet<LibraryMaterial> LibraryMaterial { get; set; }
}
