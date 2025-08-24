namespace ClientServer.API;

public class Queries
{
    [UseProjection]
    [UseFiltering]
    [UseSorting]
    public IQueryable<Server> GetServers(ApplicationDbContext dbContext)
    {
        return dbContext.Servers;
    }
}