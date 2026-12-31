namespace FFmpegArgs.Test.FeatureTest
{
    /// <summary>
    /// Options of inputs with the real ffmpeg. The network options only talk to a listener on 127.0.0.1.
    /// </summary>
    [TestClass]
    public class InputOptionsRenderTest
    {
        readonly RenderDirectory _directory = new RenderDirectory(nameof(InputOptionsRenderTest));

        [TestInitialize]
        public void CreateVideo()
        {
            FFmpegArg ffmpegArg = new FFmpegArg(true);
            VideoMap video = ffmpegArg.AddVideoInput(new FilterStringInput("testsrc=s=64x64:r=10:d=1"));
            ImageFileOutput output = new ImageFileOutput(_directory.GetPath("a.mkv"), video.ImageMaps.First());
            output.ImageStream.Codec("mpeg4");
            ffmpegArg.AddOutput(output);
            RenderDirectory.Run(ffmpegArg).EnsureSuccess();
        }

        [TestCleanup]
        public void DeleteDirectory() => _directory.Dispose();

        LocalServer CreateServer(int errors = 0) => new LocalServer(File.ReadAllBytes(_directory.GetPath("a.mkv")), errors);

        FFmpegRenderResult Copy(BaseInput input)
        {
            FFmpegArg ffmpegArg = new FFmpegArg(true);
            ImageMap image = input switch
            {
                VideoInput video => ffmpegArg.AddVideoInput(video).ImageMaps.First(),
                ImageInput x => ffmpegArg.AddImagesInput(x).First(),
                _ => throw new NotSupportedException(),
            };
            ImageFileOutput output = new ImageFileOutput(_directory.GetPath("b.mkv"), image);
            output.ImageStream.Codec("copy");
            ffmpegArg.AddOutput(output);
            return RenderDirectory.Run(ffmpegArg);
        }

        static VideoUrlInput OpenUrl(LocalServer server) => new VideoUrlInput(server.GetUrl("http"), DemuxingFileFormat.matroska);

        [TestMethod]
        public void Probing_IsAccepted()
            => Copy(new ImageFileInput(_directory.GetPath("a.mkv"))
                .ThreadQueueSize(1).Probesize(32).AnalyzeDuration(TimeSpan.FromSeconds(1))
                .Fflags(Enum.GetValues<Fflags>().Aggregate((x, y) => x | y))).EnsureSuccess();

        [TestMethod]
        public void HeadersAndUserAgent_AreSent()
        {
            using LocalServer server = CreateServer();
            Copy(OpenUrl(server).UserAgent("my app/1").Headers("X-A: 1", "X-B: b \"c\"")).EnsureSuccess();

            string[] request = server.Requests.First().Split("\r\n");
            CollectionAssert.Contains(request, "User-Agent: my app/1");
            CollectionAssert.Contains(request, "X-A: 1");
            CollectionAssert.Contains(request, "X-B: b \"c\"");
        }

        [TestMethod]
        public void Reconnect_AfterHttpError()
        {
            using (LocalServer server = CreateServer(1))
            {
                Assert.AreNotEqual(0, Copy(OpenUrl(server)).ExitCode);
                Assert.AreEqual(1, server.Requests.Count);
            }
            using (LocalServer server = CreateServer(1))
            {
                Copy(OpenUrl(server).Reconnect().ReconnectStreamed().ReconnectAtEof(false).ReconnectOnNetworkError().ReconnectOnHttpError("5xx", "429")
                    .ReconnectDelayMax(10).ReconnectMaxRetries(3).ReconnectDelayTotalMax(20)).EnsureSuccess();
                Assert.IsTrue(server.Requests.Count >= 2, $"{server.Requests.Count}");
            }
        }

        /// <summary>
        /// ffmpeg reads the option before it connects. http and https open more connections than the server answers.
        /// </summary>
        [DataTestMethod]
        [DataRow(RtspTransport.udp)]
        [DataRow(RtspTransport.tcp)]
        [DataRow(RtspTransport.udp_multicast)]
        [DataRow(RtspTransport.udp | RtspTransport.tcp)]
        public void RtspTransport_IsKnown(RtspTransport transport)
        {
            using LocalServer server = CreateServer();
            FFmpegRenderResult result = Copy(new VideoUrlInput(server.GetUrl("rtsp"), DemuxingFileFormat.rtsp).RtspTransport(transport).UserAgent("my app/1"));

            Assert.AreNotEqual(0, result.ExitCode);
            Assert.IsTrue(server.Requests.TryPeek(out string? request), string.Join("\n", result.ErrorDatas));
            StringAssert.StartsWith(request, "OPTIONS rtsp://", StringComparison.Ordinal);
            StringAssert.Contains(request, "User-Agent: my app/1", StringComparison.Ordinal);
        }
    }
}
