using System.Reflection;

namespace FFmpegArgs.Test.FilterOptions
{
    /// <summary>
    /// A filter class of the hand-written filter projects with its factories and setters.
    /// </summary>
    internal sealed class HandwrittenFilter
    {
        private HandwrittenFilter(Type type, IReadOnlyList<MethodInfo> factories, IEnumerable<MethodInfo> setterExtensions)
        {
            Type = type;
            Factories = factories;
            if (factories.Count == 0) throw new InvalidOperationException($"{type.Name} has no extension method that creates it");
            FilterName = Create().FilterName;
            Setters = type.GetMethods(BindingFlags.Public | BindingFlags.Instance)
                .Where(x => typeof(BaseFilter).IsAssignableFrom(x.ReturnType) && !x.IsSpecialName)
                .Concat(setterExtensions.Select(TryBind).OfType<MethodInfo>())
                .Select(x => new FilterSetter(this, x))
                .ToArray();
        }

        public Type Type { get; }
        public string FilterName { get; }
        /// <summary>
        /// The public extension methods that add this filter to a graph.
        /// </summary>
        public IReadOnlyList<MethodInfo> Factories { get; }
        public IReadOnlyList<FilterSetter> Setters { get; }

        public BaseFilter Create() => Create(Factories[0]);

        public BaseFilter Create(MethodInfo factory) => (BaseFilter)new FilterSampleArguments().Invoke(factory, null);

        public static IReadOnlyList<HandwrittenFilter> LoadAll()
        {
            Type[] types = Directory.GetFiles(AppContext.BaseDirectory, "FFmpegArgs.Filters.*.dll")
                .Where(x => !x.EndsWith("Generated.dll", StringComparison.Ordinal) && !x.EndsWith("FFmpegArgs.Filters.dll", StringComparison.Ordinal))
                .SelectMany(x => Assembly.Load(Path.GetFileNameWithoutExtension(x)).GetExportedTypes())
                .ToArray();
            MethodInfo[] extensions = GetExtensions(types.Concat(typeof(SliceThreadingExtension).Assembly.GetExportedTypes())).ToArray();
            MethodInfo[] setters = extensions
                .Where(x => x.IsGenericMethodDefinition || typeof(BaseFilter).IsAssignableFrom(x.GetParameters()[0].ParameterType))
                .ToArray();
            ILookup<Type, MethodInfo> factories = extensions.Except(setters)
                .Where(x => typeof(BaseFilter).IsAssignableFrom(x.ReturnType))
                .ToLookup(x => x.ReturnType);

            return types.Where(x => !x.IsAbstract && typeof(BaseFilter).IsAssignableFrom(x))
                .OrderBy(x => x.Name, StringComparer.Ordinal)
                .Select(x => new HandwrittenFilter(x, factories[x].ToArray(), setters))
                .ToArray();
        }

        private static IEnumerable<MethodInfo> GetExtensions(IEnumerable<Type> types)
            => types.Where(x => x.IsAbstract && x.IsSealed)
                .SelectMany(x => x.GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly))
                .Where(x => x.IsDefined(typeof(System.Runtime.CompilerServices.ExtensionAttribute), false));

        private MethodInfo? TryBind(MethodInfo extension)
        {
            if (!extension.IsGenericMethodDefinition) return extension.GetParameters()[0].ParameterType.IsAssignableFrom(Type) ? extension : null;
            try
            {
                return extension.MakeGenericMethod(Type);
            }
            catch (ArgumentException)
            {
                return null;// the filter does not meet the constraints
            }
        }
    }
}
