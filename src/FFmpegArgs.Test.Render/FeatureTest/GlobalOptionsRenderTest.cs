namespace FFmpegArgs.Test.FeatureTest
{
    /// <summary>
    /// Global options with the real ffmpeg
    /// </summary>
    [TestClass]
    public class GlobalOptionsRenderTest
    {
        readonly RenderDirectory _directory = new RenderDirectory(nameof(GlobalOptionsRenderTest));

        [TestCleanup]
        public void DeleteDirectory() => _directory.Dispose();

        FFmpegArg Create(string name)
        {
            FFmpegArg ffmpegArg = new FFmpegArg(true);
            VideoMap video = ffmpegArg.AddVideoInput(new FilterStringInput("testsrc=s=64x64:r=10:d=1"));
            ImageFileOutput output = new ImageFileOutput(_directory.GetPath(name), video.ImageMaps.First());
            output.ImageStream.Codec("mpeg4");
            ffmpegArg.AddOutput(output);
            return ffmpegArg;
        }

        static (FFmpegRenderResult, List<RenderProgress>) RunWithProgress(FFmpegArg ffmpegArg)
        {
            List<RenderProgress> progresses = new List<RenderProgress>();
            FFmpegRender render = ffmpegArg.Render();
            render.OnEncodingProgress += progresses.Add;
            return (render.Execute().EnsureSuccess(), progresses);
        }

        [TestMethod]
        public void Progress_ToAFile_KeepsTheEvent()
        {
            string file = _directory.GetPath("the progress.txt");
            (FFmpegRenderResult result, List<RenderProgress> progresses) = RunWithProgress(Create("a.mkv").Progress(file));

            CollectionAssert.Contains(File.ReadAllLines(file), "progress=end");
            Assert.AreEqual(10, progresses.Last().Frame);
            Assert.IsFalse(result.ErrorDatas.Contains("progress=end"));
        }

        [TestMethod]
        public void Progress_ToStdErr_KeepsTheEvent()
        {
            (FFmpegRenderResult result, List<RenderProgress> progresses) = RunWithProgress(Create("a.mkv").Progress("pipe:2"));

            Assert.AreEqual(10, progresses.Last().Frame);
            Assert.IsTrue(result.ErrorDatas.Contains("progress=end"));
        }

        [TestMethod]
        public void NoStats_KeepsOnlyTheLastEvent()
        {
            // slow enough for several lines
            FFmpegArg CreateSlow() => Create("a.mkv").StatsPeriod(TimeSpan.FromMilliseconds(100)).AndSet(x => x.Inputs.Single().Re());

            Assert.IsTrue(RunWithProgress(CreateSlow()).Item2.Count > 2);
            Assert.AreEqual(10, RunWithProgress(CreateSlow().NoStats()).Item2.Single().Frame);
        }

        [DataTestMethod]
        [DataRow(false, 0.0)]
        [DataRow(true, 5.0)]
        public void Copyts_KeepsTheTimestamps(bool isCopyts, double start)
        {
            FFmpegArg create = Create("a.mkv");
            create.Outputs.Single().SetOption("-output_ts_offset", "5");
            RunWithProgress(create);

            FFmpegArg copy = new FFmpegArg(true);
            if (isCopyts) copy.Copyts();
            ImageFileOutput output = new ImageFileOutput(_directory.GetPath("b.mkv"), copy.AddImagesInput(new ImageFileInput(_directory.GetPath("a.mkv"))).First());
            output.ImageStream.Codec("copy");
            copy.AddOutput(output);
            RunWithProgress(copy);

            string time = _directory.Probe("b.mkv", "packet=pts_time")[0].Trim(',');
            Assert.AreEqual(start, double.Parse(time, System.Globalization.CultureInfo.InvariantCulture), 0.01);
        }

        [TestMethod]
        public void Xerror_FailsOnTheFirstError()
        {
            RunWithProgress(Create("a.avi"));
            byte[] bytes = File.ReadAllBytes(_directory.GetPath("a.avi"));
            for (int i = bytes.Length / 2; i < bytes.Length * 3 / 4; i++) bytes[i] = 0;
            File.WriteAllBytes(_directory.GetPath("a.avi"), bytes);

            FFmpegRenderResult Decode(bool isXerror)
            {
                FFmpegArg ffmpegArg = new FFmpegArg(true);
                if (isXerror) ffmpegArg.Xerror();
                ImageFileInput input = new ImageFileInput(_directory.GetPath("a.avi")).SetOption("-err_detect", "explode");
                ImageFileOutput output = new ImageFileOutput(_directory.GetPath("b.mkv"), ffmpegArg.AddImagesInput(input).First());
                output.ImageStream.Codec("mpeg4");
                ffmpegArg.AddOutput(output);
                return RenderDirectory.Run(ffmpegArg);
            }

            Assert.AreEqual(0, Decode(false).ExitCode);
            Assert.AreNotEqual(0, Decode(true).ExitCode);
        }
    }
}
