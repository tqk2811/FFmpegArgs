using Autogens.Codec;
using Autogens.Filter;
using Autogens.Format;

namespace Autogens
{
    internal class Program
    {
        static void Main(string[] args)
        {
            FFmpegProcess ffmpeg = new FFmpegProcess();
            new FiltersGen(ffmpeg).Gen();
            FormatsGen.Gen(ffmpeg.ReadLines("-formats"));
            CodecGen.Gen(ffmpeg.ReadLines("-codecs"));
        }
    }
}
