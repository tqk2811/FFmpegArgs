namespace FFmpegArgs.Filters.Generated
{
    /// <summary>
    /// TS anequalizer       A-&gt;N       Apply high-order audio parametric multi band equalizer.
    /// </summary>
    public class AnequalizerFilterGen : MixedOutputFilter<AudioMap>, ITimelineSupport, ISliceThreading
    {
        internal AnequalizerFilterGen(AudioMap input, bool curves) : base("anequalizer", input)
        {
            this.SetOption("curves", curves.ToFFmpegFlag());
            AddAudioMapOut();
            if (curves)
                AddImageMapOut();
        }

        /// <summary>
        ///  (default &quot;&quot;)
        /// </summary>
        public AnequalizerFilterGen _params(String _params) => this.SetOption("params", _params.ToString());
        /// <summary>
        ///  set video size (default &quot;hd720&quot;)
        /// </summary>
        public AnequalizerFilterGen size(Size size) => this.SetOption("size", $"{size.Width}x{size.Height}");
        /// <summary>
        ///  set max gain (from -900 to 900) (default 60)
        /// </summary>
        public AnequalizerFilterGen mgain(double mgain) => this.SetOptionRange("mgain", mgain, -900, 900);
        /// <summary>
        ///  set frequency scale (from 0 to 1) (default log)
        /// </summary>
        public AnequalizerFilterGen fscale(AnequalizerFilterGenFscale fscale) => this.SetOption("fscale", fscale.GetEnumAttribute<NameAttribute>().Name);
        /// <summary>
        ///  set frequency scale (from 0 to 1) (default log)
        /// </summary>
        public AnequalizerFilterGen fscale(int fscale) => this.SetOptionRange("fscale", fscale, 0, 1);
        /// <summary>
        ///  set channels curves colors (default &quot;red|green|blue|yellow|orange|lime|pink|magenta|brown&quot;)
        /// </summary>
        public AnequalizerFilterGen colors(String colors) => this.SetOption("colors", colors.ToString());
    }

    /// <summary>
    ///  set frequency scale (from 0 to 1) (default log)
    /// </summary>
    public enum AnequalizerFilterGenFscale
    {
        /// <summary>
        /// lin             0            ..FV....... linear
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("lin")]
        lin = 0,
        /// <summary>
        /// log             1            ..FV....... logarithmic
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("log")]
        log = 1
    }

    public static partial class FilterGeneratedExtensions
    {
        /// <summary>
        /// Apply high-order audio parametric multi band equalizer.
        /// </summary>
        public static AnequalizerFilterGen AnequalizerFilterGen(this AudioMap input0, bool curves = false) => new AnequalizerFilterGen(input0, curves);
    }
}