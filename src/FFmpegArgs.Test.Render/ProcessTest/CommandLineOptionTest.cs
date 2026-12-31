using FFmpegArgs.Filters.AudioSinks;
using FFmpegArgs.Filters.AudioSources;
using FFmpegArgs.Filters.VideoSinks;

namespace FFmpegArgs.Test.ProcessTest
{
    [TestClass]
    public class CommandLineOptionTest
    {
        [DataTestMethod]
        [DataRow(true, DisplayName = "chain")]
        [DataRow(false, DisplayName = "no chain")]
        public void Nullsinks_RunInFFmpeg(bool useChain)
        {
            FFmpegArg ffmpegArg = CreateArg(out ImageMap image);
            ImageMap[] split = image.SplitFilter(2).MapsOut.ToArray();
            split[0].NullsinkFilter();
            ffmpegArg.FilterGraph.AnullsrcFilter().MapOut.AtrimFilter().Duration(TimeSpan.FromSeconds(1)).MapOut.AnullsinkFilter();
            ffmpegArg.AddOutput(new ImageFileOutput("-", split[1]).Format(MuxingFileFormat._null));

            AssertSuccess(ffmpegArg, useChain);
        }

        [TestMethod]
        public void Timestamp_IsAcceptedByFFmpeg()
        {
            FFmpegArg ffmpegArg = CreateArg(out ImageMap image);
            ffmpegArg.AddOutput(new ImageFileOutput("-", image)
                .Format(MuxingFileFormat._null)
                .Timestamp(new DateTime(2026, 1, 2, 3, 4, 5)));

            AssertSuccess(ffmpegArg, true);
        }

        static FFmpegArg CreateArg(out ImageMap image)
        {
            FFmpegArg ffmpegArg = new FFmpegArg();
            ImageFilterGraphInput input = new ImageFilterGraphInput(x => x.ColorFilter());
            image = ffmpegArg.AddImagesInput(input.Duration(TimeSpan.FromSeconds(1))).First();
            return ffmpegArg;
        }

        static void AssertSuccess(FFmpegArg ffmpegArg, bool useChain)
        {
            FFmpegRenderResult result = HardTimeout.Execute(ffmpegArg.Render(x => x.UseFilterChain(useChain)), false);
            Assert.AreEqual(0, result.ExitCode, string.Join(Environment.NewLine, result.ErrorDatas));
        }
    }
}
