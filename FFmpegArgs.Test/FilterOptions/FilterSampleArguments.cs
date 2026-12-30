using System.Reflection;

namespace FFmpegArgs.Test.FilterOptions
{
    /// <summary>
    /// Makes argument values for calling filter factories and setters by reflection.
    /// </summary>
    internal sealed class FilterSampleArguments
    {
        /// <summary>
        /// Tried in this order until the method does not throw a range error.
        /// </summary>
        private static readonly double[] _numbers = { 1, 0, 2, 0.5, 3, 4, 9, 10, 16, 20, 0.05, 0.001, 50, 100, 200, 1000, 5000, 20000, 48000, -1, -10, -30, -60, -100 };

        private readonly FilterGraph _graph = new FilterGraph();

        public static bool IsNumber(Type type) => Type.GetTypeCode(type) is >= TypeCode.SByte and <= TypeCode.Decimal && !type.IsEnum;

        /// <summary>
        /// Calls <paramref name="method"/> with sample values.
        /// </summary>
        /// <exception cref="NotSupportedException">No sample value is accepted.</exception>
        public object Invoke(MethodInfo method, object? instance, object? firstArgument = null)
        {
            Exception? last = null;
            foreach (double number in _numbers)
            {
                object?[] args = method.GetParameters()
                    .Select((p, i) => i == 0 && firstArgument is not null ? firstArgument : Create(p.ParameterType, number))
                    .ToArray();
                try
                {
                    return method.Invoke(instance, args)!;
                }
                catch (TargetInvocationException ex)
                {
                    last = ex.InnerException;
                    if (!method.GetParameters().Any(p => UsesNumber(p.ParameterType))) break;
                }
            }
            throw new NotSupportedException($"No sample value works for {method.DeclaringType!.Name}.{method.Name}: {last!.GetType().Name} {last.Message}");
        }

        private static bool UsesNumber(Type type)
        {
            type = Nullable.GetUnderlyingType(type) ?? type;
            return IsNumber(type) || (type.IsArray && IsNumber(type.GetElementType()!))
                || type == typeof(ExpressionValue) || type == typeof(Rational) || type == typeof(TimeSpan);
        }

        private object? Create(Type type, double number)
        {
            type = Nullable.GetUnderlyingType(type) ?? type;
            if (type.IsInstanceOfType(_graph)) return _graph;
            if (type == typeof(ImageMap) || type == typeof(BaseMap)) return _graph.ColorFilter().MapOut;
            if (type == typeof(AudioMap)) return FFmpegArgs.Filters.AudioSources.AnullsrcFilterExtensions.AnullsrcFilter(_graph).MapOut;
            if (type == typeof(string)) return "1";
            if (type == typeof(bool)) return true;
            if (type == typeof(TimeSpan)) return TimeSpan.FromSeconds(number);
            if (type == typeof(Size)) return new Size(64, 64);
            if (type == typeof(Color)) return Color.Red;
            if (type == typeof(Rational)) return new Rational((int)number, 1);
            if (type == typeof(ExpressionValue)) return new ExpressionValue(number);
            if (type == typeof(SubtitleStyleConfig)) return new SubtitleStyleConfig() { Fontname = "Arial" };
            if (type.IsEnum) return Enum.GetValues(type).GetValue(0);
            if (IsNumber(type)) return ToNumber(type, number);

            Type? element = type.IsArray ? type.GetElementType() : type.IsGenericType ? type.GetGenericArguments()[0] : null;
            if (element is not null)
            {
                Array array = Array.CreateInstance(element, 2);
                array.SetValue(Create(element, number), 0);
                array.SetValue(Create(element, number), 1);
                if (type.IsInstanceOfType(array)) return array;
            }
            ConstructorInfo? constructor = type.GetConstructors().OrderByDescending(x => x.GetParameters().Length).FirstOrDefault();
            if (constructor is not null)
                return constructor.Invoke(constructor.GetParameters().Select(x => Create(x.ParameterType, number)).ToArray());
            throw new NotSupportedException($"No sample value for {type}");
        }

        /// <summary>
        /// Converts and clamps, so that a limit like INT_MAX printed for a float option can be passed.
        /// </summary>
        public static object ToNumber(Type type, double number)
        {
            if (type == typeof(double)) return number;
            if (type == typeof(float)) return (float)number;
            if (type == typeof(decimal)) return (decimal)number;
            double min = Convert.ToDouble(type.GetField("MinValue")!.GetValue(null), CultureInfo.InvariantCulture);
            double max = Convert.ToDouble(type.GetField("MaxValue")!.GetValue(null), CultureInfo.InvariantCulture);
            if (number >= max) return type.GetField("MaxValue")!.GetValue(null)!;
            if (number <= min) return type.GetField("MinValue")!.GetValue(null)!;
            return Convert.ChangeType(Math.Round(number), type, CultureInfo.InvariantCulture);
        }
    }
}
