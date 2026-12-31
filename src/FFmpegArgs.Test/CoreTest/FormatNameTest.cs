using FFmpegArgs.Cores.Outputs;
using FFmpegArgs.Inputs.Demuxers;
using FFmpegArgs.Outputs.Muxers;

namespace FFmpegArgs.Test.CoreTest
{
    /// <summary>
    /// -f with a name instead of the enums, which do not have the devices of Linux and macOS
    /// </summary>
    [TestClass]
    public class FormatNameTest
    {
        static readonly Uri _url = new Uri("http://a/b");

        static string Args(BaseInputOutput inputOutput) => string.Join(" ", inputOutput.GetAllArgs());

        static VideoMap CreateMaps() => new FFmpegArg().AddInput(new VideoFileInput("in", 1, 1, 1));

        #region F, Format
        [TestMethod]
        public void Input()
        {
            Assert.AreEqual("-f v4l2 -i /dev/video0", Args(new ImageFileInput("/dev/video0").Format("v4l2")));
            Assert.AreEqual("-f alsa -i default", Args(new AudioFileInput("default").F("alsa")));
            Assert.AreEqual("-f avfoundation -i 0:0", Args(new VideoFileInput("0:0").Format(format: "avfoundation")));
            Assert.AreEqual("-f mp3 -i a", Args(new AudioFileInput("a").F(DemuxingFileFormat.mp3)));
            Assert.AreEqual("-f mp3 -i a", Args(new AudioFileInput("a").Format(format: DemuxingFileFormat.mp3)));
            BaseInput input = new VideoFileInput("a");
            Assert.AreEqual("-f x11grab -i a", Args(input.F("x11grab")));
            Assert.AreEqual("-f image2pipe -i a", Args(new ImageFileInput("a").Image2Demux(d => d.Format("image2pipe"))));
        }

        [TestMethod]
        public void Output()
        {
            VideoMap maps = CreateMaps();
            Assert.AreEqual("-f alsa -map 0:a:0 default", Args(new AudioFileOutput("default", maps.AudioMaps).F("alsa")));
            Assert.AreEqual("-f pulse -map 0:a:0 a", Args(new AudioFileOutput("a", maps.AudioMaps).Format(format: "pulse")));
            Assert.AreEqual("-f mp3 -map 0:a:0 a", Args(new AudioFileOutput("a", maps.AudioMaps).F(MuxingFileFormat.mp3).Format(MuxingFileFormat.mp3)));
            BaseOutput output = new ImageFileOutput("a", maps.ImageMaps);
            Assert.AreEqual("-f v4l2 -map 0:v:0 a", Args(output.F("v4l2")));
            Assert.AreEqual("-f ismv -map 0:v:0 a", Args(new ImageFileOutput("a", maps.ImageMaps).MovMux(m => m.Format("ismv"))));
        }

        [TestMethod]
        public void FFplay()
        {
            Assert.AreEqual("-f v4l2", string.Join(" ", new FFplayArg().F("v4l2").GetGlobalArgs()));
            Assert.AreEqual("format", Assert.ThrowsException<ArgumentNullException>(() => new FFplayArg().F(null!)).ParamName);
        }

        [TestMethod]
        public void NullOrEmpty_Throws()
        {
            VideoMap maps = CreateMaps();
            foreach (string format in new string[] { null!, "", " " })
            {
                Assert.ThrowsException<ArgumentNullException>(() => new ImageFileInput("a").F(format));
                Assert.ThrowsException<ArgumentNullException>(() => new ImageFileInput("a").Format(format));
                Assert.ThrowsException<ArgumentNullException>(() => new ImageFileOutput("a", maps.ImageMaps).F(format));
                Assert.ThrowsException<ArgumentNullException>(() => new ImageFileOutput("a", maps.ImageMaps).Format(format));
                Assert.AreEqual("format", Assert.ThrowsException<ArgumentNullException>(() => new ImagePipeInput(Stream.Null, format)).ParamName);
                Assert.AreEqual("format", Assert.ThrowsException<ArgumentNullException>(() => new ImagePipeOutput(Stream.Null, format, maps.ImageMaps)).ParamName);
                Assert.ThrowsException<ArgumentNullException>(() => new ImageUrlOutput(_url, format, maps.ImageMaps));
            }
            Assert.ThrowsException<ArgumentNullException>(() => new VideoUrlInput(_url, ""));
        }
        #endregion

        #region Constructors
        [TestMethod]
        public void PipeInputs()
        {
            foreach (BaseInput input in new BaseInput[]
            {
                new AudioPipeInput(Stream.Null, "mpegts"), new AudioPipeInput(Stream.Null, "mpegts", 2),
                new ImagePipeInput(Stream.Null, "mpegts"), new ImagePipeInput(stream: Stream.Null, format: "mpegts", imageStreamCount: 2),
                new VideoPipeInput(Stream.Null, "mpegts"), new VideoPipeInput(Stream.Null, "mpegts", 1, 0, 1),
                new AudioPipeInput(Stream.Null, DemuxingFileFormat.mpegts), new ImagePipeInput(Stream.Null, DemuxingFileFormat.mpegts, 2),
                new VideoPipeInput(Stream.Null, DemuxingFileFormat.mpegts, 1, 0, 1), new VideoPipeInput(stream: Stream.Null, format: DemuxingFileFormat.mpegts),
            })
            {
                Assert.AreEqual("-f mpegts -i pipe:0", Args(input));
                Assert.AreSame(Stream.Null, input.PipeStream);
            }
            Assert.ThrowsException<ArgumentNullException>(() => new VideoPipeInput(null!, "mpegts"));
            Assert.ThrowsException<ArgumentNullException>(() => new VideoPipeInput(null!, DemuxingFileFormat.mpegts));
        }

        [TestMethod]
        public void UrlInput_FormatIsOptional()
        {
            foreach (VideoUrlInput input in new[]
            {
                new VideoUrlInput(_url), new VideoUrlInput(_url, null), new VideoUrlInput(_url, null, 1, 1, 1),
                new VideoUrlInput(_url, imageStreamCount: 1, audioStreamCount: 0), new VideoUrlInput(url: _url, subtitleCount: 1),
            })
                Assert.AreEqual("-i http://a/b", Args(input));

            foreach (VideoUrlInput input in new[]
            {
                new VideoUrlInput(_url, "hls"), new VideoUrlInput(_url, "hls", 1, 0, 1), new VideoUrlInput(_url, format: "hls"),
                new VideoUrlInput(_url, DemuxingFileFormat.hls), new VideoUrlInput(_url, DemuxingFileFormat.hls, 1, 0, 1),
                new VideoUrlInput(format: DemuxingFileFormat.hls, url: _url),
            })
                Assert.AreEqual("-f hls -i http://a/b", Args(input));

            VideoUrlInput counts = new VideoUrlInput(_url, "hls", 2, 0, 3);
            Assert.AreEqual("2 0 3", $"{counts.ImageStreams.Count()} {counts.AudioStreams.Count()} {counts.SubtitleStreams.Count()}");
            Assert.ThrowsException<ArgumentNullException>(() => new VideoUrlInput(null!));
            Assert.ThrowsException<ArgumentNullException>(() => new VideoUrlInput(null!, DemuxingFileFormat.hls));
        }

        [TestMethod]
        public void Outputs()
        {
            VideoMap maps = CreateMaps();
            ImageMap image = maps.ImageMaps.First();
            AudioMap audio = maps.AudioMaps.First();
            SubtitleMap subtitle = maps.SubtitleMaps.First();
            IEnumerable<ImageMap> images = maps.ImageMaps;
            IEnumerable<AudioMap> audios = maps.AudioMaps;
            IEnumerable<SubtitleMap> subtitles = maps.SubtitleMaps;
            const string Name = "mpegts";
            const MuxingFileFormat Format = MuxingFileFormat.mpegts;

            AssertOutputs("-map 0:a:0",
                new AudioPipeOutput(Stream.Null, Name, audio), new AudioPipeOutput(Stream.Null, Name, [audio]), new AudioPipeOutput(Stream.Null, Name, audios),
                new AudioUrlOutput(_url, Name, audio), new AudioUrlOutput(_url, Name, [audio]), new AudioUrlOutput(_url, Name, audios),
                new AudioPipeOutput(Stream.Null, Format, audio), new AudioPipeOutput(Stream.Null, Format, [audio]), new AudioPipeOutput(Stream.Null, Format, audios),
                new AudioUrlOutput(_url, Format, audio), new AudioUrlOutput(_url, Format, [audio]), new AudioUrlOutput(audioMaps: audios, format: Format, url: _url));
            AssertOutputs("-map 0:v:0",
                new ImagePipeOutput(Stream.Null, Name, image), new ImagePipeOutput(Stream.Null, Name, [image]), new ImagePipeOutput(Stream.Null, Name, images),
                new ImageUrlOutput(_url, Name, image), new ImageUrlOutput(_url, Name, [image]), new ImageUrlOutput(_url, Name, images),
                new ImagePipeOutput(Stream.Null, Format, image), new ImagePipeOutput(Stream.Null, Format, [image]), new ImagePipeOutput(Stream.Null, Format, images),
                new ImageUrlOutput(_url, Format, image), new ImageUrlOutput(_url, Format, [image]), new ImageUrlOutput(_url, Format, images));
            AssertOutputs("-map 0:v:0 -map 0:a:0",
                new VideoPipeOutput(Stream.Null, Name, image, audio), new VideoPipeOutput(Stream.Null, Name, images, audios), new VideoPipeOutput(Stream.Null, Name, [image], [audio]),
                new VideoUrlOutput(_url, Name, image, audio), new VideoUrlOutput(_url, Name, images, audios), new VideoUrlOutput(_url, format: Name, imageMap: image, audioMap: audio),
                new VideoPipeOutput(Stream.Null, Format, image, audio), new VideoPipeOutput(Stream.Null, Format, images, audios), new VideoPipeOutput(Stream.Null, Format, [image], [audio]),
                new VideoUrlOutput(_url, Format, image, audio), new VideoUrlOutput(_url, Format, images, audios), new VideoUrlOutput(_url, format: Format, imageMap: image, audioMap: audio));
            AssertOutputs("-map 0:v:0 -map 0:a:0 -map 0:s:0",
                new VideoPipeOutput(Stream.Null, Name, image, audio, subtitle), new VideoPipeOutput(Stream.Null, Name, image, audio, subtitles), new VideoPipeOutput(Stream.Null, Name, images, audios, subtitles),
                new VideoUrlOutput(_url, Name, image, audio, subtitle), new VideoUrlOutput(_url, Name, image, audio, subtitles), new VideoUrlOutput(_url, Name, images, audios, subtitles),
                new VideoPipeOutput(Stream.Null, Format, image, audio, subtitle), new VideoPipeOutput(Stream.Null, Format, image, audio, subtitles), new VideoPipeOutput(Stream.Null, Format, images, audios, subtitles),
                new VideoUrlOutput(_url, Format, image, audio, subtitle), new VideoUrlOutput(_url, Format, image, audio, subtitles), new VideoUrlOutput(_url, Format, images, audios, subtitles));
            Assert.ThrowsException<ArgumentNullException>(() => new VideoUrlOutput(null!, Name, image, audio));
            Assert.ThrowsException<ArgumentNullException>(() => new VideoPipeOutput(null!, Format, image, audio));

            static void AssertOutputs(string maps, params BaseOutput[] outputs)
            {
                foreach (BaseOutput output in outputs)
                    Assert.AreEqual($"-f mpegts {maps} {(output.PipeStream == null ? "http://a/b" : "pipe:1")}", Args(output));
            }
        }
        #endregion
    }
}
