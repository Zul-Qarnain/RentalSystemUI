namespace RentalSystemUI.Services
{
    /// <summary>
    /// Pure normalisation of property image path lists: trims entries, drops
    /// blank entries and de-duplicates case-insensitively (keeping first occurrence
    /// and original order). Extracted from PropertyService.AddProperty/UpdateProperty
    /// (no behaviour change) so it can be unit-tested.
    /// </summary>
    public static class ImagePathNormalizer
    {
        public static List<string> Normalize(IEnumerable<string>? imagePaths)
        {
            var result = new List<string>();
            if (imagePaths == null) return result;

            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var path in imagePaths)
            {
                if (string.IsNullOrWhiteSpace(path)) continue;
                var p = path.Trim();
                if (!seen.Add(p)) continue;
                result.Add(p);
            }
            return result;
        }
    }
}
