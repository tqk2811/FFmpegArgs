namespace FFmpegArgs.Filters.Generated
{
    /// <summary>
    /// .. agraphmonitor     A-&gt;V       Show various filtergraph stats.
    /// </summary>
    public class AgraphmonitorFilterGen : AudioToImageFilter
    {
        internal AgraphmonitorFilterGen(AudioMap input) : base("agraphmonitor", input)
        {
            AddMapOut();
        }

        /// <summary>
        ///  set monitor size (default &quot;hd720&quot;)
        /// </summary>
        public AgraphmonitorFilterGen size(Size size) => this.SetOption("size", $"{size.Width}x{size.Height}");
        /// <summary>
        ///  set video opacity (from 0 to 1) (default 0.9)
        /// </summary>
        public AgraphmonitorFilterGen opacity(float opacity) => this.SetOptionRange("opacity", opacity, 0, 1);
        /// <summary>
        ///  set mode (default 0)
        /// </summary>
        public AgraphmonitorFilterGen mode(AgraphmonitorFilterGenMode mode) => this.SetOption("mode", mode.ToFlagNames());
        /// <summary>
        ///  set flags (default all+queue)
        /// </summary>
        public AgraphmonitorFilterGen flags(AgraphmonitorFilterGenFlags flags) => this.SetOption("flags", flags.ToFlagNames());
        /// <summary>
        ///  set video rate (default &quot;25&quot;)
        /// </summary>
        public AgraphmonitorFilterGen rate(Rational rate) => this.SetOption("rate", rate.ToString());
    }

    /// <summary>
    ///  set mode (default 0)
    /// </summary>
    [Flags]
    public enum AgraphmonitorFilterGenMode
    {
        /// <summary>
        /// full                         ..FV.....T.
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("full")]
        full = 1,
        /// <summary>
        /// compact                      ..FV.....T.
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("compact")]
        compact = 2,
        /// <summary>
        /// nozero                       ..FV.....T.
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("nozero")]
        nozero = 4,
        /// <summary>
        /// noeof                        ..FV.....T.
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("noeof")]
        noeof = 8,
        /// <summary>
        /// nodisabled                   ..FV.....T.
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("nodisabled")]
        nodisabled = 16
    }

    /// <summary>
    ///  set flags (default all+queue)
    /// </summary>
    [Flags]
    public enum AgraphmonitorFilterGenFlags
    {
        /// <summary>
        /// none                         ..FV.....T.
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("none")]
        none = 0,
        /// <summary>
        /// all                          ..FV.....T.
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("all")]
        all = 1,
        /// <summary>
        /// queue                        ..FV.....T.
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("queue")]
        queue = 2,
        /// <summary>
        /// frame_count_in               ..FV.....T.
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("frame_count_in")]
        frame_count_in = 4,
        /// <summary>
        /// frame_count_out              ..FV.....T.
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("frame_count_out")]
        frame_count_out = 8,
        /// <summary>
        /// frame_count_delta              ..FV.....T.
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("frame_count_delta")]
        frame_count_delta = 16,
        /// <summary>
        /// pts                          ..FV.....T.
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("pts")]
        pts = 32,
        /// <summary>
        /// pts_delta                    ..FV.....T.
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("pts_delta")]
        pts_delta = 64,
        /// <summary>
        /// time                         ..FV.....T.
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("time")]
        time = 128,
        /// <summary>
        /// time_delta                   ..FV.....T.
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("time_delta")]
        time_delta = 256,
        /// <summary>
        /// timebase                     ..FV.....T.
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("timebase")]
        timebase = 512,
        /// <summary>
        /// format                       ..FV.....T.
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("format")]
        format = 1024,
        /// <summary>
        /// size                         ..FV.....T.
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("size")]
        size = 2048,
        /// <summary>
        /// rate                         ..FV.....T.
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("rate")]
        rate = 4096,
        /// <summary>
        /// eof                          ..FV.....T.
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("eof")]
        eof = 8192,
        /// <summary>
        /// sample_count_in              ..FV.....T.
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("sample_count_in")]
        sample_count_in = 16384,
        /// <summary>
        /// sample_count_out              ..FV.....T.
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("sample_count_out")]
        sample_count_out = 32768,
        /// <summary>
        /// sample_count_delta              ..FV.....T.
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("sample_count_delta")]
        sample_count_delta = 65536,
        /// <summary>
        /// disabled                     ..FV.....T.
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("disabled")]
        disabled = 131072
    }

    public static partial class FilterGeneratedExtensions
    {
        /// <summary>
        /// Show various filtergraph stats.
        /// </summary>
        public static AgraphmonitorFilterGen AgraphmonitorFilterGen(this AudioMap input0) => new AgraphmonitorFilterGen(input0);
    }
}