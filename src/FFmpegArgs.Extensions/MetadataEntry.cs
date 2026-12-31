namespace FFmpegArgs
{
    /// <summary>
    /// The value of -metadata
    /// </summary>
    internal static class MetadataEntry
    {
        internal static string Create(string key, string value)
        {
            if (string.IsNullOrEmpty(key)) throw new ArgumentNullException(nameof(key));
            if (value is null) throw new ArgumentNullException(nameof(value));
            // ffmpeg splits at the first =
            if (key.IndexOf("=", StringComparison.Ordinal) >= 0) throw new ArgumentException("The key of a metadata entry cannot contain =", nameof(key));
            return $"{key}={value}";
        }
    }
}
