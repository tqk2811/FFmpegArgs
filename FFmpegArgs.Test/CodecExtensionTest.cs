using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FFmpegArgs.Test
{
    [TestClass]
    public class CodecExtensionTest
    {
        [TestMethod]
        public void Libx265_OptionMethods_CanBeFollowedBySetOption()
        {
            ImageFileOutput output = new ImageFileOutput("abc", new ImageMap(new FilterGraph(), "def"));
            output.ImageStream.Hevc_libx265_Codec().Crf(20).Preset("slow").SetOption("-tag", "hvc1").Tune("grain");
            Assert.AreEqual("20", output.ImageStream.Options["-crf"]);
            Assert.AreEqual("hvc1", output.ImageStream.Options["-tag"]);
            Assert.AreEqual("grain", output.ImageStream.Options["-tune"]);
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidException))]
        public void TestThrowEncoding()
        {
            ImageFilterGraphInput imageFilterGraphInput = new ImageFilterGraphInput();//decoding image
            imageFilterGraphInput.ImageStream.Codec(Codecs.ljpeg);//.EVI.S //image
        }
        [TestMethod]
        [ExpectedException(typeof(InvalidException))]
        public void TestThrowDecoing()
        {
            ImageFileOutput imageFileOutput = new ImageFileOutput("abc", new ImageMap(new FilterGraph(), "def"));
            imageFileOutput.ImageStream.Codec(Codecs.idf);//D.VI..
        }
        [TestMethod]
        [ExpectedException(typeof(InvalidException))]
        public void TestThrowAudio()
        {
            AudioFilterGraphInput audioFilterGraphInput = new AudioFilterGraphInput();
            audioFilterGraphInput.AudioStream.Codec(Codecs.idf);//D.VI..
        }
        [TestMethod]
        [ExpectedException(typeof(InvalidException))]
        public void TestThrowImage()
        {
            ImageFileOutput imageFileOutput = new ImageFileOutput("abc", new ImageMap(new FilterGraph(), "def"));
            imageFileOutput.ImageStream.Codec(Codecs.aac);//DEAIL.
        }

        [TestMethod]
        public void TestNotThrow()
        {
            ImageFilterGraphInput imageFilterGraphInput = new ImageFilterGraphInput();
            imageFilterGraphInput.ImageStream.Codec(Codecs.idf);//D.VI..
        }
    }
}
