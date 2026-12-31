using FFmpegArgs.Cores.Outputs;
using FFmpegArgs.Cores.Streams;

namespace FFmpegArgs.Test.OptionsTest
{
    [TestClass]
    public class FramesAndTagTest
    {
        readonly VideoFileOutput _output = TestOutput.Create();

        [DataTestMethod]
        [DataRow(StreamType.Video, "-frames:v")]
        [DataRow(StreamType.Audio, "-frames:a")]
        [DataRow(StreamType.Subtitle, "-frames:s")]
        [DataRow(StreamType.Data, "-frames:d")]
        public void Frames_OfAllStreamsOfAType(StreamType type, string key)
        {
            _output.Frames(type, 5000000000);
            Assert.AreEqual("5000000000", _output.Options[key]);
            CollectionAssert.Contains(_output.GetAllArgs().ToList(), key);
        }

        [TestMethod]
        public void Frames_OfOneStream()
        {
            _output.ImageStream.Frames(1);
            _output.AudioStream.Frames(20);
            Assert.AreEqual("-frames:v:0 1 -map 0:v:0 -frames:a:0 20 -map 0:a:0 -map 0:s:0", string.Join(" ", _output.GetAVStreamArgs()));
        }

        [TestMethod]
        public void Frames_Range()
        {
            Assert.ThrowsException<InvalidRangeException>(() => _output.Frames(StreamType.Video, -1));
            Assert.ThrowsException<InvalidRangeException>(() => _output.ImageStream.Frames(-1));
            Assert.ThrowsException<InvalidRangeException>(() => _output.ImageStream.Frames(long.MaxValue));
            Assert.AreEqual("0", _output.ImageStream.Frames(0).Options["-frames"]);
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => _output.Frames((StreamType)99, 1));
        }

        [TestMethod]
        public void Tag_OfOutputAndStream()
        {
            _output.Vtag("hvc1").Atag("mp4a").Stag("text");
            Assert.AreEqual("-vtag hvc1 -atag mp4a -stag text", string.Join(" ", _output.GetOptionArgs()));
            _output.SubtitleStream.Tag("tx3g");
            StringAssert.Contains(string.Join(" ", _output.GetAVStreamArgs()), "-tag:s:0 tx3g", StringComparison.Ordinal);
        }

        [TestMethod]
        public void Tags_OnlyForTheirStreamType()
        {
            AssertConstraint(typeof(AudioAVStreamOptionsExtension), "Atag", typeof(IAudio));
            AssertConstraint(typeof(OutputOptionsExtension), "Vtag", typeof(IImage));
            AssertConstraint(typeof(OutputOptionsExtension), "Stag", typeof(ISubtitle));
        }

        static void AssertConstraint(Type type, string method, Type constraint)
            => CollectionAssert.AreEquivalent(new[] { typeof(BaseOutput), constraint },
                type.GetMethod(method)!.GetGenericArguments()[0].GetGenericParameterConstraints());

        [DataTestMethod]
        [DataRow(typeof(AudioAVStreamOptionsExtension), "Aframes", StreamType.Audio)]
        [DataRow(typeof(VideoAVStreamOptionsExtension), "Vframes", StreamType.Video)]
        [DataRow(typeof(InputOutputOptionsExtension), "Dframes", StreamType.Data)]
        public void OldFrames_NameTheNewMethod(Type type, string method, StreamType streamType)
        {
            ObsoleteAttribute obsolete = (ObsoleteAttribute)type.GetMethod(method)!.GetCustomAttributes(typeof(ObsoleteAttribute), false).Single();
            StringAssert.Contains(obsolete.Message, $"Frames(StreamType.{streamType}, count)", StringComparison.Ordinal);
        }
    }

    internal static class TestOutput
    {
        /// <summary>
        /// Output with the first video, audio and subtitle stream of the input 0
        /// </summary>
        internal static VideoFileOutput Create()
        {
            VideoMap video = new FFmpegArg().AddVideoInput(new VideoFileInput("a.mkv", subtitleCount: 1));
            return new VideoFileOutput("b.mkv", video.ImageMaps, video.AudioMaps, video.SubtitleMaps);
        }
    }
}
