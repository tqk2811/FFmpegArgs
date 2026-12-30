/*h264_nvenc AVOptions:
  -preset            <int>        E..V....... Set the encoding preset (from 0 to 9) (default p4)
     slow            0            E..V....... hq 2 passes
     medium          1            E..V....... hq 1 pass
     fast            2            E..V....... hp 1 pass
     p1              3            E..V....... fastest (lowest quality)
     p2              4            E..V....... faster (lower quality)
     p3              5            E..V....... fast (low quality)
     p4              6            E..V....... medium (default)
     p5              7            E..V....... slow (good quality)
     p6              8            E..V....... slower (better quality)
     p7              9            E..V....... slowest (best quality)
  -tune              <int>        E..V....... Set the encoding tuning info (from 1 to 4) (default hq)
     hq              1            E..V....... High quality
     ll              2            E..V....... Low latency
     ull             3            E..V....... Ultra low latency
     lossless        4            E..V....... Lossless
  -profile           <int>        E..V....... Set the encoding profile (from 0 to 5) (default high)
     baseline        0            E..V.......
     main            1            E..V.......
     high            2            E..V.......
     high10          3            E..V.......
     high422         4            E..V.......
     high444p        5            E..V.......
  -level             <int>        E..V....... Set the encoding level restriction (from 0 to 62) (default auto)
     auto            0            E..V.......
     1               10           E..V.......
     1.0             10           E..V.......
     1b              9            E..V.......
     1.0b            9            E..V.......
     1.1             11           E..V.......
     1.2             12           E..V.......
     1.3             13           E..V.......
     2               20           E..V.......
     2.0             20           E..V.......
     2.1             21           E..V.......
     2.2             22           E..V.......
     3               30           E..V.......
     3.0             30           E..V.......
     3.1             31           E..V.......
     3.2             32           E..V.......
     4               40           E..V.......
     4.0             40           E..V.......
     4.1             41           E..V.......
     4.2             42           E..V.......
     5               50           E..V.......
     5.0             50           E..V.......
     5.1             51           E..V.......
     5.2             52           E..V.......
     6.0             60           E..V.......
     6.1             61           E..V.......
     6.2             62           E..V.......
  -rc                <int>        E..V....... Override the preset rate-control (from -1 to INT_MAX) (default -1)
     constqp         0            E..V....... Constant QP mode
     vbr             1            E..V....... Variable bitrate mode
     cbr             2            E..V....... Constant bitrate mode
  -rc-lookahead      <int>        E..V....... Number of frames to look ahead for rate-control (from 0 to INT_MAX) (default 0)
  -surfaces          <int>        E..V....... Number of concurrent surfaces (from 0 to 64) (default 0)
  -gpu               <int>        E..V....... Selects which NVENC capable GPU to use. First GPU is 0, second is 1, and so on. (from -2 to INT_MAX) (default any)
     any             -1           E..V....... Pick the first device available
     list            -2           E..V....... List the available devices
  -rgb_mode          <int>        E..V....... Configure how nvenc handles packed RGB input. (from 0 to INT_MAX) (default yuv420)
     yuv420          1            E..V....... Convert to yuv420
     yuv444          2            E..V....... Convert to yuv444
     disabled        0            E..V....... Disables support, throws an error.
  -delay             <int>        E..V....... Delay frame output by the given amount of frames (from 0 to INT_MAX) (default INT_MAX)
  -no-scenecut       <boolean>    E..V....... When lookahead is enabled, set this to 1 to disable adaptive I-frame insertion at scene cuts (default false)
  -forced-idr        <boolean>    E..V....... If forcing keyframes, force them as IDR frames. (default false)
  -b_adapt           <boolean>    E..V....... When lookahead is enabled, set this to 0 to disable adaptive B-frame decision (default true)
  -spatial-aq        <boolean>    E..V....... set to 1 to enable Spatial AQ (default false)
  -temporal-aq       <boolean>    E..V....... set to 1 to enable Temporal AQ (default false)
  -zerolatency       <boolean>    E..V....... Set 1 to indicate zero latency operation (no reordering delay) (default false)
  -nonref_p          <boolean>    E..V....... Set this to 1 to enable automatic insertion of non-reference P-frames (default false)
  -strict_gop        <boolean>    E..V....... Set 1 to minimize GOP-to-GOP rate fluctuations (default false)
  -aq-strength       <int>        E..V....... When Spatial AQ is enabled, this field is used to specify AQ strength. AQ strength scale is from 1 (low) - 15 (aggressive) (from 1 to 15) (default 8)
  -cq                <float>      E..V....... Set target quality level (0 to 51, 0 means automatic) for constant quality mode in VBR rate control (from 0 to 51) (default 0)
  -aud               <boolean>    E..V....... Use access unit delimiters (default false)
  -bluray-compat     <boolean>    E..V....... Bluray compatibility workarounds (default false)
  -init_qpP          <int>        E..V....... Initial QP value for P frame (from -1 to 51) (default -1)
  -init_qpB          <int>        E..V....... Initial QP value for B frame (from -1 to 51) (default -1)
  -init_qpI          <int>        E..V....... Initial QP value for I frame (from -1 to 51) (default -1)
  -qp                <int>        E..V....... Constant quantization parameter rate control method (from -1 to 51) (default -1)
  -qp_cb_offset      <int>        E..V....... Quantization parameter offset for cb channel (from -12 to 12) (default 0)
  -qp_cr_offset      <int>        E..V....... Quantization parameter offset for cr channel (from -12 to 12) (default 0)
  -qmin              <int>        E..V....... Specifies the minimum QP used for rate control (from -1 to 51) (default -1)
  -qmax              <int>        E..V....... Specifies the maximum QP used for rate control (from -1 to 51) (default -1)
  -weighted_pred     <int>        E..V....... Set 1 to enable weighted prediction (from 0 to 1) (default 0)
  -coder             <int>        E..V....... Coder type (from -1 to 2) (default default)
     default         -1           E..V.......
     auto            0            E..V.......
     cabac           1            E..V.......
     cavlc           2            E..V.......
     ac              1            E..V.......
     vlc             2            E..V.......
  -b_ref_mode        <int>        E..V....... Use B frames as references (from -1 to 2) (default -1)
     disabled        0            E..V....... B frames will not be used for reference
     each            1            E..V....... Each B frame will be used for reference
     middle          2            E..V....... Only (number of B frames)/2 will be used for reference
  -a53cc             <boolean>    E..V....... Use A53 Closed Captions (if available) (default true)
  -s12m_tc           <boolean>    E..V....... Use timecode (if available) (default true)
  -dpb_size          <int>        E..V....... Specifies the DPB size used for encoding (0 means automatic) (from 0 to INT_MAX) (default 0)
  -multipass         <int>        E..V....... Set the multipass encoding (from 0 to 2) (default disabled)
     disabled        0            E..V....... Single Pass
     qres            1            E..V....... Two Pass encoding is enabled where first Pass is quarter resolution
     fullres         2            E..V....... Two Pass encoding is enabled where first Pass is full resolution
  -highbitdepth      <boolean>    E..V....... Enable 10 bit encode for 8 bit input (default false)
  -ldkfs             <int>        E..V....... Low delay key frame scale; Specifies the Scene Change frame size increase allowed in case of single frame VBV and CBR (from 0 to 255) (default 0)
  -extra_sei         <boolean>    E..V....... Pass on extra SEI data (e.g. a53 cc) to be included in the bitstream (default true)
  -udu_sei           <boolean>    E..V....... Pass on user data unregistered SEI if available (default false)
  -intra-refresh     <boolean>    E..V....... Use Periodic Intra Refresh instead of IDR frames (default false)
  -single-slice-intra-refresh <boolean>    E..V....... Use single slice intra refresh (default false)
  -max_slice_size    <int>        E..V....... Maximum encoded slice size in bytes (from 0 to INT_MAX) (default 0)
  -constrained-encoding <boolean>    E..V....... Enable constrainedFrame encoding where each slice in the constrained picture is independent of other slices (default false)
  -cbr_padding       <boolean>    E..V....... Pad the bitstream to ensure bitrate does not drop below the target in CBR mode (default false)
  -tf_level          <int>        E..V....... Specifies the strength of the temporal filtering (from -1 to INT_MAX) (default -1)
     0               0            E..V.......
     4               4            E..V.......
  -lookahead_level   <int>        E..V....... Specifies the lookahead level. Higher level may improve quality at the expense of performance. (from -1 to 15) (default -1)
     auto            15           E..V.......
     0               0            E..V.......
     1               1            E..V.......
     2               2            E..V.......
     3               3            E..V.......
*/
namespace FFmpegArgs.Codec.Encoders.Images
{
    /// <summary>
    /// 
    /// </summary>
    public class H264_nvenc_CodecEncoder : BaseImageCodecEncoder
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="stream"></param>
        public H264_nvenc_CodecEncoder(ImageOutputAVStream stream) : base("h264_nvenc", stream)
        {
        }

        /// <summary>
        /// Set the encoding preset (default p4)
        /// </summary>
        /// <param name="preset"></param>
        /// <returns></returns>
        public H264_nvenc_CodecEncoder Preset(H264_nvenc_Preset preset)
            => this.SetOptionEnum("-preset", preset);

        /// <summary>
        /// Set the encoding tuning info (default hq)
        /// </summary>
        /// <param name="tune"></param>
        /// <returns></returns>
        public H264_nvenc_CodecEncoder Tune(H264_nvenc_Tune tune)
            => this.SetOptionEnum("-tune", tune);

        /// <summary>
        /// Set the encoding profile (default main)
        /// </summary>
        /// <param name="profile"></param>
        /// <returns></returns>
        public H264_nvenc_CodecEncoder Profile(H264_nvenc_Profile profile)
            => this.SetOptionEnum("-profile", profile);

        /// <summary>
        /// Set the encoding level restriction (default auto)
        /// </summary>
        /// <param name="level"></param>
        /// <returns></returns>
        public H264_nvenc_CodecEncoder Level(H264_nvenc_Level level)
            => this.SetOptionEnum("-level", level);

        /// <summary>
        /// Override the preset rate-control (default -1)
        /// </summary>
        /// <param name="rateControl"></param>
        /// <returns></returns>
        public H264_nvenc_CodecEncoder Rc(H264_nvenc_RateControl rateControl)
            => this.SetOptionEnum("-rc", rateControl);

        /// <summary>
        /// umber of frames to look ahead for rate-control (from 0 to INT_MAX) (default 0)
        /// </summary>
        /// <param name="rc_lookahead"></param>
        /// <returns></returns>
        public H264_nvenc_CodecEncoder RcLookahead(int rc_lookahead)
            => this.SetOptionRange("-rc-lookahead", rc_lookahead, 0, INT_MAX);

        /// <summary>
        /// Number of concurrent surfaces (from 0 to 64) (default 0)
        /// </summary>
        /// <param name="surfaces"></param>
        /// <returns></returns>
        public H264_nvenc_CodecEncoder Surfaces(int surfaces)
            => this.SetOptionRange("-surfaces", surfaces, 0, 64);

        /// <summary>
        /// Use cbr encoding mode (default false)
        /// </summary>
        /// <param name="cbr"></param>
        /// <returns></returns>
        [Obsolete("ffmpeg 9.0 removed this option. Use Rc with cbr.")]
        public H264_nvenc_CodecEncoder Cbr(bool cbr)
            => this.SetOption("-cbr", cbr.ToFFmpegFlag());

        /// <summary>
        /// Use 2pass encoding mode (default auto)
        /// </summary>
        /// <returns></returns>
        [Obsolete("ffmpeg 9.0 removed this option. Use MultiPass.")]
        public H264_nvenc_CodecEncoder _2pass()
            => this.SetOption("-2pass", true.ToFFmpegFlag());

        /// <summary>
        /// Selects which NVENC capable GPU to use. First GPU is 0, second is 1, and so on. -1 picks the first device available, -2 lists the devices (from -2 to INT_MAX) (default any)
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        public H264_nvenc_CodecEncoder Gpu(int index)
            => this.SetOptionRange("-gpu", index, -2, INT_MAX);

        /// <summary>
        /// Configure how nvenc handles packed RGB input. (default yuv420)
        /// </summary>
        /// <param name="mode"></param>
        /// <returns></returns>
        public H264_nvenc_CodecEncoder RgbMode(H264_nvenc_RgbMode mode)
            => this.SetOptionEnum("-rgb_mode", mode);

        /// <summary>
        /// Delay frame output by the given amount of frames (from 0 to INT_MAX) (default INT_MAX)
        /// </summary>
        /// <param name="delay"></param>
        /// <returns></returns>
        public H264_nvenc_CodecEncoder Delay(int delay)
            => this.SetOptionRange("-delay", delay, 0, INT_MAX);

        /// <summary>
        /// When lookahead is enabled, set this to 1 to disable adaptive I-frame insertion at scene cuts (default false)
        /// </summary>
        /// <param name="noScenecut"></param>
        /// <returns></returns>
        public H264_nvenc_CodecEncoder NoScenecut(bool noScenecut)
            => this.SetOption("-no-scenecut", noScenecut.ToFFmpegFlag());

        /// <summary>
        /// If forcing keyframes, force them as IDR frames. (default false)
        /// </summary>
        /// <param name="forcedIdr"></param>
        /// <returns></returns>
        public H264_nvenc_CodecEncoder ForcedIdr(bool forcedIdr)
            => this.SetOption("-forced-idr", forcedIdr.ToFFmpegFlag());

        /// <summary>
        /// When lookahead is enabled, set this to 0 to disable adaptive B-frame decision (default true)
        /// </summary>
        /// <param name="bAdapt"></param>
        /// <returns></returns>
        public H264_nvenc_CodecEncoder BAdapt(bool bAdapt)
            => this.SetOption("-b_adapt", bAdapt.ToFFmpegFlag());

        /// <summary>
        /// set to 1 to enable Spatial AQ (default false)
        /// </summary>
        /// <param name="spatialAQ"></param>
        /// <returns></returns>
        public H264_nvenc_CodecEncoder SpatialAq(bool spatialAQ)
            => this.SetOption("-spatial-aq", spatialAQ.ToFFmpegFlag());

        /// <summary>
        /// set to 1 to enable Temporal AQ (default false)
        /// </summary>
        /// <param name="temporalAQ"></param>
        /// <returns></returns>
        public H264_nvenc_CodecEncoder TemporalAq(bool temporalAQ)
            => this.SetOption("-temporal-aq", temporalAQ.ToFFmpegFlag());

        /// <summary>
        /// Set 1 to indicate zero latency operation (no reordering delay) (default false)
        /// </summary>
        /// <param name="zeroLatency"></param>
        /// <returns></returns>
        public H264_nvenc_CodecEncoder ZeroLatency(bool zeroLatency)
            => this.SetOption("-zerolatency", zeroLatency.ToFFmpegFlag());

        /// <summary>
        /// Set this to 1 to enable automatic insertion of non-reference P-frames (default false)
        /// </summary>
        /// <param name="nonRefP"></param>
        /// <returns></returns>
        public H264_nvenc_CodecEncoder NonRefP(bool nonRefP)
            => this.SetOption("-nonref_p", nonRefP.ToFFmpegFlag());

        /// <summary>
        /// Set 1 to minimize GOP-to-GOP rate fluctuations (default false)
        /// </summary>
        /// <param name="strictGop"></param>
        /// <returns></returns>
        public H264_nvenc_CodecEncoder StrictGop(bool strictGop)
            => this.SetOption("-strict_gop", strictGop.ToFFmpegFlag());

        /// <summary>
        /// When Spatial AQ is enabled, this field is used to specify AQ strength. AQ strength scale is from 1 (low) - 15 (aggressive) (from 1 to 15) (default 8)
        /// </summary>
        /// <param name="aqStrength"></param>
        /// <returns></returns>
        public H264_nvenc_CodecEncoder AqStrength(int aqStrength)
            => this.SetOptionRange("-aq-strength", aqStrength, 1, 15);

        /// <summary>
        /// Set target quality level (0 to 51, 0 means automatic) for constant quality mode in VBR rate control (from 0 to 51) (default 0)
        /// </summary>
        /// <param name="cq"></param>
        /// <returns></returns>
        public H264_nvenc_CodecEncoder Cq(float cq)
            => this.SetOptionRange("-cq", cq, 0, 51);

        /// <summary>
        /// Use access unit delimiters (default false)
        /// </summary>
        /// <param name="aud"></param>
        /// <returns></returns>
        public H264_nvenc_CodecEncoder Aud(bool aud)
            => this.SetOption("-aud", aud.ToFFmpegFlag());

        /// <summary>
        /// Bluray compatibility workarounds (default false)
        /// </summary>
        /// <param name="blurayCompat"></param>
        /// <returns></returns>
        public H264_nvenc_CodecEncoder BlurayCompat(bool blurayCompat)
            => this.SetOption("-bluray-compat", blurayCompat.ToFFmpegFlag());

        /// <summary>
        /// Initial QP value for P frame (from -1 to 51) (default -1)
        /// </summary>
        /// <param name="init_qpP"></param>
        /// <returns></returns>
        public H264_nvenc_CodecEncoder InitQpP(int init_qpP)
            => this.SetOptionRange("-init_qpP", init_qpP, -1, 51);

        /// <summary>
        /// Initial QP value for B frame (from -1 to 51) (default -1)
        /// </summary>
        /// <param name="init_qpB"></param>
        /// <returns></returns>
        public H264_nvenc_CodecEncoder InitQpB(int init_qpB)
            => this.SetOptionRange("-init_qpB", init_qpB, -1, 51);

        /// <summary>
        /// Initial QP value for I frame (from -1 to 51) (default -1)
        /// </summary>
        /// <param name="init_qpI"></param>
        /// <returns></returns>
        public H264_nvenc_CodecEncoder InitQpI(int init_qpI)
            => this.SetOptionRange("-init_qpI", init_qpI, -1, 51);

        /// <summary>
        /// Constant quantization parameter rate control method (from -1 to 51) (default -1)
        /// </summary>
        /// <param name="qp"></param>
        /// <returns></returns>
        public H264_nvenc_CodecEncoder Qp(int qp)
            => this.SetOptionRange("-qp", qp, -1, 51);

        /// <summary>
        /// Quantization parameter offset for cb channel (from -12 to 12) (default 0)
        /// </summary>
        /// <param name="qp_cb_offset"></param>
        /// <returns></returns>
        public H264_nvenc_CodecEncoder QpCbOffset(int qp_cb_offset)
            => this.SetOptionRange("-qp_cb_offset", qp_cb_offset, -12, 12);

        /// <summary>
        /// Quantization parameter offset for cr channel (from -12 to 12) (default 0)
        /// </summary>
        /// <param name="qp_cr_offset"></param>
        /// <returns></returns>
        public H264_nvenc_CodecEncoder QpCrOffset(int qp_cr_offset)
            => this.SetOptionRange("-qp_cr_offset", qp_cr_offset, -12, 12);

        /// <summary>
        /// Set 1 to enable weighted prediction (from 0 to 1) (default 0)
        /// </summary>
        /// <param name="weighted_pred"></param>
        /// <returns></returns>
        public H264_nvenc_CodecEncoder WeightedPred(int weighted_pred)
            => this.SetOptionRange("-weighted_pred", weighted_pred, 0, 1);

        /// <summary>
        /// Coder type (default default)
        /// </summary>
        /// <param name="coder"></param>
        /// <returns></returns>
        public H264_nvenc_CodecEncoder Coder(H264_nvenc_Coder coder)
            => this.SetOptionEnum("-coder", coder);

        /// <summary>
        /// Use B frames as references (default -1)
        /// </summary>
        /// <param name="b_ref_mode"></param>
        /// <returns></returns>
        public H264_nvenc_CodecEncoder BRefMode(H264_nvenc_BRefMode b_ref_mode)
            => this.SetOptionEnum("-b_ref_mode", b_ref_mode);

        /// <summary>
        /// Use A53 Closed Captions (if available) (default true)
        /// </summary>
        /// <param name="a53cc"></param>
        /// <returns></returns>
        public H264_nvenc_CodecEncoder A53cc(bool a53cc)
            => this.SetOption("-a53cc", a53cc.ToFFmpegFlag());

        /// <summary>
        /// Specifies the DPB size used for encoding (0 means automatic) (from 0 to INT_MAX) (default 0)
        /// </summary>
        /// <param name="dpb_size"></param>
        /// <returns></returns>
        public H264_nvenc_CodecEncoder DpbSize(int dpb_size)
            => this.SetOptionRange("-dpb_size", dpb_size, 0, INT_MAX);

        /// <summary>
        /// Set the multipass encoding (default disabled)
        /// </summary>
        /// <param name="multiPass"></param>
        /// <returns></returns>
        public H264_nvenc_CodecEncoder MultiPass(H264_nvenc_MultiPass multiPass)
            => this.SetOptionEnum("-multipass", multiPass);

        /// <summary>
        /// Low delay key frame scale; Specifies the Scene Change frame size increase allowed in case of single frame VBV and CBR (from 0 to 255) (default 0)
        /// </summary>
        /// <param name="ldkfs"></param>
        /// <returns></returns>
        public H264_nvenc_CodecEncoder Ldkfs(int ldkfs)
            => this.SetOptionRange("-ldkfs", ldkfs, 0, 255);

        /// <summary>
        /// Pass on extra SEI data (e.g. a53 cc) to be included in the bitstream (default true)
        /// </summary>
        /// <param name="extraSEI"></param>
        /// <returns></returns>
        public H264_nvenc_CodecEncoder ExtraSei(bool extraSEI)
            => this.SetOption("-extra_sei", extraSEI.ToFFmpegFlag());

        /// <summary>
        /// Pass on user data unregistered SEI if available (default false)
        /// </summary>
        /// <param name="udu_sei"></param>
        /// <returns></returns>
        public H264_nvenc_CodecEncoder UduSei(bool udu_sei)
            => this.SetOption("-udu_sei", udu_sei.ToFFmpegFlag());

        /// <summary>
        /// Use Periodic Intra Refresh instead of IDR frames (default false)
        /// </summary>
        /// <param name="intraRefresh"></param>
        /// <returns></returns>
        public H264_nvenc_CodecEncoder IntraRefresh(bool intraRefresh)
            => this.SetOption("-intra-refresh", intraRefresh.ToFFmpegFlag());

        /// <summary>
        /// Use single slice intra refresh (default false)
        /// </summary>
        /// <param name="singleSliceIntraRefresh"></param>
        /// <returns></returns>
        public H264_nvenc_CodecEncoder SingleSliceIntraRefresh(bool singleSliceIntraRefresh)
            => this.SetOption("-single-slice-intra-refresh", singleSliceIntraRefresh.ToFFmpegFlag());

        /// <summary>
        /// Maximum encoded slice size in bytes (from 0 to INT_MAX) (default 0)
        /// </summary>
        /// <param name="max_slice_size"></param>
        /// <returns></returns>
        public H264_nvenc_CodecEncoder MaxSliceSize(int max_slice_size)
            => this.SetOptionRange("-max_slice_size", max_slice_size, 0, INT_MAX);

        /// <summary>
        /// Enable constrainedFrame encoding where each slice in the constrained picture is independent of other slices (default false)
        /// </summary>
        /// <param name="constrainedEncoding"></param>
        /// <returns></returns>
        public H264_nvenc_CodecEncoder ConstrainedEncoding(bool constrainedEncoding)
            => this.SetOption("-constrained-encoding", constrainedEncoding.ToFFmpegFlag());
    }

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member
    public enum H264_nvenc_Preset
    {
        [Obsolete("ffmpeg 9.0 removed this preset. Use p1..p7 together with Tune.")]
        @default = 0,
        /// <summary>
        /// hq 2 passes
        /// </summary>
        slow = 1,
        /// <summary>
        /// hq 1 pass
        /// </summary>
        medium = 2,
        /// <summary>
        /// hp 1 pass
        /// </summary>
        fast = 3,
        [Obsolete("ffmpeg 9.0 removed this preset. Use p1..p7 together with Tune.")]
        hp = 4,
        [Obsolete("ffmpeg 9.0 removed this preset. Use p1..p7 together with Tune.")]
        hq = 5,
        [Obsolete("ffmpeg 9.0 removed this preset. Use p1..p7 together with Tune.")]
        bd = 6,
        /// <summary>
        /// low latency
        /// </summary>
        [Obsolete("ffmpeg 9.0 removed this preset. Use p1..p7 together with Tune.")]
        ll = 7,
        /// <summary>
        /// low latency hq
        /// </summary>
        [Obsolete("ffmpeg 9.0 removed this preset. Use p1..p7 together with Tune.")]
        llhq = 8,
        /// <summary>
        /// low latency hp
        /// </summary>
        [Obsolete("ffmpeg 9.0 removed this preset. Use p1..p7 together with Tune.")]
        llhp = 9,
        [Obsolete("ffmpeg 9.0 removed this preset. Use p1..p7 together with Tune.")]
        lossless = 10,
        [Obsolete("ffmpeg 9.0 removed this preset. Use p1..p7 together with Tune.")]
        losslesshp = 11,
        /// <summary>
        /// fastest (lowest quality)
        /// </summary>
        p1 = 12,
        /// <summary>
        /// faster (lower quality)
        /// </summary>
        p2 = 13,
        /// <summary>
        /// fast (low quality)
        /// </summary>
        p3 = 14,
        /// <summary>
        /// medium (default)
        /// </summary>
        p4 = 15,
        /// <summary>
        /// slow (good quality)
        /// </summary>
        p5 = 16,
        /// <summary>
        /// slower (better quality)
        /// </summary>
        p6 = 17,
        /// <summary>
        /// slowest (best quality)
        /// </summary>
        p7 = 18,
    }
    public enum H264_nvenc_Tune
    {
        /// <summary>
        /// High quality
        /// </summary>
        hq = 1,
        /// <summary>
        /// Low latency
        /// </summary>
        ll = 2,
        /// <summary>
        /// Ultra low latency
        /// </summary>
        ull = 3,
        /// <summary>
        /// Lossless
        /// </summary>
        lossless = 4,
    }
    public enum H264_nvenc_Profile
    {
        baseline = 0,
        main = 1,
        high = 2,
        high10 = 3,
        high422 = 4,
        high444p = 5,
    }
    public enum H264_nvenc_Level
    {
        auto = 0,

        [Name("1b")]
        Level_1b = 9,
        [Name("1.0b")]
        Level_1_0b = 9,

        [Name("1")]
        Level_1 = 10,
        [Name("1.0")]
        Level_1_0 = 10,
        [Name("1.1")]
        Level_1_1 = 11,
        [Name("1.2")]
        Level_1_2 = 12,
        [Name("1.3")]
        Level_1_3 = 13,

        [Name("2")]
        Level_2 = 20,
        [Name("2.0")]
        Level_2_0 = 20,
        [Name("2.1")]
        Level_2_1 = 21,
        [Name("2.2")]
        Level_2_2 = 22,

        [Name("3")]
        Level_3 = 30,
        [Name("3.0")]
        Level_3_0 = 30,
        [Name("3.1")]
        Level_3_1 = 31,
        [Name("3.2")]
        Level_3_2 = 32,

        [Name("4")]
        Level_4 = 40,
        [Name("4.0")]
        Level_4_0 = 40,
        [Name("4.1")]
        Level_4_1 = 41,
        [Name("4.2")]
        Level_4_2 = 42,

        [Name("5")]
        Level_5 = 50,
        [Name("5.0")]
        Level_5_0 = 50,
        [Name("5.1")]
        Level_5_1 = 51,
        [Name("5.2")]
        Level_5_2 = 52,

        [Name("6.0")]
        Level_6_0 = 60,
        [Name("6.1")]
        Level_6_1 = 61,
        [Name("6.2")]
        Level_6_2 = 62,

    }
    public enum H264_nvenc_RateControl
    {
        /// <summary>
        /// Constant QP mode
        /// </summary>
        constqp = 0,
        /// <summary>
        /// Variable bitrate mode
        /// </summary>
        vbr = 1,
        /// <summary>
        /// Constant bitrate mode
        /// </summary>
        cbr = 2,
        /// <summary>
        /// Variable bitrate mode with MinQP (deprecated)
        /// </summary>
        [Obsolete("ffmpeg 9.0 removed this mode. Use cbr or vbr together with Preset, Tune and MultiPass.")]
        vbr_minqp = 8388609,
        /// <summary>
        /// Multi-pass optimized for image quality (deprecated)
        /// </summary>
        [Obsolete("ffmpeg 9.0 removed this mode. Use cbr or vbr together with Preset, Tune and MultiPass.")]
        ll_2pass_quality = 8388609,
        /// <summary>
        /// Multi-pass optimized for constant frame size (deprecated)
        /// </summary>
        [Obsolete("ffmpeg 9.0 removed this mode. Use cbr or vbr together with Preset, Tune and MultiPass.")]
        ll_2pass_size = 8388610,
        /// <summary>
        /// Multi-pass variable bitrate mode (deprecated)
        /// </summary>
        [Obsolete("ffmpeg 9.0 removed this mode. Use cbr or vbr together with Preset, Tune and MultiPass.")]
        vbr_2pass = 8388609,
        /// <summary>
        /// Constant bitrate low delay high quality mode
        /// </summary>
        [Obsolete("ffmpeg 9.0 removed this mode. Use cbr or vbr together with Preset, Tune and MultiPass.")]
        cbr_ld_hq = 8388610,
        /// <summary>
        /// Constant bitrate high quality mode
        /// </summary>
        [Obsolete("ffmpeg 9.0 removed this mode. Use cbr or vbr together with Preset, Tune and MultiPass.")]
        cbr_hq = 8388610,
        /// <summary>
        /// Variable bitrate high quality mode
        /// </summary>
        [Obsolete("ffmpeg 9.0 removed this mode. Use cbr or vbr together with Preset, Tune and MultiPass.")]
        vbr_hq = 8388609,
    }
    public enum H264_nvenc_RgbMode
    {
        /// <summary>
        /// Disables support, throws an error.
        /// </summary>
        disabled = 0,
        /// <summary>
        /// Convert to yuv420
        /// </summary>
        yuv420 = 1,
        /// <summary>
        /// Convert to yuv444
        /// </summary>
        yuv444 = 2,
    }
    public enum H264_nvenc_Coder
    {
        @default = -1,
        auto = 0,
        cabac = 1,
        cavlc = 2,
        ac = 1,
        vlc = 2
    }
    public enum H264_nvenc_BRefMode
    {
        /// <summary>
        /// B frames will not be used for reference
        /// </summary>
        disabled = 0,
        /// <summary>
        /// Each B frame will be used for reference
        /// </summary>
        each = 1,
        /// <summary>
        /// Only (number of B frames)/2 will be used for reference
        /// </summary>
        middle = 2,
    }
    public enum H264_nvenc_MultiPass
    {
        /// <summary>
        /// Single Pass
        /// </summary>
        disabled = 0,
        /// <summary>
        /// Two Pass encoding is enabled where first Pass is quarter resolution
        /// </summary>
        qres = 1,
        /// <summary>
        /// Two Pass encoding is enabled where first Pass is full resolution
        /// </summary>
        fullres = 2,
    }
#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member

    public static partial class ImageEncoderExtensions
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="stream"></param>
        /// <returns></returns>
        public static H264_nvenc_CodecEncoder H264_nvenc_Codec(this ImageOutputAVStream stream)
            => new H264_nvenc_CodecEncoder(stream);
        public static T H264_nvenc_Codec<T>(this T stream, Action<H264_nvenc_CodecEncoder> action) where T : ImageOutputAVStream
        {
            if (action is null) throw new ArgumentNullException(nameof(action));
            action.Invoke(stream.H264_nvenc_Codec());
            return stream;
        }
    }
}
