namespace MangaSensei.Api;

public static class Context7Config
{
    public static void AddContext7(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddHttpClient("Context7", client =>
        {
            client.BaseAddress = new Uri(configuration["Context7:BaseUrl"] ?? "https://api.context7.com");
            client.DefaultRequestHeaders.Add("Authorization", $"Bearer {configuration["Context7:ApiKey"]}");
            client.Timeout = TimeSpan.FromSeconds(30);
        });
    }
}