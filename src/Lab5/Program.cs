using Lab5.Application;
using Lab5.Infrastructure.Persistence;
using Lab5.Presentation.Http;

namespace Itmo.ObjectOrientedProgramming.Lab5;

public class Program
{
    public static void Main(string[] args)
    {
        WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

        builder.Services
            .AddApplication()
            .AddInfrastructurePersistence(builder.Configuration)
            .AddPresentationHttp();

        builder.Services.AddSwaggerGen().AddEndpointsApiExplorer();

        WebApplication app = builder.Build();

        app.UseSwagger();
        app.UseSwaggerUI();

        app.MapControllers();

        app.Run();
    }
}