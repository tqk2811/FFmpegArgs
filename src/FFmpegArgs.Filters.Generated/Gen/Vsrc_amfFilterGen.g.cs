namespace FFmpegArgs.Filters.Generated
{
    /// <summary>
    /// .. vsrc_amf          |-&gt;V       AMD AMF screen capture
    /// </summary>
    public class Vsrc_amfFilterGen : SourceToImageFilter
    {
        internal Vsrc_amfFilterGen(IImageFilterGraph input) : base("vsrc_amf", input)
        {
            AddMapOut();
        }

        /// <summary>
        ///  Index of display monitor to capture (from 0 to 8) (default 0)
        /// </summary>
        public Vsrc_amfFilterGen monitor_index(int monitor_index) => this.SetOptionRange("monitor_index", monitor_index, 0, 8);
        /// <summary>
        ///  Capture framerate (default &quot;60&quot;)
        /// </summary>
        public Vsrc_amfFilterGen framerate(Rational framerate) => this.SetOption("framerate", framerate.ToString());
        /// <summary>
        ///  Use display output duplication for screen capture (default true)
        /// </summary>
        public Vsrc_amfFilterGen duplicate_output(bool duplicate_output) => this.SetOption("duplicate_output", duplicate_output.ToFFmpegFlag());
        /// <summary>
        ///  Capture synchronization mode (from 0 to 2) (default keep_framerate)
        /// </summary>
        public Vsrc_amfFilterGen capture_mode(Vsrc_amfFilterGenCapture_mode capture_mode) => this.SetOption("capture_mode", capture_mode.GetEnumAttribute<NameAttribute>().Name);
        /// <summary>
        ///  Capture synchronization mode (from 0 to 2) (default keep_framerate)
        /// </summary>
        public Vsrc_amfFilterGen capture_mode(int capture_mode) => this.SetOptionRange("capture_mode", capture_mode, 0, 2);
    }

    /// <summary>
    ///  Capture synchronization mode (from 0 to 2) (default keep_framerate)
    /// </summary>
    public enum Vsrc_amfFilterGenCapture_mode
    {
        /// <summary>
        /// keep_framerate  0            ..FV....... Capture component maintains the frame rate
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("keep_framerate")]
        keep_framerate = 0,
        /// <summary>
        /// wait_for_present 1            ..FV....... Capture component waits for flip (present) event
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("wait_for_present")]
        wait_for_present = 1,
        /// <summary>
        /// get_current     2            ..FV....... Returns current visible surface immediately
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("get_current")]
        get_current = 2
    }

    public static partial class FilterGeneratedExtensions
    {
        /// <summary>
        /// AMD AMF screen capture
        /// </summary>
        public static Vsrc_amfFilterGen Vsrc_amfFilterGen(this IImageFilterGraph input) => new Vsrc_amfFilterGen(input);
    }
}