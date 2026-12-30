namespace FFmpegArgs.Filters.Generated
{
    /// <summary>
    /// TS lutyuv            V-&gt;V       Compute and apply a lookup table to the YUV input video.
    /// </summary>
    public class LutyuvFilterGen : ImageToImageFilter, ITimelineSupport, ISliceThreading
    {
        internal LutyuvFilterGen(ImageMap input) : base("lutyuv", input)
        {
            AddMapOut();
        }

        /// <summary>
        ///  set component #0 expression (default &quot;clipval&quot;)
        /// </summary>
        public LutyuvFilterGen c0(ExpressionValue c0) => this.SetOption("c0", (string)c0);
        /// <summary>
        ///  set component #1 expression (default &quot;clipval&quot;)
        /// </summary>
        public LutyuvFilterGen c1(ExpressionValue c1) => this.SetOption("c1", (string)c1);
        /// <summary>
        ///  set component #2 expression (default &quot;clipval&quot;)
        /// </summary>
        public LutyuvFilterGen c2(ExpressionValue c2) => this.SetOption("c2", (string)c2);
        /// <summary>
        ///  set component #3 expression (default &quot;clipval&quot;)
        /// </summary>
        public LutyuvFilterGen c3(ExpressionValue c3) => this.SetOption("c3", (string)c3);
        /// <summary>
        ///  set Y expression (default &quot;clipval&quot;)
        /// </summary>
        public LutyuvFilterGen y(ExpressionValue y) => this.SetOption("y", (string)y);
        /// <summary>
        ///  set U expression (default &quot;clipval&quot;)
        /// </summary>
        public LutyuvFilterGen u(ExpressionValue u) => this.SetOption("u", (string)u);
        /// <summary>
        ///  set V expression (default &quot;clipval&quot;)
        /// </summary>
        public LutyuvFilterGen v(ExpressionValue v) => this.SetOption("v", (string)v);
        /// <summary>
        ///  set R expression (default &quot;clipval&quot;)
        /// </summary>
        public LutyuvFilterGen r(ExpressionValue r) => this.SetOption("r", (string)r);
        /// <summary>
        ///  set G expression (default &quot;clipval&quot;)
        /// </summary>
        public LutyuvFilterGen g(ExpressionValue g) => this.SetOption("g", (string)g);
        /// <summary>
        ///  set B expression (default &quot;clipval&quot;)
        /// </summary>
        public LutyuvFilterGen b(ExpressionValue b) => this.SetOption("b", (string)b);
        /// <summary>
        ///  set A expression (default &quot;clipval&quot;)
        /// </summary>
        public LutyuvFilterGen a(ExpressionValue a) => this.SetOption("a", (string)a);
    }

    public static partial class FilterGeneratedExtensions
    {
        /// <summary>
        /// Compute and apply a lookup table to the YUV input video.
        /// </summary>
        public static LutyuvFilterGen LutyuvFilterGen(this ImageMap input0) => new LutyuvFilterGen(input0);
    }
}