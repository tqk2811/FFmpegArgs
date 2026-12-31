using System.Reflection;
using FFmpegArgs.Filters.AudioSources;

namespace FFmpegArgs.Test.FiltersTest
{
    /// <summary>
    /// ffmpeg reads the name of every value of the enums: format and aformat fail on an unknown one.
    /// </summary>
    [TestClass]
    public class CoreEnumRenderTest
    {
        [TestMethod]
        public void EveryPixFmt_IsKnown()
        {
            FFmpegArg ffmpegArg = new FFmpegArg();
            ImageMap image = ffmpegArg.AddImagesInput(new ImageFilterGraphInput(x => x.ColorFilter().Size(new Size(64, 64)))).First();
            ImagePipeOutput output = new ImagePipeOutput(Stream.Null, MuxingFileFormat.rawvideo, image.FormatFilter(GetValues<PixFmt>()).MapOut);
            output.ImageStream.SetOption("-frames", 1).PixFmt(PixFmt._0rgb);
            ffmpegArg.AddOutput(output);

            AssertRenders(ffmpegArg);
        }

        [TestMethod]
        public void EveryChannelLayout_IsKnown()
        {
            FFmpegArg ffmpegArg = new FFmpegArg();
            AudioMap audio = ffmpegArg.AddAudiosInput(new AudioFilterGraphInput(x => x.AnullsrcFilter())).First();
            // The same channels twice are an error, and FC is mono
            ChannelLayout[] layouts = GetValues<ChannelLayout>().Where(x => x != ChannelLayout.FC).ToArray();
            AudioPipeOutput output = new AudioPipeOutput(Stream.Null, MuxingFileFormat.wav, audio.AformatFilter().ChannelLayouts(layouts).MapOut);
            output.AudioStream.SetOption("-frames", 1);
            ffmpegArg.AddOutput(output);

            AssertRenders(ffmpegArg);
        }

        static T[] GetValues<T>() where T : struct, Enum
            => Enum.GetValues<T>().Where(x => typeof(T).GetField(x.ToString())!.GetCustomAttribute<ObsoleteAttribute>() is null).ToArray();

        static void AssertRenders(FFmpegArg ffmpegArg)
        {
            FFmpegRenderResult result = ffmpegArg.Render().Execute();
            Assert.AreEqual(0, result.ExitCode, string.Join(Environment.NewLine, result.ErrorDatas));
        }
    }
}
