using System.Threading;
using System.Threading.Tasks;

namespace FFmpegArgs.Test.ProcessTest
{
    [TestClass]
    public class FilterScriptTest
    {
        [DataTestMethod]
        [DataRow(false, DisplayName = "sync")]
        [DataRow(true, DisplayName = "async")]
        public void TemporaryScript_IsDeletedAfterEachRun(bool isAsync)
        {
            FFmpegRender render = CreateRender(1, x => { }, out _);
            string script = GetScriptPath(render);

            for (int i = 0; i < 2; i++)
            {
                AssertSuccess(HardTimeout.Execute(render, isAsync));
                Assert.IsFalse(File.Exists(script));
            }
        }

        [TestMethod]
        public void LongFilterGraph_WithDefaultConfig_UsesScript()
        {
            FFmpegArg ffmpegArg = new FFmpegArg();
            ImageMap image = ffmpegArg.AddImagesInput(new ImageFilterGraphInput(x => x.ColorFilter().Duration(TimeSpan.FromSeconds(0.04)))).First();
            for (int i = 0; i < 2000; i++) image = image.FpsFilter().Fps(25).Round(FpsRound.near).MapOut;
            ffmpegArg.AddOutput(new ImageFileOutput("-", image).Format(MuxingFileFormat._null));

            FFmpegRender render = ffmpegArg.Render();

            AssertSuccess(HardTimeout.Execute(render, false));
            Assert.IsFalse(File.Exists(GetScriptPath(render)));
        }

        [TestMethod]
        public void TemporaryScript_ParallelRunsOfOneRender_Succeed()
        {
            FFmpegRender render = CreateRender(1, x => { }, out _);

            FFmpegRenderResult[] results = Task.WhenAll(Enumerable.Range(0, 4).Select(_ => render.ExecuteAsync())).GetAwaiter().GetResult();

            foreach (FFmpegRenderResult result in results) AssertSuccess(result);
            Assert.IsFalse(File.Exists(GetScriptPath(render)));
        }

        [TestMethod]
        public void RendersWithDefaultConfig_DoNotShareTheirScript()
        {
            FFmpegRender first = CreateRender(1, x => { }, out MemoryStream firstOutput);
            FFmpegRender second = CreateRender(2, x => { }, out MemoryStream secondOutput);

            AssertSuccess(HardTimeout.Execute(first, false));
            AssertSuccess(HardTimeout.Execute(second, false));

            Assert.AreEqual(16 * 16 * 25, firstOutput.Length);
            Assert.AreEqual(16 * 16 * 50, secondOutput.Length);
        }

        [TestMethod]
        public void NamedScript_IsKept_AndWrittenAgainByEachRun()
        {
            string name = $"{nameof(FilterScriptTest)} {Guid.NewGuid():N}.txt";
            FFmpegRender render = CreateRender(1, x => x.FilterScriptName = name, out _);
            Assert.AreEqual(name, GetScriptPath(render));
            try
            {
                Assert.IsFalse(File.Exists(name));
                AssertSuccess(HardTimeout.Execute(render, false));
                Assert.IsTrue(File.Exists(name));
                File.Delete(name);
                AssertSuccess(HardTimeout.Execute(render, false));
                Assert.IsTrue(File.Exists(name));
            }
            finally
            {
                File.Delete(name);
            }
        }

        [DataTestMethod]
        [DataRow(false, DisplayName = "sync")]
        [DataRow(true, DisplayName = "async")]
        public void Cancel_DeletesTemporaryScript(bool isAsync)
        {
            using CancellationTokenSource cancellation = new CancellationTokenSource(TimeSpan.FromMilliseconds(500));
            FFmpegRender render = CreateRender(80_000, x => { }, out _, Stream.Null);

            try
            {
                HardTimeout.Execute(render, isAsync, cancellation.Token);
            }
            catch (OperationCanceledException)
            {
            }

            Assert.IsTrue(cancellation.IsCancellationRequested);
            Assert.IsFalse(File.Exists(GetScriptPath(render)));
        }

        /// <summary>
        /// Raw gray 16x16 video of <paramref name="seconds"/> seconds (25 fps), its length is set by the filter script.
        /// </summary>
        static FFmpegRender CreateRender(int seconds, Action<FFmpegRenderConfig> configure, out MemoryStream output, Stream? destination = null)
        {
            output = new MemoryStream();
            FFmpegArg ffmpegArg = new FFmpegArg();
            ImageMap image = ffmpegArg.FilterGraph.ColorFilter().Size(new Size(16, 16)).MapOut
                .TrimFilter().Duration(TimeSpan.FromSeconds(seconds)).MapOut;
            ffmpegArg.AddImagesInput(new ImageFilterGraphInput(x => x.ColorFilter().Duration(TimeSpan.FromSeconds(0.04))));
            ffmpegArg.AddOutput(new ImagePipeOutput(destination ?? output, MuxingFileFormat.rawvideo, image).SetOption("-pix_fmt", "gray"));
            return ffmpegArg.Render(x =>
            {
                x.IsForceUseScript = true;
                configure(x);
            });
        }

        static string GetScriptPath(FFmpegRender render)
        {
            List<string> args = render.ArgumentsList.ToList();
            return args[args.IndexOf("-/filter_complex") + 1];
        }

        static void AssertSuccess(FFmpegRenderResult result)
            => Assert.AreEqual(0, result.ExitCode, string.Join(Environment.NewLine, result.ErrorDatas));
    }
}
