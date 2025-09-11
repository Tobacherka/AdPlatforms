using AdPlatforms.Models;

namespace AdPlatforms.Services
{
    public interface IAdPlatformIndex
    {
        Task<UploadResult> LoadFromStreamAsync(Stream stream);
        IReadOnlyCollection<string> GetAdPlatformsForLocation(string fileStream);
    }
}
