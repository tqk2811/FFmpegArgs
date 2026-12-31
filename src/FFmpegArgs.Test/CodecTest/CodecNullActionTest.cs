using System.Reflection;

namespace FFmpegArgs.Test.CodecTest
{
    [TestClass]
    public class CodecNullActionTest
    {
        [TestMethod]
        public void NullActionIsRejectedBeforeTheStreamChanges()
        {
            MethodInfo[] methods = typeof(ImageEncoderExtensions).Assembly.GetTypes()
                .SelectMany(x => x.GetMethods(BindingFlags.Public | BindingFlags.Static))
                .Where(x => x.IsGenericMethodDefinition && x.GetParameters().Length == 2)
                .Where(x => x.GetParameters()[1].ParameterType.Name == "Action`1")
                .ToArray();
            Assert.AreEqual(30, methods.Length);

            foreach (MethodInfo method in methods)
            {
                Type streamType = method.GetGenericArguments()[0].GetGenericParameterConstraints().Single();
                BaseOption stream = streamType.Name switch
                {
                    "ImageOutputAVStream" => new ImageFileOutput("abc", new ImageMap(new FilterGraph(), "def")).ImageStream,
                    "AudioOutputAVStream" => new AudioFileOutput("abc", new AudioMap(new FilterGraph(), "def")).AudioStream,
                    "ImageInputAVStream" => new ImageFilterGraphInput().ImageStream,
                    _ => throw new NotSupportedException(streamType.Name),
                };
                TargetInvocationException exception = Assert.ThrowsException<TargetInvocationException>(
                    () => method.MakeGenericMethod(streamType).Invoke(null, new object?[] { stream, null }), method.Name);
                Assert.IsInstanceOfType(exception.InnerException, typeof(ArgumentNullException), method.Name);
                Assert.AreEqual("action", ((ArgumentNullException)exception.InnerException!).ParamName, method.Name);
                Assert.IsFalse(stream.Options.ContainsKey("-c"), method.Name);
            }
        }
    }
}
