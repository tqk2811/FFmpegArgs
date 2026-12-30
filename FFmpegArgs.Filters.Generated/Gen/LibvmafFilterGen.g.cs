namespace FFmpegArgs.Filters.Generated
{
    /// <summary>
    /// .. libvmaf           VV-&gt;V      Calculate the VMAF between two video streams.
    /// </summary>
    public class LibvmafFilterGen : ImageToImageFilter
    {
        internal LibvmafFilterGen(params ImageMap[] inputs) : base("libvmaf", inputs)
        {
            AddMapOut();
        }

        /// <summary>
        ///  Set the file path to be used to write log.
        /// </summary>
        public LibvmafFilterGen log_path(String log_path) => this.SetOption("log_path", log_path.ToString());
        /// <summary>
        ///  Set the format of the log (csv, json, xml, or sub). (default &quot;xml&quot;)
        /// </summary>
        public LibvmafFilterGen log_fmt(String log_fmt) => this.SetOption("log_fmt", log_fmt.ToString());
        /// <summary>
        ///  Set the pool method to be used for computing vmaf.
        /// </summary>
        public LibvmafFilterGen pool(String pool) => this.SetOption("pool", pool.ToString());
        /// <summary>
        ///  Set number of threads to be used when computing vmaf. (from 0 to UINT32_MAX) (default 0)
        /// </summary>
        public LibvmafFilterGen n_threads(int n_threads) => this.SetOptionRange("n_threads", n_threads, 0, UINT32_MAX);
        /// <summary>
        ///  Set interval for frame subsampling used when computing vmaf. (from 1 to UINT32_MAX) (default 1)
        /// </summary>
        public LibvmafFilterGen n_subsample(int n_subsample) => this.SetOptionRange("n_subsample", n_subsample, 1, UINT32_MAX);
        /// <summary>
        ///  Set the model to be used for computing vmaf. (default &quot;version=vmaf_v0.6.1&quot;)
        /// </summary>
        public LibvmafFilterGen model(String model) => this.SetOption("model", model.ToString());
        /// <summary>
        ///  Set the feature to be used for computing vmaf.
        /// </summary>
        public LibvmafFilterGen feature(String feature) => this.SetOption("feature", feature.ToString());
        /// <summary>
        ///  Action to take when encountering EOF from secondary input  (from 0 to 2) (default repeat)
        /// </summary>
        public LibvmafFilterGen eof_action(LibvmafFilterGenEof_action eof_action) => this.SetOption("eof_action", eof_action.GetEnumAttribute<NameAttribute>().Name);
        /// <summary>
        ///  Action to take when encountering EOF from secondary input  (from 0 to 2) (default repeat)
        /// </summary>
        public LibvmafFilterGen eof_action(int eof_action) => this.SetOptionRange("eof_action", eof_action, 0, 2);
        /// <summary>
        ///  force termination when the shortest input terminates (default false)
        /// </summary>
        public LibvmafFilterGen shortest(bool shortest) => this.SetOption("shortest", shortest.ToFFmpegFlag());
        /// <summary>
        ///  extend last frame of secondary streams beyond EOF (default true)
        /// </summary>
        public LibvmafFilterGen repeatlast(bool repeatlast) => this.SetOption("repeatlast", repeatlast.ToFFmpegFlag());
        /// <summary>
        ///  How strictly to sync streams based on secondary input timestamps (from 0 to 1) (default default)
        /// </summary>
        public LibvmafFilterGen ts_sync_mode(LibvmafFilterGenTs_sync_mode ts_sync_mode) => this.SetOption("ts_sync_mode", ts_sync_mode.GetEnumAttribute<NameAttribute>().Name);
        /// <summary>
        ///  How strictly to sync streams based on secondary input timestamps (from 0 to 1) (default default)
        /// </summary>
        public LibvmafFilterGen ts_sync_mode(int ts_sync_mode) => this.SetOptionRange("ts_sync_mode", ts_sync_mode, 0, 1);
    }

    /// <summary>
    ///  Action to take when encountering EOF from secondary input  (from 0 to 2) (default repeat)
    /// </summary>
    public enum LibvmafFilterGenEof_action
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
    public enum LibvmafFilterGenTs_sync_mode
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
        /// Calculate the VMAF between two video streams.
        /// </summary>
        public static LibvmafFilterGen LibvmafFilterGen(this ImageMap input0, ImageMap input1) => new LibvmafFilterGen(input0, input1);
    }
}