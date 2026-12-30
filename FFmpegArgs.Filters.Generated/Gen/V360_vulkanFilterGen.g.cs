namespace FFmpegArgs.Filters.Generated
{
    /// <summary>
    /// .. v360_vulkan       V-&gt;V       Convert 360 projection of video.
    /// </summary>
    public class V360_vulkanFilterGen : ImageToImageFilter
    {
        internal V360_vulkanFilterGen(ImageMap input) : base("v360_vulkan", input)
        {
            AddMapOut();
        }

        /// <summary>
        ///  set input projection (from 0 to 24) (default e)
        /// </summary>
        public V360_vulkanFilterGen input(V360_vulkanFilterGenInput input) => this.SetOption("input", input.GetEnumAttribute<NameAttribute>().Name);
        /// <summary>
        ///  set input projection (from 0 to 24) (default e)
        /// </summary>
        public V360_vulkanFilterGen input(int input) => this.SetOptionRange("input", input, 0, 24);
        /// <summary>
        ///  set output projection (from 0 to 24) (default flat)
        /// </summary>
        public V360_vulkanFilterGen output(V360_vulkanFilterGenOutput output) => this.SetOption("output", output.GetEnumAttribute<NameAttribute>().Name);
        /// <summary>
        ///  set output projection (from 0 to 24) (default flat)
        /// </summary>
        public V360_vulkanFilterGen output(int output) => this.SetOptionRange("output", output, 0, 24);
        /// <summary>
        ///  output width (from 0 to 32767) (default 0)
        /// </summary>
        public V360_vulkanFilterGen w(int w) => this.SetOptionRange("w", w, 0, 32767);
        /// <summary>
        ///  output height (from 0 to 32767) (default 0)
        /// </summary>
        public V360_vulkanFilterGen h(int h) => this.SetOptionRange("h", h, 0, 32767);
        /// <summary>
        ///  yaw rotation (from -180 to 180) (default 0)
        /// </summary>
        public V360_vulkanFilterGen yaw(float yaw) => this.SetOptionRange("yaw", yaw, -180, 180);
        /// <summary>
        ///  pitch rotation (from -180 to 180) (default 0)
        /// </summary>
        public V360_vulkanFilterGen pitch(float pitch) => this.SetOptionRange("pitch", pitch, -180, 180);
        /// <summary>
        ///  roll rotation (from -180 to 180) (default 0)
        /// </summary>
        public V360_vulkanFilterGen roll(float roll) => this.SetOptionRange("roll", roll, -180, 180);
        /// <summary>
        ///  rotation order (default &quot;ypr&quot;)
        /// </summary>
        public V360_vulkanFilterGen rorder(String rorder) => this.SetOption("rorder", rorder.ToString());
        /// <summary>
        ///  set output horizontal FOV angle (from 1e-05 to 360) (default 90)
        /// </summary>
        public V360_vulkanFilterGen h_fov(float h_fov) => this.SetOptionRange("h_fov", h_fov, 1e-05f, 360);
        /// <summary>
        ///  set output vertical FOV angle (from 1e-05 to 360) (default 45)
        /// </summary>
        public V360_vulkanFilterGen v_fov(float v_fov) => this.SetOptionRange("v_fov", v_fov, 1e-05f, 360);
        /// <summary>
        ///  set input horizontal FOV angle (from 1e-05 to 360) (default 90)
        /// </summary>
        public V360_vulkanFilterGen ih_fov(float ih_fov) => this.SetOptionRange("ih_fov", ih_fov, 1e-05f, 360);
        /// <summary>
        ///  set input vertical FOV angle (from 1e-05 to 360) (default 45)
        /// </summary>
        public V360_vulkanFilterGen iv_fov(float iv_fov) => this.SetOptionRange("iv_fov", iv_fov, 1e-05f, 360);
    }

    /// <summary>
    ///  set input projection (from 0 to 24) (default e)
    /// </summary>
    public enum V360_vulkanFilterGenInput
    {
        /// <summary>
        /// e               0            ..FV....... equirectangular
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("e")]
        e = 0,
        /// <summary>
        /// equirect        0            ..FV....... equirectangular
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("equirect")]
        equirect = 0,
        /// <summary>
        /// flat            4            ..FV....... regular video
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("flat")]
        flat = 4,
        /// <summary>
        /// dfisheye        5            ..FV....... dual fisheye
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("dfisheye")]
        dfisheye = 5,
        /// <summary>
        /// sg              8            ..FV....... stereographic
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("sg")]
        sg = 8,
        /// <summary>
        /// fisheye         13           ..FV....... fisheye
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("fisheye")]
        fisheye = 13
    }

    /// <summary>
    ///  set output projection (from 0 to 24) (default flat)
    /// </summary>
    public enum V360_vulkanFilterGenOutput
    {
        /// <summary>
        /// e               0            ..FV....... equirectangular
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("e")]
        e = 0,
        /// <summary>
        /// equirect        0            ..FV....... equirectangular
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("equirect")]
        equirect = 0,
        /// <summary>
        /// flat            4            ..FV....... regular video
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("flat")]
        flat = 4,
        /// <summary>
        /// dfisheye        5            ..FV....... dual fisheye
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("dfisheye")]
        dfisheye = 5,
        /// <summary>
        /// sg              8            ..FV....... stereographic
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("sg")]
        sg = 8,
        /// <summary>
        /// fisheye         13           ..FV....... fisheye
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("fisheye")]
        fisheye = 13
    }

    public static partial class FilterGeneratedExtensions
    {
        /// <summary>
        /// Convert 360 projection of video.
        /// </summary>
        public static V360_vulkanFilterGen V360_vulkanFilterGen(this ImageMap input0) => new V360_vulkanFilterGen(input0);
    }
}