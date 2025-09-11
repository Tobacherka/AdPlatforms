using AdPlatforms.Models;
using AdPlatforms.Services;
using Microsoft.AspNetCore.Http.HttpResults;

namespace AdPlatforms.Endpoints
{
    public static class AdPlatformEndpoints
    {
        public static void MapAdPlatformEndpoints(this WebApplication app)
        {
            var adPlatforms = app.MapGroup("/adplatforms");

            adPlatforms.MapPost("/upload", UploadAdPlatforms);
            adPlatforms.MapGet("/", GetAdPlatformsByLocation);
        }

        static async Task<Results<Ok<UploadResult>, BadRequest<string>>> UploadAdPlatforms(HttpRequest request, IAdPlatformIndex index)
        {
            if (!request.HasFormContentType)
                return TypedResults.BadRequest("Content type must be multipart/form-data");

            var form = await request.ReadFormAsync();
            var file = form.Files.FirstOrDefault();
            if (file == null)
                return TypedResults.BadRequest("No file uploaded");

            using var stream = file.OpenReadStream();
            var result = await index.LoadFromStreamAsync(stream);

            return TypedResults.Ok(result);
        }

        static Results<Ok<IReadOnlyCollection<string>>, BadRequest<string>> GetAdPlatformsByLocation(string? location, IAdPlatformIndex index)
        {
            if (string.IsNullOrEmpty(location))
                return TypedResults.BadRequest("Parameter 'location' is required");

            var platforms = index.GetAdPlatformsForLocation(location);
            return TypedResults.Ok(platforms);
        }
    }
}
