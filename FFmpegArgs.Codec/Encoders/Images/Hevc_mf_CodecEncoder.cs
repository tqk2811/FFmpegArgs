/*hevc_mf AVOptions:
  -rate_control      <int>        E..V....... Select rate control mode (from -1 to INT_MAX) (default default)
     default         -1           E..V....... Default mode
     cbr             0            E..V....... CBR mode
     pc_vbr          1            E..V....... Peak constrained VBR mode
     u_vbr           2            E..V....... Unconstrained VBR mode
     quality         3            E..V....... Quality mode
     ld_vbr          4            E..V....... Low delay VBR mode
     g_vbr           5            E..V....... Global VBR mode
     gld_vbr         6            E..V....... Global low delay VBR mode
  -scenario          <int>        E..V....... Select usage scenario (from -1 to INT_MAX) (default default)
     default         -1           E..V....... Default scenario
     display_remoting 1           E..V....... Display remoting
     video_conference 2           E..V....... Video conference
     archive         3            E..V....... Archive
     live_streaming  4            E..V....... Live streaming
     camera_record   5            E..V....... Camera record
     display_remoting_with_feature_map 6 E..V....... Display remoting with feature map
  -quality           <int>        E..V....... Quality (from -1 to 100) (default -1)
  -hw_encoding       <boolean>    E..V....... Force hardware encoding (default false)
*/
namespace FFmpegArgs.Codec.Encoders.Images
{
    /// <summary>
    /// Windows Media Foundation H.265/HEVC encoder.
    /// </summary>
    public class Hevc_mf_CodecEncoder : BaseImageCodecEncoder
    {
        /// <summary>
        ///
        /// </summary>
        public Hevc_mf_CodecEncoder(ImageOutputAVStream stream) : base("hevc_mf", stream)
        {
        }

        /// <summary>
        /// Select rate control mode (default default)
        /// </summary>
        public Hevc_mf_CodecEncoder RateControl(Hevc_mf_RateControl rateControl)
            => this.SetOptionEnum("-rate_control", rateControl);

        /// <summary>
        /// Select usage scenario (default default)
        /// </summary>
        public Hevc_mf_CodecEncoder Scenario(Hevc_mf_Scenario scenario)
            => this.SetOptionEnum("-scenario", scenario);

        /// <summary>
        /// Quality (from -1 to 100) (default -1)
        /// </summary>
        public Hevc_mf_CodecEncoder Quality(int quality)
            => this.SetOptionRange("-quality", quality, -1, 100);

        /// <summary>
        /// Force hardware encoding (default false)
        /// </summary>
        public Hevc_mf_CodecEncoder HwEncoding(bool flag)
            => this.SetOption("-hw_encoding", flag.ToFFmpegFlag());
    }

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member
    public enum Hevc_mf_RateControl
    {
        /// <summary>Default mode</summary>
        [Name("default")]
        Default = -1,
        /// <summary>CBR mode</summary>
        [Name("cbr")]
        CBR = 0,
        /// <summary>Peak constrained VBR mode</summary>
        [Name("pc_vbr")]
        PC_VBR = 1,
        /// <summary>Unconstrained VBR mode</summary>
        [Name("u_vbr")]
        U_VBR = 2,
        /// <summary>Quality mode</summary>
        [Name("quality")]
        Quality = 3,
        /// <summary>Low delay VBR mode</summary>
        [Name("ld_vbr")]
        LD_VBR = 4,
        /// <summary>Global VBR mode</summary>
        [Name("g_vbr")]
        G_VBR = 5,
        /// <summary>Global low delay VBR mode</summary>
        [Name("gld_vbr")]
        GLD_VBR = 6,
    }
    public enum Hevc_mf_Scenario
    {
        /// <summary>Default scenario</summary>
        [Name("default")]
        Default = -1,
        /// <summary>Display remoting</summary>
        [Name("display_remoting")]
        DisplayRemoting = 1,
        /// <summary>Video conference</summary>
        [Name("video_conference")]
        VideoConference = 2,
        /// <summary>Archive</summary>
        [Name("archive")]
        Archive = 3,
        /// <summary>Live streaming</summary>
        [Name("live_streaming")]
        LiveStreaming = 4,
        /// <summary>Camera record</summary>
        [Name("camera_record")]
        CameraRecord = 5,
        /// <summary>Display remoting with feature map</summary>
        [Name("display_remoting_with_feature_map")]
        DisplayRemotingWithFeatureMap = 6,
    }
#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member

    public static partial class ImageEncoderExtensions
    {
        /// <summary>
        /// Windows Media Foundation H.265/HEVC encoder.
        /// </summary>
        public static Hevc_mf_CodecEncoder Hevc_mf_Codec(this ImageOutputAVStream stream)
            => new Hevc_mf_CodecEncoder(stream);
        public static T Hevc_mf_Codec<T>(this T stream, Action<Hevc_mf_CodecEncoder> action) where T : ImageOutputAVStream
        {
            if (action is null) throw new ArgumentNullException(nameof(action));
            action.Invoke(stream.Hevc_mf_Codec());
            return stream;
        }
    }
}
