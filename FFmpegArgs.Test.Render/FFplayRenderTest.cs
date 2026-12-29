using FFmpegArgs.Filters.Generated;
using System.Threading;
using System.Threading.Tasks;

namespace FFmpegArgs.Test
{
    /// <summary>
    /// Runs the real ffplay with the dummy drivers of SDL (no window, no sound device).
    /// ffplay exits with 0 even if a filter is wrong, so the log is checked too.
    /// </summary>
    [TestClass]
    public class FFplayRenderTest
    {
#if Render
        static readonly string[] LogErrors =
        {
            "error", "invalid", "not found", "no such", "unable", "cannot", "failed", "does not match", "unconnected", "option"
        };

        static string _directory = string.Empty;
        /// <summary>
        /// 1 s, video 320x240 + 160x120, audio 44100 + 22050 Hz
        /// </summary>
        static string _media = string.Empty;

        static readonly TimeSpan TestTimeout = TimeSpan.FromSeconds(30);

        [ClassInitialize]
        public static void CreateMedia(TestContext context)
        {
            _directory = Path.Combine(Path.GetTempPath(), $"ffplay test {Guid.NewGuid():N}");
            Directory.CreateDirectory(_directory);
            _media = Path.Combine(_directory, "two streams.mkv");
            FFmpegRender.FromArgumentsList(new FFmpegRenderConfig(),
                "-v", "error",
                "-f", "lavfi", "-i", "testsrc=s=320x240:d=1", "-f", "lavfi", "-i", "testsrc=s=160x120:d=1",
                "-f", "lavfi", "-i", "sine=d=1:r=44100", "-f", "lavfi", "-i", "sine=d=1:r=22050",
                "-map", "0", "-map", "1", "-map", "2", "-map", "3", "-c:v", "mpeg4", "-c:a", "pcm_s16le",
                _media).Execute().EnsureSuccess();
        }

        [ClassCleanup]
        public static void DeleteMedia()
        {
            if (Directory.Exists(_directory)) Directory.Delete(_directory, true);
        }

        static void Headless(FFplayRenderConfig config) => config
            .WithEnvironmentVariable("SDL_VIDEODRIVER", "dummy")
            .WithEnvironmentVariable("SDL_AUDIODRIVER", "dummy");

        static FFplayArg NewArg() => new FFplayArg().HideBanner().AutoExit();

        static FFplayRenderResult Run(FFplayRender render)
        {
            using CancellationTokenSource timeout = new CancellationTokenSource(TestTimeout);
            return render.Execute(timeout.Token);
        }

        static string GetLog(FFplayRenderResult result) => string.Join("\n", result.LogDatas);

        static void AssertClean(FFplayRenderResult result)
        {
            Assert.AreEqual(0, result.ExitCode, GetLog(result));
            string[] errors = result.LogDatas
                // SDL dummy driver: "Failed to initialize a hardware accelerated renderer"
                .Where(x => !x.Contains("hardware accelerated renderer", StringComparison.Ordinal))
                // verbose log of the demuxer
                .Where(x => !x.Contains("parser not found for codec pcm_s16le", StringComparison.Ordinal))
                .Where(x => LogErrors.Any(y => x.Contains(y, StringComparison.OrdinalIgnoreCase)))
                .ToArray();
            Assert.AreEqual(0, errors.Length, GetLog(result));
        }

        static void AssertLog(FFplayRenderResult result, string text)
            => Assert.IsTrue(result.LogDatas.Any(x => x.Contains(text, StringComparison.Ordinal)), $"'{text}' not found in: {GetLog(result)}");

        [TestMethod]
        public void Execute_Plain()
        {
            FFplayArg ffplayArg = NewArg();
            ffplayArg.AddInput(new VideoFileInput(_media, 2, 2));
            FFplayRenderResult result = Run(ffplayArg.Render(Headless)).EnsureSuccess();
            AssertClean(result);
            AssertLog(result, "two streams.mkv");
        }

        [TestMethod]
        public async Task ExecuteAsync_Plain()
        {
            FFplayArg ffplayArg = NewArg();
            ffplayArg.AddInput(new VideoFileInput(_media, 2, 2));
            using CancellationTokenSource timeout = new CancellationTokenSource(TestTimeout);
            FFplayRenderResult result = await ffplayArg.Render(Headless).ExecuteAsync(timeout.Token).EnsureSuccessAsync();
            AssertClean(result);
            AssertLog(result, "two streams.mkv");
        }

        [DataTestMethod]
        [DataRow(true)]
        [DataRow(false)]
        public void Execute_VideoFilter_UsesSelectedStream(bool useChain)
        {
            FFplayArg ffplayArg = NewArg();
            ImageMap input = ffplayArg.AddInput(new VideoFileInput(_media, 2, 2)).ImageMaps.ElementAt(1);
            var maps = input.SplitFilter(2).MapsOut.ToArray();
            maps[0].HstackFilter(maps[1].FpsFilter().Fps(25).MapOut).MapOut.ShowinfoFilterGen();

            FFplayRenderResult result = Run(ffplayArg.Render(x => { Headless(x); x.UseFilterChain(useChain); }));
            AssertClean(result);
            AssertLog(result, "s:320x120");// 2 * 160x120: second stream
        }

        [TestMethod]
        public void Execute_SourceFilterInsideGraph()
        {
            FFplayArg ffplayArg = NewArg();
            ImageMap input = ffplayArg.AddInput(new VideoFileInput(_media, 2, 2)).ImageMaps.First();
            ImageMap color = ((IImageFilterGraph)ffplayArg.FilterGraph).ColorFilter().Color(Color.Red).Size(new Size(64, 64)).MapOut;
            input.OverlayFilter(color).MapOut.ShowinfoFilterGen();
            FFplayRenderResult result = Run(ffplayArg.Render(Headless));
            AssertClean(result);
            AssertLog(result, "s:320x240");
        }

        [TestMethod]
        public void Execute_AudioFilter_UsesSelectedStream()
        {
            FFplayArg ffplayArg = NewArg().LogLevel(LogLevel.verbose);
            ffplayArg.AddInput(new VideoFileInput(_media, 2, 2)).AudioMaps.ElementAt(1).VolumeFilter("0.5");
            FFplayRenderResult result = Run(ffplayArg.Render(Headless));
            AssertClean(result);
            AssertLog(result, "samplerate:22050");
            AssertLog(result, "volume:0.500000");
        }

        [TestMethod]
        public void Execute_FilterScripts_AreLoadedAndDeleted()
        {
            FFplayArg ffplayArg = NewArg().LogLevel(LogLevel.verbose);
            VideoMap video = ffplayArg.AddInput(new VideoFileInput(_media, 2, 2));
            var maps = video.ImageMaps.First().SplitFilter(2).MapsOut.ToArray();
            maps[0].HstackFilter(maps[1]).MapOut.ShowinfoFilterGen();
            video.AudioMaps.First().VolumeFilter("0.25");

            FFplayRender render = ffplayArg.Render(x => { Headless(x); x.ForceUseScript(); });
            List<string> args = render.ArgumentsList.ToList();
            string videoScript = args[args.IndexOf("-/vf") + 1];
            string audioScript = args[args.IndexOf("-/af") + 1];

            // twice: the files are written again
            for (int i = 0; i < 2; i++)
            {
                FFplayRenderResult result = Run(render);
                AssertClean(result);
                AssertLog(result, "s:640x240");
                AssertLog(result, "volume:0.250000");
                Assert.IsFalse(File.Exists(videoScript));
                Assert.IsFalse(File.Exists(audioScript));
            }
        }

        [TestMethod]
        public void Execute_MixedGraph_AsLavfiInput()
        {
            FFplayArg ffplayArg = NewArg();
            ffplayArg.AddInput(new VideoFileInput("testsrc=d=0.5[out0];sine=d=0.5[out1]").Format(DemuxingFileFormat.lavfi));
            FFplayRenderResult result = Run(ffplayArg.Render(Headless));
            AssertClean(result);
            AssertLog(result, "Audio:");
            AssertLog(result, "Video:");
        }

        [TestMethod]
        public void Execute_TimeOptions_AreAccepted()
        {
            FFplayArg ffplayArg = NewArg().Ss(TimeSpan.FromSeconds(0.5)).T(new TimeSpan(1, 2, 3, 4, 5)).SeekInterval(TimeSpan.FromSeconds(1.5));
            ffplayArg.AddInput(new VideoFileInput(_media));
            AssertClean(Run(ffplayArg.Render(Headless)));
        }

        [TestMethod]
        public void Execute_WrongFilter_IsVisibleInLog()
        {
            // proves that AssertClean can fail
            FFplayArg ffplayArg = NewArg().Vf("not_a_filter");
            ffplayArg.AddInput(new VideoFileInput(_media));
            FFplayRenderResult result = Run(ffplayArg.Render(Headless));
            Assert.ThrowsException<AssertFailedException>(() => AssertClean(result));
            AssertLog(result, "not_a_filter");
        }

        [TestMethod]
        public void Execute_WrongOption_EnsureSuccessThrows()
        {
            FFplayRenderResult result = Run(FFplayRender.FromArgumentsList(Headless, "-hide_banner", "-not_an_option", "1", _media));
            FFplayRenderException ex = Assert.ThrowsException<FFplayRenderException>(() => result.EnsureSuccess());
            Assert.AreEqual(result.ExitCode, ex.ExitCode);
            Assert.IsTrue(ex.LogDatas.Count > 0);
        }

        [DataTestMethod]
        [DataRow(true)]
        [DataRow(false)]
        public async Task StdInPipe_IsPlayed(bool isAsync)
        {
            using FileStream stream = File.OpenRead(_media);
            FFplayArg ffplayArg = NewArg();
            ffplayArg.AddInput(new VideoPipeInput(stream, DemuxingFileFormat.matroska, 2, 2)).ImageMaps.First().ShowinfoFilterGen();
            using CancellationTokenSource timeout = new CancellationTokenSource(TestTimeout);
            FFplayRender render = ffplayArg.Render(Headless);
            FFplayRenderResult result = isAsync ? await render.ExecuteAsync(timeout.Token) : render.Execute(timeout.Token);
            AssertClean(result);
            AssertLog(result, "s:320x240");
            Assert.IsTrue(stream.CanRead, "the stream belongs to the caller");
        }

        /// <summary>
        /// Same as closing the window: the player exits without reading stdin to the end, while the copy is blocked
        /// in a write (endless source) or in a read which ignores cancellation (source without data)
        /// </summary>
        [DataTestMethod]
        [DataRow(true, true)]
        [DataRow(true, false)]
        [DataRow(false, true)]
        [DataRow(false, false)]
        public async Task StdInPipe_PlayerExitsFirst_DoesNotHangOrThrow(bool isAsync, bool sourceHasData)
        {
            using EndlessPcmStream stream = new EndlessPcmStream(sourceHasData ? long.MaxValue : 0);
            FFplayRender render = FFplayRender
                .FromArgumentsList(Headless, "-hide_banner", "-nostats", "-autoexit", "-f", "lavfi", "-i", "sine=d=0.3")
                .WithStdInStream(stream);
            using CancellationTokenSource timeout = new CancellationTokenSource(TestTimeout);
            FFplayRenderResult result = isAsync ? await render.ExecuteAsync(timeout.Token) : render.Execute(timeout.Token);
            AssertClean(result);
        }

        [DataTestMethod]
        [DataRow(true)]
        [DataRow(false)]
        public async Task StdInPipe_SourceFails_ErrorIsRethrown(bool isAsync)
        {
            using EndlessPcmStream stream = new EndlessPcmStream(200000, new InvalidDataException("broken source"));
            FFplayRender render = FFplayRender
                .FromArgumentsList(Headless, "-f", "s16le", "-i", "pipe:0")
                .WithStdInStream(stream);
            InvalidDataException ex = await Assert.ThrowsExceptionAsync<InvalidDataException>(async () =>
            {
                if (isAsync) await render.ExecuteAsync();
                else render.Execute();
            });
            Assert.AreEqual("broken source", ex.Message);
        }

        [DataTestMethod]
        [DataRow(true, true)]
        [DataRow(true, false)]
        [DataRow(false, true)]
        [DataRow(false, false)]
        public async Task Cancel_KillsPlayerAndThrows(bool isAsync, bool usePipe)
        {
            using EndlessPcmStream stream = new EndlessPcmStream(long.MaxValue);
            FFplayRender render = usePipe
                ? FFplayRender.FromArgumentsList(Headless, "-f", "s16le", "-i", "pipe:0").WithStdInStream(stream)
                : FFplayRender.FromArgumentsList(Headless, "-f", "lavfi", "-i", "sine");
            using CancellationTokenSource cancel = new CancellationTokenSource(TimeSpan.FromMilliseconds(600));

            Stopwatch stopwatch = Stopwatch.StartNew();
            try
            {
                if (isAsync) await render.ExecuteAsync(cancel.Token);
                else render.Execute(cancel.Token);
                Assert.Fail("should throw");
            }
            catch (OperationCanceledException ex)
            {
                Assert.AreEqual(cancel.Token, ex.CancellationToken);
            }
            // sine never ends: returning at all proves that ffplay is gone (stderr was read to the end)
            Assert.IsTrue(stopwatch.Elapsed < TimeSpan.FromSeconds(10), $"took {stopwatch.Elapsed}");
        }

        [TestMethod]
        public void Cancel_DeletesFilterScript()
        {
            FFplayArg ffplayArg = NewArg().Loop(0);
            ffplayArg.AddInput(new VideoFileInput(_media)).ImageMaps.First().FpsFilter();
            FFplayRender render = ffplayArg.Render(x => { Headless(x); x.ForceUseScript(); });
            using CancellationTokenSource cancel = new CancellationTokenSource(TimeSpan.FromMilliseconds(600));
            Assert.ThrowsException<OperationCanceledException>(() => render.Execute(cancel.Token));
            List<string> args = render.ArgumentsList.ToList();
            Assert.IsFalse(File.Exists(args[args.IndexOf("-/vf") + 1]));
        }

        /// <summary>
        /// Silence, then (after <see cref="_length"/> bytes) an error or a read which ignores cancellation and never returns
        /// </summary>
        sealed class EndlessPcmStream : Stream
        {
            readonly long _length;
            readonly Exception? _error;
            readonly ManualResetEventSlim _disposed = new ManualResetEventSlim();
            long _position;

            public EndlessPcmStream(long length, Exception? error = null)
            {
                _length = length;
                _error = error;
            }

            public override int Read(byte[] buffer, int offset, int count)
            {
                if (_position >= _length)
                {
                    if (_error != null) throw _error;
                    _disposed.Wait();
                    return 0;
                }
                Array.Clear(buffer, offset, count);
                _position += count;
                return count;
            }

            protected override void Dispose(bool disposing)
            {
                _disposed.Set();
                base.Dispose(disposing);
            }

            public override bool CanRead => true;
            public override bool CanSeek => false;
            public override bool CanWrite => false;
            public override long Length => throw new NotSupportedException();
            public override long Position { get => throw new NotSupportedException(); set => throw new NotSupportedException(); }
            public override void Flush() { }
            public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
            public override void SetLength(long value) => throw new NotSupportedException();
            public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();
        }
#endif
    }
}
