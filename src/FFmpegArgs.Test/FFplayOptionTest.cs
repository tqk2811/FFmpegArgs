using FFplayArgs.Enums;

namespace FFmpegArgs.Test
{
    [TestClass]
    public class FFplayOptionTest
    {
        static readonly (string Method, Action<FFplayArg> Set, string Expected)[] Cases =
        {
            // main options
            (nameof(FFplayMainOptionsExtension.LogLevel), x => x.LogLevel(LogLevel.error), "-v 16"),
            (nameof(FFplayMainOptionsExtension.X), x => x.X(640), "-x 640"),
            (nameof(FFplayMainOptionsExtension.Y), x => x.Y(480), "-y 480"),
            (nameof(FFplayMainOptionsExtension.Fs), x => x.Fs(), "-fs"),
            (nameof(FFplayMainOptionsExtension.An), x => x.An(), "-an"),
            (nameof(FFplayMainOptionsExtension.Vn), x => x.Vn(), "-vn"),
            (nameof(FFplayMainOptionsExtension.Sn), x => x.Sn(), "-sn"),
            (nameof(FFplayMainOptionsExtension.Ss), x => x.Ss(TimeSpan.FromMilliseconds(1500)), "-ss 1.5"),
            (nameof(FFplayMainOptionsExtension.T), x => x.T(TimeSpan.FromMinutes(1)), "-t 60"),
            (nameof(FFplayMainOptionsExtension.Bytes), x => x.Bytes(OnOffAuto.Auto), "-bytes -1"),
            (nameof(FFplayMainOptionsExtension.SeekInterval), x => x.SeekInterval(TimeSpan.FromSeconds(2.5)), "-seek_interval 2.5"),
            (nameof(FFplayMainOptionsExtension.Nodisp), x => x.Nodisp(), "-nodisp"),
            (nameof(FFplayMainOptionsExtension.Noborder), x => x.Noborder(), "-noborder"),
            (nameof(FFplayMainOptionsExtension.AlwaysOnTop), x => x.AlwaysOnTop(), "-alwaysontop"),
            (nameof(FFplayMainOptionsExtension.Volume), x => x.Volume(0), "-volume 0"),
            (nameof(FFplayMainOptionsExtension.F), x => x.F(DemuxingFileFormat.lavfi), "-f lavfi"),
            (nameof(FFplayMainOptionsExtension.F), x => x.F("v4l2"), "-f v4l2"),
            (nameof(FFplayMainOptionsExtension.WindowTitle), x => x.WindowTitle("my title"), "-window_title my title"),
            (nameof(FFplayMainOptionsExtension.Af), x => x.Af("volume=0.5"), "-af volume=0.5"),
            (nameof(FFplayMainOptionsExtension.ShowMode), x => x.ShowMode(ShowMode.Waves), "-showmode waves"),
            (nameof(FFplayMainOptionsExtension.Codec), x => x.Codec(CodecMediaType.Video, "h264"), "-codec:v h264"),
            (nameof(FFplayMainOptionsExtension.Autorotate), x => x.Autorotate(false), "-noautorotate"),
            (nameof(FFplayMainOptionsExtension.EnableVulkan), x => x.EnableVulkan(), "-enable_vulkan"),
            // advanced options
            (nameof(FFplayAdvancedOptionsExtension.Report), x => x.Report(), "-report"),
            (nameof(FFplayAdvancedOptionsExtension.MaxAlloc), x => x.MaxAlloc(3000000000), "-max_alloc 3000000000"),
            (nameof(FFplayAdvancedOptionsExtension.CpuFlags), x => x.CpuFlags("sse2"), "-cpuflags sse2"),
            (nameof(FFplayAdvancedOptionsExtension.CpuCount), x => x.CpuCount(2), "-cpucount 2"),
            (nameof(FFplayAdvancedOptionsExtension.HideBanner), x => x.HideBanner(), "-hide_banner"),
            (nameof(FFplayAdvancedOptionsExtension.Ast), x => x.Ast("a:1"), "-ast a:1"),
            (nameof(FFplayAdvancedOptionsExtension.Vst), x => x.Vst("v:1"), "-vst v:1"),
            (nameof(FFplayAdvancedOptionsExtension.Sst), x => x.Sst("s:1"), "-sst s:1"),
            (nameof(FFplayAdvancedOptionsExtension.Stats), x => x.Stats(), "-stats"),
            (nameof(FFplayAdvancedOptionsExtension.Fast), x => x.Fast(), "-fast"),
            (nameof(FFplayAdvancedOptionsExtension.Genpts), x => x.Genpts(), "-genpts"),
            (nameof(FFplayAdvancedOptionsExtension.Drp), x => x.Drp(OnOffAuto.On), "-drp 1"),
            (nameof(FFplayAdvancedOptionsExtension.Lowres), x => x.Lowres(1), "-lowres 1"),
            (nameof(FFplayAdvancedOptionsExtension.Sync), x => x.Sync(SyncType.External), "-sync ext"),
            (nameof(FFplayAdvancedOptionsExtension.AutoExit), x => x.AutoExit(), "-autoexit"),
            (nameof(FFplayAdvancedOptionsExtension.ExitOnKeyDown), x => x.ExitOnKeyDown(), "-exitonkeydown"),
            (nameof(FFplayAdvancedOptionsExtension.ExitOnMouseDown), x => x.ExitOnMouseDown(), "-exitonmousedown"),
            (nameof(FFplayAdvancedOptionsExtension.Loop), x => x.Loop(0), "-loop 0"),
            (nameof(FFplayAdvancedOptionsExtension.Framedrop), x => x.Framedrop(), "-framedrop"),
            (nameof(FFplayAdvancedOptionsExtension.Infbuf), x => x.Infbuf(false), "-noinfbuf"),
            (nameof(FFplayAdvancedOptionsExtension.Left), x => x.Left(-10), "-left -10"),
            (nameof(FFplayAdvancedOptionsExtension.Top), x => x.Top(20), "-top 20"),
            (nameof(FFplayAdvancedOptionsExtension.Vf), x => x.Vf("hflip"), "-vf hflip"),
            (nameof(FFplayAdvancedOptionsExtension.RdftSpeed), x => x.RdftSpeed(20), "-rdftspeed 20"),
            (nameof(FFplayAdvancedOptionsExtension.Acodec), x => x.Acodec("aac"), "-acodec aac"),
            (nameof(FFplayAdvancedOptionsExtension.Scodec), x => x.Scodec("srt"), "-scodec srt"),
            (nameof(FFplayAdvancedOptionsExtension.Vcodec), x => x.Vcodec("h264"), "-vcodec h264"),
            (nameof(FFplayAdvancedOptionsExtension.FindStreamInfo), x => x.FindStreamInfo(false), "-nofind_stream_info"),
            (nameof(FFplayAdvancedOptionsExtension.FilterThreads), x => x.FilterThreads(4), "-filter_threads 4"),
            (nameof(FFplayAdvancedOptionsExtension.VulkanParams), x => x.VulkanParams("debug=1"), "-vulkan_params debug=1"),
            (nameof(FFplayAdvancedOptionsExtension.Hwaccel), x => x.Hwaccel("auto"), "-hwaccel auto"),
        };

        static string GetArgs(Action<FFplayArg> set)
        {
            FFplayArg ffplayArg = new FFplayArg();
            set(ffplayArg);
            return string.Join(" ", ffplayArg.GetGlobalArgs());
        }

        static void AssertAllCases()
        {
            foreach (var item in Cases)
                Assert.AreEqual(item.Expected, GetArgs(item.Set), item.Method);
        }

        [TestMethod]
        public void EachOption_WritesItsArgument() => AssertAllCases();

        [TestMethod]
        public void EachOption_HasACase()
        {
            string[] methods = new[] { typeof(FFplayMainOptionsExtension), typeof(FFplayAdvancedOptionsExtension) }
                .SelectMany(x => x.GetMethods().Where(y => y.IsStatic).Select(y => y.Name))
                .ToArray();
            CollectionAssert.AreEquivalent(methods, Cases.Select(x => x.Method).ToArray());
        }

        [DataTestMethod]
        [DataRow("vi-VN")]
        [DataRow("tr-TR")]
        [DataRow("th-TH")]
        public void EachOption_DoesNotDependOnCulture(string cultureName)
        {
            CultureInfo culture = CultureInfo.CurrentCulture;
            try
            {
                CultureInfo.CurrentCulture = new CultureInfo(cultureName);
                AssertAllCases();

                FFplayArg ffplayArg = new FFplayArg().Ss(TimeSpan.FromSeconds(0.25));
                ffplayArg.AddInput(new VideoFileInput("a.mkv", 2)).ImageMaps.ElementAt(1).FpsFilter().Fps(12.5);
                Assert.AreEqual("-ss 0.25 -i a.mkv -vst v:1 -vf [in]fps=fps=12.5/1[out]", string.Join(" ", ffplayArg.GetFullCommandline()));
            }
            finally
            {
                CultureInfo.CurrentCulture = culture;
            }
        }

        [TestMethod]
        public void TimeSpan_IsWrittenInSeconds()
        {
            Assert.AreEqual("-ss 0", GetArgs(x => x.Ss(TimeSpan.Zero)));
            Assert.AreEqual("-ss 0.000001", GetArgs(x => x.Ss(TimeSpan.FromTicks(10))));
            Assert.AreEqual("-ss 86400", GetArgs(x => x.Ss(TimeSpan.FromHours(24))));
            Assert.AreEqual("-t 93784.005", GetArgs(x => x.T(new TimeSpan(1, 2, 3, 4, 5))));
            Assert.AreEqual("-t 922337203685.477581", GetArgs(x => x.T(TimeSpan.MaxValue)));
        }

        [TestMethod]
        public void OutOfRangeValues_Throw()
        {
            Action<FFplayArg>[] invalid =
            {
                x => x.X(0),
                x => x.Y(0),
                x => x.Volume(101),
                x => x.Volume(-1),
                x => x.Loop(-1),
                x => x.Lowres(-1),
                x => x.RdftSpeed(0),
                x => x.Ss(TimeSpan.FromTicks(-1)),
                x => x.T(TimeSpan.FromSeconds(-1)),
                x => x.SeekInterval(TimeSpan.FromSeconds(-1)),
            };
            foreach (Action<FFplayArg> item in invalid)
                Assert.ThrowsException<InvalidRangeException>(() => GetArgs(item));
        }

        [TestMethod]
        public void OppositeToggle_Throws()
        {
            Assert.AreEqual("-nostats", GetArgs(x => x.Stats(false).Stats(false)));
            Assert.ThrowsException<InvalidOperationException>(() => GetArgs(x => x.Stats().Stats(false)));
            Assert.ThrowsException<InvalidOperationException>(() => GetArgs(x => x.Framedrop(false).Framedrop()));
        }
    }
}
