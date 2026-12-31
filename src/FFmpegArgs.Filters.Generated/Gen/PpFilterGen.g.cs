namespace FFmpegArgs.Filters.Generated
{
    /// <summary>
    /// T.C pp                V-&gt;V       Filter video using libpostproc.
    /// </summary>
    [Obsolete("ffmpeg 8.0 removed libpostproc and this filter with it, only older versions have it. Use another filter instead, such as deblock, fspp or pp7.")]
    public class PpFilterGen : ImageToImageFilter, ITimelineSupport, ICommandSupport
    {
        internal PpFilterGen(ImageMap input) : base("pp", input)
        {
            AddMapOut();
        }

        /// <summary>
        ///  set postprocess subfilters (default &quot;de&quot;)
        /// </summary>
        public PpFilterGen subfilters(String subfilters) => this.SetOption("subfilters", subfilters.ToString());
    }

    public static partial class FilterGeneratedExtensions
    {
        /// <summary>
        /// Filter video using libpostproc.
        /// </summary>
        [Obsolete("ffmpeg 8.0 removed libpostproc and this filter with it, only older versions have it. Use another filter instead, such as deblock, fspp or pp7.")]
        public static PpFilterGen PpFilterGen(this ImageMap input0) => new PpFilterGen(input0);
    }
}