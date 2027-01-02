using FFmpegArgs.Filters.VAAPIVideoFilters;

namespace FFmpegArgs.Test
{
    /// <summary>
    /// The text of the VAAPI filters. They cannot run without a VAAPI device.
    /// </summary>
    [TestClass]
    public class VaapiFilterTest
    {
        static string Graph(int count, Func<ImageMap[], ImageMap> filter)
        {
            FFmpegArg ffmpegArg = new FFmpegArg();
            ImageMap[] maps = Enumerable.Range(0, count)
                .Select(x => ffmpegArg.AddInput(new VideoFileInput($"{x}.mp4")).ImageMaps.First())
                .ToArray();
            ffmpegArg.AddOutput(new ImageFileOutput("out.mp4", filter(maps)));
            List<string> args = ffmpegArg.GetFullCommandline().ToList();
            return args[args.IndexOf("-filter_complex") + 1];
        }

        static void AssertOptions(string filter, string options, Func<ImageMap, ImageMap> create)
            => Assert.AreEqual($"[0:v:0]{filter}={options}[f_0]", Graph(1, x => create(x[0])));

        [TestMethod]
        public void Scale()
        {
            AssertOptions("scale_vaapi",
                "w=iw/2:h=-2:format=nv12:mode=nl_anamorphic:out_color_matrix=bt709:out_range=full:out_color_primaries=bt2020"
                + ":out_color_transfer=smpte2084:out_chroma_location=topleft:force_original_aspect_ratio=decrease:force_divisible_by=2:reset_sar=1",
                x => x.ScaleVaapiFilter().W("iw/2").H("-2").Format(PixFmt.nv12).Mode(ScaleVaapiMode.nl_anamorphic)
                    .OutColorMatrix(Colorspace.bt709).OutRange(ScaleVaapiRange.full).OutColorPrimaries(ColorPrimaries.bt2020)
                    .OutColorTransfer(ColorTrc.smpte2084).OutChromaLocation(ScaleVaapiChromaLocation.topleft)
                    .ForceOriginalAspectRatio(ScaleVaapiAspectRatio.decrease).ForceDivisibleBy(2).ResetSar(true).MapOut);
            AssertOptions("scale_vaapi", "mode=default", x => x.ScaleVaapiFilter().Mode(ScaleVaapiMode.@default).MapOut);
        }

        [TestMethod]
        [DataRow(Colorspace.rgb, "gbr")]
        [DataRow(Colorspace.chroma_derived_nc, "chroma-derived-nc")]
        public void ColorMatrix_UsesLibavutilName(Colorspace value, string expected)
            => AssertOptions("tonemap_vaapi", $"matrix={expected}", x => x.TonemapVaapiFilter().Matrix(value).MapOut);

        [TestMethod]
        [DataRow(ColorTrc.gamma22, "bt470m")]
        [DataRow(ColorTrc.gamma28, "bt470bg")]
        [DataRow(ColorTrc.arib_std_b67, "arib-std-b67")]
        public void ColorTransfer_UsesLibavutilName(ColorTrc value, string expected)
            => AssertOptions("tonemap_vaapi", $"transfer={expected}", x => x.TonemapVaapiFilter().Transfer(value).MapOut);

        [TestMethod]
        public void Tonemap()
        {
            AssertOptions("tonemap_vaapi", "format=p010le:primaries=bt709:light=1000 400",
                x => x.TonemapVaapiFilter().Format(PixFmt.p010le).Primaries(ColorPrimaries.bt709).Light(1000, 400).MapOut);
            TonemapVaapiFilter filter = new FFmpegArg().AddInput(new VideoFileInput("a.mp4")).ImageMaps.First()
                .TonemapVaapiFilter().Display("1 2|3 4|5 6|7 8|9 10");
            Assert.AreEqual("1 2|3 4|5 6|7 8|9 10", filter.Options["display"]);
            AssertOptions("tonemap_vaapi", "display=1 2|3 4|5 6|7 8|9 10", x => x.TonemapVaapiFilter().Display("1 2|3 4|5 6|7 8|9 10").MapOut);
            Assert.ThrowsException<InvalidRangeException>(() => filter.Light(65536, 0));
            Assert.ThrowsException<InvalidRangeException>(() => filter.Light(0, -1));
        }

        [TestMethod]
        public void Deinterlace()
        {
            AssertOptions("deinterlace_vaapi", "mode=motion_adaptive:rate=field:auto=1",
                x => x.DeinterlaceVaapiFilter().Mode(DeinterlaceVaapiMode.motion_adaptive).Rate(DeinterlaceVaapiRate.field).Auto(true).MapOut);
            AssertOptions("deinterlace_vaapi", "mode=default", x => x.DeinterlaceVaapiFilter().Mode(DeinterlaceVaapiMode.@default).MapOut);
        }

        [TestMethod]
        public void DenoiseAndSharpness()
        {
            AssertOptions("denoise_vaapi", "denoise=64", x => x.DenoiseVaapiFilter().Denoise(64).MapOut);
            AssertOptions("sharpness_vaapi", "sharpness=0", x => x.SharpnessVaapiFilter().Sharpness(0).MapOut);
            Assert.ThrowsException<InvalidRangeException>(() => Graph(1, x => x[0].DenoiseVaapiFilter().Denoise(65).MapOut));
            Assert.ThrowsException<InvalidRangeException>(() => Graph(1, x => x[0].SharpnessVaapiFilter().Sharpness(-1).MapOut));
        }

        [TestMethod]
        public void Procamp()
        {
            AssertOptions("procamp_vaapi", "b=-10:s=2:c=1.5:h=90",
                x => x.ProcampVaapiFilter().Brightness(-10).Saturation(2).Contrast(1.5f).Hue(90).MapOut);
            Assert.ThrowsException<InvalidRangeException>(() => Graph(1, x => x[0].ProcampVaapiFilter().Saturation(11).MapOut));
        }

        [TestMethod]
        public void Transpose()
            => AssertOptions("transpose_vaapi", "dir=clock_flip:passthrough=portrait",
                x => x.TransposeVaapiFilter().Dir(TransposeVaapiDir.clock_flip).Passthrough(TransposeVaapiPassthrough.portrait).MapOut);

        [TestMethod]
        public void Pad()
        {
            AssertOptions("pad_vaapi", "w=iw+20:h=ih+20:x=(ow-iw)/2:y=(oh-ih)/2:color=0xFF0000FF:aspect=16/9",
                x => x.PadVaapiFilter().W("iw+20").H("ih+20").X("(ow-iw)/2").Y("(oh-ih)/2").Color(Color.Red).Aspect(new Rational(16, 9)).MapOut);
            Assert.ThrowsException<InvalidRangeException>(() => Graph(1, x => x[0].PadVaapiFilter().Aspect(new Rational(40000, 1)).MapOut));
        }

        [TestMethod]
        public void Drawbox()
        {
            AssertOptions("drawbox_vaapi", "x=10:y=20:w=iw/2:h=ih/2:color=0xFF0000FF:t=5:replace=1",
                x => x.DrawboxVaapiFilter().X(10).Y(20).W("iw/2").H("ih/2").Color(Color.Red).Thickness(5).Replace(true).MapOut);
            AssertOptions("drawbox_vaapi", "t=fill", x => x.DrawboxVaapiFilter().ThicknessFill().MapOut);
        }

        [TestMethod]
        public void Overlay()
        {
            const string options = "x=W-w-10:y=main_h-overlay_h:w=overlay_iw/2:h=-1:alpha=0.5:ts_sync_mode=nearest:eof_action=pass:shortest=1:repeatlast=0";
            static OverlayVaapiFilter Set(OverlayVaapiFilter filter)
                => filter.X("W-w-10").Y("main_h-overlay_h").W("overlay_iw/2").H("-1").Alpha(0.5f)
                    .TsSyncMode(OverlayVaapiTsSyncMode.nearest).EofAction(EofAction.Pass).Shortest(true).Repeatlast(false);

            Assert.AreEqual($"[0:v:0][1:v:0]overlay_vaapi={options}[f_0]", Graph(2, x => Set(x[0].OverlayVaapiFilter(x[1])).MapOut));
            Assert.AreEqual($"[0:v:0][1:v:0]overlay_vaapi={options}[f_0]", Graph(2, x => Set(x[1].OverlayVaapiFilterOn(x[0])).MapOut));
            Assert.ThrowsException<InvalidRangeException>(() => Graph(2, x => x[0].OverlayVaapiFilter(x[1]).Alpha(1.1f).MapOut));
        }

        [TestMethod]
        public void Hstack()
        {
            const string expected = "[0:v:0][1:v:0][2:v:0]hstack_vaapi=inputs=3:shortest=1:height=720[f_0]";
            Assert.AreEqual(expected, Graph(3, x => x[0].HstackVaapiFilter(x[1], x[2]).Shortest(true).Height(720).MapOut));
            Assert.AreEqual(expected, Graph(3, x => x.HstackVaapiFilter().Shortest(true).Height(720).MapOut));
            Assert.AreEqual(expected, Graph(3, x => x.AsEnumerable().HstackVaapiFilter().Shortest(true).Height(720).MapOut));
            Assert.ThrowsException<ArgumentException>(() => Graph(1, x => x[0].HstackVaapiFilter().MapOut));
        }

        [TestMethod]
        public void Vstack()
        {
            const string expected = "[0:v:0][1:v:0]vstack_vaapi=inputs=2:shortest=0:width=1280[f_0]";
            Assert.AreEqual(expected, Graph(2, x => x[0].VstackVaapiFilter(x[1]).Shortest(false).Width(1280).MapOut));
            Assert.AreEqual(expected, Graph(2, x => x.VstackVaapiFilter().Shortest(false).Width(1280).MapOut));
            Assert.AreEqual(expected, Graph(2, x => x.AsEnumerable().VstackVaapiFilter().Shortest(false).Width(1280).MapOut));
            Assert.ThrowsException<ArgumentException>(() => Graph(1, x => x.VstackVaapiFilter().MapOut));
            Assert.ThrowsException<InvalidRangeException>(() => Graph(2, x => x.VstackVaapiFilter().Width(65536).MapOut));
        }

        [TestMethod]
        public void Xstack()
        {
            Assert.AreEqual("[0:v:0][1:v:0]xstack_vaapi=inputs=2:layout=0_0|w0_0:fill=0xFF0000FF:shortest=1[f_0]",
                Graph(2, x => x[0].XstackVaapiFilter(x[1]).Layout("0_0|w0_0").Fill(Color.Red).Shortest(true).MapOut));
            Assert.AreEqual("[0:v:0][1:v:0][2:v:0][3:v:0]xstack_vaapi=inputs=4:grid=2x2:grid_tile_size=640x360[f_0]",
                Graph(4, x => x.XstackVaapiFilter().Grid(new Size(2, 2)).GridTileSize(new Size(640, 360)).MapOut));
            Assert.AreEqual("[0:v:0][1:v:0]xstack_vaapi=inputs=2[f_0]", Graph(2, x => x.AsEnumerable().XstackVaapiFilter().MapOut));
            Assert.ThrowsException<ArgumentException>(() => Graph(1, x => x.XstackVaapiFilter().MapOut));
        }
    }
}
