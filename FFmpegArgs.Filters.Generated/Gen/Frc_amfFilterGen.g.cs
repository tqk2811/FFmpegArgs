namespace FFmpegArgs.Filters.Generated
{
    /// <summary>
    /// .. frc_amf           V-&gt;V       AMF video Frame Rate Converter
    /// </summary>
    public class Frc_amfFilterGen : ImageToImageFilter
    {
        internal Frc_amfFilterGen(ImageMap input) : base("frc_amf", input)
        {
            AddMapOut();
        }

        /// <summary>
        ///  Engine type (from -1 to 3) (default -1)
        /// </summary>
        public Frc_amfFilterGen engine_type(Frc_amfFilterGenEngine_type engine_type) => this.SetOption("engine_type", engine_type.GetEnumAttribute<NameAttribute>().Name);
        /// <summary>
        ///  Engine type (from -1 to 3) (default -1)
        /// </summary>
        public Frc_amfFilterGen engine_type(int engine_type) => this.SetOptionRange("engine_type", engine_type, -1, 3);
        /// <summary>
        ///  Enable FRC (default true)
        /// </summary>
        public Frc_amfFilterGen enable(bool enable) => this.SetOption("enable", enable.ToFFmpegFlag());
        /// <summary>
        ///  Fallback behavior in case of low interpolation confidence (from 0 to 1) (default blend)
        /// </summary>
        public Frc_amfFilterGen fallback_mode(Frc_amfFilterGenFallback_mode fallback_mode) => this.SetOption("fallback_mode", fallback_mode.GetEnumAttribute<NameAttribute>().Name);
        /// <summary>
        ///  Fallback behavior in case of low interpolation confidence (from 0 to 1) (default blend)
        /// </summary>
        public Frc_amfFilterGen fallback_mode(int fallback_mode) => this.SetOptionRange("fallback_mode", fallback_mode, 0, 1);
        /// <summary>
        ///  Show FRC indicator square in the top left corner of the video. (default false)
        /// </summary>
        public Frc_amfFilterGen indicator(bool indicator) => this.SetOption("indicator", indicator.ToFFmpegFlag());
        /// <summary>
        ///  Level of hierarchical motion search (from 0 to 2) (default high)
        /// </summary>
        public Frc_amfFilterGen profile(Frc_amfFilterGenProfile profile) => this.SetOption("profile", profile.GetEnumAttribute<NameAttribute>().Name);
        /// <summary>
        ///  Level of hierarchical motion search (from 0 to 2) (default high)
        /// </summary>
        public Frc_amfFilterGen profile(int profile) => this.SetOptionRange("profile", profile, 0, 2);
        /// <summary>
        ///  Performance mode of the motion search (from 0 to 1) (default native)
        /// </summary>
        public Frc_amfFilterGen mv_search_mode(Frc_amfFilterGenMv_search_mode mv_search_mode) => this.SetOption("mv_search_mode", mv_search_mode.GetEnumAttribute<NameAttribute>().Name);
        /// <summary>
        ///  Performance mode of the motion search (from 0 to 1) (default native)
        /// </summary>
        public Frc_amfFilterGen mv_search_mode(int mv_search_mode) => this.SetOptionRange("mv_search_mode", mv_search_mode, 0, 1);
        /// <summary>
        ///  Enable dependency on future frame, improves quality for the cost of latency (default true)
        /// </summary>
        public Frc_amfFilterGen use_future_frame(bool use_future_frame) => this.SetOption("use_future_frame", use_future_frame.ToFFmpegFlag());
    }

    /// <summary>
    ///  Engine type (from -1 to 3) (default -1)
    /// </summary>
    public enum Frc_amfFilterGenEngine_type
    {
        /// <summary>
        /// dx11            3            ..FV....... DirectX 11
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("dx11")]
        dx11 = 3,
        /// <summary>
        /// dx12            1            ..FV....... DirectX 12
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("dx12")]
        dx12 = 1
    }

    /// <summary>
    ///  Fallback behavior in case of low interpolation confidence (from 0 to 1) (default blend)
    /// </summary>
    public enum Frc_amfFilterGenFallback_mode
    {
        /// <summary>
        /// duplicate       0            ..FV....... Duplicate frame
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("duplicate")]
        duplicate = 0,
        /// <summary>
        /// blend           1            ..FV....... Blend two frames together
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("blend")]
        blend = 1
    }

    /// <summary>
    ///  Level of hierarchical motion search (from 0 to 2) (default high)
    /// </summary>
    public enum Frc_amfFilterGenProfile
    {
        /// <summary>
        /// low             0            ..FV....... Less levels of hierarchical motion search. Only recommended for extremely low resolutions.
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("low")]
        low = 0,
        /// <summary>
        /// high            1            ..FV....... Recommended for any resolution up to 1440p.
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("high")]
        high = 1,
        /// <summary>
        /// super           2            ..FV....... More levels of hierarchical motion search. Recommended for resolutions 1440p or higher.
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("super")]
        super = 2
    }

    /// <summary>
    ///  Performance mode of the motion search (from 0 to 1) (default native)
    /// </summary>
    public enum Frc_amfFilterGenMv_search_mode
    {
        /// <summary>
        /// native          0            ..FV....... Conduct motion search on the full resolution of source images.
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("native")]
        native = 0,
        /// <summary>
        /// performance     1            ..FV....... Conduct motion search on the down scaled source images. Recommended for APU or low end GPU for better performance.
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("performance")]
        performance = 1
    }

    public static partial class FilterGeneratedExtensions
    {
        /// <summary>
        /// AMF video Frame Rate Converter
        /// </summary>
        public static Frc_amfFilterGen Frc_amfFilterGen(this ImageMap input0) => new Frc_amfFilterGen(input0);
    }
}