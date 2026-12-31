using System.Threading;
using System.Threading.Tasks;

namespace FFmpegArgs.Test.ProcessTest
{
    /// <summary>
    /// Runs a render on its own background thread, so that a hang fails the test instead of blocking the run.
    /// </summary>
    internal static class HardTimeout
    {
        static readonly TimeSpan _limit = TimeSpan.FromSeconds(15);

        internal static FFmpegRenderResult Execute(FFmpegRender render, bool isAsync, CancellationToken token = default)
        {
            Task<FFmpegRenderResult> task = Task.Factory.StartNew(
                () => isAsync ? render.ExecuteAsync(token).GetAwaiter().GetResult() : render.Execute(token),
                CancellationToken.None,
                TaskCreationOptions.LongRunning,
                TaskScheduler.Default);
            if (Task.WaitAny(new Task[] { task }, _limit) < 0)
                Assert.Fail($"The render did not return within {_limit.TotalSeconds} s");
            return task.GetAwaiter().GetResult();
        }
    }
}
