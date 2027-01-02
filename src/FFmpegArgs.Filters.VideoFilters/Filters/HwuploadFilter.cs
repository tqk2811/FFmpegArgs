/*
hwupload AVOptions:
   derive_device     <string>     ..FV....... Derive a new device of this type
*/
namespace FFmpegArgs.Filters.VideoFilters
{
    /// <summary>
    /// ... hwupload          V->V       Upload a normal frame to a hardware frame<br></br>
    /// https://ffmpeg.org/ffmpeg-filters.html#hwupload-1
    /// </summary>
    public class HwuploadFilter : ImageToImageFilter
    {
        internal HwuploadFilter(ImageMap imageMap) : base("hwupload", imageMap)
        {
            AddMapOut();
        }
        /// <summary>
        /// Upload to a device of this type, derived from the filter device.
        /// </summary>
        public HwuploadFilter DeriveDevice(HwDeviceType type)
            => this.SetOption("derive_device", type.ToString());
        /// <summary>
        /// Upload to a device of this type, derived from the filter device.
        /// </summary>
        public HwuploadFilter DeriveDevice(string type)
            => this.SetOption("derive_device", type);
    }
    /// <summary>
    /// 
    /// </summary>
    public static class HwuploadFilterExtension
    {
        /// <summary>
        /// Upload a normal frame to a hardware frame.<br></br>
        /// The graph needs a device: set it with <c>FilterHwDevice</c> (see <c>InitHwDevice</c>).
        /// </summary>
        public static HwuploadFilter HwuploadFilter(this ImageMap imageMap)
            => new HwuploadFilter(imageMap);
    }
}
