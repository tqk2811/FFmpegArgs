/*
hwmap AVOptions:
   mode              <flags>      ..FV....... Frame mapping mode (default read+write)
     read                         ..FV....... Mapping should be readable
     write                        ..FV....... Mapping should be writeable
     overwrite                    ..FV....... Mapping will always overwrite the entire frame
     direct                       ..FV....... Mapping should not involve any copying
   derive_device     <string>     ..FV....... Derive a new device of this type
   reverse           <int>        ..FV....... Map in reverse (create and allocate in the sink) (from 0 to 1) (default 0)
*/
namespace FFmpegArgs.Filters.VideoFilters
{
    /// <summary>
    /// ... hwmap             V->V       Map hardware frames<br></br>
    /// https://ffmpeg.org/ffmpeg-filters.html#hwmap
    /// </summary>
    public class HwmapFilter : ImageToImageFilter
    {
        // listed by hand: no reflection over the enum, which keeps NativeAOT happy
        static readonly HwmapMode[] _modes = { HwmapMode.read, HwmapMode.write, HwmapMode.overwrite, HwmapMode.direct };

        internal HwmapFilter(ImageMap imageMap) : base("hwmap", imageMap)
        {
            AddMapOut();
        }
        /// <summary>
        /// Frame mapping mode (default read+write).
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">No flag is set, or one that the enum does not have</exception>
        public HwmapFilter Mode(HwmapMode mode)
        {
            HwmapMode all = HwmapMode.read | HwmapMode.write | HwmapMode.overwrite | HwmapMode.direct;
            if (mode == 0 || (mode & ~all) != 0)
                throw new ArgumentOutOfRangeException(nameof(mode), mode, $"Set one or more {nameof(HwmapMode)} values");
            return this.SetOption("mode", string.Join("+", _modes.Where(x => (mode & x) != 0).Select(x => x.ToString())));
        }
        /// <summary>
        /// Map to a device of this type, derived from the device of the input frames.<br></br>
        /// ffmpeg ignores it when the input frames are in system memory.
        /// </summary>
        public HwmapFilter DeriveDevice(HwDeviceType type)
            => this.SetOption("derive_device", type.ToString());
        /// <summary>
        /// Map to a device of this type, derived from the device of the input frames.<br></br>
        /// ffmpeg ignores it when the input frames are in system memory.
        /// </summary>
        public HwmapFilter DeriveDevice(string type)
            => this.SetOption("derive_device", type);
        /// <summary>
        /// Map in reverse: create and allocate the frames in the sink.
        /// </summary>
        public HwmapFilter Reverse(bool reverse)
            => this.SetOption("reverse", reverse.ToFFmpegFlag());
    }
    /// <summary>
    /// 
    /// </summary>
    public static class HwmapFilterExtension
    {
        /// <summary>
        /// Map hardware frames to system memory or to another device.
        /// </summary>
        public static HwmapFilter HwmapFilter(this ImageMap imageMap)
            => new HwmapFilter(imageMap);
    }
    /// <summary>
    /// Frame mapping mode of hwmap.
    /// </summary>
    [Flags]
    public enum HwmapMode
    {
        /// <summary>
        /// Mapping should be readable.
        /// </summary>
        read = 1,
        /// <summary>
        /// Mapping should be writeable.
        /// </summary>
        write = 2,
        /// <summary>
        /// Mapping will always overwrite the entire frame.
        /// </summary>
        overwrite = 4,
        /// <summary>
        /// Mapping should not involve any copying.
        /// </summary>
        direct = 8,
    }
}
