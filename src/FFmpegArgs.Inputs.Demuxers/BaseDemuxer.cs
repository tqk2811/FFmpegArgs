using FFmpegArgs.Cores;
using FFmpegArgs.Cores.Enums;
using FFmpegArgs.Cores.Inputs;
using FFmpegArgs.Cores.Interfaces;

namespace FFmpegArgs.Inputs.Demuxers
{
    public abstract class BaseDemuxer : BaseOption, IDemux
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="format"></param>
        /// <param name="baseInput"></param>
        protected BaseDemuxer(DemuxingFileFormat format, BaseInput baseInput) : base(baseInput)
        {
            this.Format(format);
        }

        /// <summary>
        /// Value of -framerate. A frame rate which is zero, negative or has a zero denominator throws, ffmpeg refuses it.
        /// </summary>
        private protected static string GetFramerateArg(Rational framerate)
        {
            if (framerate is null) throw new ArgumentNullException(nameof(framerate));
            return framerate.Check(double.Epsilon, double.MaxValue).ToStringSlash();
        }
    }
}
