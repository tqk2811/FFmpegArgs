using System.IO.Pipes;
using System.Runtime.InteropServices;
using System.Threading;

namespace FFmpegArgs.Test.ProcessTest
{
    [TestClass]
    public class FFmpegRenderRunTest
    {
        [DataTestMethod]
        [DataRow(false, DisplayName = "sync")]
        [DataRow(true, DisplayName = "async")]
        public void ProgressCallback_IsOnlyUsedByItsOwnRun(bool isAsync)
        {
            FFmpegRender render = CreateRender("-f", "lavfi", "-i", "color=d=1", "-f", "null", "-");
            int first = 0, second = 0, subscribed = 0;
            render.OnEncodingProgress += _ => subscribed++;

            Execute(_ => first++);
            int firstRun = first;
            Execute(_ => second++);

            Assert.IsTrue(firstRun > 0);
            Assert.AreEqual(firstRun, first);
            Assert.IsTrue(second > 0);
            Assert.AreEqual(first + second, subscribed);

            void Execute(Action<RenderProgress> onProgress)
            {
                FFmpegRenderResult result = isAsync
                    ? render.ExecuteAsync(onProgress).GetAwaiter().GetResult()
                    : render.Execute(onProgress);
                AssertSuccess(result);
            }
        }

        /// <summary>
        /// ffmpeg is a child of the started process: killing only the wrapper would wait until ffmpeg ends by itself.
        /// </summary>
        [DataTestMethod]
        [DataRow(false, DisplayName = "sync")]
        [DataRow(true, DisplayName = "async")]
        public void Cancel_WithWrapper_KillsFFmpeg(bool isAsync)
        {
            string wrapper = Path.GetFullPath($"{nameof(FFmpegRenderRunTest)}_{Guid.NewGuid():N}.cmd");
            File.WriteAllText(wrapper, $"@\"{Path.Combine(AppContext.BaseDirectory, "ffmpeg.exe")}\" %*");
            try
            {
                FFmpegRender render = FFmpegRender.FromArgumentsList(
                    new FFmpegRenderConfig() { FFmpegBinaryPath = wrapper },
                    "-re", "-f", "lavfi", "-i", "color=d=20", "-f", "null", "-");
                using CancellationTokenSource cancellation = new CancellationTokenSource(TimeSpan.FromSeconds(1));
                Stopwatch stopwatch = Stopwatch.StartNew();

                Assert.ThrowsException<OperationCanceledException>(() => isAsync
                    ? render.ExecuteAsync(cancellation.Token).GetAwaiter().GetResult()
                    : render.Execute(cancellation.Token));

                Assert.IsTrue(stopwatch.Elapsed > TimeSpan.FromMilliseconds(900), $"ended before the cancellation: {stopwatch.Elapsed}");
                Assert.IsTrue(stopwatch.Elapsed < TimeSpan.FromSeconds(10), $"took {stopwatch.Elapsed}");
            }
            finally
            {
                File.Delete(wrapper);
            }
        }

        /// <summary>
        /// The stdin of this process is open but silent, like the one of a service or of a program started by another one.
        /// </summary>
        [DataTestMethod]
        [DataRow(false, DisplayName = "list")]
        [DataRow(true, DisplayName = "raw")]
        public void OutputExists_WithoutOverwrite_DoesNotWaitForAnswer(bool isRaw)
        {
            string file = Path.GetFullPath($"{nameof(FFmpegRenderRunTest)}_{Guid.NewGuid():N}.mkv");
            File.WriteAllText(file, "existing");
            using AnonymousPipeServerStream pipe = new AnonymousPipeServerStream(PipeDirection.Out, HandleInheritability.Inheritable);
            IntPtr stdIn = GetStdHandle(StdInputHandle);
            using CancellationTokenSource cancellation = new CancellationTokenSource(TimeSpan.FromSeconds(10));
            try
            {
                Assert.IsTrue(SetStdHandle(StdInputHandle, pipe.ClientSafePipeHandle.DangerousGetHandle()));
                FFmpegRender render = isRaw
                    ? FFmpegRender.FromArguments($"-f lavfi -i color=d=0.1 \"{file}\"", new FFmpegRenderConfig())
                    : CreateRender("-f", "lavfi", "-i", "color=d=0.1", file);

                FFmpegRenderResult result = HardTimeout.Execute(render, false, cancellation.Token);

                Assert.IsFalse(cancellation.IsCancellationRequested, "ffmpeg waited for an answer");
                Assert.IsTrue(result.ErrorDatas.Any(x => x.Contains("already exists", StringComparison.Ordinal)));
                Assert.AreEqual("existing", File.ReadAllText(file));
            }
            finally
            {
                SetStdHandle(StdInputHandle, stdIn);
                File.Delete(file);
            }
        }

        [TestMethod]
        public void NoStdIn_IsAddedOnce_AndOnlyWithoutStdInStream()
        {
            string[] arguments = { "-f", "rawvideo", "-video_size", "16x16", "-i", "pipe:0", "-f", "null", "-" };

            Assert.AreEqual(1, CountNoStdIn(CreateRender("-version")));
            Assert.AreEqual(1, CountNoStdIn(CreateRender("-nostdin", "-version")));
            Assert.AreEqual(0, CountNoStdIn(CreateRender("-stdin", "-version")));
            Assert.AreEqual(0, CountNoStdIn(CreateRender(arguments).WithStdInStream(new MemoryStream(new byte[16 * 16 * 3 / 2]))));

            static int CountNoStdIn(FFmpegRender render)
            {
                FFmpegRenderResult result = HardTimeout.Execute(render, false);
                AssertSuccess(result);
                return result.ArgumentList.Count(x => x == "-nostdin");
            }
        }

        [TestMethod]
        public void ErrorDatas_AreDecodedAsUtf8()
        {
            const string file = "không có.mkv";
            uint codePage = GetConsoleOutputCP();
            // Without a console the code page can not be changed: .NET then uses the one of the system.
            bool isChanged = SetConsoleOutputCP(437);
            try
            {
                FFmpegRenderResult result = HardTimeout.Execute(CreateRender("-i", file), false);
                Assert.AreNotEqual(0, result.ExitCode);
                Assert.IsTrue(result.ErrorDatas.Any(x => x.Contains(file, StringComparison.Ordinal)), string.Join(Environment.NewLine, result.ErrorDatas));
            }
            finally
            {
                if (isChanged) SetConsoleOutputCP(codePage);
            }
        }

        [DllImport("kernel32.dll")]
        static extern uint GetConsoleOutputCP();

        [DllImport("kernel32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        static extern bool SetConsoleOutputCP(uint codePage);

        const int StdInputHandle = -10;

        [DllImport("kernel32.dll")]
        static extern IntPtr GetStdHandle(int handle);

        [DllImport("kernel32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        static extern bool SetStdHandle(int handle, IntPtr value);

        static FFmpegRender CreateRender(params string[] arguments)
            => FFmpegRender.FromArgumentsList(new FFmpegRenderConfig(), arguments.Prepend("-hide_banner"));

        static void AssertSuccess(FFmpegRenderResult result)
            => Assert.AreEqual(0, result.ExitCode, string.Join(Environment.NewLine, result.ErrorDatas));
    }
}
