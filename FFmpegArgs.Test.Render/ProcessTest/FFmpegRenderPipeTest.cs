using System.Threading;

namespace FFmpegArgs.Test.ProcessTest
{
    [TestClass]
    public class FFmpegRenderPipeTest
    {
        const int FrameSize = 64 * 64;
        const int LargeSize = 2048 * FrameSize;//8 MiB, far above any pipe buffer

        static readonly string[] _rawInput =
            { "-hide_banner", "-y", "-f", "rawvideo", "-pix_fmt", "gray", "-video_size", "64x64", "-i", "pipe:0" };

        string? _outputFile;

        [TestCleanup]
        public void DeleteOutputFile()
        {
            if (_outputFile is null) return;
            try { File.Delete(_outputFile); }
            catch (IOException) { }//still open in the ffmpeg process that a failed test left behind
        }

        [DataTestMethod]
        [DataRow(false, DisplayName = "sync")]
        [DataRow(true, DisplayName = "async")]
        public void StdInAndStdOut_LargeData_DoesNotDeadlock(bool isAsync)
        {
            byte[] data = new byte[LargeSize];
            new Random(1).NextBytes(data);
            using MemoryStream output = new MemoryStream();
            FFmpegRender render = CreateRender("-f", "rawvideo", "pipe:1")
                .WithStdInStream(new MemoryStream(data))
                .WithStdOutStream(output);

            FFmpegRenderResult result = HardTimeout.Execute(render, isAsync);

            Assert.AreEqual(0, result.ExitCode, string.Join(Environment.NewLine, result.ErrorDatas));
            Assert.IsTrue(data.AsSpan().SequenceEqual(output.ToArray()));
        }

        [DataTestMethod]
        [DataRow(false, DisplayName = "sync")]
        [DataRow(true, DisplayName = "async")]
        public void DestinationThrows_KillsProcessAndRethrows(bool isAsync)
        {
            string file = NewOutputFile();
            InvalidOperationException expected = new InvalidOperationException("destination");
            FFmpegRender render = FFmpegRender.FromArgumentsList(new FFmpegRenderConfig(),
                    "-hide_banner", "-y", "-f", "lavfi", "-i", "color",
                    "-map", "0:v", "-f", "rawvideo", file,
                    "-map", "0:v", "-f", "rawvideo", "pipe:1")
                .WithStdOutStream(new ThrowingWriteStream(expected));

            Exception actual = Assert.ThrowsException<InvalidOperationException>(() => HardTimeout.Execute(render, isAsync));

            Assert.AreSame(expected, actual);
            AssertProcessExited(file);
        }

        [DataTestMethod]
        [DataRow(false, DisplayName = "sync")]
        [DataRow(true, DisplayName = "async")]
        public void ProcessClosesStdInEarly_ReturnsSuccess(bool isAsync)
        {
            FFmpegRender render = CreateRender("-frames:v", "1", "-f", "null", "-")
                .WithStdInStream(new MemoryStream(new byte[LargeSize * 4]));

            FFmpegRenderResult result = HardTimeout.Execute(render, isAsync);

            Assert.AreEqual(0, result.ExitCode, string.Join(Environment.NewLine, result.ErrorDatas));
        }

        [DataTestMethod]
        [DataRow(false, DisplayName = "sync")]
        [DataRow(true, DisplayName = "async")]
        public void InvalidOption_ReturnsExitCodeAndStdErr(bool isAsync)
        {
            FFmpegRender render = CreateRender("-no_such_option", "1", "-f", "null", "-")
                .WithStdInStream(new MemoryStream(new byte[LargeSize]));

            FFmpegRenderResult result = HardTimeout.Execute(render, isAsync);

            Assert.AreNotEqual(0, result.ExitCode);
            Assert.IsTrue(result.ErrorDatas.Any(x => x.Contains("no_such_option", StringComparison.Ordinal)));
        }

        /// <summary>
        /// The source fails with the same exception type as a broken pipe: it must not be taken for one.
        /// </summary>
        [DataTestMethod]
        [DataRow(false, DisplayName = "sync")]
        [DataRow(true, DisplayName = "async")]
        public void SourceThrows_KillsProcessAndRethrows(bool isAsync)
        {
            string file = NewOutputFile();
            IOException expected = new IOException("source");
            FFmpegRender render = CreateRender("-f", "rawvideo", file)
                .WithStdInStream(new ScriptedReadStream(LargeSize, _ =>
                {
                    WaitForFile(file);
                    throw expected;
                }));

            Exception actual = Assert.ThrowsException<IOException>(() => HardTimeout.Execute(render, isAsync));

            Assert.AreSame(expected, actual);
            AssertProcessExited(file);
        }

        [DataTestMethod]
        [DataRow(false, DisplayName = "sync")]
        [DataRow(true, DisplayName = "async")]
        public void SourceBlocked_ReturnsWhenProcessExits(bool isAsync)
        {
            using ManualResetEventSlim release = new ManualResetEventSlim();
            FFmpegRender render = CreateRender("-no_such_option", "1", "-f", "null", "-")
                .WithStdInStream(new ScriptedReadStream(0, _ =>
                {
                    release.Wait();
                    return 0;
                }));

            try
            {
                FFmpegRenderResult result = HardTimeout.Execute(render, isAsync);
                Assert.AreNotEqual(0, result.ExitCode);
            }
            finally
            {
                release.Set();
            }
        }

        [TestMethod]
        public void CancelWithStdIn_Sync_KillsProcessAndReturnsExitCode()
        {
            string file = NewOutputFile();
            using CancellationTokenSource cancellation = new CancellationTokenSource();
            FFmpegRender render = CreateRender("-f", "rawvideo", file)
                .WithStdInStream(CreateCancelingSource(file, cancellation));

            FFmpegRenderResult result = HardTimeout.Execute(render, false, cancellation.Token);

            Assert.AreNotEqual(0, result.ExitCode);
            AssertProcessExited(file);
        }

        [TestMethod]
        public void CancelWithStdIn_Async_KillsProcessAndThrows()
        {
            string file = NewOutputFile();
            using CancellationTokenSource cancellation = new CancellationTokenSource();
            FFmpegRender render = CreateRender("-f", "rawvideo", file)
                .WithStdInStream(CreateCancelingSource(file, cancellation));

            try
            {
                HardTimeout.Execute(render, true, cancellation.Token);
                Assert.Fail("Cancellation was not reported");
            }
            catch (OperationCanceledException)
            {
            }
            AssertProcessExited(file);
        }

        [DataTestMethod]
        [DataRow(false, DisplayName = "sync")]
        [DataRow(true, DisplayName = "async")]
        public void CancelWithStdOut_KillsProcessAndReturnsExitCode(bool isAsync)
        {
            using CancellationTokenSource cancellation = new CancellationTokenSource(TimeSpan.FromSeconds(1));
            FFmpegRender render = FFmpegRender.FromArgumentsList(new FFmpegRenderConfig(),
                    "-hide_banner", "-f", "lavfi", "-i", "color", "-f", "rawvideo", "pipe:1")
                .WithStdOutStream(Stream.Null);

            FFmpegRenderResult result = HardTimeout.Execute(render, isAsync, cancellation.Token);

            Assert.AreNotEqual(0, result.ExitCode);
        }

        static FFmpegRender CreateRender(params string[] outputArguments)
            => FFmpegRender.FromArgumentsList(new FFmpegRenderConfig(), _rawInput.Concat(outputArguments));

        /// <summary>
        /// Cancels once ffmpeg is writing, and then keeps sending data.
        /// </summary>
        static ScriptedReadStream CreateCancelingSource(string file, CancellationTokenSource cancellation)
            => new ScriptedReadStream(LargeSize, token =>
            {
                WaitForFile(file);
                cancellation.Cancel();
                token.ThrowIfCancellationRequested();
                return FrameSize;
            });

        string NewOutputFile()
        {
            _outputFile = Path.GetFullPath($"{nameof(FFmpegRenderPipeTest)}_{Guid.NewGuid():N}.raw");
            return _outputFile;
        }

        static void WaitForFile(string file)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            while (!File.Exists(file))
            {
                if (stopwatch.Elapsed > TimeSpan.FromSeconds(10))
                    throw new InvalidOperationException("ffmpeg did not open its output file");
                Thread.Sleep(10);
            }
        }

        /// <summary>
        /// ffmpeg keeps its output file open until it exits.
        /// </summary>
        static void AssertProcessExited(string file)
        {
            try
            {
                using FileStream stream = new FileStream(file, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
            }
            catch (IOException ex) when (ex is not FileNotFoundException)
            {
                Assert.Fail($"ffmpeg is still running: {ex.Message}");
            }
        }
    }
}
