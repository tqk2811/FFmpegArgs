using System.Reflection;

namespace FFmpegArgs.Test.FilterOptions
{
    /// <summary>
    /// A public method that sets options of a hand-written filter: a member of the filter, or a generic extension
    /// of one of its interfaces such as <see cref="ISliceThreading"/>.
    /// </summary>
    internal sealed class FilterSetter
    {
        private readonly MethodInfo _method;
        private readonly HandwrittenFilter _filter;

        public FilterSetter(HandwrittenFilter filter, MethodInfo method)
        {
            _filter = filter;
            _method = method;
        }

        public string Name => _method.Name;
        public MethodInfo Method => _method;
        /// <summary>
        /// The parameters without the "this" of an extension.
        /// </summary>
        public ParameterInfo[] Parameters => _method.GetParameters().Skip(_method.IsStatic ? 1 : 0).ToArray();

        public override string ToString() => $"{_filter.Type.Name}.{Name}({string.Join(", ", Parameters.Select(x => x.ParameterType.Name))})";

        /// <summary>
        /// Calls the setter on a new filter and returns only the options written by that call.
        /// </summary>
        public IReadOnlyDictionary<string, string> CallWithSamples()
        {
            BaseFilter filter = CreateFilterWithoutOptions();
            new FilterSampleArguments().Invoke(_method, _method.IsStatic ? null : filter, _method.IsStatic ? filter : null);
            return filter.Options;
        }

        /// <inheritdoc cref="CallWithSamples"/>
        public IReadOnlyDictionary<string, string> Call(params object[] arguments)
        {
            BaseFilter filter = CreateFilterWithoutOptions();
            try
            {
                _method.Invoke(_method.IsStatic ? null : filter, _method.IsStatic ? new object[] { filter }.Concat(arguments).ToArray() : arguments);
            }
            catch (TargetInvocationException ex)
            {
                System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(ex.InnerException!).Throw();
            }
            return filter.Options;
        }

        private BaseFilter CreateFilterWithoutOptions()
        {
            BaseFilter filter = _filter.Create();
            ((Dictionary<string, string>)filter.Options).Clear();
            return filter;
        }
    }
}
