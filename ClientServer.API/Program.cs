using ClientServer.API;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
{
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen();

    builder.Services.AddDbContext<ApplicationDbContext>(options =>
    {
        options.UseSqlServer("data source=.;initial catalog=ClientServer;User id=admin;Password=110;Trusted_Connection=false;TrustServerCertificate=True;MultipleActiveResultSets=true");
    });
    builder.Services
        .AddGraphQLServer()
        .AddQueryType<Queries>()
        .AddMutationType<Mutations>()
        .AddFiltering()
        .AddSorting()
        .AddProjections()
        .AddQueryContext()
        ;
}

var app = builder.Build();
{
    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }
    //app.UseCors("");
    app.UseHttpsRedirection();
    app.MapGraphQL();
    app.Run();
}