namespace FFmpegArgs.Filters.Generated
{
    /// <summary>
    /// TS anlms             AA-&gt;A      Apply Normalized Least-Mean-Squares algorithm to first audio stream.
    /// </summary>
    public class AnlmsFilterGen : AudioToAudioFilter, ITimelineSupport, ISliceThreading
    {
        internal AnlmsFilterGen(params AudioMap[] inputs) : base("anlms", inputs)
        {
            AddMapOut();
        }

        /// <summary>
        ///  set the filter order (from 1 to 32767) (default 256)
        /// </summary>
        public AnlmsFilterGen order(int order) => this.SetOptionRange("order", order, 1, 32767);
        /// <summary>
        ///  set the filter mu (from 0 to 2) (default 0.75)
        /// </summary>
        public AnlmsFilterGen mu(float mu) => this.SetOptionRange("mu", mu, 0, 2);
        /// <summary>
        ///  set the filter eps (from 0 to 1) (default 1)
        /// </summary>
        public AnlmsFilterGen eps(float eps) => this.SetOptionRange("eps", eps, 0, 1);
        /// <summary>
        ///  set the filter leakage (from 0 to 1) (default 0)
        /// </summary>
        public AnlmsFilterGen leakage(float leakage) => this.SetOptionRange("leakage", leakage, 0, 1);
        /// <summary>
        ///  set output mode (from 0 to 4) (default o)
        /// </summary>
        public AnlmsFilterGen out_mode(AnlmsFilterGenOut_mode out_mode) => this.SetOption("out_mode", out_mode.GetEnumAttribute<NameAttribute>().Name);
        /// <summary>
        ///  set output mode (from 0 to 4) (default o)
        /// </summary>
        public AnlmsFilterGen out_mode(int out_mode) => this.SetOptionRange("out_mode", out_mode, 0, 4);
        /// <summary>
        ///  set processing precision (from 0 to 2) (default auto)
        /// </summary>
        public AnlmsFilterGen precision(AnlmsFilterGenPrecision precision) => this.SetOption("precision", precision.GetEnumAttribute<NameAttribute>().Name);
        /// <summary>
        ///  set processing precision (from 0 to 2) (default auto)
        /// </summary>
        public AnlmsFilterGen precision(int precision) => this.SetOptionRange("precision", precision, 0, 2);
    }

    /// <summary>
    ///  set output mode (from 0 to 4) (default o)
    /// </summary>
    public enum AnlmsFilterGenOut_mode
    {
        /// <summary>
        /// i               0            ..F.A....T. input
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("i")]
        i = 0,
        /// <summary>
        /// d               1            ..F.A....T. desired
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("d")]
        d = 1,
        /// <summary>
        /// o               2            ..F.A....T. output
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("o")]
        o = 2,
        /// <summary>
        /// n               3            ..F.A....T. noise
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("n")]
        n = 3,
        /// <summary>
        /// e               4            ..F.A....T. error
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("e")]
        e = 4
    }

    /// <summary>
    ///  set processing precision (from 0 to 2) (default auto)
    /// </summary>
    public enum AnlmsFilterGenPrecision
    {
        /// <summary>
        /// auto            0            ..F.A...... set auto processing precision
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("auto")]
        auto = 0,
        /// <summary>
        /// float           1            ..F.A...... set single-floating point processing precision
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("float")]
        _float = 1,
        /// <summary>
        /// double          2            ..F.A...... set double-floating point processing precision
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("double")]
        _double = 2
    }

    public static partial class FilterGeneratedExtensions
    {
        /// <summary>
        /// Apply Normalized Least-Mean-Squares algorithm to first audio stream.
        /// </summary>
        public static AnlmsFilterGen AnlmsFilterGen(this AudioMap input0, AudioMap input1) => new AnlmsFilterGen(input0, input1);
    }
}