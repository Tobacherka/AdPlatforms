using AdPlatforms.Endpoints;
using AdPlatforms.Services;
using System.Text.Json.Serialization;

namespace AdPlatforms
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateSlimBuilder(args);

            builder.Services.AddSingleton<IAdPlatformIndex, AdPlatformIndex>();

            var app = builder.Build();

            app.MapAdPlatformEndpoints();

            app.Run();
        }
    }

    public record Todo(int Id, string? Title, DateOnly? DueBy = null, bool IsComplete = false);

    [JsonSerializable(typeof(Todo[]))]
    internal partial class AppJsonSerializerContext : JsonSerializerContext
    {

    }
}
