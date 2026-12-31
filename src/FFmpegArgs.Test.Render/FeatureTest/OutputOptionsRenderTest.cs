namespace FFmpegArgs.Test.FeatureTest
{
    /// <summary>
    /// Options of outputs and output streams with the real ffmpeg, the results are read with ffprobe
    /// </summary>
    [TestClass]
    public class OutputOptionsRenderTest
    {
        readonly RenderDirectory _directory = new RenderDirectory(nameof(OutputOptionsRenderTest));

        [TestCleanup]
        public void DeleteDirectory() => _directory.Dispose();

        /// <summary>
        /// 2 seconds, 10 fps, with a video and an audio stream
        /// </summary>
        VideoFileOutput Create(FFmpegArg ffmpegArg, string name, string imageCodec = "mpeg4")
        {
            VideoMap video = ffmpegArg.AddVideoInput(new FilterStringInput("testsrc=s=64x64:r=10:d=2[out0];sine=d=2[out1]"));
            return AddOutput(ffmpegArg, name, video, imageCodec, "aac");
        }

        VideoFileOutput AddOutput(FFmpegArg ffmpegArg, string name, VideoMap video, string imageCodec = "copy", string audioCodec = "copy")
        {
            VideoFileOutput output = new VideoFileOutput(_directory.GetPath(name), video.ImageMaps, video.AudioMaps);
            output.ImageStream.Codec(imageCodec);
            output.AudioStream.Codec(audioCodec);
            ffmpegArg.AddOutput(output);
            return output;
        }

        VideoFileInput Open(string name) => new VideoFileInput(_directory.GetPath(name));

        /// <summary>
        /// a.mkv with metadata and two chapters
        /// </summary>
        void CreateTagged()
        {
            File.WriteAllText(_directory.GetPath("chapters.txt"),
                ";FFMETADATA1\n[CHAPTER]\nTIMEBASE=1/1\nSTART=0\nEND=1\ntitle=one\n[CHAPTER]\nTIMEBASE=1/1\nSTART=1\nEND=2\ntitle=two\n");
            FFmpegArg ffmpegArg = new FFmpegArg(true);
            VideoFileOutput output = Create(ffmpegArg, "a.mkv");
            // the file has no streams: only the metadata and the chapters are read
            ffmpegArg.AddInput(new SubtitleFileInput(_directory.GetPath("chapters.txt")));
            output.Metadata("title", "t = \"xin chào\"").MapChapters(1);
            output.ImageStream.Metadata("language", "eng");
            output.AudioStream.Metadata("language", "vie").Metadata("title", "tiếng Việt");
            RenderDirectory.Run(ffmpegArg).EnsureSuccess();
        }

        [TestMethod]
        public void MetadataAndChapters()
        {
            CreateTagged();
            CollectionAssert.AreEqual(new[] { "\"t = \"\"xin chào\"\"\"" }, _directory.Probe("a.mkv", "format_tags=title"));
            CollectionAssert.AreEqual(new[] { "video,eng", "audio,vie,tiếng Việt" }, _directory.Probe("a.mkv", "stream=codec_type:stream_tags=language,title"));
            CollectionAssert.AreEqual(new[] { "one", "two" }, _directory.Probe("a.mkv", "chapter_tags=title"));
        }

        [TestMethod]
        public void MapMetadataAndChapters_OfTheFile()
        {
            CreateTagged();
            FFmpegArg ffmpegArg = new FFmpegArg(true);
            VideoMap video = ffmpegArg.AddVideoInput(Open("a.mkv"));
            AddOutput(ffmpegArg, "copy.mkv", video);
            AddOutput(ffmpegArg, "none.mkv", video).MapMetadata(-1).MapChapters(-1);
            AddOutput(ffmpegArg, "stream.mkv", video).MapMetadata("0:s:a:0");
            RenderDirectory.Run(ffmpegArg).EnsureSuccess();

            Assert.AreEqual(2, _directory.Probe("copy.mkv", "chapter=start_time").Length);
            CollectionAssert.AreEqual(new[] { "video,eng", "audio,vie" }, _directory.Probe("copy.mkv", "stream=codec_type:stream_tags=language"));
            Assert.AreEqual("", string.Join("|", _directory.Probe("none.mkv", "format_tags=title").Concat(_directory.Probe("none.mkv", "chapter=start_time"))));
            CollectionAssert.AreEqual(new[] { "video", "audio" }, _directory.Probe("none.mkv", "stream=codec_type:stream_tags=language"));
            CollectionAssert.AreEqual(new[] { "tiếng Việt" }, _directory.Probe("stream.mkv", "format_tags=title"));
        }

        [TestMethod]
        public void MapMetadata_OfAStream()
        {
            CreateTagged();
            FFmpegArg ffmpegArg = new FFmpegArg(true);
            VideoFileOutput output = Create(ffmpegArg, "b.mkv");
            VideoMap tagged = ffmpegArg.AddVideoInput(Open("a.mkv"));
            output.AudioStream.MapMetadata(tagged.AudioMaps.First());
            VideoFileOutput none = AddOutput(ffmpegArg, "c.mkv", tagged);
            none.AudioStream.MapMetadata("-1");
            RenderDirectory.Run(ffmpegArg).EnsureSuccess();

            CollectionAssert.AreEqual(new[] { "video", "audio,vie" }, _directory.Probe("b.mkv", "stream=codec_type:stream_tags=language"));
            // the video stream loses its language too, as the doc says
            CollectionAssert.AreEqual(new[] { "video", "audio" }, _directory.Probe("c.mkv", "stream=codec_type:stream_tags=language"));
        }

        [TestMethod]
        public void Disposition_ReplacesTheDefault()
        {
            FFmpegArg ffmpegArg = new FFmpegArg(true);
            VideoFileOutput output = Create(ffmpegArg, "a.mkv");
            VideoFileOutput second = AddOutput(ffmpegArg, "b.mkv", ffmpegArg.AddVideoInput(new FilterStringInput("testsrc=d=1[out0];sine=d=1[out1]")), "mpeg4", "aac");
            second.ImageStream.Disposition(Disposition.none);
            second.AudioStream.Disposition(Disposition.@default | Disposition.forced);
            RenderDirectory.Run(ffmpegArg).EnsureSuccess();

            const string entries = "stream=codec_type:stream_disposition=default,forced";
            CollectionAssert.AreEqual(new[] { "video,0,0", "audio,0,0" }, _directory.Probe("a.mkv", entries));
            CollectionAssert.AreEqual(new[] { "video,0,0", "audio,1,1" }, _directory.Probe("b.mkv", entries));
        }

        [TestMethod]
        public void Disposition_EveryValueIsKnown()
        {
            FFmpegArg ffmpegArg = new FFmpegArg(true);
            Create(ffmpegArg, "a.mkv").AudioStream.Disposition(Enum.GetValues<Disposition>().Aggregate((x, y) => x | y));
            RenderDirectory.Run(ffmpegArg).EnsureSuccess();
        }

        [TestMethod]
        public void Frames_OfTypeAndStream()
        {
            FFmpegArg ffmpegArg = new FFmpegArg(true);
            Create(ffmpegArg, "a.mkv").Frames(StreamType.Video, 3).Frames(StreamType.Audio, 1000).Frames(StreamType.Data, 1).Frames(StreamType.Subtitle, 1);
            RenderDirectory.Run(ffmpegArg).EnsureSuccess();
            ffmpegArg = new FFmpegArg(true);
            Create(ffmpegArg, "b.mkv").ImageStream.Frames(4);
            RenderDirectory.Run(ffmpegArg).EnsureSuccess();

            AssertPackets("a.mkv", 3);
            AssertPackets("b.mkv", 4);

            void AssertPackets(string name, int video)
            {
                int[] counts = _directory.Probe(name, "stream=nb_read_packets", "-count_packets").Select(x => int.Parse(x.Trim(','), System.Globalization.CultureInfo.InvariantCulture)).ToArray();
                Assert.AreEqual(video, counts[0]);
                // the audio of 2 seconds has more than 80: it ends with the video, as the doc says
                Assert.IsTrue(counts[1] is > 5 and < 40, $"{counts[1]}");
            }
        }

        [TestMethod]
        public void Tags_AreWritten()
        {
            FFmpegArg ffmpegArg = new FFmpegArg(true);
            VideoFileOutput output = Create(ffmpegArg, "a.mp4", "libx264").Vtag("avc3");
            VideoFileOutput stream = AddOutput(ffmpegArg, "b.avi", ffmpegArg.AddVideoInput(new FilterStringInput("testsrc=d=1[out0];sine=d=1[out1]")), "mpeg4", "libmp3lame");
            stream.Atag("0x55");
            stream.ImageStream.Tag("DIVX");
            RenderDirectory.Run(ffmpegArg).EnsureSuccess();

            Assert.AreEqual("avc3", _directory.Probe("a.mp4", "stream=codec_tag_string")[0]);
            CollectionAssert.AreEqual(new[] { "DIVX", "U[0][0][0]" }, _directory.Probe("b.avi", "stream=codec_tag_string"));
        }

        string KeyFrames(string name)
            => string.Join(" ", _directory.Probe(name, "frame=pts_time", "-select_streams", "v", "-skip_frame", "nokey").Select(x => x.Split(',')[0].TrimEnd('0')));

        [TestMethod]
        public void ForceKeyFrames_TimesAndExpression()
        {
            FFmpegArg ffmpegArg = new FFmpegArg(true);
            Create(ffmpegArg, "a.mkv", "libx264").ImageStream.ForceKeyFrames(TimeSpan.FromSeconds(0.5), TimeSpan.FromSeconds(1.2));
            RenderDirectory.Run(ffmpegArg).EnsureSuccess();
            ffmpegArg = new FFmpegArg(true);
            Create(ffmpegArg, "b.mkv", "libx264").ImageStream.ForceKeyFramesExpr("gte(t,n_forced*0.7)");
            RenderDirectory.Run(ffmpegArg).EnsureSuccess();

            Assert.AreEqual("0. 0.5 1.2", KeyFrames("a.mkv"));
            Assert.AreEqual("0. 0.7 1.4", KeyFrames("b.mkv"));
        }

        [TestMethod]
        public void Bsf_ChangesThePackets()
        {
            FFmpegArg ffmpegArg = new FFmpegArg(true);
            VideoFileOutput output = Create(ffmpegArg, "a.mkv");
            // a comma inside a value is escaped
            output.ImageStream.Bsf("setts=pts=PTS+if(gte(N\\,0)\\,1000\\,0)", "noise=drop=gte(n\\,5)");
            RenderDirectory.Run(ffmpegArg).EnsureSuccess();

            string[] times = _directory.Probe("a.mkv", "packet=pts_time", "-select_streams", "v").Select(x => x.Trim(',')).ToArray();
            Assert.AreEqual(5, times.Length, string.Join(" ", times));
        }

        [TestMethod]
        public void Qscale_ChangesTheSize()
        {
            FFmpegArg ffmpegArg = new FFmpegArg(true);
            Create(ffmpegArg, "good.mkv").ImageStream.Qscale(1);
            RenderDirectory.Run(ffmpegArg).EnsureSuccess();
            ffmpegArg = new FFmpegArg(true);
            VideoFileOutput output = Create(ffmpegArg, "bad.mkv");
            output.ImageStream.Qscale(31);
            output.AudioStream.Codec("libmp3lame").Qscale(9.5);
            RenderDirectory.Run(ffmpegArg).EnsureSuccess();

            long good = new FileInfo(_directory.GetPath("good.mkv")).Length, bad = new FileInfo(_directory.GetPath("bad.mkv")).Length;
            Assert.IsTrue(good > bad * 1.5, $"{good} {bad}");
        }

        [TestMethod]
        public void Colors_OfTheInputAreWritten()
        {
            FFmpegArg ffmpegArg = new FFmpegArg(true);
            Create(ffmpegArg, "plain.mkv", "libx264").ImageStream.PixFmt(PixFmt.yuv420p);
            RenderDirectory.Run(ffmpegArg).EnsureSuccess();

            const string entries = "stream=color_range,color_space,color_transfer,color_primaries";
            ffmpegArg = new FFmpegArg(true);
            VideoFileInput input = Open("plain.mkv");
            input.ImageStream.ColorPrimaries(ColorPrimaries.bt2020).ColorTrc(ColorTrc.smpte2084).Colorspace(Colorspace.bt2020nc).ColorRange(ColorRange.tv);
            AddOutput(ffmpegArg, "input.mkv", ffmpegArg.AddVideoInput(input), "libx264");
            VideoMap plain = ffmpegArg.AddVideoInput(Open("plain.mkv"));
            AddOutput(ffmpegArg, "copy.mkv", plain).ImageStream
                .ColorPrimaries(ColorPrimaries.bt2020).ColorTrc(ColorTrc.smpte2084).Colorspace(Colorspace.bt2020nc);
            AddOutput(ffmpegArg, "encode.mkv", plain, "libx264").ImageStream
                .ColorPrimaries(ColorPrimaries.bt2020).ColorTrc(ColorTrc.smpte2084).Colorspace(Colorspace.bt2020nc).ColorRange(ColorRange.pc);
            RenderDirectory.Run(ffmpegArg).EnsureSuccess();

            Assert.AreEqual("tv,bt2020nc,smpte2084,bt2020", _directory.Probe("input.mkv", entries)[0]);
            Assert.AreEqual("tv,bt2020nc,smpte2084,bt2020", _directory.Probe("copy.mkv", entries)[0]);
            // an encoder takes the primaries and the transfer from the frames, as the doc says
            Assert.AreEqual("pc,bt2020nc,unknown,unknown", _directory.Probe("encode.mkv", entries)[0]);
        }

        static IEnumerable<object[]> EveryColor
            => new[] { typeof(ColorPrimaries), typeof(ColorTrc), typeof(Colorspace), typeof(ColorRange) }.Select(x => new object[] { x });

        /// <summary>
        /// One command with an input for each value: ffmpeg fails on an unknown name
        /// </summary>
        [DataTestMethod]
        [DynamicData(nameof(EveryColor))]
        public void Colors_EveryValueIsKnown(Type type)
        {
            FFmpegArg ffmpegArg = new FFmpegArg(true);
            List<ImageMap> maps = new List<ImageMap>();
            foreach (object value in Enum.GetValues(type))
            {
                ImageFileInput input = new ImageFileInput(Path.GetFullPath(Path.Combine("Resources", "img0.jpg")));
                _ = value switch
                {
                    ColorPrimaries x => input.ImageStream.ColorPrimaries(x),
                    ColorTrc x => input.ImageStream.ColorTrc(x),
                    Colorspace x => input.ImageStream.Colorspace(x),
                    ColorRange x => input.ImageStream.ColorRange(x),
                    _ => throw new NotSupportedException(),
                };
                maps.AddRange(ffmpegArg.AddImagesInput(input));
            }
            ImageFileOutput output = new ImageFileOutput(_directory.GetPath("a.mkv"), maps);
            output.SetOption("-c", "copy");
            ffmpegArg.AddOutput(output);
            RenderDirectory.Run(ffmpegArg).EnsureSuccess();
        }
    }
}
