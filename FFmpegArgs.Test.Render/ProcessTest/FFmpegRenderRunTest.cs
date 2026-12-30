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

        static FFmpegRender CreateRender(params string[] arguments)
            => FFmpegRender.FromArgumentsList(new FFmpegRenderConfig(), arguments.Prepend("-hide_banner"));

        static void AssertSuccess(FFmpegRenderResult result)
            => Assert.AreEqual(0, result.ExitCode, string.Join(Environment.NewLine, result.ErrorDatas));
    }
}
