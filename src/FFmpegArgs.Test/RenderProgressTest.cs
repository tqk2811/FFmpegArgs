using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FFmpegArgs.Test
{
    [TestClass]
    public class RenderProgressTest
    {
        [TestMethod]
        public void Test0()
        {
            RenderProgress? renderProgress = RenderProgress
                .FromProgressString($"frame= 1500 fps=537 q=-1.0 Lsize=    3584kB time=00:00:59.97 bitrate= 489.5kbits/s speed=21.5x    ");
            Assert.IsNotNull(renderProgress);
        }
        [TestMethod]
        public void Test1()
        {
            RenderProgress? renderProgress = RenderProgress
                .FromProgressString($"frame= 1500 fps=537 q=-1.0 Lsize=    3584KiB time=00:00:59.97 bitrate= 489.5kbits/s speed=21.5x    ");
            Assert.IsNotNull(renderProgress);
        }

        [DataTestMethod]
        [DataRow("999x", 999f)]
        [DataRow("1e+03x", 1000f)]
        [DataRow("1.23e+04x", 12300f)]
        [DataRow("0.01x", 0.01f)]
        public void Speed_IsParsed(string speed, float expected)
        {
            RenderProgress? renderProgress = RenderProgress
                .FromProgressString($"frame= 1500 fps=537 q=-1.0 Lsize=    3584KiB time=00:00:59.97 bitrate= 489.5kbits/s speed={speed} elapsed=0:00:00.05");
            Assert.IsNotNull(renderProgress);
            Assert.AreEqual(expected, renderProgress.Speed);
        }

        [TestMethod]
        public void NotAvailable_IsStillProgress()
        {
            RenderProgress? renderProgress = RenderProgress
                .FromProgressString("frame=    3 fps=0.0 q=0.0 size=       0KiB time=N/A bitrate=N/A speed=N/A elapsed=0:00:00.51");
            Assert.IsNotNull(renderProgress);
            Assert.AreEqual(3, renderProgress.Frame);
            Assert.AreEqual(0d, renderProgress.Size);
            Assert.AreEqual(TimeSpan.Zero, renderProgress.Time);
            Assert.IsTrue(double.IsNaN(renderProgress.Bitrate));
            Assert.IsTrue(float.IsNaN(renderProgress.Speed));
        }

        [TestMethod]
        public void NegativeTime_IsParsed()
        {
            RenderProgress? renderProgress = RenderProgress
                .FromProgressString("size=       0KiB time=-00:00:01.02 bitrate=N/A speed=N/A elapsed=0:00:00.51");
            Assert.IsNotNull(renderProgress);
            Assert.IsNull(renderProgress.Frame);
            Assert.AreEqual(TimeSpan.FromMilliseconds(-1020), renderProgress.Time);
        }
    }
}
