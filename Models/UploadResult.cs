namespace AdPlatforms.Models
{
    public record UploadResult(int TotalLines, int AdPlatformCount, List<ParseError> Errors);
}
