namespace FFmpegArgs.Filters.Generated
{
    /// <summary>
    /// TS lut               V-&gt;V       Compute and apply a lookup table to the RGB/YUV input video.
    /// </summary>
    public class LutFilterGen : ImageToImageFilter, ITimelineSupport, ISliceThreading
    {
        internal LutFilterGen(ImageMap input) : base("lut", input)
        {
            AddMapOut();
        }

        /// <summary>
        ///  set component #0 expression (default &quot;clipval&quot;)
        /// </summary>
        public LutFilterGen c0(ExpressionValue c0) => this.SetOption("c0", (string)c0);
        /// <summary>
        ///  set component #1 expression (default &quot;clipval&quot;)
        /// </summary>
        public LutFilterGen c1(ExpressionValue c1) => this.SetOption("c1", (string)c1);
        /// <summary>
        ///  set component #2 expression (default &quot;clipval&quot;)
        /// </summary>
        public LutFilterGen c2(ExpressionValue c2) => this.SetOption("c2", (string)c2);
        /// <summary>
        ///  set component #3 expression (default &quot;clipval&quot;)
        /// </summary>
        public LutFilterGen c3(ExpressionValue c3) => this.SetOption("c3", (string)c3);
        /// <summary>
        ///  set Y expression (default &quot;clipval&quot;)
        /// </summary>
        public LutFilterGen y(ExpressionValue y) => this.SetOption("y", (string)y);
        /// <summary>
        ///  set U expression (default &quot;clipval&quot;)
        /// </summary>
        public LutFilterGen u(ExpressionValue u) => this.SetOption("u", (string)u);
        /// <summary>
        ///  set V expression (default &quot;clipval&quot;)
        /// </summary>
        public LutFilterGen v(ExpressionValue v) => this.SetOption("v", (string)v);
        /// <summary>
        ///  set R expression (default &quot;clipval&quot;)
        /// </summary>
        public LutFilterGen r(ExpressionValue r) => this.SetOption("r", (string)r);
        /// <summary>
        ///  set G expression (default &quot;clipval&quot;)
        /// </summary>
        public LutFilterGen g(ExpressionValue g) => this.SetOption("g", (string)g);
        /// <summary>
        ///  set B expression (default &quot;clipval&quot;)
        /// </summary>
        public LutFilterGen b(ExpressionValue b) => this.SetOption("b", (string)b);
        /// <summary>
        ///  set A expression (default &quot;clipval&quot;)
        /// </summary>
        public LutFilterGen a(ExpressionValue a) => this.SetOption("a", (string)a);
    }

    public static partial class FilterGeneratedExtensions
    {
        /// <summary>
        /// Compute and apply a lookup table to the RGB/YUV input video.
        /// </summary>
        public static LutFilterGen LutFilterGen(this ImageMap input0) => new LutFilterGen(input0);
    }
}