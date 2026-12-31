/*av1_amf AVOptions:
  -usage             <int>        E..V....... Set the encoding usage (from -1 to 5) (default -1)
     transcoding     0            E..V....... Generic Transcoding
     ultralowlatency 2            E..V....... ultra low latency transcoding
     lowlatency      1            E..V....... Low latency usecase
     webcam          3            E..V....... Webcam
     high_quality    4            E..V....... high quality transcoding
     lowlatency_high_quality 5            E..V....... low latency yet high quality transcoding
  -bitdepth          <int>        E..V....... Set color bit deph (from 0 to 10) (default 0)
     8               8            E..V....... 8 bit
     10              10           E..V....... 10 bit
  -profile           <int>        E..V....... Set the profile (from -1 to 1) (default -1)
     main            1            E..V.......
  -level             <int>        E..V....... Set the encoding level (default auto) (from -1 to 23) (default auto)
     auto            -1           E..V.......
     2.0             0            E..V.......
     2.1             1            E..V.......
     2.2             2            E..V.......
     2.3             3            E..V.......
     3.0             4            E..V.......
     3.1             5            E..V.......
     3.2             6            E..V.......
     3.3             7            E..V.......
     4.0             8            E..V.......
     4.1             9            E..V.......
     4.2             10           E..V.......
     4.3             11           E..V.......
     5.0             12           E..V.......
     5.1             13           E..V.......
     5.2             14           E..V.......
     5.3             15           E..V.......
     6.0             16           E..V.......
     6.1             17           E..V.......
     6.2             18           E..V.......
     6.3             19           E..V.......
     7.0             20           E..V.......
     7.1             21           E..V.......
     7.2             22           E..V.......
     7.3             23           E..V.......
  -quality           <int>        E..V....... Set the encoding quality preset (from -1 to 100) (default -1)
     high_quality    0            E..V.......
     quality         30           E..V.......
     balanced        70           E..V.......
     speed           100          E..V.......
  -preset            <int>        E..V....... Set the encoding quality preset (from -1 to 100) (default -1)
     high_quality    0            E..V.......
     quality         30           E..V.......
     balanced        70           E..V.......
     speed           100          E..V.......
  -latency           <int>        E..V....... Set the encoding latency mode (from -1 to 3) (default -1)
     none            0            E..V....... No encoding latency requirement.
     power_saving_real_time 1            E..V....... Try the best to finish encoding a frame within 1/framerate sec.
     real_time       2            E..V....... Try the best to finish encoding a frame within 1/(2 x framerate) sec.
     lowest_latency  3            E..V....... Encoding as fast as possible. This mode causes highest power consumption
  -rc                <int>        E..V....... Set the rate control mode (from -1 to 6) (default -1)
     cqp             0            E..V....... Constant Quantization Parameter
     vbr_latency     1            E..V....... Latency Constrained Variable Bitrate
     vbr_peak        2            E..V....... Peak Constrained Variable Bitrate
     cbr             3            E..V....... Constant Bitrate
     qvbr            4            E..V....... Quality Variable Bitrate
     hqvbr           5            E..V....... High Quality Variable Bitrate
     hqcbr           6            E..V....... High Quality Constant Bitrate
  -qvbr_quality_level <int>        E..V....... Sets the QVBR quality level (from -1 to 51) (default -1)
  -header_insertion_mode <int>        E..V....... Set header insertion mode (from -1 to 2) (default -1)
     none            0            E..V.......
     gop             1            E..V.......
     frame           2            E..V.......
  -async_depth       <int>        E..V....... Set maximum encoding parallelism. Higher values increase output latency. (from 1 to 42) (default 16)
  -preencode         <boolean>    E..V....... Enable preencode (default auto)
  -enforce_hrd       <boolean>    E..V....... Enforce HRD (default auto)
  -filler_data       <boolean>    E..V....... Filler Data Enable (default auto)
  -max_b_frames      <int>        E..V....... Maximum number of consecutive B Pictures (from -1 to 3) (default -1)
  -bf                <int>        E..V....... B Picture Pattern (from -1 to 3) (default -1)
  -high_motion_quality_boost_enable <boolean>    E..V....... Enable High motion quality boost mode (default auto)
  -min_qp_i          <int>        E..V....... min quantization parameter for I-frame (from -1 to 255) (default -1)
  -max_qp_i          <int>        E..V....... max quantization parameter for I-frame (from -1 to 255) (default -1)
  -min_qp_p          <int>        E..V....... min quantization parameter for P-frame (from -1 to 255) (default -1)
  -max_qp_p          <int>        E..V....... max quantization parameter for P-frame (from -1 to 255) (default -1)
  -min_qp_b          <int>        E..V....... min quantization parameter for B-frame (from -1 to 255) (default -1)
  -max_qp_b          <int>        E..V....... max quantization parameter for B-frame (from -1 to 255) (default -1)
  -qp_p              <int>        E..V....... quantization parameter for P-frame (from -1 to 255) (default -1)
  -qp_i              <int>        E..V....... quantization parameter for I-frame (from -1 to 255) (default -1)
  -qp_b              <int>        E..V....... quantization parameter for B-frame (from -1 to 255) (default -1)
  -skip_frame        <boolean>    E..V....... Rate Control Based Frame Skip (default auto)
  -aq_mode           <int>        E..V....... adaptive quantization mode (from -1 to 1) (default -1)
     none            0            E..V....... no adaptive quantization
     caq             1            E..V....... context adaptive quantization
  -forced_idr        <boolean>    E..V....... Force I frames to be IDR frames (default false)
  -align             <int>        E..V....... alignment mode (from 1 to 3) (default none)
     64x16           1            E..V.......
     1080p           2            E..V.......
     none            3            E..V.......
  -smart_access_video <boolean>    E..V....... Enable Smart Access Video to enhance  performance by utilizing both APU and dGPU memory access (default auto)
  -preanalysis       <boolean>    E..V....... Enable preanalysis (default auto)
  -pa_activity_type  <int>        E..V....... Set the type of activity analysis (from -1 to 1) (default -1)
     y               0            E..V....... activity y
     yuv             1            E..V....... activity yuv
  -pa_scene_change_detection_enable <boolean>    E..V....... Enable scene change detection (default auto)
  -pa_scene_change_detection_sensitivity <int>        E..V....... Set the sensitivity of scene change detection (from -1 to 2) (default -1)
     low             0            E..V....... low scene change detection sensitivity
     medium          1            E..V....... medium scene change detection sensitivity
     high            2            E..V....... high scene change detection sensitivity
  -pa_static_scene_detection_enable <boolean>    E..V....... Enable static scene detection (default auto)
  -pa_static_scene_detection_sensitivity <int>        E..V....... Set the sensitivity of static scene detection (from -1 to 2) (default -1)
     low             0            E..V....... low static scene detection sensitivity
     medium          1            E..V....... medium static scene detection sensitivity
     high            2            E..V....... high static scene detection sensitivity
  -pa_initial_qp_after_scene_change <int>        E..V....... The QP value that is used immediately after a scene change (from -1 to 51) (default -1)
  -pa_max_qp_before_force_skip <int>        E..V....... The QP threshold to allow a skip frame (from -1 to 51) (default -1)
  -pa_caq_strength   <int>        E..V....... Content Adaptive Quantization strength (from -1 to 2) (default -1)
     low             0            E..V....... low Content Adaptive Quantization strength
     medium          1            E..V....... medium Content Adaptive Quantization strength
     high            2            E..V....... high Content Adaptive Quantization strength
  -pa_frame_sad_enable <boolean>    E..V....... Enable Frame SAD algorithm (default auto)
  -pa_ltr_enable     <boolean>    E..V....... Enable long term reference frame management (default auto)
  -pa_lookahead_buffer_depth <int>        E..V....... Sets the PA lookahead buffer size (from -1 to 41) (default -1)
  -pa_paq_mode       <int>        E..V....... Sets the perceptual adaptive quantization mode (from -1 to 1) (default -1)
     none            0            E..V....... no perceptual adaptive quantization
     caq             1            E..V....... caq perceptual adaptive quantization
  -pa_taq_mode       <int>        E..V....... Sets the temporal adaptive quantization mode (from -1 to 2) (default -1)
     none            0            E..V....... no temporal adaptive quantization
     1               1            E..V....... temporal adaptive quantization mode 1
     2               2            E..V....... temporal adaptive quantization mode 2
  -pa_high_motion_quality_boost_mode <int>        E..V....... Sets the PA high motion quality boost mode (from -1 to 1) (default -1)
     none            0            E..V....... no high motion quality boost
     auto            1            E..V....... auto high motion quality boost
  -pa_adaptive_mini_gop <boolean>    E..V....... Enable Adaptive B-frame (default auto)
*/
namespace FFmpegArgs.Codec.Encoders.Images
{
    /// <summary>
    /// AMD AMF AV1 encoder (av1_amf).
    /// </summary>
    public class Av1_amf_CodecEncoder : BaseImageCodecEncoder
    {
        /// <summary>
        ///
        /// </summary>
        public Av1_amf_CodecEncoder(ImageOutputAVStream stream) : base("av1_amf", stream)
        {
        }

        /// <summary>
        /// Set the encoding usage (default transcoding)
        /// </summary>
        public Av1_amf_CodecEncoder Usage(Av1_amf_Usage usage)
            => this.SetOptionEnum("-usage", usage);

        /// <summary>
        /// Set the encoding level (default auto)
        /// </summary>
        public Av1_amf_CodecEncoder Level(Av1_amf_Level level)
            => this.SetOptionEnum("-level", level);

        /// <summary>
        /// Set the encoding quality (default speed)
        /// </summary>
        public Av1_amf_CodecEncoder Quality(Av1_amf_Quality quality)
            => this.SetOptionEnum("-quality", quality);

        /// <summary>
        /// Set the rate control mode (default -1)
        /// </summary>
        public Av1_amf_CodecEncoder Rc(Av1_amf_RateControl rc)
            => this.SetOptionEnum("-rc", rc);

        /// <summary>
        /// Sets the QVBR quality level (from -1 to 51) (default -1)
        /// </summary>
        public Av1_amf_CodecEncoder QvbrQualityLevel(int level)
            => this.SetOptionRange("-qvbr_quality_level", level, -1, 51);

        /// <summary>
        /// Set header insertion mode (default -1)
        /// </summary>
        public Av1_amf_CodecEncoder HeaderInsertionMode(Av1_amf_HeaderInsertionMode mode)
            => this.SetOptionEnum("-header_insertion_mode", mode);

        /// <summary>
        /// Enable preencode (default false)
        /// </summary>
        public Av1_amf_CodecEncoder Preencode(bool flag)
            => this.SetOption("-preencode", flag.ToFFmpegFlag());

        /// <summary>
        /// Enforce HRD (default false)
        /// </summary>
        public Av1_amf_CodecEncoder EnforceHrd(bool flag)
            => this.SetOption("-enforce_hrd", flag.ToFFmpegFlag());

        /// <summary>
        /// Filler Data Enable (default false)
        /// </summary>
        public Av1_amf_CodecEncoder FillerData(bool flag)
            => this.SetOption("-filler_data", flag.ToFFmpegFlag());

        /// <summary>
        /// Enable High motion quality boost mode (default auto)
        /// </summary>
        public Av1_amf_CodecEncoder HighMotionQualityBoostEnable(bool flag)
            => this.SetOption("-high_motion_quality_boost_enable", flag.ToFFmpegFlag());

        /// <summary>
        /// Min quantization parameter for I-frame (from -1 to 255) (default -1)
        /// </summary>
        public Av1_amf_CodecEncoder MinQpI(int qp)
            => this.SetOptionRange("-min_qp_i", qp, -1, 255);

        /// <summary>
        /// Max quantization parameter for I-frame (from -1 to 255) (default -1)
        /// </summary>
        public Av1_amf_CodecEncoder MaxQpI(int qp)
            => this.SetOptionRange("-max_qp_i", qp, -1, 255);

        /// <summary>
        /// Min quantization parameter for P-frame (from -1 to 255) (default -1)
        /// </summary>
        public Av1_amf_CodecEncoder MinQpP(int qp)
            => this.SetOptionRange("-min_qp_p", qp, -1, 255);

        /// <summary>
        /// Max quantization parameter for P-frame (from -1 to 255) (default -1)
        /// </summary>
        public Av1_amf_CodecEncoder MaxQpP(int qp)
            => this.SetOptionRange("-max_qp_p", qp, -1, 255);

        /// <summary>
        /// Quantization parameter for P-frame (from -1 to 255) (default -1)
        /// </summary>
        public Av1_amf_CodecEncoder QpP(int qp)
            => this.SetOptionRange("-qp_p", qp, -1, 255);

        /// <summary>
        /// Quantization parameter for I-frame (from -1 to 255) (default -1)
        /// </summary>
        public Av1_amf_CodecEncoder QpI(int qp)
            => this.SetOptionRange("-qp_i", qp, -1, 255);

        /// <summary>
        /// Rate Control Based Frame Skip (default false)
        /// </summary>
        public Av1_amf_CodecEncoder SkipFrame(bool flag)
            => this.SetOption("-skip_frame", flag.ToFFmpegFlag());

        /// <summary>
        /// Alignment mode (default none)
        /// </summary>
        public Av1_amf_CodecEncoder Align(Av1_amf_Align align)
            => this.SetOptionEnum("-align", align);

        /// <summary>
        /// Enable preanalysis (default auto)
        /// </summary>
        public Av1_amf_CodecEncoder Preanalysis(bool flag)
            => this.SetOption("-preanalysis", flag.ToFFmpegFlag());

        /// <summary>
        /// Set the type of activity analysis (default -1)
        /// </summary>
        public Av1_amf_CodecEncoder PaActivityType(Av1_amf_PaActivityType type)
            => this.SetOptionEnum("-pa_activity_type", type);

        /// <summary>
        /// Enable scene change detection (default auto)
        /// </summary>
        public Av1_amf_CodecEncoder PaSceneChangeDetectionEnable(bool flag)
            => this.SetOption("-pa_scene_change_detection_enable", flag.ToFFmpegFlag());

        /// <summary>
        /// Set the sensitivity of scene change detection (default -1)
        /// </summary>
        public Av1_amf_CodecEncoder PaSceneChangeDetectionSensitivity(Av1_amf_Sensitivity sensitivity)
            => this.SetOptionEnum("-pa_scene_change_detection_sensitivity", sensitivity);

        /// <summary>
        /// Enable static scene detection (default auto)
        /// </summary>
        public Av1_amf_CodecEncoder PaStaticSceneDetectionEnable(bool flag)
            => this.SetOption("-pa_static_scene_detection_enable", flag.ToFFmpegFlag());

        /// <summary>
        /// Set the sensitivity of static scene detection (default -1)
        /// </summary>
        public Av1_amf_CodecEncoder PaStaticSceneDetectionSensitivity(Av1_amf_Sensitivity sensitivity)
            => this.SetOptionEnum("-pa_static_scene_detection_sensitivity", sensitivity);

        /// <summary>
        /// The QP value that is used immediately after a scene change (from -1 to 51) (default -1)
        /// </summary>
        public Av1_amf_CodecEncoder PaInitialQpAfterSceneChange(int qp)
            => this.SetOptionRange("-pa_initial_qp_after_scene_change", qp, -1, 51);

        /// <summary>
        /// The QP threshold to allow a skip frame (from -1 to 51) (default -1)
        /// </summary>
        public Av1_amf_CodecEncoder PaMaxQpBeforeForceSkip(int qp)
            => this.SetOptionRange("-pa_max_qp_before_force_skip", qp, -1, 51);

        /// <summary>
        /// Content Adaptive Quantization strength (default -1)
        /// </summary>
        public Av1_amf_CodecEncoder PaCaqStrength(Av1_amf_Sensitivity strength)
            => this.SetOptionEnum("-pa_caq_strength", strength);

        /// <summary>
        /// Enable Frame SAD algorithm (default auto)
        /// </summary>
        public Av1_amf_CodecEncoder PaFrameSadEnable(bool flag)
            => this.SetOption("-pa_frame_sad_enable", flag.ToFFmpegFlag());

        /// <summary>
        /// Enable long term reference frame management (default auto)
        /// </summary>
        public Av1_amf_CodecEncoder PaLtrEnable(bool flag)
            => this.SetOption("-pa_ltr_enable", flag.ToFFmpegFlag());

        /// <summary>
        /// Sets the PA lookahead buffer size (from -1 to 41) (default -1)
        /// </summary>
        public Av1_amf_CodecEncoder PaLookaheadBufferDepth(int depth)
            => this.SetOptionRange("-pa_lookahead_buffer_depth", depth, -1, 41);

        /// <summary>
        /// Sets the perceptual adaptive quantization mode (default -1)
        /// </summary>
        public Av1_amf_CodecEncoder PaPaqMode(Av1_amf_PaqMode mode)
            => this.SetOptionEnum("-pa_paq_mode", mode);

        /// <summary>
        /// Sets the temporal adaptive quantization mode (default -1)
        /// </summary>
        public Av1_amf_CodecEncoder PaTaqMode(Av1_amf_TaqMode mode)
            => this.SetOptionEnum("-pa_taq_mode", mode);

        /// <summary>
        /// Sets the PA high motion quality boost mode (default -1)
        /// </summary>
        public Av1_amf_CodecEncoder PaHighMotionQualityBoostMode(Av1_amf_HighMotionQualityBoostMode mode)
            => this.SetOptionEnum("-pa_high_motion_quality_boost_mode", mode);
    }

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member
    public enum Av1_amf_Usage
    {
        transcoding = 0,
        lowlatency = 1,
        ultralowlatency = 2,
        webcam = 3,
        high_quality = 4,
        lowlatency_high_quality = 5,
    }
    public enum Av1_amf_Level
    {
        auto = -1,
        [Name("2.0")]
        Level_2_0 = 0,
        [Name("2.1")]
        Level_2_1 = 1,
        [Name("2.2")]
        Level_2_2 = 2,
        [Name("2.3")]
        Level_2_3 = 3,
        [Name("3.0")]
        Level_3_0 = 4,
        [Name("3.1")]
        Level_3_1 = 5,
        [Name("3.2")]
        Level_3_2 = 6,
        [Name("3.3")]
        Level_3_3 = 7,
        [Name("4.0")]
        Level_4_0 = 8,
        [Name("4.1")]
        Level_4_1 = 9,
        [Name("4.2")]
        Level_4_2 = 10,
        [Name("4.3")]
        Level_4_3 = 11,
        [Name("5.0")]
        Level_5_0 = 12,
        [Name("5.1")]
        Level_5_1 = 13,
        [Name("5.2")]
        Level_5_2 = 14,
        [Name("5.3")]
        Level_5_3 = 15,
        [Name("6.0")]
        Level_6_0 = 16,
        [Name("6.1")]
        Level_6_1 = 17,
        [Name("6.2")]
        Level_6_2 = 18,
        [Name("6.3")]
        Level_6_3 = 19,
        [Name("7.0")]
        Level_7_0 = 20,
        [Name("7.1")]
        Level_7_1 = 21,
        [Name("7.2")]
        Level_7_2 = 22,
        [Name("7.3")]
        Level_7_3 = 23,
    }
    public enum Av1_amf_Quality
    {
        /// <summary>Balanced (70)</summary>
        balanced = 70,
        /// <summary>Speed (100)</summary>
        speed = 100,
        /// <summary>Quality (30)</summary>
        quality = 30,
        /// <summary>High Quality (0)</summary>
        high_quality = 0,
    }
    public enum Av1_amf_RateControl
    {
        /// <summary>Constant Quantization Parameter</summary>
        cqp = 0,
        /// <summary>Latency Constrained Variable Bitrate</summary>
        vbr_latency = 1,
        /// <summary>Peak Constrained Variable Bitrate</summary>
        vbr_peak = 2,
        /// <summary>Constant Bitrate</summary>
        cbr = 3,
        /// <summary>Quality Variable Bitrate</summary>
        qvbr = 4,
        /// <summary>High Quality Variable Bitrate</summary>
        hqvbr = 5,
        /// <summary>High Quality Constant Bitrate</summary>
        hqcbr = 6,
    }
    public enum Av1_amf_HeaderInsertionMode
    {
        none = 0,
        gop = 1,
        frame = 2,
    }
    public enum Av1_amf_Align
    {
        /// <summary>64x16 alignment</summary>
        [Name("64x16")]
        Align_64x16 = 1,
        /// <summary>1080p alignment</summary>
        [Name("1080p")]
        Align_1080p = 2,
        /// <summary>No alignment</summary>
        none = 3,
    }
    public enum Av1_amf_PaActivityType
    {
        y = 0,
        yuv = 1,
    }
    public enum Av1_amf_Sensitivity
    {
        low = 0,
        medium = 1,
        high = 2,
    }
    public enum Av1_amf_PaqMode
    {
        none = 0,
        caq = 1,
    }
    public enum Av1_amf_TaqMode
    {
        none = 0,
        [Name("1")]
        Mode1 = 1,
        [Name("2")]
        Mode2 = 2,
    }
    public enum Av1_amf_HighMotionQualityBoostMode
    {
        none = 0,
        auto = 1,
    }
#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member

    public static partial class ImageEncoderExtensions
    {
        /// <summary>
        /// AMD AMF AV1 encoder.
        /// </summary>
        public static Av1_amf_CodecEncoder Av1_amf_Codec(this ImageOutputAVStream stream)
            => new Av1_amf_CodecEncoder(stream);
        public static T Av1_amf_Codec<T>(this T stream, Action<Av1_amf_CodecEncoder> action) where T : ImageOutputAVStream
        {
            if (action is null) throw new ArgumentNullException(nameof(action));
            action.Invoke(stream.Av1_amf_Codec());
            return stream;
        }
    }
}
