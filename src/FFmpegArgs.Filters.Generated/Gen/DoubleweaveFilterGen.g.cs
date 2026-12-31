namespace FFmpegArgs.Filters.Generated
{
    /// <summary>
    /// .S doubleweave       V-&gt;V       Weave input video fields into double number of frames.
    /// </summary>
    public class DoubleweaveFilterGen : ImageToImageFilter, ISliceThreading
    {
        internal DoubleweaveFilterGen(ImageMap input) : base("doubleweave", input)
        {
            AddMapOut();
        }

        /// <summary>
        ///  set first field (from 0 to 1) (default top)
        /// </summary>
        public DoubleweaveFilterGen first_field(DoubleweaveFilterGenFirst_field first_field) => this.SetOption("first_field", first_field.GetEnumAttribute<NameAttribute>().Name);
        /// <summary>
        ///  set first field (from 0 to 1) (default top)
        /// </summary>
        public DoubleweaveFilterGen first_field(int first_field) => this.SetOptionRange("first_field", first_field, 0, 1);
    }

    /// <summary>
    ///  set first field (from 0 to 1) (default top)
    /// </summary>
    public enum DoubleweaveFilterGenFirst_field
    {
        /// <summary>
        /// top             0            ..FV....... set top field first
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("top")]
        top = 0,
        /// <summary>
        /// t               0            ..FV....... set top field first
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("t")]
        t = 0,
        /// <summary>
        /// bottom          1            ..FV....... set bottom field first
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("bottom")]
        bottom = 1,
        /// <summary>
        /// b               1            ..FV....... set bottom field first
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("b")]
        b = 1
    }

    public static partial class FilterGeneratedExtensions
    {
        /// <summary>
        /// Weave input video fields into double number of frames.
        /// </summary>
        public static DoubleweaveFilterGen DoubleweaveFilterGen(this ImageMap input0) => new DoubleweaveFilterGen(input0);
    }
}