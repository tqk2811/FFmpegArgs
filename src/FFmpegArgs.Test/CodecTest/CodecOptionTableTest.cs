using System.Reflection;
using FFmpegArgs.Codec;
using FFmpegArgs.Cores.Streams;

namespace FFmpegArgs.Test.CodecTest
{
    /// <summary>
    /// Calls every setter of every class in FFmpegArgs.Codec and compares the option it writes with what
    /// ffmpeg 9.0 lists for that codec: option name, accepted range and enum constants.
    /// </summary>
    [TestClass]
    public class CodecOptionTableTest
    {
        public static IEnumerable<object[]> CodecTypes => typeof(BaseCodec).Assembly.GetTypes()
            .Where(x => !x.IsAbstract && typeof(BaseCodec).IsAssignableFrom(x))
            .OrderBy(x => x.Name, StringComparer.Ordinal)
            .Select(x => new object[] { x });

        [TestMethod]
        public void EveryCodecClassIsChecked()
        {
            Assert.AreEqual(31, CodecTypes.Count());
            foreach (object[] row in CodecTypes)
                Assert.AreNotEqual(0, GetSetters((Type)row[0]).Count(), row[0].ToString());
        }

        [TestMethod]
        [DynamicData(nameof(CodecTypes))]
        public void SettersMatchFFmpegHelp(Type codecType)
        {
            string kind = typeof(ICodecEncoder).IsAssignableFrom(codecType) ? "encoder" : "decoder";
            string codecName = Create(codecType).Options["-c"];
            IReadOnlyDictionary<string, FFmpegHelpOption> help = FFmpegCodecHelp.Load($"{kind}.{codecName}");

            List<string> errors = new List<string>();
            foreach (MethodInfo setter in GetSetters(codecType))
            {
                ParameterInfo parameter = setter.GetParameters().Last();
                object sample = GetSample(parameter);
                (string key, string value)? written = Invoke(codecType, setter, sample, out Exception? exception);
                if (written is null)
                {
                    errors.Add($"{setter.Name}({sample}) threw {exception!.Message}");
                    continue;
                }
                if (!help.TryGetValue(written.Value.key, out FFmpegHelpOption? option))
                {
                    errors.Add($"{setter.Name}: ffmpeg has no option '{written.Value.key}'");
                    continue;
                }

                Type type = parameter.ParameterType;
                Type? enumType = type.IsEnum ? type : type.IsArray && type.GetElementType()!.IsEnum ? type.GetElementType() : null;
                if (enumType is not null)
                    CheckEnum(codecType, setter, enumType, type.IsArray, option, errors);
                else if (type == typeof(bool))
                    CheckBool(codecType, setter, option, errors);
                else if (type != typeof(string) && !typeof(IEnumerable).IsAssignableFrom(type))
                    CheckRange(codecType, setter, type, option, errors);
                else if (option.Type != "string" && option.Type != "dictionary" && option.Type != "image_size")
                    errors.Add($"{setter.Name}: takes text but '{option.Name}' is <{option.Type}>");
            }
            if (errors.Count > 0)
                Assert.Fail($"{codecType.Name}:\n{string.Join("\n", errors)}");
        }

        private static void CheckEnum(
            Type codecType, MethodInfo setter, Type enumType, bool isArray, FFmpegHelpOption option, List<string> errors)
        {
            HashSet<long> numbers = new HashSet<long>();
            HashSet<string> names = new HashSet<string>(StringComparer.Ordinal);
            foreach (FieldInfo field in enumType.GetFields(BindingFlags.Public | BindingFlags.Static))
            {
                // Kept for older ffmpeg only, so 9.0 is expected to miss it.
                if (field.IsDefined(typeof(ObsoleteAttribute)))
                    continue;
                object member = field.GetValue(null)!;
                object argument = member;
                if (isArray)
                {
                    Array array = Array.CreateInstance(enumType, 1);
                    array.SetValue(member, 0);
                    argument = array;
                }
                (string key, string value)? written = Invoke(codecType, setter, argument, out Exception? exception);
                if (written is null)
                {
                    errors.Add($"{setter.Name}({field.Name}) threw {exception!.Message}");
                    continue;
                }
                string value = written.Value.value;
                names.Add(value);
                if (option.Constants.TryGetValue(value, out long? constant))
                {
                    if (constant.HasValue)
                        numbers.Add(constant.Value);
                }
                else if (option.Type == "string")
                {
                    // ffmpeg does not list the values of text options.
                }
                else if (!long.TryParse(value, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out long number))
                    errors.Add($"{setter.Name}({field.Name}): '{option.Name}' has no constant '{value}'");
                else if (option.Constants.Any(x => x.Value == number))
                    errors.Add($"{setter.Name}({field.Name}): writes {number} instead of the name '{option.Constants.First(x => x.Value == number).Key}'");
                else if (number < option.Min || number > option.Max)
                    errors.Add($"{setter.Name}({field.Name}): {number} is outside {option.Min}..{option.Max}");
            }
            foreach (KeyValuePair<string, long?> constant in option.Constants)
            {
                if (constant.Value.HasValue ? !numbers.Contains(constant.Value.Value) : !names.Contains(constant.Key))
                    errors.Add($"{setter.Name}: {enumType.Name} misses '{constant.Key}' ({constant.Value})");
            }
        }

        private static void CheckBool(Type codecType, MethodInfo setter, FFmpegHelpOption option, List<string> errors)
        {
            if (option.Type != "boolean" && !(option.Type == "int" && option.Min <= 0 && option.Max == 1))
                errors.Add($"{setter.Name}: takes bool but '{option.Name}' is <{option.Type}> {option.Min}..{option.Max}");
            foreach (bool flag in new[] { false, true })
            {
                string? value = Invoke(codecType, setter, flag, out _)?.value;
                if (value != (flag ? "1" : "0"))
                    errors.Add($"{setter.Name}({flag}) wrote '{value}'");
            }
        }

        private static void CheckRange(Type codecType, MethodInfo setter, Type type, FFmpegHelpOption option, List<string> errors)
        {
            if (option.Min is null || option.Max is null)
            {
                errors.Add($"{setter.Name}: takes {type.Name} but '{option.Name}' is <{option.Type}> without a range");
                return;
            }
            double min = option.Min.Value;
            double max = option.Max.Value;
            double tolerance = option.IsMaxRounded ? max * 1e-5 : 0;
            Expect(min, true);
            Expect(max - tolerance, true);
            Expect(min - 1, false);
            Expect(max + tolerance + 1, false);

            void Expect(double number, bool isAccepted)
            {
                object argument;
                if (type == typeof(float))
                {
                    argument = (float)number;
                    if (!isAccepted && ((float)number == (float)min || (float)number == (float)max))
                        return;
                }
                else if (type == typeof(double))
                {
                    argument = number;
                    if (!isAccepted && (number == min || number == max))
                        return;
                }
                else if (type == typeof(int))
                {
                    if (number < int.MinValue || number > int.MaxValue)
                        return;// the parameter type already limits it
                    argument = (int)number;
                }
                else
                    throw new NotSupportedException($"{setter.Name}: add {type.Name} to this test");

                bool accepted = Invoke(codecType, setter, argument, out _) is not null;
                if (accepted != isAccepted)
                    errors.Add($"{setter.Name}({argument}) was {(accepted ? "accepted" : "rejected")} but '{option.Name}' is {min}..{max}");
            }
        }

        private static object GetSample(ParameterInfo parameter)
        {
            Type type = parameter.ParameterType;
            if (type == typeof(string)) return "abc";
            if (type == typeof(bool)) return true;
            if (type == typeof(IReadOnlyDictionary<string, string>)) return new Dictionary<string, string> { ["a"] = "1" };
            if (type.IsEnum) return type.GetFields(BindingFlags.Public | BindingFlags.Static).First(x => !x.IsDefined(typeof(ObsoleteAttribute))).GetValue(null)!;
            if (type.IsArray)
            {
                Array array = Array.CreateInstance(type.GetElementType()!, 1);
                array.SetValue(Enum.GetValues(type.GetElementType()!).GetValue(0), 0);
                return array;
            }
            // Any number both sides accept will do here, CheckRange tests the limits.
            foreach (int number in new[] { 1, 0, -1, 3 })
            {
                object argument = Convert.ChangeType(number, type, CultureInfo.InvariantCulture);
                if (Invoke(parameter.Member.ReflectedType!, (MethodInfo)parameter.Member, argument, out _) is not null)
                    return argument;
            }
            return Convert.ChangeType(0, type, CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// Instance methods of the class, plus the libx264 options that are extension methods on its interface.
        /// </summary>
        private static IEnumerable<MethodInfo> GetSetters(Type codecType)
        {
            IEnumerable<MethodInfo> instance = codecType
                .GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
                .Where(x => !x.IsSpecialName);
            IEnumerable<MethodInfo> extension = typeof(ImageEncoderExtensions)
                .GetMethods(BindingFlags.Public | BindingFlags.Static)
                .Where(x => x.IsGenericMethodDefinition)
                .Where(x => x.GetGenericArguments()[0].GetGenericParameterConstraints()
                    .All(constraint => constraint.IsAssignableFrom(codecType)))
                .Select(x => x.MakeGenericMethod(codecType));
            // Obsolete setters write options that ffmpeg 9.0 has removed.
            return instance.Concat(extension).Where(x => !x.IsDefined(typeof(ObsoleteAttribute)));
        }

        private static (string key, string value)? Invoke(Type codecType, MethodInfo setter, object argument, out Exception? exception)
        {
            exception = null;
            if (!typeof(BaseCodec).IsAssignableFrom(codecType))// extension methods are declared in a static class
                codecType = setter.GetGenericArguments()[0];
            BaseCodec codec = Create(codecType);
            string[] before = codec.Options.Keys.ToArray();
            try
            {
                if (setter.IsStatic)
                    setter.Invoke(null, new object[] { codec, argument });
                else
                    setter.Invoke(codec, new object[] { argument });
            }
            catch (TargetInvocationException ex)
            {
                exception = ex.InnerException;
                return null;
            }
            KeyValuePair<string, string> option = codec.Options.Single(x => !before.Contains(x.Key));
            return (option.Key, option.Value);
        }

        private static BaseCodec Create(Type codecType)
        {
            Type streamType = codecType.GetConstructors().Single().GetParameters().Single().ParameterType;
            object stream;
            if (streamType == typeof(ImageOutputAVStream))
                stream = new ImageFileOutput("abc", new ImageMap(new FilterGraph(), "def")).ImageStream;
            else if (streamType == typeof(AudioOutputAVStream))
                stream = new AudioFileOutput("abc", new AudioMap(new FilterGraph(), "def")).AudioStream;
            else if (streamType == typeof(ImageInputAVStream))
                stream = new ImageFilterGraphInput().ImageStream;
            else
                throw new NotSupportedException(streamType.Name);
            return (BaseCodec)Activator.CreateInstance(codecType, stream)!;
        }
    }
}
