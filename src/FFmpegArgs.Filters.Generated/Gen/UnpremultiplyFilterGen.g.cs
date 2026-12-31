namespace FFmpegArgs.Filters.Generated
{
    /// <summary>
    /// TS unpremultiply     N-&gt;V       UnPreMultiply first stream with first plane of second stream.
    /// </summary>
    public class UnpremultiplyFilterGen : ImageToImageFilter, ITimelineSupport, ISliceThreading
    {
        internal UnpremultiplyFilterGen(params ImageMap[] inputs) : base("unpremultiply", inputs)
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
        public UnpremultiplyFilterGen planes(int planes) => this.SetOptionRange("planes", planes, 0, 15);
        /// <summary>
        ///  enable inplace mode (default false)
        /// </summary>
        public UnpremultiplyFilterGen inplace(bool inplace) => this.SetOption("inplace", inplace.ToFFmpegFlag());
    }

    public static partial class FilterGeneratedExtensions
    {
        /// <summary>
        /// UnPreMultiply first stream with first plane of second stream.
        /// </summary>
        public static UnpremultiplyFilterGen UnpremultiplyFilterGen(this ImageMap input, params ImageMap[] inputs) => new UnpremultiplyFilterGen([input, ..inputs]);
    }
}