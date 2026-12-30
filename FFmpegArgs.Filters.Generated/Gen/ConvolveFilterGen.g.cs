namespace FFmpegArgs.Filters.Generated
{
    /// <summary>
    /// TS convolve          VV-&gt;V      Convolve first video stream with second video stream.
    /// </summary>
    public class ConvolveFilterGen : ImageToImageFilter, ITimelineSupport, ISliceThreading
    {
        internal ConvolveFilterGen(params ImageMap[] inputs) : base("convolve", inputs)
        {
            AddMapOut();
        }

        /// <summary>
        ///  set planes to convolve (from 0 to 15) (default 7)
        /// </summary>
        public ConvolveFilterGen planes(int planes) => this.SetOptionRange("planes", planes, 0, 15);
        /// <summary>
        ///  when to process impulses (from 0 to 1) (default all)
        /// </summary>
        public ConvolveFilterGen impulse(ConvolveFilterGenImpulse impulse) => this.SetOption("impulse", impulse.GetEnumAttribute<NameAttribute>().Name);
        /// <summary>
        ///  when to process impulses (from 0 to 1) (default all)
        /// </summary>
        public ConvolveFilterGen impulse(int impulse) => this.SetOptionRange("impulse", impulse, 0, 1);
        /// <summary>
        ///  set noise (from 0 to 1) (default 1e-07)
        /// </summary>
        public ConvolveFilterGen noise(float noise) => this.SetOptionRange("noise", noise, 0, 1);
        /// <summary>
        ///  Action to take when encountering EOF from secondary input  (from 0 to 2) (default repeat)
        /// </summary>
        public ConvolveFilterGen eof_action(ConvolveFilterGenEof_action eof_action) => this.SetOption("eof_action", eof_action.GetEnumAttribute<NameAttribute>().Name);
        /// <summary>
        ///  Action to take when encountering EOF from secondary input  (from 0 to 2) (default repeat)
        /// </summary>
        public ConvolveFilterGen eof_action(int eof_action) => this.SetOptionRange("eof_action", eof_action, 0, 2);
        /// <summary>
        ///  force termination when the shortest input terminates (default false)
        /// </summary>
        public ConvolveFilterGen shortest(bool shortest) => this.SetOption("shortest", shortest.ToFFmpegFlag());
        /// <summary>
        ///  extend last frame of secondary streams beyond EOF (default true)
        /// </summary>
        public ConvolveFilterGen repeatlast(bool repeatlast) => this.SetOption("repeatlast", repeatlast.ToFFmpegFlag());
        /// <summary>
        ///  How strictly to sync streams based on secondary input timestamps (from 0 to 1) (default default)
        /// </summary>
        public ConvolveFilterGen ts_sync_mode(ConvolveFilterGenTs_sync_mode ts_sync_mode) => this.SetOption("ts_sync_mode", ts_sync_mode.GetEnumAttribute<NameAttribute>().Name);
        /// <summary>
        ///  How strictly to sync streams based on secondary input timestamps (from 0 to 1) (default default)
        /// </summary>
        public ConvolveFilterGen ts_sync_mode(int ts_sync_mode) => this.SetOptionRange("ts_sync_mode", ts_sync_mode, 0, 1);
    }

    /// <summary>
    ///  when to process impulses (from 0 to 1) (default all)
    /// </summary>
    public enum ConvolveFilterGenImpulse
    {
        /// <summary>
        /// first           0            ..FV....... process only first impulse, ignore rest
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("first")]
        first = 0,
        /// <summary>
        /// all             1            ..FV....... process all impulses
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("all")]
        all = 1
    }

    /// <summary>
    ///  Action to take when encountering EOF from secondary input  (from 0 to 2) (default repeat)
    /// </summary>
    public enum ConvolveFilterGenEof_action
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
    public enum ConvolveFilterGenTs_sync_mode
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
        /// Convolve first video stream with second video stream.
        /// </summary>
        public static ConvolveFilterGen ConvolveFilterGen(this ImageMap input0, ImageMap input1) => new ConvolveFilterGen(input0, input1);
    }
}