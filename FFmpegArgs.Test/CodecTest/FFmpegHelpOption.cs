namespace FFmpegArgs.Test.CodecTest
{
    /// <summary>
    /// One option listed under "AVOptions" by <c>ffmpeg -h encoder=...</c>.
    /// </summary>
    internal class FFmpegHelpOption
    {
        public required string Name { get; init; }

        /// <summary>Type column without the angle brackets, e.g. <c>int</c>, <c>flags</c>.</summary>
        public required string Type { get; init; }

        public double? Min { get; init; }

        public double? Max { get; init; }

        /// <summary>True when ffmpeg printed the maximum rounded, e.g. <c>2.68435e+08</c>.</summary>
        public bool IsMaxRounded { get; init; }

        /// <summary>Named constants of the option. Flags constants have no number, their value is null.</summary>
        public Dictionary<string, long?> Constants { get; } = new Dictionary<string, long?>(StringComparer.Ordinal);
    }
}
