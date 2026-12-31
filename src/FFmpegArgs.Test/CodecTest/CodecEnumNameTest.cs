namespace FFmpegArgs.Test.CodecTest
{
    /// <summary>
    /// What <see cref="CodecOptionTableTest"/> cannot see: undefined values and members only older ffmpeg has.
    /// </summary>
    [TestClass]
    public class CodecEnumNameTest
    {
        [TestMethod]
        public void EnumIsWrittenByName()
        {
            ImageFileOutput output = CreateOutput();
            output.ImageStream.Hevc_nvenc_Codec(x => x
                .Preset(Hevc_nvenc_Preset.p5)
                .Level(Hevc_nvenc_Level.Level_5_1));

            Assert.AreEqual("p5", output.ImageStream.Options["-preset"]);
            Assert.AreEqual("5.1", output.ImageStream.Options["-level"]);
        }

        [TestMethod]
        public void Av1AmfLevelAutoIsNotLevel20()
        {
            ImageFileOutput output = CreateOutput();
            output.ImageStream.Av1_amf_Codec().Level(Av1_amf_Level.auto);
            Assert.AreEqual("auto", output.ImageStream.Options["-level"]);

            output.ImageStream.Av1_amf_Codec().Level(Av1_amf_Level.Level_2_0);
            Assert.AreEqual("2.0", output.ImageStream.Options["-level"]);
        }

        [TestMethod]
        public void UndefinedValueIsRejected()
        {
            InvalidRangeException exception = Assert.ThrowsException<InvalidRangeException>(
                () => CreateOutput().ImageStream.H264_nvenc_Codec().Preset((H264_nvenc_Preset)99));

            StringAssert.Contains(exception.Message, "99");
            StringAssert.Contains(exception.Message, nameof(H264_nvenc_Preset));
            StringAssert.Contains(exception.Message, "-preset");
        }

#pragma warning disable CS0618 // The obsolete members still have to work with ffmpeg 8
        [TestMethod]
        public void ObsoleteMembersKeepTheirName()
        {
            ImageFileOutput output = CreateOutput();
            output.ImageStream.H264_nvenc_Codec()
                .Preset(H264_nvenc_Preset.llhq)
                .Rc(H264_nvenc_RateControl.cbr);
            Assert.AreEqual("llhq", output.ImageStream.Options["-preset"]);
            Assert.AreEqual("cbr", output.ImageStream.Options["-rc"]);

            // ffmpeg 8 gives cbr_hq, cbr_ld_hq and ll_2pass_size one number, any of the three names will do.
            output.ImageStream.H264_nvenc_Codec().Rc(H264_nvenc_RateControl.cbr_hq);
            CollectionAssert.Contains(
                new[] { "cbr_hq", "cbr_ld_hq", "ll_2pass_size" }, output.ImageStream.Options["-rc"]);
        }
#pragma warning restore CS0618

        private static ImageFileOutput CreateOutput()
            => new ImageFileOutput("abc", new ImageMap(new FilterGraph(), "def"));
    }
}
