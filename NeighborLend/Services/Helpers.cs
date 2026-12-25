namespace NeighborLend.Services
{
    public static class NameHelper
    {
        /// <summary>First letters (upper-cased) of the first two words, or <paramref name="fallback"/> if the name is blank.</summary>
        public static string GetInitials(string name, string fallback)
        {
            var parts = name.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            return parts.Length > 0
                ? string.Concat(parts.Take(2).Select(p => char.ToUpperInvariant(p[0])))
                : fallback;
        }
    }

    public static class CategoryHelper
    {
        /// <summary>Maps a category display name (picker text) to the key stored in Firebase and used by Browse filters.</summary>
        public static string GetKey(string category)
        {
            bool Has(string text) => category.Contains(text, StringComparison.OrdinalIgnoreCase);

            if (Has("Wood")) return "wood";
            if (Has("Hand")) return "hand";
            if (Has("Yard") || Has("Lawn") || Has("Garden")) return "garden";
            if (Has("Measure") || Has("Level")) return "measurement";
            if (Has("Pressure") || Has("Vacuum")) return "washers";
            if (Has("Paint")) return "painting";
            if (Has("Ladder") || Has("Access")) return "ladders";
            if (Has("Plumb")) return "plumbing";
            if (Has("Electr")) return "electrical";
            if (Has("Mov") || Has("Lift")) return "moving";
            if (Has("Clean")) return "cleaning";
            return "power";
        }
    }
}
