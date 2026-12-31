using System.Runtime.InteropServices;

namespace FFmpegArgs.Test
{
    /// <summary>
    /// Everything of <see cref="FFplayRender"/> which does not start ffplay
    /// </summary>
    [TestClass]
    public class FFplayRenderBuildTest
    {
        static FFplayArg NewVideoArg()
        {
            FFplayArg ffplayArg = new FFplayArg();
            ffplayArg.AddInput(new ImageFileInput("a.png")).First().ScaleFilter().W("160").MapOut.FpsFilter();
            return ffplayArg;
        }

        [DataTestMethod]
        [DataRow("plain", "plain")]
        [DataRow("", "\"\"")]
        [DataRow("a b", "\"a b\"")]
        [DataRow("a\tb", "\"a\tb\"")]
        [DataRow("a\"b", "\"a\\\"b\"")]
        [DataRow("C:\\dir\\", "C:\\dir\\")]
        [DataRow("C:\\my dir\\", "\"C:\\my dir\\\\\"")]
        [DataRow("a\\\"b", "\"a\\\\\\\"b\"")]
        [DataRow("a\\b c", "\"a\\b c\"")]
        public void Arguments_AreEscaped(string arg, string expected)
        {
            FFplayRender render = FFplayRender.FromArgumentsList(new FFplayRenderConfig(), "-i", arg, "-fs");
            Assert.AreEqual($"-i {expected} -fs", render.Arguments);
            CollectionAssert.AreEqual(new[] { "-i", arg, "-fs" }, render.ArgumentsList.ToArray());
        }

        [DllImport("shell32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        static extern IntPtr CommandLineToArgvW(string commandLine, out int count);

        [DllImport("kernel32.dll")]
        static extern IntPtr LocalFree(IntPtr memory);

        [TestMethod]
        public void Arguments_RoundTripThroughWindowsParser()
        {
            if (!OperatingSystem.IsWindows()) return;// the parser only exists there, see Arguments_AreEscaped

            string[] args = { "", " ", "a b", "\t", "\"", "\\", "\\\\", "\\\"", "a\\\\\"b\\", "C:\\my dir\\", "[in]drawtext=text=\\\"a b\\\"[out]", "end" };
            FFplayRender render = FFplayRender.FromArgumentsList(new FFplayRenderConfig(), args);
            IntPtr argv = CommandLineToArgvW("ffplay " + render.Arguments, out int count);
            Assert.AreNotEqual(IntPtr.Zero, argv);
            try
            {
                string[] parsed = Enumerable.Range(1, count - 1)
                    .Select(x => Marshal.PtrToStringUni(Marshal.ReadIntPtr(argv, x * IntPtr.Size))!)
                    .ToArray();
                CollectionAssert.AreEqual(args, parsed);
            }
            finally
            {
                LocalFree(argv);
            }
        }

        [TestMethod]
        public void FromArguments_UsesVf()
        {
            FFplayRender render = NewVideoArg().Render();
            CollectionAssert.AreEqual(
                new[] { "-i", "a.png", "-vst", "v:0", "-vf", "[in]scale=w=160,fps[out]" },
                render.ArgumentsList.ToArray());
            CollectionAssert.Contains(
                NewVideoArg().Render(x => x.UseFilterChain(false)).ArgumentsList.ToArray(),
                "[in]scale=w=160[f_0];[f_0]fps[out]");
        }

        [TestMethod]
        public void FilterScript_HasUniqueName_AndIsNotWrittenBeforeExecute()
        {
            static string GetPath(FFplayRender render)
            {
                List<string> args = render.ArgumentsList.ToList();
                CollectionAssert.DoesNotContain(args, "-vf");
                return args[args.IndexOf("-/vf") + 1];
            }
            FFplayArg ffplayArg = NewVideoArg();
            string first = GetPath(ffplayArg.Render(x => x.ForceUseScript()));
            string second = GetPath(ffplayArg.Render(x => x.ForceUseScript()));
            Assert.AreNotEqual(first, second);
            Assert.IsFalse(File.Exists(first));
        }

        [TestMethod]
        public void ArgumentsMaxLength_FallsBackToScript_ThenThrows()
        {
            FFplayArg ffplayArg = new FFplayArg();
            ffplayArg.AddInput(new ImageFileInput("a.png")).First().DrawTextFilter().Text(new string('a', 5000));
            FFplayRender render = ffplayArg.Render(x => x.ArgumentsMaxLength = 1000);
            CollectionAssert.Contains(render.ArgumentsList.ToArray(), "-/vf");

            Assert.ThrowsException<FFplayArgs.ProcessArgumentOutOfRangeException>(() => ffplayArg.Render(x => x.ArgumentsMaxLength = 11));
            FFplayArg noFilter = new FFplayArg();
            noFilter.AddInput(new ImageFileInput(new string('a', 100)));
            Assert.ThrowsException<FFplayArgs.ProcessArgumentOutOfRangeException>(() => noFilter.Render(x => x.ArgumentsMaxLength = 50));
            Assert.ThrowsException<FFplayArgs.ProcessArgumentOutOfRangeException>(
                () => FFplayRender.FromArguments(new string('a', 100), x => x.ArgumentsMaxLength = 50));
        }

        [TestMethod]
        public void ForceUseScript_WithoutFilter_IsIgnored()
        {
            FFplayArg ffplayArg = new FFplayArg();
            ffplayArg.AddInput(new ImageFileInput("a.png"));
            CollectionAssert.AreEqual(new[] { "-i", "a.png" }, ffplayArg.Render(x => x.ForceUseScript()).ArgumentsList.ToArray());
        }

        [TestMethod]
        public void Config_BinaryPath()
        {
            FFplayRenderConfig config = new FFplayRenderConfig();
            Assert.AreEqual("ffplay", config.FFplayBinaryPath);
            string file = typeof(FFplayRenderBuildTest).Assembly.Location;
            Assert.AreEqual(file, config.WithFFplayBinaryPath(file).FFplayBinaryPath);
            Assert.AreEqual("ffplay", config.WithFFplayBinaryPath("ffplay").FFplayBinaryPath);
            Assert.ThrowsException<FileNotFoundException>(() => config.WithFFplayBinaryPath("./not_exist/ffplay"));
            Assert.ThrowsException<ArgumentNullException>(() => config.FFplayBinaryPath = " ");
            Assert.ThrowsException<ArgumentNullException>(() => config.WithFFplayBinaryPath(null!));
        }

        [TestMethod]
        public void Config_WorkingDirectory_And_MaxLength()
        {
            FFplayRenderConfig config = new FFplayRenderConfig();
            Assert.AreEqual(Directory.GetCurrentDirectory(), config.WorkingDirectory);
            Assert.ThrowsException<DirectoryNotFoundException>(() => config.WithWorkingDirectory("./not_exist"));
            Assert.ThrowsException<ArgumentNullException>(() => config.WorkingDirectory = null!);
            config.ArgumentsMaxLength = 100;
            config.ArgumentsMaxLength = -1;
            Assert.AreEqual(-1, config.ArgumentsMaxLength);
            Assert.ThrowsException<InvalidDataException>(() => config.ArgumentsMaxLength = 10);
            Assert.ThrowsException<ArgumentNullException>(() => config.WithEnvironmentVariable("", "a"));
        }

        [TestMethod]
        public void NullArguments_Throw()
        {
            FFplayRenderConfig config = new FFplayRenderConfig();
            Action[] actions =
            {
                () => FFplayRender.FromArguments((FFplayArg)null!, config),
                () => FFplayRender.FromArguments(NewVideoArg(), (FFplayRenderConfig)null!),
                () => FFplayRender.FromArguments(NewVideoArg(), (Action<FFplayRenderConfig>)null!),
                () => FFplayRender.FromArguments((string)null!, config),
                () => FFplayRender.FromArguments("-fs", (FFplayRenderConfig)null!),
                () => FFplayRender.FromArguments("-fs", (Action<FFplayRenderConfig>)null!),
                () => FFplayRender.FromArgumentsList((FFplayRenderConfig)null!, "-fs"),
                () => FFplayRender.FromArgumentsList((Action<FFplayRenderConfig>)null!, "-fs"),
                () => FFplayRender.FromArgumentsList(config, (IEnumerable<string>)null!),
                () => FFplayRender.FromArgumentsList(x => { }, (IEnumerable<string>)null!),
                () => FFplayRender.FromArgumentsList(config, "-fs", null!),
                () => FFplayRender.FromArgumentsList(config, "-fs").WithStdInStream(null!),
            };
            for (int i = 0; i < actions.Length; i++)
                Assert.ThrowsException<ArgumentNullException>(actions[i], $"action {i}");
        }

        [TestMethod]
        public void WithStdInStream_OnlyOnce_AndNotForFFplayArg()
        {
            using MemoryStream stream = new MemoryStream();
            FFplayRender render = FFplayRender.FromArgumentsList(new FFplayRenderConfig(), "-i", "pipe:0").WithStdInStream(stream);
            Assert.ThrowsException<InvalidOperationException>(() => render.WithStdInStream(stream));
            Assert.ThrowsException<InvalidOperationException>(() => NewVideoArg().Render().WithStdInStream(stream));
        }
    }
}
