using FFmpegArgs.Executes.Exceptions;

namespace FFmpegArgs.Test.ProcessTest
{
    [TestClass]
    public class OutputExistsTest
    {
        const string ExistingText = "existing";

        string _file = string.Empty;

        [TestInitialize]
        public void CreateFile()
        {
            _file = Path.GetFullPath($"{nameof(OutputExistsTest)} it's {Guid.NewGuid():N}.mkv");
            File.WriteAllText(_file, ExistingText);
        }

        [TestCleanup]
        public void DeleteFile() => File.Delete(_file);

        FFmpegRenderResult Run(FFmpegArg ffmpegArg, bool isAsync)
        {
            ImageMap image = ffmpegArg.AddImagesInput(new ImageFilterGraphInput(x => x.ColorFilter().Size(new Size(64, 64)))).First();
            ffmpegArg.AddOutput(new ImageFileOutput(_file, image).Duration(TimeSpan.FromSeconds(0.2)));
            return HardTimeout.Execute(ffmpegArg.Render(), isAsync);
        }

        [DataTestMethod]
        [DataRow(false, null, DisplayName = "sync")]
        [DataRow(true, null, DisplayName = "async")]
        [DataRow(false, "level+info", DisplayName = "with level prefix")]
        [DataRow(false, "datetime+level+error", DisplayName = "with time prefix")]
        public void WithoutOverWrite_KeepsTheFile_AndThrows(bool isAsync, string logLevel)
        {
            FFmpegArg ffmpegArg = new FFmpegArg(overWriteOutput: false);
            if (logLevel != null) ffmpegArg.SetOption("-loglevel", logLevel);

            FFmpegRenderResult result = Run(ffmpegArg, isAsync);

            Assert.AreEqual(0, result.ExitCode);
            FFmpegOutputExistsException exception = Assert.ThrowsException<FFmpegOutputExistsException>(
                () => result.EnsureSuccess(), string.Join(Environment.NewLine, result.ErrorDatas));
            Assert.AreEqual(_file, exception.FilePath);
            Assert.AreEqual(ExistingText, File.ReadAllText(_file));
        }

        [TestMethod]
        public void OverWrite_ReplacesTheFile()
        {
            Run(new FFmpegArg(overWriteOutput: true), false).EnsureSuccess();

            Assert.IsTrue(new FileInfo(_file).Length > ExistingText.Length);
            Assert.AreNotEqual(ExistingText, File.ReadAllText(_file));
        }

        /// <summary>
        /// The documented limit of EnsureSuccess: ffmpeg does not write its message at this level
        /// </summary>
        [TestMethod]
        public void QuietLogLevel_IsNotDetected()
        {
            Run(new FFmpegArg().LogLevel(LogLevel.quiet), false).EnsureSuccess();
            Assert.AreEqual(ExistingText, File.ReadAllText(_file));
        }
    }
}
