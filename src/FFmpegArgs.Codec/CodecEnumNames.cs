using System.Diagnostics.CodeAnalysis;
using System.Reflection;

namespace FFmpegArgs.Codec
{
    /// <summary>
    /// Writes enum options with the constant name ffmpeg uses, never with its number: ffmpeg renumbers constants
    /// between versions (<c>p4</c> of nvenc is 15 in 8.0 and 6 in 9.0) while the names stay the same.
    /// </summary>
    internal static class CodecEnumNames
    {
        /// <summary>
        /// Set an option to the name of <paramref name="value"/>.
        /// </summary>
        /// <exception cref="InvalidRangeException"></exception>
        public static T SetOptionEnum<T, [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicFields)] TEnum>(this T baseOption, string key, TEnum value)
            where T : BaseOption
            where TEnum : struct, Enum
            => baseOption.SetOption(key, GetName(key, value));

        /// <summary>
        /// The text of <see cref="NameAttribute"/> when the member has one, otherwise the member name.
        /// </summary>
        /// <exception cref="InvalidRangeException"></exception>
        public static string GetName<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicFields)] TEnum>(string key, TEnum value)
            where TEnum : struct, Enum
            => Cache<TEnum>.Names.TryGetValue(value, out string? name)
                ? name
                : throw new InvalidRangeException(
                    $"'{value}' is not a value of {typeof(TEnum).Name}. Use SetOption(\"{key}\", ...) to write a value that enum does not have");

        private static class Cache<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicFields)] TEnum> where TEnum : struct, Enum
        {
            public static readonly IReadOnlyDictionary<TEnum, string> Names = Build();

            private static Dictionary<TEnum, string> Build()
            {
                Dictionary<TEnum, string> names = new Dictionary<TEnum, string>();
                // Members sharing a value are aliases in ffmpeg too, prefer one that is not obsolete.
                foreach (FieldInfo field in typeof(TEnum).GetFields(BindingFlags.Public | BindingFlags.Static)
                    .OrderBy(x => x.IsDefined(typeof(ObsoleteAttribute), false)))
                {
                    TEnum value = (TEnum)field.GetValue(null)!;
                    if (!names.ContainsKey(value))
                        names.Add(value, field.GetCustomAttribute<NameAttribute>()?.Name ?? field.Name);
                }
                return names;
            }
        }
    }
}
