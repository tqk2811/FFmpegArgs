namespace FFmpegArgs.Filters.Generated
{
    /// <summary>
    /// .. adrawgraph        A-&gt;V       Draw a graph using input audio metadata.
    /// </summary>
    public class AdrawgraphFilterGen : AudioToImageFilter
    {
        internal AdrawgraphFilterGen(AudioMap input) : base("adrawgraph", input)
        {
            AddMapOut();
        }

        /// <summary>
        ///  set 1st metadata key (default &quot;&quot;)
        /// </summary>
        public AdrawgraphFilterGen m1(String m1) => this.SetOption("m1", m1.ToString());
        /// <summary>
        ///  set 1st foreground color expression (default &quot;0xffff0000&quot;)
        /// </summary>
        public AdrawgraphFilterGen fg1(ExpressionValue fg1) => this.SetOption("fg1", (string)fg1);
        /// <summary>
        ///  set 2nd metadata key (default &quot;&quot;)
        /// </summary>
        public AdrawgraphFilterGen m2(String m2) => this.SetOption("m2", m2.ToString());
        /// <summary>
        ///  set 2nd foreground color expression (default &quot;0xff00ff00&quot;)
        /// </summary>
        public AdrawgraphFilterGen fg2(ExpressionValue fg2) => this.SetOption("fg2", (string)fg2);
        /// <summary>
        ///  set 3rd metadata key (default &quot;&quot;)
        /// </summary>
        public AdrawgraphFilterGen m3(String m3) => this.SetOption("m3", m3.ToString());
        /// <summary>
        ///  set 3rd foreground color expression (default &quot;0xffff00ff&quot;)
        /// </summary>
        public AdrawgraphFilterGen fg3(ExpressionValue fg3) => this.SetOption("fg3", (string)fg3);
        /// <summary>
        ///  set 4th metadata key (default &quot;&quot;)
        /// </summary>
        public AdrawgraphFilterGen m4(String m4) => this.SetOption("m4", m4.ToString());
        /// <summary>
        ///  set 4th foreground color expression (default &quot;0xffffff00&quot;)
        /// </summary>
        public AdrawgraphFilterGen fg4(ExpressionValue fg4) => this.SetOption("fg4", (string)fg4);
        /// <summary>
        ///  set background color (default &quot;white&quot;)
        /// </summary>
        public AdrawgraphFilterGen bg(Color bg) => this.SetOption("bg", bg.ToHexStringRGBA());
        /// <summary>
        ///  set minimal value (from INT_MIN to INT_MAX) (default -1)
        /// </summary>
        public AdrawgraphFilterGen min(float min) => this.SetOptionRange("min", min, INT_MIN, INT_MAX);
        /// <summary>
        ///  set maximal value (from INT_MIN to INT_MAX) (default 1)
        /// </summary>
        public AdrawgraphFilterGen max(float max) => this.SetOptionRange("max", max, INT_MIN, INT_MAX);
        /// <summary>
        ///  set graph mode (from 0 to 2) (default line)
        /// </summary>
        public AdrawgraphFilterGen mode(AdrawgraphFilterGenMode mode) => this.SetOption("mode", mode.GetEnumAttribute<NameAttribute>().Name);
        /// <summary>
        ///  set graph mode (from 0 to 2) (default line)
        /// </summary>
        public AdrawgraphFilterGen mode(int mode) => this.SetOptionRange("mode", mode, 0, 2);
        /// <summary>
        ///  set slide mode (from 0 to 4) (default frame)
        /// </summary>
        public AdrawgraphFilterGen slide(AdrawgraphFilterGenSlide slide) => this.SetOption("slide", slide.GetEnumAttribute<NameAttribute>().Name);
        /// <summary>
        ///  set slide mode (from 0 to 4) (default frame)
        /// </summary>
        public AdrawgraphFilterGen slide(int slide) => this.SetOptionRange("slide", slide, 0, 4);
        /// <summary>
        ///  set graph size (default &quot;900x256&quot;)
        /// </summary>
        public AdrawgraphFilterGen size(Size size) => this.SetOption("size", $"{size.Width}x{size.Height}");
        /// <summary>
        ///  set video rate (default &quot;25&quot;)
        /// </summary>
        public AdrawgraphFilterGen rate(Rational rate) => this.SetOption("rate", rate.ToString());
    }

    /// <summary>
    ///  set graph mode (from 0 to 2) (default line)
    /// </summary>
    public enum AdrawgraphFilterGenMode
    {
        /// <summary>
        /// bar             0            ..FV....... draw bars
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("bar")]
        bar = 0,
        /// <summary>
        /// dot             1            ..FV....... draw dots
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("dot")]
        dot = 1,
        /// <summary>
        /// line            2            ..FV....... draw lines
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("line")]
        line = 2
    }

    /// <summary>
    ///  set slide mode (from 0 to 4) (default frame)
    /// </summary>
    public enum AdrawgraphFilterGenSlide
    {
        /// <summary>
        /// frame           0            ..FV....... draw new frames
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("frame")]
        frame = 0,
        /// <summary>
        /// replace         1            ..FV....... replace old columns with new
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("replace")]
        replace = 1,
        /// <summary>
        /// scroll          2            ..FV....... scroll from right to left
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("scroll")]
        scroll = 2,
        /// <summary>
        /// rscroll         3            ..FV....... scroll from left to right
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("rscroll")]
        rscroll = 3,
        /// <summary>
        /// picture         4            ..FV....... display graph in single frame
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("picture")]
        picture = 4
    }

    public static partial class FilterGeneratedExtensions
    {
        /// <summary>
        /// Draw a graph using input audio metadata.
        /// </summary>
        public static AdrawgraphFilterGen AdrawgraphFilterGen(this AudioMap input0) => new AdrawgraphFilterGen(input0);
    }
}