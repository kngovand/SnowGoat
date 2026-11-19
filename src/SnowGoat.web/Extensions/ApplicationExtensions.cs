using SnowGoat.web.Endpoints;

public static class EndpointExtensions
{
    public static WebApplication MapApplicationEndpoints(this WebApplication app)
    {
        app.MapResortEndpoints();
        app.MapWeatherConditionsEndpoints();
        app.MapLiftDetailsEndpoints();

        return app;
    }
}