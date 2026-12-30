/*Encoder libvorbis [libvorbis]:
    General capabilities: dr1 delay small
    Threading capabilities: none
    Supported sample formats: fltp
libvorbis AVOptions:
  -iblock            <double>     E...A...... Sets the impulse block bias (from -15 to 0) (default 0)
*/
namespace FFmpegArgs.Codec.Encoders.Audios
{
    /// <summary>
    /// libvorbis (Vorbis)
    /// </summary>
    public class Vorbis_libvorbis_CodecEncoder : BaseAudioCodecEncoder
    {
        /// <summary>
        ///
        /// </summary>
        /// <param name="stream"></param>
        public Vorbis_libvorbis_CodecEncoder(AudioOutputAVStream stream) : base("libvorbis", stream)
        {
        }

        /// <summary>
        /// Sets the impulse block bias (from -15 to 0) (default 0)
        /// </summary>
        public Vorbis_libvorbis_CodecEncoder Iblock(double iblock)
            => this.SetOptionRange("-iblock", iblock, -15, 0);
    }

    public static partial class AudioEncoderExtensions
    {
        /// <summary>
        /// libvorbis (Vorbis) encoder.
        /// </summary>
        public static Vorbis_libvorbis_CodecEncoder Vorbis_libvorbis_Codec(this AudioOutputAVStream stream)
            => new Vorbis_libvorbis_CodecEncoder(stream);
        /// <summary>
        /// libvorbis (Vorbis) encoder.
        /// </summary>
        public static T Vorbis_libvorbis_Codec<T>(this T stream, Action<Vorbis_libvorbis_CodecEncoder> action) where T : AudioOutputAVStream
        {
            action.Invoke(stream.Vorbis_libvorbis_Codec());
            return stream;
        }
    }
}
