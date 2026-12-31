/*
AV1 decoder AVOptions:
  -operating_point   <int>        .D.V....... Select an operating point of the scalable bitstream (from 0 to 31) (default 0)
*/
namespace FFmpegArgs.Codec.Decoders.Images
{
    /// <summary>
    /// 
    /// </summary>
    public class Av1_CodecDecoder : BaseImageCodecDecoder
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="stream"></param>
        public Av1_CodecDecoder(ImageInputAVStream stream) : base(Codecs.av1, stream)
        {
        }

        /// <summary>
        /// Select an operating point of a scalable AV1 bitstream (0 - 31). Default is 0.
        /// </summary>
        /// <returns></returns>
        public Av1_CodecDecoder OperatingPoint(int operating_point)
            => this.SetOptionRange("-operating_point", operating_point, 0, 31);
    }

    public static partial class ImageDecoderExtensions
    {
        /// <summary>
        /// AOMedia Video 1 (AV1) decoder.
        /// </summary>
        /// <param name="stream"></param>
        /// <returns></returns>
        public static Av1_CodecDecoder Av1_Codec(this ImageInputAVStream stream)
            => new Av1_CodecDecoder(stream);
        public static T Av1_Codec<T>(this T stream, Action<Av1_CodecDecoder> action) where T : ImageInputAVStream
        {
            if (action is null) throw new ArgumentNullException(nameof(action));
            action.Invoke(stream.Av1_Codec());
            return stream;
        }
    }
}
