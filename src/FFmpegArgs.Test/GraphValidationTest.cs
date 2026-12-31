namespace FFmpegArgs.Test
{
    /// <summary>
    /// Tests for the opt-in, read-only graph validator
    /// (<see cref="GraphValidationExtension.Validate(IFFmpegArg)"/>).
    /// No ffmpeg execution; pure arg-build / read-only inspection.
    /// </summary>
    [TestClass]
    public class GraphValidationTest
    {
        // ---- valid graph -> 0 issues ----

        [TestMethod]
        public void ValidGraph_HasNoIssues()
        {
            FFmpegArg ffmpegArg = new FFmpegArg();
            VideoFileInput input = new VideoFileInput("in.mp4");
            VideoMap videoMap = ffmpegArg.AddVideoInput(input);

            ImageMap scaled = videoMap.ImageMaps.First().ScaleFilter().MapOut;

            VideoFileOutput output = new VideoFileOutput("out.mp4", scaled, videoMap.AudioMaps.First());
            ffmpegArg.AddOutput(output);

            IReadOnlyList<GraphValidationIssue> issues = ffmpegArg.Validate();

            Assert.AreEqual(0, issues.Count, string.Join("; ", issues.Select(x => x.ToString())));
        }

        // ---- input map reused without split: valid for ffmpeg ----

        [TestMethod]
        public void InputMapReusedWithoutSplit_IsValid()
        {
            FFmpegArg ffmpegArg = new FFmpegArg();
            VideoFileInput input = new VideoFileInput("in.mp4");
            VideoMap videoMap = ffmpegArg.AddVideoInput(input);

            ImageMap inputImage = videoMap.ImageMaps.First();

            // ffmpeg accepts [0:v:0] in several filters, only filter outputs need a split.
            ImageMap a = inputImage.ScaleFilter().MapOut;
            ImageMap b = inputImage.ScaleFilter().MapOut;

            VideoFileOutput output = new VideoFileOutput("out.mp4", new[] { a, b }, videoMap.AudioMaps.ToArray());
            ffmpegArg.AddOutput(output);

            IReadOnlyList<GraphValidationIssue> issues = ffmpegArg.Validate();

            Assert.AreEqual("", string.Join("; ", issues));
        }

        [TestMethod]
        public void InputMapUsedOnceViaSplit_IsValid()
        {
            FFmpegArg ffmpegArg = new FFmpegArg();
            VideoFileInput input = new VideoFileInput("in.mp4");
            VideoMap videoMap = ffmpegArg.AddVideoInput(input);

            // Correct pattern: consume the input ONCE, fork with split.
            var split = videoMap.ImageMaps.First().SplitFilter(2);
            ImageMap a = split.MapsOut.First().ScaleFilter().MapOut;
            ImageMap b = split.MapsOut.Last().ScaleFilter().MapOut;

            VideoFileOutput output = new VideoFileOutput("out.mp4", new[] { a, b }, videoMap.AudioMaps.ToArray());
            ffmpegArg.AddOutput(output);

            IReadOnlyList<GraphValidationIssue> issues = ffmpegArg.Validate();

            Assert.AreEqual("", string.Join("; ", issues));
        }

        // ---- dangling filter output ----

        [TestMethod]
        public void DanglingFilterOutput_IsReportedAsError()
        {
            FFmpegArg ffmpegArg = new FFmpegArg();
            VideoFileInput input = new VideoFileInput("in.mp4");
            VideoMap videoMap = ffmpegArg.AddVideoInput(input);

            // Scale output is never mapped/consumed -> dangling.
            _ = videoMap.ImageMaps.First().ScaleFilter();

            // Provide an output (from the audio map) so the only relevant issue is the dangling video output.
            AudioFileOutput output = new AudioFileOutput("out.mp3", videoMap.AudioMaps.First());
            ffmpegArg.AddOutput(output);

            IReadOnlyList<GraphValidationIssue> issues = ffmpegArg.Validate();

            GraphValidationIssue? dangling = issues.FirstOrDefault(x => x.Code == "DanglingFilterOutput");
            Assert.IsNotNull(dangling, "Expected DanglingFilterOutput issue.");
            Assert.AreEqual(GraphValidationSeverity.Error, dangling!.Severity);
        }

        [TestMethod]
        public void DanglingFilterOutput_WithAutoSink_IsInfoOnly()
        {
            FFmpegArg ffmpegArg = new FFmpegArg();
            ffmpegArg.FilterGraph.AutoSinkUnusedMapOut = true;

            VideoFileInput input = new VideoFileInput("in.mp4");
            VideoMap videoMap = ffmpegArg.AddVideoInput(input);

            _ = videoMap.ImageMaps.First().ScaleFilter();// dangling but auto-sinked

            AudioFileOutput output = new AudioFileOutput("out.mp3", videoMap.AudioMaps.First());
            ffmpegArg.AddOutput(output);

            IReadOnlyList<GraphValidationIssue> issues = ffmpegArg.Validate();

            Assert.IsFalse(issues.Any(x => x.Code == "DanglingFilterOutput"),
                "Auto-sink on: should not be a hard error.");
            Assert.IsTrue(issues.Any(x => x.Code == "DanglingFilterOutputAutoSinked"
                                          && x.Severity == GraphValidationSeverity.Info));
        }

        // ---- map of an input which was not added ----

        [TestMethod]
        public void MapOfAnInputWhichWasNotAdded_IsReportedAsError()
        {
            FFmpegArg ffmpegArg = new FFmpegArg();
            VideoMap videoMap = ffmpegArg.AddVideoInput(new VideoFileInput("in.mp4"));
            ImageMap image = new ImageMap(ffmpegArg, ffmpegArg.FilterGraph, new ImageFileInput("a.png").ImageStreams.First());
            SubtitleMap subtitle = new SubtitleMap(ffmpegArg, ffmpegArg.FilterGraph, new SubtitleFileInput("a.srt").SubtitleStream);
            ImageMap overlay = videoMap.ImageMaps.First().OverlayFilterOn(image).MapOut;
            ffmpegArg.AddOutput(new VideoFileOutput("out.mkv", overlay, videoMap.AudioMaps.First(), subtitle));
            ffmpegArg.AddOutput(new SubtitleFileOutput("out.srt", subtitle));

            GraphValidationIssue[] issues = ffmpegArg.Validate().ToArray();

            Assert.AreEqual("InputNotAdded, InputNotAdded", string.Join(", ", issues.Select(x => x.Code)));
            Assert.IsTrue(issues.All(x => x.Severity == GraphValidationSeverity.Error));
            CollectionAssert.AreEquivalent(new[] { "-1:v:0", "-1:s:0" }, issues.Select(x => x.Context).ToArray());
        }

        // ---- empty input / output ----

        [TestMethod]
        public void NoInput_And_NoOutput_AreReported()
        {
            FFmpegArg ffmpegArg = new FFmpegArg();

            IReadOnlyList<GraphValidationIssue> issues = ffmpegArg.Validate();

            Assert.IsTrue(issues.Any(x => x.Code == "NoInput" && x.Severity == GraphValidationSeverity.Error));
            Assert.IsTrue(issues.Any(x => x.Code == "NoOutput" && x.Severity == GraphValidationSeverity.Error));
        }

        [TestMethod]
        public void Validate_IsReadOnly_DoesNotChangeBuildOutput()
        {
            FFmpegArg ffmpegArg = new FFmpegArg();
            VideoFileInput input = new VideoFileInput("in.mp4");
            VideoMap videoMap = ffmpegArg.AddVideoInput(input);
            ImageMap scaled = videoMap.ImageMaps.First().ScaleFilter().MapOut;
            VideoFileOutput output = new VideoFileOutput("out.mp4", scaled, videoMap.AudioMaps.First());
            ffmpegArg.AddOutput(output);

            string before = string.Join(" ", ffmpegArg.GetFullCommandline());
            int filterCountBefore = ffmpegArg.FilterGraph.Filters.Count();

            _ = ffmpegArg.Validate();

            string after = string.Join(" ", ffmpegArg.GetFullCommandline());
            int filterCountAfter = ffmpegArg.FilterGraph.Filters.Count();

            Assert.AreEqual(before, after, "Validate must not change the rendered command.");
            Assert.AreEqual(filterCountBefore, filterCountAfter, "Validate must not add filters.");
        }

        [TestMethod]
        public void Validate_NullArg_Throws()
        {
            FFmpegArg? ffmpegArg = null;
            Assert.ThrowsException<ArgumentNullException>(() => ffmpegArg!.Validate());
        }
    }
}
