namespace FFmpegArgs.Cores.Attributes
{
    /// <summary>
    /// 
    /// </summary>
    public static class AttributeExtensions
    {
        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="TAttribute"></typeparam>
        /// <param name="value"></param>
        /// <returns></returns>
#if NET5_0_OR_GREATER
        [System.Diagnostics.CodeAnalysis.UnconditionalSuppressMessage("Trimming", "IL2075",
            Justification = "The trimmer and NativeAOT keep the fields of an enum that is used. FFmpegArgs.Test.Aot checks it.")]
#endif
        public static TAttribute GetEnumAttribute<TAttribute>(this Enum value) where TAttribute : Attribute
        {
            var enumType = value.GetType();
            var name = Enum.GetName(enumType, value)
                ?? throw new ArgumentOutOfRangeException(nameof(value), value, $"The value is not a member of {enumType.Name}");
            return enumType.GetField(name)?.GetCustomAttributes(false).OfType<TAttribute>().SingleOrDefault()
                ?? throw new InvalidOperationException($"{enumType.Name}.{name} has no {typeof(TAttribute).Name}");
        }
    }
}
