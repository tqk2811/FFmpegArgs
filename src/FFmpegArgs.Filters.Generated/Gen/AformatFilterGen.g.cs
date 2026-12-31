namespace FFmpegArgs.Filters.Generated
{
    /// <summary>
    /// .. aformat           A-&gt;A       Convert the input audio to one of the specified formats.
    /// </summary>
    public class AformatFilterGen : AudioToAudioFilter
    {
        internal AformatFilterGen(AudioMap input) : base("aformat", input)
        {
            AddMapOut();
        }

        /// <summary>
        ///  A &#39;|&#39;-separated list of sample formats.
        /// </summary>
        public AformatFilterGen sample_fmts(params AVSampleFormat[] sample_fmts) => this.SetOption("sample_fmts", sample_fmts.ToArrayValue(x => x.GetEnumAttribute<NameAttribute>().Name));
        /// <summary>
        ///  A &#39;|&#39;-separated list of sample formats.
        /// </summary>
        public AformatFilterGen f(params AVSampleFormat[] f) => this.SetOption("f", f.ToArrayValue(x => x.GetEnumAttribute<NameAttribute>().Name));
        /// <summary>
        ///  A &#39;|&#39;-separated list of sample rates.
        /// </summary>
        public AformatFilterGen sample_rates(params int[] sample_rates) => this.SetOption("sample_rates", sample_rates.ToArrayValue(x => x.ToString(System.Globalization.CultureInfo.InvariantCulture)));
        /// <summary>
        ///  A &#39;|&#39;-separated list of sample rates.
        /// </summary>
        public AformatFilterGen r(params int[] r) => this.SetOption("r", r.ToArrayValue(x => x.ToString(System.Globalization.CultureInfo.InvariantCulture)));
        /// <summary>
        ///  A &#39;|&#39;-separated list of channel layouts.
        /// </summary>
        public AformatFilterGen channel_layouts(params ChannelLayout[] channel_layouts) => this.SetOption("channel_layouts", channel_layouts.ToArrayValue(x => x.GetEnumAttribute<NameAttribute>().Name));
        /// <summary>
        ///  A &#39;|&#39;-separated list of channel layouts.
        /// </summary>
        public AformatFilterGen cl(params ChannelLayout[] cl) => this.SetOption("cl", cl.ToArrayValue(x => x.GetEnumAttribute<NameAttribute>().Name));
    }

    public static partial class FilterGeneratedExtensions
    {
        /// <summary>
        /// Convert the input audio to one of the specified formats.
        /// </summary>
        public static AformatFilterGen AformatFilterGen(this AudioMap input0) => new AformatFilterGen(input0);
    }
}