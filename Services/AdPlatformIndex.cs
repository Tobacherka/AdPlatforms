using AdPlatforms.Models;
using AdPlatforms.Utils;
using System.Collections.Immutable;
using System.Text;

namespace AdPlatforms.Services
{
    public class AdPlatformIndex : IAdPlatformIndex
    {
        private ImmutableDictionary<string, ImmutableHashSet<string>> _adPlatformsByLocation = 
            ImmutableDictionary<string, ImmutableHashSet<string>>.Empty;

        public IReadOnlyCollection<string> GetAdPlatformsForLocation(string location)
        {
            if (string.IsNullOrWhiteSpace(location))
                return Array.Empty<string>();

            string? normalizedLocation = LocationNormalizer.Normalize(location);
            if (normalizedLocation == null)
                return Array.Empty<string>();

            var result = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var prefix in LocationNormalizer.GetPrefixes(normalizedLocation))
            {
                if (_adPlatformsByLocation.TryGetValue(prefix, out var platforms))
                {
                    result.UnionWith(platforms);
                }
            }

            return result.ToArray();
        }

        public async Task<UploadResult> LoadFromStreamAsync(Stream fileStream)
        {
            var newDictionary = new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase);
            var errors = new List<ParseError>();

            using var reader = new StreamReader(fileStream, Encoding.UTF8);
            string? line;
            int lineNumber = 0;

            while((line = await reader.ReadLineAsync()) != null)
            {
                lineNumber++;
                if (string.IsNullOrWhiteSpace(line)) continue;

                int colonIndex = line.IndexOf(':');
                if (colonIndex <= 0 ||  colonIndex > line.Length - 1)
                {
                    errors.Add(new ParseError(lineNumber, "Line must contain 'Ad platform: location1, location2'"));
                    continue;
                }

                string platform = line.Substring(0, colonIndex).Trim();
                string locationsPart = line.Substring(colonIndex + 1);

                if (string.IsNullOrWhiteSpace(platform))
                {
                    errors.Add(new ParseError(lineNumber, "Empty platform name"));
                    continue;
                }

                var locations = locationsPart.Split(
                    ',', 
                    StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries
                );
                if (locations.Length == 0)
                {
                    errors.Add(new ParseError(lineNumber, "No locations found"));
                    continue;
                }

                foreach (var rawLocation in locations)
                {
                    var location = LocationNormalizer.Normalize(rawLocation);
                    if (location == null)
                    {
                        errors.Add(new ParseError(lineNumber, $"Invalid location: {location}"));
                        continue;
                    }

                    if (!newDictionary.TryGetValue(location, out var set))
                    {
                        set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                        newDictionary[location] = set;
                    }
                    set.Add(platform);
                }
            }

            var immutableDictionary = newDictionary.ToDictionary(
                kvp => kvp.Key,
                kvp => kvp.Value.ToImmutableHashSet(StringComparer.OrdinalIgnoreCase),
                StringComparer.OrdinalIgnoreCase
            ).ToImmutableDictionary(StringComparer.OrdinalIgnoreCase);

            _adPlatformsByLocation = immutableDictionary;

            return new UploadResult(
                TotalLines: lineNumber,
                AdPlatformCount: newDictionary.SelectMany(kvp => kvp.Value).Distinct(StringComparer.OrdinalIgnoreCase).Count(),
                Errors: errors
            );
        }
    }
}
