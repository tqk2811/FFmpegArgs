using FFmpegArgs.Cores.Attributes;

namespace FFmpegArgs.Test.OptionsTest
{
    [TestClass]
    public class OutputOptionsTest
    {
        readonly VideoFileOutput _output = TestOutput.Create();

        string StreamArgs => string.Join(" ", _output.GetAVStreamArgs());

        [TestMethod]
        public void Metadata_IsRepeated()
        {
            _output.Metadata("title", "a = b").Metadata("artist", "");
            _output.AudioStream.Metadata("language", "vie").Metadata("title", "x");
            Assert.AreEqual("-map 0:v:0 -metadata:s:a:0 language=vie -metadata:s:a:0 title=x -map 0:a:0 -map 0:s:0 -metadata title=a = b -metadata artist=", StreamArgs);
        }

        [TestMethod]
        public void Metadata_ChecksTheKey()
        {
            Assert.ThrowsException<ArgumentNullException>(() => _output.Metadata("", "a"));
            Assert.ThrowsException<ArgumentNullException>(() => _output.Metadata("a", null!));
            Assert.ThrowsException<ArgumentException>(() => _output.Metadata("a=b", "c"));
            Assert.ThrowsException<ArgumentException>(() => _output.ImageStream.Metadata("a=b", "c"));
        }

        [TestMethod]
        public void MapMetadata_AndChapters()
        {
            _output.MapMetadata(1).MapChapters(-1);
            Assert.AreEqual("1", _output.Options["-map_metadata"]);
            Assert.AreEqual("-1", _output.Options["-map_chapters"]);
            Assert.AreEqual("0:s:a:0", _output.MapMetadata("0:s:a:0").Options["-map_metadata"]);
            Assert.ThrowsException<InvalidRangeException>(() => _output.MapMetadata(-2));
            Assert.ThrowsException<InvalidRangeException>(() => _output.MapChapters(-2));
        }

        [TestMethod]
        public void MapMetadata_OfAStream()
        {
            FFmpegArg ffmpegArg = new FFmpegArg();
            VideoMap first = ffmpegArg.AddVideoInput(new VideoFileInput("a.mkv"));
            VideoMap second = ffmpegArg.AddVideoInput(new VideoFileInput("b.mkv", 1, 2, subtitleCount: 1));
            VideoFileOutput output = new VideoFileOutput("c.mkv", first.ImageMaps, first.AudioMaps, second.SubtitleMaps.Select(x => x.Optional()));

            output.ImageStream.MapMetadata("-1");
            output.AudioStream.MapMetadata(second.AudioMaps.Last());
            output.SubtitleStream.MapMetadata(second.SubtitleMaps.First());

            string args = string.Join(" ", output.GetAVStreamArgs());
            StringAssert.Contains(args, "-map_metadata:s:v:0 -1 ", StringComparison.Ordinal);
            StringAssert.Contains(args, "-map_metadata:s:a:0 1:s:a:1 ", StringComparison.Ordinal);
            StringAssert.Contains(args, "-map_metadata:s:s:0 1:s:s:0 ", StringComparison.Ordinal);

            // ffmpeg fails when the stream is missing, -map_metadata has no "?"
            Assert.ThrowsException<ArgumentException>(() => output.SubtitleStream.MapMetadata(output.SubtitleMap));
            Assert.ThrowsException<ArgumentNullException>(() => output.ImageStream.MapMetadata((BaseMap)null!));
            Assert.ThrowsException<ArgumentException>(() => output.ImageStream.MapMetadata(first.ImageMaps.First().ScaleFilter().W("1").H("1").MapOut));
            Assert.ThrowsException<InvalidOperationException>(() => _output.ImageStream.MapMetadata(first.ImageMaps.First()));
        }

        [TestMethod]
        public void Disposition_Flags()
        {
            Assert.AreEqual("default+forced", _output.SubtitleStream.Disposition(Disposition.forced | Disposition.@default).Options["-disposition"]);
            Assert.AreEqual("0", _output.SubtitleStream.Disposition(Disposition.none).Options["-disposition"]);
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => _output.SubtitleStream.Disposition((Disposition)(1 << 30)));
        }

        [TestMethod]
        public void Bsf_JoinsTheFilters()
        {
            _output.ImageStream.Bsf("h264_mp4toannexb", "h264_metadata=aud=insert");
            StringAssert.StartsWith(StreamArgs, "-bsf:v:0 h264_mp4toannexb,h264_metadata=aud=insert ", StringComparison.Ordinal);
            Assert.ThrowsException<ArgumentException>(() => _output.ImageStream.Bsf());
            Assert.ThrowsException<ArgumentException>(() => _output.ImageStream.Bsf("null", ""));
            Assert.ThrowsException<ArgumentNullException>(() => _output.ImageStream.Bsf(null!));
        }

        [TestMethod]
        public void ForceKeyFrames_TimesAndExpression()
        {
            _output.ImageStream.ForceKeyFrames(TimeSpan.Zero, TimeSpan.FromMilliseconds(2500), TimeSpan.FromDays(1.5));
            StringAssert.StartsWith(StreamArgs, "-force_key_frames:v:0 0,2.5,129600 ", StringComparison.Ordinal);
            _output.ImageStream.ForceKeyFramesExpr("gte(t,n_forced*2)");
            StringAssert.StartsWith(StreamArgs, "-force_key_frames:v:0 expr:gte(t,n_forced*2) ", StringComparison.Ordinal);
            Assert.ThrowsException<ArgumentException>(() => _output.ImageStream.ForceKeyFrames());
            Assert.ThrowsException<InvalidRangeException>(() => _output.ImageStream.ForceKeyFrames(TimeSpan.FromSeconds(-1)));
            Assert.ThrowsException<ArgumentNullException>(() => _output.ImageStream.ForceKeyFramesExpr(""));
        }

        [TestMethod]
        public void NumbersAreCultureInvariant()
        {
            CultureInfo culture = CultureInfo.CurrentCulture;
            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("vi-VN");
                Assert.AreEqual("2.5", _output.AudioStream.Qscale(2.5).Options["-q"]);
                Assert.AreEqual("0.5", _output.ImageStream.ForceKeyFrames(TimeSpan.FromSeconds(0.5)).Options["-force_key_frames"]);
            }
            finally
            {
                CultureInfo.CurrentCulture = culture;
            }
        }

        [TestMethod]
        public void Qscale_Range()
        {
            _output.ImageStream.Qscale(3);
            StringAssert.StartsWith(StreamArgs, "-q:v:0 3 ", StringComparison.Ordinal);
            Assert.ThrowsException<InvalidRangeException>(() => _output.ImageStream.Qscale(-1));
            Assert.ThrowsException<InvalidRangeException>(() => _output.ImageStream.Qscale(1e9));
            Assert.ThrowsException<InvalidRangeException>(() => _output.ImageStream.Qscale(double.NaN));
        }

        [TestMethod]
        public void Colors_OfOutputAndInput()
        {
            _output.ImageStream.ColorPrimaries(ColorPrimaries.bt2020).ColorTrc(ColorTrc.arib_std_b67).Colorspace(Colorspace.chroma_derived_nc).ColorRange(ColorRange.tv);
            StringAssert.StartsWith(StreamArgs, "-color_primaries:v:0 bt2020 -color_trc:v:0 arib-std-b67 -colorspace:v:0 chroma-derived-nc -color_range:v:0 tv ", StringComparison.Ordinal);

            ImageFileInput input = new ImageFileInput("a.y4m");
            input.ImageStream.ColorPrimaries(ColorPrimaries.bt709);
            Assert.AreEqual("-color_primaries:v:0 bt709", string.Join(" ", input.GetAVStreamArgs()));
        }

        [TestMethod]
        public void EnumValues_HaveAName()
        {
            foreach (Enum value in new[] { typeof(ColorPrimaries), typeof(ColorTrc), typeof(Colorspace), typeof(ColorRange), typeof(StreamType) }
                .SelectMany(x => Enum.GetValues(x).Cast<Enum>()))
                Assert.IsFalse(string.IsNullOrEmpty(value.GetEnumAttribute<NameAttribute>().Name), value.ToString());
        }
    }
}
