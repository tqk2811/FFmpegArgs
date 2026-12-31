using FFmpegArgs.Inputs.Demuxers;
using FFmpegArgs.Outputs.Muxers;

namespace FFmpegArgs.Test
{
    [TestClass]
    public class MuxerDemuxerOptionsTest
    {
        [TestMethod]
        public void Image2Demux_Emits_Format_And_Options()
        {
            FFmpegArg ffmpegArg = new FFmpegArg();
            ImageFileInput input = new ImageFileInput("img-%03d.png");
            input.Re()
                 .Image2Demux(d => d.StartNumber(5).PatternType(Image2PatternType.glob));
            ffmpegArg.AddInput(input);

            string args = string.Join(" ", ffmpegArg.GetInputsArgs());

            Assert.IsTrue(args.Contains("-re"), args);
            Assert.IsTrue(args.Contains("-f image2"), args);
            Assert.IsTrue(args.Contains("-start_number 5"), args);
            Assert.IsTrue(args.Contains("-pattern_type glob"), args);
        }

        [TestMethod]
        public void Image2Demux_LoopAndFramerate()
        {
            Assert.AreEqual("-f image2 -loop 1 -framerate 30000/1001 -i a.png", GetImage2Args(d => d.Loop(true).Framerate(new Rational(30000, 1001))));
            Assert.AreEqual("-f image2 -loop 0 -framerate 25/1 -i a.png", GetImage2Args(d => d.Loop(false).Framerate(25)));
            Assert.AreEqual("-f image2 -framerate 0.5/1 -i a.png", GetImage2Args(d => d.Framerate(0.5)));

            static string GetImage2Args(Action<Image2Demuxer> action)
                => string.Join(" ", new ImageFileInput("a.png").Image2Demux(action).GetAllArgs());
        }

        [TestMethod]
        public void RawvideoDemux_Framerate()
        {
            Assert.AreEqual("-f rawvideo -framerate 30000/1001 -i a.yuv", GetRawvideoArgs(d => d.Framerate(new Rational(30000, 1001))));
            Assert.AreEqual("-f rawvideo -framerate 25/1 -i a.yuv", GetRawvideoArgs(d => d.Framerate(frameRate: 25)));

            static string GetRawvideoArgs(Action<RawvideoDemuxer> action)
                => string.Join(" ", new ImageFileInput("a.yuv").RawvideoDemux(action).GetAllArgs());
        }

        /// <summary>
        /// Values which ffmpeg refuses: Unable to parse "framerate" option value "0/1" as video rate
        /// </summary>
        [TestMethod]
        public void Framerate_Invalid_Throws()
        {
            Image2Demuxer image2 = new ImageFileInput("a.png").Image2Demux();
            RawvideoDemuxer rawvideo = new ImageFileInput("a.yuv").RawvideoDemux();
            foreach (Rational rational in new Rational[] { 0, -1, new Rational(1, 0) })
            {
                Assert.ThrowsException<InvalidRangeException>(() => image2.Framerate(rational));
                Assert.ThrowsException<InvalidRangeException>(() => rawvideo.Framerate(rational));
            }
            Assert.ThrowsException<ArgumentNullException>(() => image2.Framerate(null!));
            Assert.ThrowsException<ArgumentNullException>(() => rawvideo.Framerate(null!));
        }

        [TestMethod]
        public void MovMux_Emits_Format_Mov_And_MovFlags()
        {
            ImageFileOutput output = new ImageFileOutput("out.mov", new ImageMap(new FilterGraph(), "v"));
            output.MovMux(m => m.MovFlags(MovFlag.faststart, MovFlag.empty_moov));

            string args = string.Join(" ", output.GetAllArgs());

            Assert.IsTrue(args.Contains("-f mov"), args);
            Assert.IsTrue(args.Contains("-movflags +faststart+empty_moov"), args);
        }

        [TestMethod]
        public void Mp4Mux_Emits_Format_Mp4_And_MovFlags()
        {
            ImageFileOutput output = new ImageFileOutput("out.mp4", new ImageMap(new FilterGraph(), "v"));
            output.Mp4Mux(m => m.MovFlags(MovFlag.faststart));

            string args = string.Join(" ", output.GetAllArgs());

            Assert.IsTrue(args.Contains("-f mp4"), args);
            Assert.IsTrue(args.Contains("-movflags +faststart"), args);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void MovFlags_Empty_Throws()
        {
            ImageFileOutput output = new ImageFileOutput("out.mov", new ImageMap(new FilterGraph(), "v"));
            output.MovMux(m => m.MovFlags());
        }
    }
}
