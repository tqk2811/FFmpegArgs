using FFmpegArgs.Filters.OpenCLVideoFilters;

namespace FFmpegArgs.Test
{
    /// <summary>
    /// Devices and the filters which move frames to and from them.
    /// </summary>
    [TestClass]
    public class HwFilterChainTest
    {
        static string DeviceArgs(Action<FFmpegArg> action)
        {
            FFmpegArg ffmpegArg = new FFmpegArg();
            action(ffmpegArg);
            return string.Join(" ", ffmpegArg.GetGlobalArgs());
        }

        static string Graph(Func<ImageMap, ImageMap> filter)
        {
            FFmpegArg ffmpegArg = new FFmpegArg();
            ImageMap map = filter(ffmpegArg.AddInput(new VideoFileInput("a.mp4")).ImageMaps.First());
            ffmpegArg.AddOutput(new ImageFileOutput("out.mp4", map));
            List<string> args = ffmpegArg.GetFullCommandline().ToList();
            return args[args.IndexOf("-filter_complex") + 1];
        }

        [TestMethod]
        [DataRow(null, null, "cuda")]
        [DataRow("", "", "cuda")]
        [DataRow("gpu0", null, "cuda=gpu0")]
        [DataRow(null, "1", "cuda:1")]
        [DataRow("gpu0", "1,primary_ctx=1", "cuda=gpu0:1,primary_ctx=1")]
        public void InitHwDevice_Typed(string name, string device, string expected)
            => Assert.AreEqual($"-init_hw_device {expected}", DeviceArgs(x => x.InitHwDevice(HwDeviceType.cuda, name, device)));

        [TestMethod]
        public void FilterHwDevice_FollowsEveryInitHwDevice()
            => Assert.AreEqual("-init_hw_device vaapi=va -init_hw_device opencl=ocl@va -filter_hw_device ocl",
                DeviceArgs(x => x.FilterHwDevice("ocl")
                    .InitHwDevice(HwDeviceType.vaapi, "va")
                    .InitHwDeviceFrom(HwDeviceType.opencl, "va", "ocl")));

        [TestMethod]
        public void InitHwDevice_Path()
            => Assert.AreEqual("-init_hw_device vaapi=va:/dev/dri/renderD128",
                DeviceArgs(x => x.InitHwDevice(HwDeviceType.vaapi, "va", "/dev/dri/renderD128")));

        [TestMethod]
        public void InitHwDeviceFrom_Typed()
        {
            Assert.AreEqual("-init_hw_device opencl=ocl@va", DeviceArgs(x => x.InitHwDeviceFrom(HwDeviceType.opencl, "va", "ocl")));
            Assert.AreEqual("-init_hw_device opencl@va", DeviceArgs(x => x.InitHwDeviceFrom(HwDeviceType.opencl, "va")));
            Assert.AreEqual("-init_hw_device opencl@va", DeviceArgs(x => x.InitHwDeviceFrom(HwDeviceType.opencl, "va", "")));
        }

        [TestMethod]
        [DataRow(null)]
        [DataRow("")]
        public void InitHwDeviceFrom_NeedsTheSource(string source)
            => Assert.ThrowsException<ArgumentNullException>(() => new FFmpegArg().InitHwDeviceFrom(HwDeviceType.opencl, source));

        [TestMethod]
        [DataRow("a:b")]
        [DataRow("a@b")]
        [DataRow("a,b")]
        public void InitHwDevice_RejectsNameWhichFFmpegWouldSplit(string name)
        {
            Assert.ThrowsException<ArgumentException>(() => new FFmpegArg().InitHwDevice(HwDeviceType.cuda, name));
            Assert.ThrowsException<ArgumentException>(() => new FFmpegArg().InitHwDeviceFrom(HwDeviceType.cuda, "x", name));
        }

        [TestMethod]
        public void HwDeviceType_NamesAreTheOnesOfFFmpeg()
            => Assert.AreEqual("cuda vaapi dxva2 qsv d3d11va d3d12va opencl vulkan amf vdpau drm videotoolbox mediacodec",
                string.Join(" ", Enum.GetValues(typeof(HwDeviceType)).Cast<HwDeviceType>()));

        [TestMethod]
        public void HwaccelOutputFormat_PixFmt()
        {
            VideoFileInput input = new VideoFileInput("input.mp4").HwaccelOutputFormat(PixFmt.cuda);
            FFmpegArg ffmpegArg = new FFmpegArg();
            ffmpegArg.AddInput(input);
            Assert.AreEqual("-hwaccel_output_format cuda -i input.mp4", string.Join(" ", ffmpegArg.GetInputsArgs()));
        }

        [TestMethod]
        public void FullChain()
            => Assert.AreEqual(
                "[0:v:0]format=pix_fmts=nv12,hwupload,avgblur_opencl=sizeX=3,hwdownload,format=pix_fmts=nv12[f_4]",
                Graph(x => x.FormatFilter(PixFmt.nv12).MapOut
                    .HwuploadFilter().MapOut
                    .AvgblurOpenclFilter().SizeX(3).MapOut
                    .HwdownloadFilter(PixFmt.nv12).MapOut));

        [TestMethod]
        public void Hwdownload_Alone()
            => Assert.AreEqual("[0:v:0]hwdownload[f_0]", Graph(x => x.HwdownloadFilter().MapOut));

        [TestMethod]
        public void Hwupload_DeriveDevice()
        {
            Assert.AreEqual("[0:v:0]hwupload=derive_device=vulkan[f_0]", Graph(x => x.HwuploadFilter().DeriveDevice(HwDeviceType.vulkan).MapOut));
            Assert.AreEqual("[0:v:0]hwupload=derive_device=qsv[f_0]", Graph(x => x.HwuploadFilter().DeriveDevice("qsv").MapOut));
        }

        [TestMethod]
        [DataRow(HwmapMode.read, "read")]
        [DataRow(HwmapMode.write, "write")]
        [DataRow(HwmapMode.overwrite, "overwrite")]
        [DataRow(HwmapMode.direct, "direct")]
        [DataRow(HwmapMode.direct | HwmapMode.read | HwmapMode.write | HwmapMode.overwrite, "read+write+overwrite+direct")]
        public void Hwmap_Mode(HwmapMode mode, string expected)
            => Assert.AreEqual($"[0:v:0]hwmap=mode={expected}[f_0]", Graph(x => x.HwmapFilter().Mode(mode).MapOut));

        [TestMethod]
        [DataRow((HwmapMode)0)]
        [DataRow((HwmapMode)16)]
        public void Hwmap_RejectsUnknownMode(HwmapMode mode)
            => Assert.ThrowsException<ArgumentOutOfRangeException>(() => Graph(x => x.HwmapFilter().Mode(mode).MapOut));

        [TestMethod]
        public void Hwmap_DeriveDeviceAndReverse()
        {
            Assert.AreEqual("[0:v:0]hwmap=derive_device=opencl:reverse=1[f_0]",
                Graph(x => x.HwmapFilter().DeriveDevice(HwDeviceType.opencl).Reverse(true).MapOut));
            Assert.AreEqual("[0:v:0]hwmap=derive_device=qsv:reverse=0[f_0]",
                Graph(x => x.HwmapFilter().DeriveDevice("qsv").Reverse(false).MapOut));
        }

        [TestMethod]
        public void HwuploadCuda_Device()
        {
            Assert.AreEqual("[0:v:0]hwupload_cuda=device=1[f_0]", Graph(x => x.HwuploadCudaFilter().Device(1).MapOut));
            Assert.ThrowsException<InvalidRangeException>(() => Graph(x => x.HwuploadCudaFilter().Device(-1).MapOut));
        }
    }
}
