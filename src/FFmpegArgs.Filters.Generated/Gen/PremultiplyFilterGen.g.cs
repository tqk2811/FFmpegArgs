namespace FFmpegArgs.Filters.Generated
{
    /// <summary>
    /// TS premultiply       N-&gt;V       PreMultiply first stream with first plane of second stream.
    /// </summary>
    public class PremultiplyFilterGen : ImageToImageFilter, ITimelineSupport, ISliceThreading
    {
        internal PremultiplyFilterGen(params ImageMap[] inputs) : base("premultiply", inputs)
        {
            if (inputs.Length < 1 || inputs.Length > 2)
                throw new InvalidRangeException("Range Required: 1 <= inputs <= 2");
            if (inputs.Length == 1)
                this.SetOption("inplace", true.ToFFmpegFlag());
            AddMapOut();
        }

        /// <summary>
        ///  set planes (from 0 to 15) (default 15)
        /// </summary>
        public PremultiplyFilterGen planes(int planes) => this.SetOptionRange("planes", planes, 0, 15);
        /// <summary>
        ///  enable inplace mode (default false)
        /// </summary>
        public PremultiplyFilterGen inplace(bool inplace) => this.SetOption("inplace", inplace.ToFFmpegFlag());
    }

    public static partial class FilterGeneratedExtensions
    {
        /// <summary>
        /// PreMultiply first stream with first plane of second stream.
        /// </summary>
        public static PremultiplyFilterGen PremultiplyFilterGen(this ImageMap input, params ImageMap[] inputs) => new PremultiplyFilterGen([input, ..inputs]);
    }
}