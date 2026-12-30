namespace FFmpegArgs.Filters.Generated
{
    /// <summary>
    /// TS xcorrelate        VV-&gt;V      Cross-correlate first video stream with second video stream.
    /// </summary>
    public class XcorrelateFilterGen : ImageToImageFilter, ITimelineSupport, ISliceThreading
    {
        internal XcorrelateFilterGen(params ImageMap[] inputs) : base("xcorrelate", inputs)
        {
            AddMapOut();
        }

        /// <summary>
        ///  set planes to cross-correlate (from 0 to 15) (default 7)
        /// </summary>
        public XcorrelateFilterGen planes(int planes) => this.SetOptionRange("planes", planes, 0, 15);
        /// <summary>
        ///  when to process secondary frame (from 0 to 1) (default all)
        /// </summary>
        public XcorrelateFilterGen secondary(XcorrelateFilterGenSecondary secondary) => this.SetOption("secondary", secondary.GetEnumAttribute<NameAttribute>().Name);
        /// <summary>
        ///  when to process secondary frame (from 0 to 1) (default all)
        /// </summary>
        public XcorrelateFilterGen secondary(int secondary) => this.SetOptionRange("secondary", secondary, 0, 1);
        /// <summary>
        ///  Action to take when encountering EOF from secondary input  (from 0 to 2) (default repeat)
        /// </summary>
        public XcorrelateFilterGen eof_action(XcorrelateFilterGenEof_action eof_action) => this.SetOption("eof_action", eof_action.GetEnumAttribute<NameAttribute>().Name);
        /// <summary>
        ///  Action to take when encountering EOF from secondary input  (from 0 to 2) (default repeat)
        /// </summary>
        public XcorrelateFilterGen eof_action(int eof_action) => this.SetOptionRange("eof_action", eof_action, 0, 2);
        /// <summary>
        ///  force termination when the shortest input terminates (default false)
        /// </summary>
        public XcorrelateFilterGen shortest(bool shortest) => this.SetOption("shortest", shortest.ToFFmpegFlag());
        /// <summary>
        ///  extend last frame of secondary streams beyond EOF (default true)
        /// </summary>
        public XcorrelateFilterGen repeatlast(bool repeatlast) => this.SetOption("repeatlast", repeatlast.ToFFmpegFlag());
        /// <summary>
        ///  How strictly to sync streams based on secondary input timestamps (from 0 to 1) (default default)
        /// </summary>
        public XcorrelateFilterGen ts_sync_mode(XcorrelateFilterGenTs_sync_mode ts_sync_mode) => this.SetOption("ts_sync_mode", ts_sync_mode.GetEnumAttribute<NameAttribute>().Name);
        /// <summary>
        ///  How strictly to sync streams based on secondary input timestamps (from 0 to 1) (default default)
        /// </summary>
        public XcorrelateFilterGen ts_sync_mode(int ts_sync_mode) => this.SetOptionRange("ts_sync_mode", ts_sync_mode, 0, 1);
    }

    /// <summary>
    ///  when to process secondary frame (from 0 to 1) (default all)
    /// </summary>
    public enum XcorrelateFilterGenSecondary
    {
        /// <summary>
        /// first           0            ..FV....... process only first secondary frame, ignore rest
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("first")]
        first = 0,
        /// <summary>
        /// all             1            ..FV....... process all secondary frames
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("all")]
        all = 1
    }

    /// <summary>
    ///  Action to take when encountering EOF from secondary input  (from 0 to 2) (default repeat)
    /// </summary>
    public enum XcorrelateFilterGenEof_action
    {
        /// <summary>
        /// repeat          0            ..FV....... Repeat the previous frame.
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("repeat")]
        repeat = 0,
        /// <summary>
        /// endall          1            ..FV....... End both streams.
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("endall")]
        endall = 1,
        /// <summary>
        /// pass            2            ..FV....... Pass through the main input.
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("pass")]
        pass = 2
    }

    /// <summary>
    ///  How strictly to sync streams based on secondary input timestamps (from 0 to 1) (default default)
    /// </summary>
    public enum XcorrelateFilterGenTs_sync_mode
    {
        /// <summary>
        /// default         0            ..FV....... Frame from secondary input with the nearest lower or equal timestamp to the primary input frame
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("default")]
        _default = 0,
        /// <summary>
        /// nearest         1            ..FV....... Frame from secondary input with the absolute nearest timestamp to the primary input frame
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("nearest")]
        nearest = 1
    }

    public static partial class FilterGeneratedExtensions
    {
        /// <summary>
        /// Cross-correlate first video stream with second video stream.
        /// </summary>
        public static XcorrelateFilterGen XcorrelateFilterGen(this ImageMap input0, ImageMap input1) => new XcorrelateFilterGen(input0, input1);
    }
}