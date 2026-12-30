/*hevc_amf AVOptions:
  -usage             <int>        E..V....... Set the encoding usage (from -1 to 5) (default -1)
     transcoding     0            E..V....... Generic Transcoding
     ultralowlatency 1            E..V....... Ultra low latency usecase
     lowlatency      2            E..V....... Low latency usecase
     webcam          3            E..V....... Webcam
     high_quality    4            E..V....... High quality usecase
     lowlatency_high_quality 5            E..V....... Low latency yet high quality usecase
  -bitdepth          <int>        E..V....... Set color bit deph (from 0 to 10) (default 0)
     8               8            E..V....... 8 bit
     10              10           E..V....... 10 bit
  -profile           <int>        E..V....... Set the profile (from -1 to 2) (default -1)
     main            1            E..V.......
     main10          2            E..V.......
  -profile_tier      <int>        E..V....... Set the profile tier (default main) (from -1 to 1) (default -1)
     main            0            E..V.......
     high            1            E..V.......
  -level             <int>        E..V....... Set the encoding level (default auto) (from 0 to 186) (default auto)
     auto            0            E..V.......
     1.0             30           E..V.......
     2.0             60           E..V.......
     2.1             63           E..V.......
     3.0             90           E..V.......
     3.1             93           E..V.......
     4.0             120          E..V.......
     4.1             123          E..V.......
     5.0             150          E..V.......
     5.1             153          E..V.......
     5.2             156          E..V.......
     6.0             180          E..V.......
     6.1             183          E..V.......
     6.2             186          E..V.......
  -quality           <int>        E..V....... Set the encoding quality preset (from -1 to 15) (default -1)
     quality         0            E..V.......
     balanced        5            E..V.......
     speed           10           E..V.......
     high_quality    15           E..V.......
  -preset            <int>        E..V....... Set the encoding quality preset (from -1 to 15) (default -1)
     quality         0            E..V.......
     balanced        5            E..V.......
     speed           10           E..V.......
     high_quality    15           E..V.......
  -latency           <boolean>    E..V....... enables low latency mode (default auto)
  -rc                <int>        E..V....... Set the rate control mode (from -1 to 6) (default -1)
     cqp             0            E..V....... Constant Quantization Parameter
     cbr             3            E..V....... Constant Bitrate
     vbr_peak        2            E..V....... Peak Constrained Variable Bitrate
     vbr_latency     1            E..V....... Latency Constrained Variable Bitrate
     qvbr            4            E..V....... Quality Variable Bitrate
     hqvbr           5            E..V....... High Quality Variable Bitrate
     hqcbr           6            E..V....... High Quality Constant Bitrate
  -qvbr_quality_level <int>        E..V....... Sets the QVBR quality level (from -1 to 51) (default -1)
  -header_insertion_mode <int>        E..V....... Set header insertion mode (from -1 to 2) (default -1)
     none            0            E..V.......
     gop             1            E..V.......
     idr             2            E..V.......
  -async_depth       <int>        E..V....... Set maximum encoding parallelism. Higher values increase output latency. (from 1 to 42) (default 16)
  -high_motion_quality_boost_enable <boolean>    E..V....... Enable High motion quality boost mode (default auto)
  -gops_per_idr      <int>        E..V....... GOPs per IDR 0-no IDR will be inserted (from 0 to INT_MAX) (default 1)
  -preencode         <boolean>    E..V....... Enable preencode (default auto)
  -vbaq              <boolean>    E..V....... Enable VBAQ (default auto)
  -enforce_hrd       <boolean>    E..V....... Enforce HRD (default auto)
  -filler_data       <boolean>    E..V....... Filler Data Enable (default auto)
  -max_au_size       <int>        E..V....... Maximum Access Unit Size for rate control (in bits) (from -1 to INT_MAX) (default -1)
  -min_qp_i          <int>        E..V....... min quantization parameter for I-frame (from -1 to 51) (default -1)
  -max_qp_i          <int>        E..V....... max quantization parameter for I-frame (from -1 to 51) (default -1)
  -min_qp_p          <int>        E..V....... min quantization parameter for P-frame (from -1 to 51) (default -1)
  -max_qp_p          <int>        E..V....... max quantization parameter for P-frame (from -1 to 51) (default -1)
  -qp_p              <int>        E..V....... quantization parameter for P-frame (from -1 to 51) (default -1)
  -qp_i              <int>        E..V....... quantization parameter for I-frame (from -1 to 51) (default -1)
  -skip_frame        <boolean>    E..V....... Rate Control Based Frame Skip (default auto)
  -me_half_pel       <boolean>    E..V....... Enable ME Half Pixel (default auto)
  -me_quarter_pel    <boolean>    E..V....... Enable ME Quarter Pixel  (default auto)
  -forced_idr        <boolean>    E..V....... Force I frames to be IDR frames (default false)
  -aud               <boolean>    E..V....... Inserts AU Delimiter NAL unit (default auto)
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
*/
namespace FFmpegArgs.Codec.Encoders.Images
{
    /// <summary>
    /// AMD AMF H.265/HEVC encoder.
    /// </summary>
    public class Hevc_amf_CodecEncoder : BaseImageCodecEncoder
    {
        /// <summary>
        ///
        /// </summary>
        public Hevc_amf_CodecEncoder(ImageOutputAVStream stream) : base("hevc_amf", stream)
        {
        }

        /// <summary>
        /// Set the encoding usage (default transcoding)
        /// </summary>
        public Hevc_amf_CodecEncoder Usage(Hevc_amf_Usage usage)
            => this.SetOptionEnum("-usage", usage);

        /// <summary>
        /// Set the profile tier (default main)
        /// </summary>
        public Hevc_amf_CodecEncoder ProfileTier(Hevc_amf_Tier tier)
            => this.SetOptionEnum("-profile_tier", tier);

        /// <summary>
        /// Set the encoding level (default auto)
        /// </summary>
        public Hevc_amf_CodecEncoder Level(Hevc_amf_Level level)
            => this.SetOptionEnum("-level", level);

        /// <summary>
        /// Set the encoding quality (default speed)
        /// </summary>
        public Hevc_amf_CodecEncoder Quality(Hevc_amf_Quality quality)
            => this.SetOptionEnum("-quality", quality);

        /// <summary>
        /// Set the rate control mode (default -1)
        /// </summary>
        public Hevc_amf_CodecEncoder Rc(Hevc_amf_RateControl rateControl)
            => this.SetOptionEnum("-rc", rateControl);

        /// <summary>
        /// Sets the QVBR quality level (from -1 to 51) (default -1)
        /// </summary>
        public Hevc_amf_CodecEncoder QvbrQualityLevel(int quality)
            => this.SetOptionRange("-qvbr_quality_level", quality, -1, 51);

        /// <summary>
        /// Set header insertion mode (default none)
        /// </summary>
        public Hevc_amf_CodecEncoder HeaderInsertionMode(Hevc_amf_HeaderInsertionMode mode)
            => this.SetOptionEnum("-header_insertion_mode", mode);

        /// <summary>
        /// Enable High motion quality boost mode (default auto)
        /// </summary>
        public Hevc_amf_CodecEncoder HighMotionQualityBoostEnable(bool flag)
            => this.SetOption("-high_motion_quality_boost_enable", flag.ToFFmpegFlag());

        /// <summary>
        /// GOPs per IDR 0-no IDR will be inserted (from 0 to INT_MAX) (default 1)
        /// </summary>
        public Hevc_amf_CodecEncoder GopsPerIdr(int gops)
            => this.SetOptionRange("-gops_per_idr", gops, 0, INT_MAX);

        /// <summary>
        /// Enable preencode (default false)
        /// </summary>
        public Hevc_amf_CodecEncoder Preencode(bool flag)
            => this.SetOption("-preencode", flag.ToFFmpegFlag());

        /// <summary>
        /// Enable VBAQ (default false)
        /// </summary>
        public Hevc_amf_CodecEncoder Vbaq(bool flag)
            => this.SetOption("-vbaq", flag.ToFFmpegFlag());

        /// <summary>
        /// Enforce HRD (default false)
        /// </summary>
        public Hevc_amf_CodecEncoder EnforceHrd(bool flag)
            => this.SetOption("-enforce_hrd", flag.ToFFmpegFlag());

        /// <summary>
        /// Filler Data Enable (default false)
        /// </summary>
        public Hevc_amf_CodecEncoder FillerData(bool flag)
            => this.SetOption("-filler_data", flag.ToFFmpegFlag());

        /// <summary>
        /// Maximum Access Unit Size for rate control (in bits) (from -1 to INT_MAX) (default 0)
        /// </summary>
        public Hevc_amf_CodecEncoder MaxAuSize(int size)
            => this.SetOptionRange("-max_au_size", size, -1, INT_MAX);

        /// <summary>
        /// min quantization parameter for I-frame (from -1 to 51) (default -1)
        /// </summary>
        public Hevc_amf_CodecEncoder MinQpI(int qp)
            => this.SetOptionRange("-min_qp_i", qp, -1, 51);

        /// <summary>
        /// max quantization parameter for I-frame (from -1 to 51) (default -1)
        /// </summary>
        public Hevc_amf_CodecEncoder MaxQpI(int qp)
            => this.SetOptionRange("-max_qp_i", qp, -1, 51);

        /// <summary>
        /// min quantization parameter for P-frame (from -1 to 51) (default -1)
        /// </summary>
        public Hevc_amf_CodecEncoder MinQpP(int qp)
            => this.SetOptionRange("-min_qp_p", qp, -1, 51);

        /// <summary>
        /// max quantization parameter for P-frame (from -1 to 51) (default -1)
        /// </summary>
        public Hevc_amf_CodecEncoder MaxQpP(int qp)
            => this.SetOptionRange("-max_qp_p", qp, -1, 51);

        /// <summary>
        /// quantization parameter for P-frame (from -1 to 51) (default -1)
        /// </summary>
        public Hevc_amf_CodecEncoder QpP(int qp)
            => this.SetOptionRange("-qp_p", qp, -1, 51);

        /// <summary>
        /// quantization parameter for I-frame (from -1 to 51) (default -1)
        /// </summary>
        public Hevc_amf_CodecEncoder QpI(int qp)
            => this.SetOptionRange("-qp_i", qp, -1, 51);

        /// <summary>
        /// Rate Control Based Frame Skip (default false)
        /// </summary>
        public Hevc_amf_CodecEncoder SkipFrame(bool flag)
            => this.SetOption("-skip_frame", flag.ToFFmpegFlag());

        /// <summary>
        /// Enable ME Half Pixel (default true)
        /// </summary>
        public Hevc_amf_CodecEncoder MeHalfPel(bool flag)
            => this.SetOption("-me_half_pel", flag.ToFFmpegFlag());

        /// <summary>
        /// Enable ME Quarter Pixel (default true)
        /// </summary>
        public Hevc_amf_CodecEncoder MeQuarterPel(bool flag)
            => this.SetOption("-me_quarter_pel", flag.ToFFmpegFlag());

        /// <summary>
        /// Inserts AU Delimiter NAL unit (default false)
        /// </summary>
        public Hevc_amf_CodecEncoder Aud(bool flag)
            => this.SetOption("-aud", flag.ToFFmpegFlag());

        /// <summary>
        /// Enable preanalysis (default auto)
        /// </summary>
        public Hevc_amf_CodecEncoder Preanalysis(bool flag)
            => this.SetOption("-preanalysis", flag.ToFFmpegFlag());

        /// <summary>
        /// Set the type of activity analysis (default -1)
        /// </summary>
        public Hevc_amf_CodecEncoder PaActivityType(Hevc_amf_PaActivityType type)
            => this.SetOptionEnum("-pa_activity_type", type);

        /// <summary>
        /// Enable scene change detection (default auto)
        /// </summary>
        public Hevc_amf_CodecEncoder PaSceneChangeDetectionEnable(bool flag)
            => this.SetOption("-pa_scene_change_detection_enable", flag.ToFFmpegFlag());

        /// <summary>
        /// Set the sensitivity of scene change detection (default -1)
        /// </summary>
        public Hevc_amf_CodecEncoder PaSceneChangeDetectionSensitivity(Hevc_amf_Sensitivity sensitivity)
            => this.SetOptionEnum("-pa_scene_change_detection_sensitivity", sensitivity);

        /// <summary>
        /// Enable static scene detection (default auto)
        /// </summary>
        public Hevc_amf_CodecEncoder PaStaticSceneDetectionEnable(bool flag)
            => this.SetOption("-pa_static_scene_detection_enable", flag.ToFFmpegFlag());

        /// <summary>
        /// Set the sensitivity of static scene detection (default -1)
        /// </summary>
        public Hevc_amf_CodecEncoder PaStaticSceneDetectionSensitivity(Hevc_amf_Sensitivity sensitivity)
            => this.SetOptionEnum("-pa_static_scene_detection_sensitivity", sensitivity);

        /// <summary>
        /// The QP value that is used immediately after a scene change (from -1 to 51) (default -1)
        /// </summary>
        public Hevc_amf_CodecEncoder PaInitialQpAfterSceneChange(int qp)
            => this.SetOptionRange("-pa_initial_qp_after_scene_change", qp, -1, 51);

        /// <summary>
        /// The QP threshold to allow a skip frame (from -1 to 51) (default -1)
        /// </summary>
        public Hevc_amf_CodecEncoder PaMaxQpBeforeForceSkip(int qp)
            => this.SetOptionRange("-pa_max_qp_before_force_skip", qp, -1, 51);

        /// <summary>
        /// Content Adaptive Quantization strength (default -1)
        /// </summary>
        public Hevc_amf_CodecEncoder PaCaqStrength(Hevc_amf_Sensitivity strength)
            => this.SetOptionEnum("-pa_caq_strength", strength);

        /// <summary>
        /// Enable Frame SAD algorithm (default auto)
        /// </summary>
        public Hevc_amf_CodecEncoder PaFrameSadEnable(bool flag)
            => this.SetOption("-pa_frame_sad_enable", flag.ToFFmpegFlag());

        /// <summary>
        /// Enable long term reference frame management (default auto)
        /// </summary>
        public Hevc_amf_CodecEncoder PaLtrEnable(bool flag)
            => this.SetOption("-pa_ltr_enable", flag.ToFFmpegFlag());

        /// <summary>
        /// Sets the PA lookahead buffer size (from -1 to 41) (default -1)
        /// </summary>
        public Hevc_amf_CodecEncoder PaLookaheadBufferDepth(int depth)
            => this.SetOptionRange("-pa_lookahead_buffer_depth", depth, -1, 41);

        /// <summary>
        /// Sets the perceptual adaptive quantization mode (default -1)
        /// </summary>
        public Hevc_amf_CodecEncoder PaPaqMode(Hevc_amf_PaqMode mode)
            => this.SetOptionEnum("-pa_paq_mode", mode);

        /// <summary>
        /// Sets the temporal adaptive quantization mode (default -1)
        /// </summary>
        public Hevc_amf_CodecEncoder PaTaqMode(Hevc_amf_TaqMode mode)
            => this.SetOptionEnum("-pa_taq_mode", mode);

        /// <summary>
        /// Sets the PA high motion quality boost mode (default -1)
        /// </summary>
        public Hevc_amf_CodecEncoder PaHighMotionQualityBoostMode(Hevc_amf_HighMotionQualityBoostMode mode)
            => this.SetOptionEnum("-pa_high_motion_quality_boost_mode", mode);
    }

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member
    public enum Hevc_amf_Usage
    {
        /// <summary>Generic Transcoding</summary>
        transcoding = 0,
        /// <summary>ultra low latency trancoding</summary>
        ultralowlatency = 1,
        /// <summary>low latency trancoding</summary>
        lowlatency = 2,
        /// <summary>Webcam</summary>
        webcam = 3,
        /// <summary>high quality trancoding</summary>
        high_quality = 4,
        /// <summary>low latency yet high quality trancoding</summary>
        lowlatency_high_quality = 5,
    }
    public enum Hevc_amf_Tier
    {
        main = 0,
        high = 1,
    }
    public enum Hevc_amf_Level
    {
        auto = 0,
        [Name("1.0")]
        level_1_0 = 30,
        [Name("2.0")]
        level_2_0 = 60,
        [Name("2.1")]
        level_2_1 = 63,
        [Name("3.0")]
        level_3_0 = 90,
        [Name("3.1")]
        level_3_1 = 93,
        [Name("4.0")]
        level_4_0 = 120,
        [Name("4.1")]
        level_4_1 = 123,
        [Name("5.0")]
        level_5_0 = 150,
        [Name("5.1")]
        level_5_1 = 153,
        [Name("5.2")]
        level_5_2 = 156,
        [Name("6.0")]
        level_6_0 = 180,
        [Name("6.1")]
        level_6_1 = 183,
        [Name("6.2")]
        level_6_2 = 186,
    }
    public enum Hevc_amf_Quality
    {
        /// <summary>Prefer Quality</summary>
        quality = 0,
        /// <summary>Balanced</summary>
        balanced = 5,
        /// <summary>Prefer Speed</summary>
        speed = 10,
        /// <summary>
        /// High quality (ffmpeg 9.0 or newer)
        /// </summary>
        high_quality = 15,
    }
    public enum Hevc_amf_RateControl
    {
        /// <summary>Constant Quantization Parameter</summary>
        cqp = 0,
        /// <summary>Latency Constrained Variable Bitrate</summary>
        vbr_latency = 1,
        /// <summary>Peak Contrained Variable Bitrate</summary>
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
    public enum Hevc_amf_HeaderInsertionMode
    {
        none = 0,
        gop = 1,
        idr = 2,
    }
    public enum Hevc_amf_PaActivityType
    {
        /// <summary>activity y</summary>
        y = 0,
        /// <summary>activity yuv</summary>
        yuv = 1,
    }
    public enum Hevc_amf_Sensitivity
    {
        low = 0,
        medium = 1,
        high = 2,
    }
    public enum Hevc_amf_PaqMode
    {
        /// <summary>no perceptual adaptive quantization</summary>
        none = 0,
        /// <summary>caq perceptual adaptive quantization</summary>
        caq = 1,
    }
    public enum Hevc_amf_TaqMode
    {
        /// <summary>no temporal adaptive quantization</summary>
        none = 0,
        /// <summary>temporal adaptive quantization mode 1</summary>
        [Name("1")]
        mode_1 = 1,
        /// <summary>temporal adaptive quantization mode 2</summary>
        [Name("2")]
        mode_2 = 2,
    }
    public enum Hevc_amf_HighMotionQualityBoostMode
    {
        /// <summary>no high motion quality boost</summary>
        none = 0,
        /// <summary>auto high motion quality boost</summary>
        auto = 1,
    }
#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member

    public static partial class ImageEncoderExtensions
    {
        /// <summary>
        /// AMD AMF H.265/HEVC encoder.
        /// </summary>
        public static Hevc_amf_CodecEncoder Hevc_amf_Codec(this ImageOutputAVStream stream)
            => new Hevc_amf_CodecEncoder(stream);
        public static T Hevc_amf_Codec<T>(this T stream, Action<Hevc_amf_CodecEncoder> action) where T : ImageOutputAVStream
        {
            if (action is null) throw new ArgumentNullException(nameof(action));
            action.Invoke(stream.Hevc_amf_Codec());
            return stream;
        }
    }
}
