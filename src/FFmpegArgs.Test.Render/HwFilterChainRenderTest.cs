using FFmpegArgs.Filters.Generated;

namespace FFmpegArgs.Test
{
    /// <summary>
    /// Hardware filter chains run by ffmpeg.<br></br>
    /// A machine without the device gets Inconclusive. OpenCL and VAAPI are not covered here.
    /// </summary>
    [TestClass]
    public class HwFilterChainRenderTest
    {
        const int FrameCount = 5;

        [TestMethod]
        public void Cuda_Hwupload_Scale_Hwdownload()
        {
            RequireDevice(HwDeviceType.cuda);
            AssertScales(HwDeviceType.cuda, x => x.FormatFilter(PixFmt.nv12).MapOut
                .HwuploadFilter().MapOut
                .Scale_cudaFilterGen().w("64").h("48").MapOut
                .HwdownloadFilter(PixFmt.nv12).MapOut);
        }

        [TestMethod]
        public void Cuda_HwuploadCuda_Scale_Hwdownload()
        {
            RequireDevice(HwDeviceType.cuda);
            AssertScales(null, x => x.FormatFilter(PixFmt.nv12).MapOut
                .HwuploadCudaFilter().Device(0).MapOut
                .Scale_cudaFilterGen().w("64").h("48").MapOut
                .HwdownloadFilter(PixFmt.nv12).MapOut);
        }

        [TestMethod]
        public void Vulkan_Hwupload_Scale_Hwdownload()
        {
            RequireDevice(HwDeviceType.vulkan);
            AssertScales(HwDeviceType.vulkan, x => x.FormatFilter(PixFmt.nv12).MapOut
                .HwuploadFilter().MapOut
                .Scale_vulkanFilterGen().w("64").h("48").MapOut
                .HwdownloadFilter(PixFmt.nv12).MapOut);
        }

        static void AssertScales(HwDeviceType? device, Func<ImageMap, ImageMap> chain)
        {
            using MemoryStream output = new MemoryStream();
            FFmpegArg ffmpegArg = new FFmpegArg();
            if (device is not null) ffmpegArg.InitHwDevice(device.Value, "hw").FilterHwDevice("hw");
            ImageMap map = chain(CreateSource(ffmpegArg));
            var imageOutput = new ImagePipeOutput(output, MuxingFileFormat.rawvideo, map);
            imageOutput.ImageStreams.First().PixFmt(PixFmt.nv12);
            ffmpegArg.AddOutput(imageOutput);

            FFmpegRenderResult result = ffmpegArg.Render().Execute();

            Assert.AreEqual(0, result.ExitCode, string.Join(Environment.NewLine, result.ErrorDatas));
            Assert.AreEqual(64 * 48 * 3 / 2 * FrameCount, output.Length);
        }

        static ImageMap CreateSource(FFmpegArg ffmpegArg)
            => ffmpegArg.AddImagesInput(new ImageFilterGraphInput(x => x
                .TestsrcFilterGen().size(new Size(128, 96)).rate(new Rational(FrameCount, 1)).duration(TimeSpan.FromSeconds(1))))
            .First();

        // Only creates the device, with the untyped overload: any other error than a missing device fails the test.
        static void RequireDevice(HwDeviceType device)
        {
            FFmpegArg ffmpegArg = new FFmpegArg().InitHwDevice(device.ToString());
            ffmpegArg.AddOutput(new ImagePipeOutput(Stream.Null, MuxingFileFormat.rawvideo, CreateSource(ffmpegArg)));

            FFmpegRenderResult result = ffmpegArg.Render().Execute();

            string errors = string.Join(Environment.NewLine, result.ErrorDatas);
            if (result.ExitCode != 0 && errors.Contains("Device creation failed"))
                Assert.Inconclusive($"ffmpeg cannot create a {device} device: " + errors);
            Assert.AreEqual(0, result.ExitCode, errors);
        }
    }
}
