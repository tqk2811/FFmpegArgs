using FFmpegArgs.Filters.Generated;

namespace FFmpegArgs.Test
{
    /// <summary>
    /// Options that ffmpeg 9.0 removed, and generated filters with a dynamic number of inputs.
    /// </summary>
    [TestClass]
    public class FFmpeg9Test
    {
        [TestMethod]
        public void FilterScript_UsesSlashOption()
        {
            FFmpegArg ffmpegArg = new FFmpegArg();
            ImageMap map = ffmpegArg.AddInput(new VideoFileInput("a.mp4")).ImageMaps.First().FpsFilter().Fps(25).MapOut;
            ffmpegArg.AddOutput(new ImageFileOutput("out.mp4", map));

            List<string> args = ffmpegArg.GetFullCommandlineWithFilterScript("filter.txt").ToList();

            Assert.AreEqual("filter.txt", args[args.IndexOf("-/filter_complex") + 1]);
            Assert.IsFalse(args.Contains("-filter_complex_script"));
        }

        [TestMethod]
        public void FpsMode_IsOutputStreamOption()
        {
            ImageFileOutput output = new ImageFileOutput("out.mp4", new ImageMap(new FilterGraph(), "v"));
            output.ImageStreams.First().FpsMode(FpsMode.vfr);

            string args = string.Join(" ", output.GetAllArgs());

            StringAssert.Matches(args, new System.Text.RegularExpressions.Regex(@"-fps_mode(:\S+)? vfr"));
        }

        [TestMethod]
        [DataRow(1, "=inputs=1")]
        [DataRow(2, "[")]// the default is not written, ffmpeg 8.0 has no option inputs
        [DataRow(3, "=inputs=3")]
        public void GeneratedFilter_DynamicInputs_TakesEveryInput(int count, string expected)
        {
            FFmpegArg ffmpegArg = new FFmpegArg();
            AudioMap[] maps = Enumerable.Range(0, count)
                .Select(x => ffmpegArg.AddInput(new AudioFileInput($"{x}.mp3")).First())
                .ToArray();

            AudioMap map = maps[0].AcrossfadeFilterGen(maps.Skip(1).ToArray()).MapOut;
            ffmpegArg.AddOutput(new AudioFileOutput("out.mp3", map));

            string args = string.Join(" ", ffmpegArg.GetFullCommandline(false));
            string inputs = string.Concat(Enumerable.Range(0, count).Select(x => $"[{x}:a:0]"));
            StringAssert.Contains(args, $"{inputs}acrossfade{expected}");
        }
    }
}
