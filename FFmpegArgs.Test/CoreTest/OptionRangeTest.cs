namespace FFmpegArgs.Test.CoreTest
{
    /// <summary>
    /// Ranges of "ffmpeg -h full" (9.0)
    /// </summary>
    [TestClass]
    public class OptionRangeTest
    {
        [TestMethod]
        public void VideoCodecOptions_AcceptFFmpegValues()
        {
            var stream = CreateOutput().ImageStream;

            stream.BQfactor(1.25f).BQoffset(1.25f).Qblur(-1f).Qcomp(1.5f).Bf(17);

            CollectionAssert.AreEqual(
                new[] { "-b_qfactor:v:0", "1.25", "-b_qoffset:v:0", "1.25", "-qblur:v:0", "-1", "-qcomp:v:0", "1.5", "-bf:v:0", "17" },
                stream.GetAllArgs().Take(10).ToArray());
            Assert.ThrowsException<InvalidRangeException>(() => stream.Qblur(-1.5f));
            Assert.ThrowsException<InvalidRangeException>(() => stream.Bf(-2));
        }

        [TestMethod]
        public void RateControl_RejectsWhatFFmpegRejects()
        {
            var stream = CreateOutput().ImageStream;

            Assert.ThrowsException<InvalidRangeException>(() => stream.B(-5));
            Assert.ThrowsException<InvalidRangeException>(() => stream.Maxrate(-1));
            Assert.ThrowsException<InvalidRangeException>(() => stream.Maxrate(int.MaxValue + 1L));
            Assert.ThrowsException<InvalidRangeException>(() => stream.Minrate(int.MaxValue + 1L));
            Assert.ThrowsException<InvalidRangeException>(() => stream.Bufsize(int.MaxValue + 1L));
            stream.B(3000000000).Maxrate(int.MaxValue).Minrate(0).Bufsize(int.MaxValue);
        }

        [TestMethod]
        public void AudioCodecOptions_RejectNegative()
        {
            var stream = CreateOutput().AudioStream;

            Assert.ThrowsException<InvalidRangeException>(() => stream.Ar(-1));
            Assert.ThrowsException<InvalidRangeException>(() => stream.FrameSize(-1));
        }

        [TestMethod]
        public void FilterThreads_RejectNegative()
        {
            Assert.ThrowsException<InvalidRangeException>(() => new FFmpegArg().FilterThreads(-1));
            Assert.ThrowsException<InvalidRangeException>(() => new FFmpegArg().FilterComplexThreads(-1));
            new FFmpegArg().FilterThreads(0).FilterComplexThreads(0);
        }

        [TestMethod]
        public void ParameterNames_MatchTheirOption()
        {
            IFFmpegArg ffmpegArg = new FFmpegArg();
            ffmpegArg.AddAudiosInput(audio: new AudioFileInput("a.mp3").StreamLoop(loop_count: 2));
            CreateOutput().ImageStream.Qblur(qblur: 1);
            CreateOutput().AudioStream.Ar(rate: 44100);
        }

        [TestMethod]
        public void AVSampleFormat_HasOnlyUsableFormats()
        {
            string[] names = Enum.GetNames(typeof(AVSampleFormat));

            CollectionAssert.DoesNotContain(names, "AV_SAMPLE_FMT_NONE");
            CollectionAssert.DoesNotContain(names, "AV_SAMPLE_FMT_NB");
            Assert.AreEqual(0, (int)AVSampleFormat.AV_SAMPLE_FMT_U8);
        }

        [TestMethod]
        public void Hwaccel_HasAmf() => CollectionAssert.Contains(Enum.GetNames(typeof(Hwaccel)), "amf");

        static VideoFileOutput CreateOutput()
        {
            FilterGraph filterGraph = new FilterGraph();
            return new VideoFileOutput("a.mp4", new ImageMap(filterGraph, "v"), new AudioMap(filterGraph, "a"));
        }
    }
}
