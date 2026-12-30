/*libx265 AVOptions:
  -crf               <float>      E..V....... set the x265 crf (from -1 to FLT_MAX) (default -1)
  -qp                <int>        E..V....... set the x265 qp (from -1 to INT_MAX) (default -1)
  -forced-idr        <boolean>    E..V....... if forcing keyframes, force them as IDR frames (default false)
  -preset            <string>     E..V....... set the x265 preset
  -tune              <string>     E..V....... set the x265 tune parameter
  -profile           <string>     E..V....... set the x265 profile
  -x265-stats        <string>     E..V....... Filename for 2 pass stats
  -udu_sei           <boolean>    E..V....... Use user data unregistered SEI if available (default false)
  -a53cc             <boolean>    E..V....... Use A53 Closed Captions (if available) (default false)
  -x265-params       <dictionary> E..V....... set the x265 configuration using a :-separated list of key=value parameters
  -dolbyvision       <boolean>    E..V....... Enable Dolby Vision RPU coding (default auto)
     auto                         E..V.......
*/
namespace FFmpegArgs.Codec.Encoders.Images
{
    /// <summary>
    /// Interface for libx265 H.265/HEVC encoder options.
    /// </summary>
    public interface IHevc_libx265_Encoder
    {
        /// <summary>
        /// Set the x265 crf (from -1 to FLT_MAX) (default -1)
        /// </summary>
        IHevc_libx265_Encoder Crf(float crf);

        /// <summary>
        /// Set the x265 qp (from -1 to INT_MAX) (default -1)
        /// </summary>
        IHevc_libx265_Encoder Qp(int qp);

        /// <summary>
        /// If forcing keyframes, force them as IDR frames (default false)
        /// </summary>
        IHevc_libx265_Encoder ForcedIdr(bool flag);

        /// <summary>
        /// Set the x265 preset (e.g. ultrafast, superfast, veryfast, faster, fast, medium, slow, slower, veryslow, placebo)
        /// </summary>
        IHevc_libx265_Encoder Preset(string preset);

        /// <summary>
        /// Set the x265 tune parameter (e.g. psnr, ssim, grain, zerolatency, fastdecode, animation)
        /// </summary>
        IHevc_libx265_Encoder Tune(string tune);

        /// <summary>
        /// Set the x265 profile (e.g. main, main10, mainstillpicture)
        /// </summary>
        IHevc_libx265_Encoder Profile(string profile);

        /// <summary>
        /// Use user data unregistered SEI if available (default false)
        /// </summary>
        IHevc_libx265_Encoder UduSei(bool flag);

        /// <summary>
        /// Use A53 Closed Captions (if available) (default true)
        /// </summary>
        IHevc_libx265_Encoder A53cc(bool flag);

        /// <summary>
        /// Set the x265 configuration using a :-separated list of key=value parameters
        /// </summary>
        IHevc_libx265_Encoder X265Params(IReadOnlyDictionary<string, string> x265params);
    }

    /// <summary>
    /// libx265 H.265/HEVC encoder.
    /// </summary>
    public class Hevc_libx265_CodecEncoder : BaseImageCodecEncoder, IHevc_libx265_Encoder
    {
        /// <summary>
        ///
        /// </summary>
        public Hevc_libx265_CodecEncoder(ImageOutputAVStream stream) : base("libx265", stream)
        {
        }

        /// <inheritdoc/>
        public IHevc_libx265_Encoder Crf(float crf)
            => this.SetOptionRange("-crf", crf, -1, FLT_MAX);

        /// <inheritdoc/>
        public IHevc_libx265_Encoder Qp(int qp)
            => this.SetOptionRange("-qp", qp, -1, INT_MAX);

        /// <inheritdoc/>
        public IHevc_libx265_Encoder ForcedIdr(bool flag)
            => this.SetOption("-forced-idr", flag.ToFFmpegFlag());

        /// <inheritdoc/>
        public IHevc_libx265_Encoder Preset(string preset)
            => this.SetOption("-preset", preset);

        /// <inheritdoc/>
        public IHevc_libx265_Encoder Tune(string tune)
            => this.SetOption("-tune", tune);

        /// <inheritdoc/>
        public IHevc_libx265_Encoder Profile(string profile)
            => this.SetOption("-profile", profile);

        /// <inheritdoc/>
        public IHevc_libx265_Encoder UduSei(bool flag)
            => this.SetOption("-udu_sei", flag.ToFFmpegFlag());

        /// <inheritdoc/>
        public IHevc_libx265_Encoder A53cc(bool flag)
            => this.SetOption("-a53cc", flag.ToFFmpegFlag());

        /// <inheritdoc/>
        public IHevc_libx265_Encoder X265Params(IReadOnlyDictionary<string, string> x265params)
            => this.SetOption("-x265-params", CodecParams.ToDictionaryText(x265params));
    }

    public static partial class ImageEncoderExtensions
    {
        /// <summary>
        /// libx265 H.265/HEVC encoder.
        /// </summary>
        public static Hevc_libx265_CodecEncoder Hevc_libx265_Codec(this ImageOutputAVStream stream)
            => new Hevc_libx265_CodecEncoder(stream);
        public static T Hevc_libx265_Codec<T>(this T stream, Action<Hevc_libx265_CodecEncoder> action) where T : ImageOutputAVStream
        {
            if (action is null) throw new ArgumentNullException(nameof(action));
            action.Invoke(stream.Hevc_libx265_Codec());
            return stream;
        }
    }
}
