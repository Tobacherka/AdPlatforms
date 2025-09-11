namespace AdPlatforms.Utils
{
    public static class LocationNormalizer
    {
        public static string? Normalize(string? raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return null;

            string location = raw.Trim();

            if (!location.StartsWith('/')) return null;

            if (location.Length > 1 && location.EndsWith('/'))
                location = location[..^1];

            return location;
        }

        public static IEnumerable<string> GetPrefixes(string location)
        {
            var parts = location.Split('/', StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length == 0) yield break;

            string current = string.Empty;

            foreach (var part in parts)
            {
                current += "/" + part;
                yield return current;
            }
        }
    }
}
