namespace ClientServer.API;

public record ServerInput(string ip, int port, string alias);

public class Mutations
{
    public async Task<Server> AddServer(
        ServerInput input,
        [Service] ApplicationDbContext dbContext)
    {
        Server server = new()
        {
            IP = input.ip,
            Port = input.port,
            Alias = input.alias
        };
        await dbContext.Servers.AddAsync(server);
        await dbContext.SaveChangesAsync();
        return server;
    }
}