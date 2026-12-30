namespace FFmpegArgs.Filters.Generated
{
    /// <summary>
    /// .. hwdownload        V-&gt;V       Download a hardware frame to a normal frame
    /// </summary>
    public class HwdownloadFilterGen : ImageToImageFilter
    {
        internal HwdownloadFilterGen(ImageMap input) : base("hwdownload", input)
        {
            AddMapOut();
        }
    }

    public static partial class FilterGeneratedExtensions
    {
        /// <summary>
        /// Download a hardware frame to a normal frame
        /// </summary>
        public static HwdownloadFilterGen HwdownloadFilterGen(this ImageMap input0) => new HwdownloadFilterGen(input0);
    }
}