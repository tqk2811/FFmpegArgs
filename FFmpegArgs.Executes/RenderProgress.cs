namespace FFmpegArgs.Executes
{
    /// <summary>
    /// 
    /// </summary>
    public class RenderProgress
    {
        const string NotAvailable = "N/A";

        // ffmpeg prints speed with %4.3g: 1e+03x from 1000 on
        static readonly Regex regex
            = new Regex(@"(|frame= *(\d+) fps= *([0-9.]+).*?)size= *(N\/A|[0-9.]+kB|[0-9.]+KiB).*?time= *(N\/A|-?\d+:\d{1,2}:\d{1,2}\.\d+).*?bitrate= *(N\/A|[0-9.]+kbits\/s).*?speed= *(N\/A|[0-9.]+(?:e[+-]?\d+)?x)");

        /// <summary>
        /// 
        /// </summary>
        /// <param name="progress"></param>
        /// <returns></returns>
        public static RenderProgress? FromProgressString(string? progress)
        {
            if (!string.IsNullOrWhiteSpace(progress))
            {
                Match match = regex.Match(progress);
                if (match.Success && match.Groups.Count == 8)
                {
                    try
                    {
                        RenderProgress renderProgress = new RenderProgress
                        {
                            Size = IsNotAvailable(match.Groups[4].Value) ? double.NaN : double.Parse(StripSuffix(match.Groups[4].Value, "KiB", "kB"), NumberStyles.Float, CultureInfo.InvariantCulture),
                            Time = ParseDuration(match.Groups[5].Value),
                            Bitrate = IsNotAvailable(match.Groups[6].Value) ? double.NaN : double.Parse(StripSuffix(match.Groups[6].Value, "kbits/s"), NumberStyles.Float, CultureInfo.InvariantCulture),
                            Speed = IsNotAvailable(match.Groups[7].Value) ? float.NaN : float.Parse(StripSuffix(match.Groups[7].Value, "x"), NumberStyles.Float, CultureInfo.InvariantCulture)
                        };
                        if (match.Groups[2].Success && !string.IsNullOrWhiteSpace(match.Groups[2].Value))
                            renderProgress.Frame = int.Parse(match.Groups[2].Value, NumberStyles.Integer, CultureInfo.InvariantCulture);
                        if (match.Groups[3].Success && !string.IsNullOrWhiteSpace(match.Groups[3].Value))
                            renderProgress.Fps = double.Parse(match.Groups[3].Value, NumberStyles.Float, CultureInfo.InvariantCulture);
                        return renderProgress;
                    }
                    catch (Exception)
                    {

                    }
                }
            }
            return null;
        }
        private static bool IsNotAvailable(string value) => string.Equals(value, NotAvailable, StringComparison.Ordinal);
        private static string StripSuffix(string value, params string[] suffixes)
        {
            foreach (string suffix in suffixes)
            {
                if (value.EndsWith(suffix, StringComparison.Ordinal))
                    return value.Substring(0, value.Length - suffix.Length);
            }
            return value;
        }
        private static readonly Regex DurationRegex = new(@"^-?(\d+):(\d{1,2}):(\d{1,2})\.(\d{1,3})", RegexOptions.Compiled);
        //https://github.com/rosenbjerg/FFMpegCore/blob/943662aa15e8cf73dce0b1a8b93ffe8e8bae274b/FFMpegCore/FFProbe/MediaAnalysis.cs#L166
        private static TimeSpan ParseDuration(string duration)
        {
            if (!string.IsNullOrEmpty(duration))
            {
                var match = DurationRegex.Match(duration);
                if (match.Success)
                {
                    // ffmpeg may provide < 3-digit number of milliseconds (omitting trailing zeros), which won't simply parse correctly
                    // e.g. 00:12:02.11 -> 12 minutes 2 seconds and 110 milliseconds
                    var millisecondsPart = match.Groups[4].Value;
                    if (millisecondsPart.Length < 3)
                    {
                        millisecondsPart = millisecondsPart.PadRight(3, '0');
                    }

                    var hours = int.Parse(match.Groups[1].Value, NumberStyles.Integer, CultureInfo.InvariantCulture);
                    var minutes = int.Parse(match.Groups[2].Value, NumberStyles.Integer, CultureInfo.InvariantCulture);
                    var seconds = int.Parse(match.Groups[3].Value, NumberStyles.Integer, CultureInfo.InvariantCulture);
                    var milliseconds = int.Parse(millisecondsPart, NumberStyles.Integer, CultureInfo.InvariantCulture);
                    TimeSpan time = new TimeSpan(0, hours, minutes, seconds, milliseconds);
                    return duration[0] == '-' ? time.Negate() : time;
                }
                else
                {
                    return TimeSpan.Zero;
                }
            }
            else
            {
                return TimeSpan.Zero;
            }
        }




        internal RenderProgress() { }
        /// <summary>
        /// Frame rendered
        /// </summary>
        public int? Frame { get; private set; }

        /// <summary>
        /// frame per second rendered
        /// </summary>
        public double? Fps { get; private set; }
        /// <summary>
        /// Size in KiB, <see cref="double.NaN"/> when ffmpeg prints N/A
        /// </summary>
        public double Size { get; private set; }

        /// <summary>
        /// Time of video rendered, <see cref="TimeSpan.Zero"/> when ffmpeg prints N/A (nothing is written yet).
        /// It can be negative at the start.
        /// </summary>
        public TimeSpan Time { get; private set; }
        /// <summary>
        /// kbits/s, <see cref="double.NaN"/> when ffmpeg prints N/A
        /// </summary>
        public double Bitrate { get; private set; }
        /// <summary>
        /// Speed render / speed video play 1x, <see cref="float.NaN"/> when ffmpeg prints N/A
        /// </summary>
        public float Speed { get; private set; }
    }
}
