using FFmpegArgs.Filters.Generated;
using System.Threading.Tasks;

namespace FFmpegArgs.Test
{
    /// <summary>
    /// Everything of <see cref="FFmpegRender"/> which does not need ffmpeg
    /// </summary>
    [TestClass]
    public class FFmpegRenderBuildTest
    {
        string _directory = string.Empty;

        [TestInitialize]
        public void CreateDirectory()
            => _directory = Directory.CreateDirectory(Path.Combine(Path.GetTempPath(), $"ffmpeg test {Guid.NewGuid():N}")).FullName;

        [TestCleanup]
        public void DeleteDirectory() => Directory.Delete(_directory, true);

        static FFmpegArg NewArg(string? text = null)
        {
            FFmpegArg ffmpegArg = new FFmpegArg();
            ImageMap image = ffmpegArg.AddImagesInput(new ImageFileInput("a.png")).First().HflipFilterGen().MapOut;
            image = text is null ? image.VflipFilterGen().MapOut : image.DrawTextFilter().Text(text).MapOut;
            ffmpegArg.AddOutput(new ImageFileOutput("b.png", image));
            return ffmpegArg;
        }

        static string GetScriptPath(FFmpegRender render)
        {
            List<string> args = render.ArgumentsList.ToList();
            CollectionAssert.DoesNotContain(args, "-filter_complex");
            return args[args.IndexOf("-/filter_complex") + 1];
        }

        #region Config
        [TestMethod]
        public void Config_BinaryPath()
        {
            FFmpegRenderConfig config = new FFmpegRenderConfig();
            Assert.AreEqual("ffmpeg", config.FFmpegBinaryPath);
            string file = typeof(FFmpegRenderBuildTest).Assembly.Location;
            Assert.AreEqual(file, config.WithFFmpegBinaryPath(file).FFmpegBinaryPath);
            Assert.AreEqual("ffmpeg", config.WithFFmpegBinaryPath("ffmpeg").FFmpegBinaryPath);
            Assert.ThrowsException<FileNotFoundException>(() => config.WithFFmpegBinaryPath("./not_exist/ffmpeg"));
            Assert.ThrowsException<ArgumentNullException>(() => config.FFmpegBinaryPath = " ");
            Assert.ThrowsException<ArgumentNullException>(() => config.WithFFmpegBinaryPath(null!));
        }

        [TestMethod]
        public void Config_ArgumentsMaxLength_CanBeResetToUnlimited()
        {
            FFmpegRenderConfig config = new FFmpegRenderConfig() { ArgumentsMaxLength = 100 };
            config.ArgumentsMaxLength = -1;
            Assert.AreEqual(-1, config.ArgumentsMaxLength);
            Assert.ThrowsException<InvalidDataException>(() => config.ArgumentsMaxLength = 10);
            Assert.ThrowsException<InvalidDataException>(() => config.ArgumentsMaxLength = -2);
        }

        [TestMethod]
        public void ArgumentsMaxLength_DefaultIsTheLimitOfTheSystem()
        {
            int expected = OperatingSystem.IsWindows() ? 32766 : -1;
            Assert.AreEqual(expected, new FFmpegRenderConfig().ArgumentsMaxLength);
            Assert.AreEqual(expected, new FFplayRenderConfig().ArgumentsMaxLength);
        }

        [TestMethod]
        public void ArgumentsMaxLength_CountsBinaryPathSpacesAndQuotes()
        {
            string[] args = { "-nostdin", "-i", "a b", "c" };
            int length = "\"ffmpeg\" -nostdin -i \"a b\" c".Length;
            FFmpegRender.FromArgumentsList(x => x.ArgumentsMaxLength = length, args);
            FFmpegRender.FromArguments("-nostdin -i \"a b\" c", x => x.ArgumentsMaxLength = length);
            FFplayRender.FromArgumentsList(x => x.ArgumentsMaxLength = length, args);
            Assert.ThrowsException<FFmpegArgs.Executes.Exceptions.ProcessArgumentOutOfRangeException>(
                () => FFmpegRender.FromArgumentsList(x => x.ArgumentsMaxLength = length - 1, args));
            Assert.ThrowsException<FFmpegArgs.Executes.Exceptions.ProcessArgumentOutOfRangeException>(
                () => FFmpegRender.FromArguments("-nostdin -i \"a b\" c", x => x.ArgumentsMaxLength = length - 1));
            Assert.ThrowsException<FFplayArgs.ProcessArgumentOutOfRangeException>(
                () => FFplayRender.FromArgumentsList(x => x.ArgumentsMaxLength = length - 1, args));
        }

        [TestMethod]
        public void ArgumentsMaxLength_FallsBackToScript()
        {
            FFmpegRender render = NewArg(new string('a', 40000)).Render(x => x.ArgumentsMaxLength = 32766);
            Assert.IsTrue(Path.IsPathRooted(GetScriptPath(render)));
        }

        [TestMethod]
        public void NullArguments_Throw()
        {
            FFmpegRenderConfig config = new FFmpegRenderConfig();
            Action[] actions =
            {
                () => FFmpegRender.FromArguments((IFFmpegArg)null!, config),
                () => FFmpegRender.FromArguments(NewArg(), (FFmpegRenderConfig)null!),
                () => FFmpegRender.FromArguments(NewArg(), (Action<FFmpegRenderConfig>)null!),
                () => FFmpegRender.FromArguments((string)null!, config),
                () => FFmpegRender.FromArguments("-version", (FFmpegRenderConfig)null!),
                () => FFmpegRender.FromArguments("-version", (Action<FFmpegRenderConfig>)null!),
                () => FFmpegRender.FromArgumentsList((FFmpegRenderConfig)null!, "-version"),
                () => FFmpegRender.FromArgumentsList((Action<FFmpegRenderConfig>)null!, "-version"),
                () => FFmpegRender.FromArgumentsList((Action<FFmpegRenderConfig>)null!, new List<string>() { "-version" }),
                () => FFmpegRender.FromArgumentsList(config, "-version", null!),
            };
            for (int i = 0; i < actions.Length; i++)
                Assert.ThrowsException<ArgumentNullException>(actions[i], $"action {i}");
        }
        #endregion

        #region Filter script
        [TestMethod]
        public void FilterScriptName_ValidatesTheNewValue()
        {
            FFmpegRenderConfig config = new FFmpegRenderConfig();
            Assert.ThrowsException<ArgumentException>(() => config.FilterScriptName = "");
            Assert.ThrowsException<ArgumentException>(() => config.FilterScriptName = " ");
            Assert.ThrowsException<ArgumentNullException>(() => config.WithFilterScriptName(null!));
            config.FilterScriptName = "a.txt";
            Assert.AreEqual("a.txt", config.FilterScriptName);
            config.FilterScriptName = null;// back to a temporary file
            Assert.IsNull(config.FilterScriptName);
        }

        [TestMethod]
        public void FilterScript_Default_IsUnique_AndNotWrittenBeforeExecute()
        {
            FFmpegArg ffmpegArg = NewArg();
            string first = GetScriptPath(ffmpegArg.Render(x => x.WithWorkingDirectory(_directory).IsForceUseScript = true));
            string second = GetScriptPath(ffmpegArg.Render(x => x.WithWorkingDirectory(_directory).IsForceUseScript = true));
            Assert.AreNotEqual(first, second);
            Assert.IsTrue(Path.IsPathRooted(first));
            Assert.IsFalse(File.Exists(first));
            Assert.AreEqual(0, Directory.GetFileSystemEntries(_directory).Length);
        }

        [DataTestMethod]
        [DataRow(false, DisplayName = "sync")]
        [DataRow(true, DisplayName = "async")]
        public async Task FilterScript_ProcessDoesNotStart_TemporaryFileIsDeleted_NamedFileIsKept(bool isAsync)
        {
            string binary = Path.Combine(_directory, "not a program.exe");
            File.WriteAllText(binary, string.Empty);

            async Task<string> Execute(Action<FFmpegRenderConfig> configure)
            {
                FFmpegRender render = NewArg().Render(x =>
                {
                    x.WithFFmpegBinaryPath(binary).WithWorkingDirectory(_directory).IsForceUseScript = true;
                    configure(x);
                });
                await Assert.ThrowsExceptionAsync<System.ComponentModel.Win32Exception>(
                    async () => _ = isAsync ? await render.ExecuteAsync() : render.Execute());
                return Path.Combine(_directory, GetScriptPath(render));
            }

            Assert.IsFalse(File.Exists(await Execute(x => { })));
            string named = await Execute(x => x.FilterScriptName = "named.txt");
            Assert.AreEqual(Path.Combine(_directory, "named.txt"), named);
            Assert.AreEqual("[0:v:0]hflip,vflip[f_1]", File.ReadAllText(named));
        }

        [TestMethod]
        public void FilterScript_RespectsUseFilterChain()
        {
            string binary = Path.Combine(_directory, "not a program.exe");
            File.WriteAllText(binary, string.Empty);
            FFmpegRender render = NewArg().Render(x => x.WithFFmpegBinaryPath(binary).WithWorkingDirectory(_directory)
                .WithFilterScriptName("fs.txt", true).UseFilterChain(false));
            Assert.ThrowsException<System.ComponentModel.Win32Exception>(() => render.Execute());
            Assert.AreEqual(
                $"[0:v:0]hflip[f_0];{Environment.NewLine}[f_0]vflip[f_1]",
                File.ReadAllText(Path.Combine(_directory, "fs.txt")));
        }

        [TestMethod]
        public void ForceUseScript_WithoutFilter_IsIgnored()
        {
            FFmpegArg ffmpegArg = new FFmpegArg();
            ffmpegArg.AddOutput(new ImageFileOutput("b.png", ffmpegArg.AddImagesInput(new ImageFileInput("a.png")).First()));
            FFmpegRender render = ffmpegArg.Render(x => x.IsForceUseScript = true);
            CollectionAssert.AreEqual(ffmpegArg.GetFullCommandline().ToArray(), render.ArgumentsList.ToArray());
            Assert.ThrowsException<FFmpegArgs.Executes.Exceptions.ProcessArgumentOutOfRangeException>(() => ffmpegArg.Render(x => x.ArgumentsMaxLength = 11));
        }
        #endregion
    }
}
