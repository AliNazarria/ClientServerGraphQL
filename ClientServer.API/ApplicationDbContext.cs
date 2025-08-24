using Microsoft.EntityFrameworkCore;

namespace ClientServer.API;

public sealed class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : DbContext(options)
{
    public DbSet<Server> Servers { get; init; }
    public DbSet<Client> Clients { get; init; }
}