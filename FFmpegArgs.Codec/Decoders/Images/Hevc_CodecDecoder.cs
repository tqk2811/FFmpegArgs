/*HEVC decoder AVOptions:
  -apply_defdispwin  <boolean>    .D.V....... Apply default display window from VUI (default false)
  -strict-displaywin <boolean>    .D.V....... stricly apply default display window size (default false)
*/
namespace FFmpegArgs.Codec.Decoders.Images
{
    /// <summary>
    /// DEV.L. hevc H.265 / HEVC (High Efficiency Video Coding)<br/>
    /// (decoders: hevc hevc_qsv hevc_amf hevc_cuvid)<br/>
    /// (encoders: libx265 hevc_amf hevc_mf hevc_nvenc hevc_qsv hevc_vaapi libkvazaar)
    /// </summary>
    public class Hevc_CodecDecoder : BaseImageCodecDecoder
    {
        /// <summary>
        ///
        /// </summary>
        public Hevc_CodecDecoder(ImageInputAVStream stream) : base(Codecs.hevc, stream)
        {
        }

        /// <summary>
        /// Apply default display window from VUI (default false)
        /// </summary>
        public Hevc_CodecDecoder ApplyDefDispWin(bool flag)
            => this.SetOption("-apply_defdispwin", flag.ToFFmpegFlag());

        /// <summary>
        /// Strictly apply default display window size (default false)
        /// </summary>
        public Hevc_CodecDecoder StrictDisplayWin(bool flag)
            => this.SetOption("-strict-displaywin", flag.ToFFmpegFlag());
    }

    public static partial class ImageDecoderExtensions
    {
        /// <summary>
        /// H.265/HEVC decoder.
        /// </summary>
        public static Hevc_CodecDecoder Hevc_Codec(this ImageInputAVStream stream)
            => new Hevc_CodecDecoder(stream);
        public static T Hevc_Codec<T>(this T stream, Action<Hevc_CodecDecoder> action) where T : ImageInputAVStream
        {
            if (action is null) throw new ArgumentNullException(nameof(action));
            action.Invoke(stream.Hevc_Codec());
            return stream;
        }
    }
}
