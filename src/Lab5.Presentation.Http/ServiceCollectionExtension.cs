namespace Lab5.Presentation.Http;

public static class ServiceCollectionExtension
{
    public static IServiceCollection AddPresentationHttp(this IServiceCollection services)
    {
        services.AddControllers();
        return services;
    }
}