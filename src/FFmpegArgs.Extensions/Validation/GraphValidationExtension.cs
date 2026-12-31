namespace FFmpegArgs
{
    /// <summary>
    /// Opt-in, read-only validation for a fully-constructed <see cref="IFFmpegArg"/> (e.g. <c>FFmpegArg</c>).
    /// </summary>
    /// <remarks>
    /// <para>
    /// Nothing here runs automatically: <c>Render</c>/<c>GetAllArgs</c>/<c>GetFullCommandline</c>
    /// are completely unaffected. The caller must explicitly call <see cref="Validate(IFFmpegArg)"/>.
    /// The validator never mutates the graph and never changes when/whether building throws — it only
    /// <em>reads</em> the already-built graph and returns a list of <see cref="GraphValidationIssue"/>.
    /// </para>
    /// <para>
    /// Several classes of error are intentionally <strong>not</strong> checked here because the core API
    /// already prevents them earlier, before this validator could ever run:
    /// </para>
    /// <list type="bullet">
    ///   <item>
    ///     <description>
    ///     <b>Audio/video type mismatch</b> is a compile-time error. Filters are
    ///     <c>BaseFilter&lt;TIn,TOut&gt;</c> over <c>ImageMap</c>/<c>AudioMap</c> and the fluent
    ///     extensions are typed (e.g. <c>this ImageMap</c>), so an <c>AudioMap</c> cannot be fed to a
    ///     video filter. No filter takes a <c>SubtitleMap</c>.
    ///     </description>
    ///   </item>
    ///   <item>
    ///     <description>
    ///     <b>Re-using a <em>filter-output</em> map twice without a split</b> is a construction-time
    ///     throw: <c>BaseFilter</c>/<c>BaseOutput</c> reject a non-input map that is already mapped
    ///     ("Map is only one to one, except input"). So by the time you hold a fully-built graph, that
    ///     mistake cannot exist. (Re-using an <em>input</em> map is fine: ffmpeg accepts the same input stream in several filters.)
    ///     </description>
    ///   </item>
    /// </list>
    /// </remarks>
    public static class GraphValidationExtension
    {
        /// <summary>
        /// Inspect <paramref name="arg"/> read-only and return any issues found. Returns an empty list
        /// for a valid graph. This does not throw for an invalid graph and does not change build behavior.
        /// </summary>
        /// <param name="arg">The fully-constructed argument to inspect.</param>
        /// <returns>Read-only list of issues, ordered by severity (most severe first), then by code.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="arg"/> is null.</exception>
        public static IReadOnlyList<GraphValidationIssue> Validate(this IFFmpegArg arg)
        {
            if (arg == null) throw new ArgumentNullException(nameof(arg));

            List<GraphValidationIssue> issues = new List<GraphValidationIssue>();

            // Snapshot — never mutate anything.
            List<BaseInput> inputs = arg.Inputs.ToList();
            List<BaseOutput> outputs = arg.Outputs.ToList();
            List<IFilter> filters = arg.FilterGraph.Filters.ToList();

            ValidateInputsOutputs(inputs, outputs, issues);
            ValidateInputMaps(inputs, outputs, filters, issues);
            ValidateDanglingFilterOutputs(arg, filters, issues);

            return issues
                .OrderByDescending(x => x.Severity)
                .ThenBy(x => x.Code, StringComparer.Ordinal)
                .ToList();
        }

        /// <summary>
        /// No input / no output. Building the command throws "Input is empty" / "Output is empty",
        /// so flag these as errors (read-only, ahead of the throw).
        /// </summary>
        static void ValidateInputsOutputs(
            List<BaseInput> inputs,
            List<BaseOutput> outputs,
            List<GraphValidationIssue> issues)
        {
            if (inputs.Count == 0)
            {
                issues.Add(new GraphValidationIssue(
                    GraphValidationSeverity.Error,
                    "NoInput",
                    "No input was added. Building the command throws \"Input is empty\"."));
            }

            if (outputs.Count == 0)
            {
                issues.Add(new GraphValidationIssue(
                    GraphValidationSeverity.Error,
                    "NoOutput",
                    "No output was added. Building the command throws \"Output is empty\"."));
            }
        }

        /// <summary>
        /// Maps of an input which was not added. Their index is -1: ffmpeg reads <c>-map -1:s:0</c> as a map to remove,
        /// so it may leave the stream out without an error.
        /// </summary>
        static void ValidateInputMaps(
            List<BaseInput> inputs,
            List<BaseOutput> outputs,
            List<IFilter> filters,
            List<GraphValidationIssue> issues)
        {
            IEnumerable<BaseMap> usedMaps = filters.SelectMany(x => x.MapsIn)
                .Concat(outputs.SelectMany(x => x.Streams).Select(x => x.BaseMap))
                .Distinct();
            foreach (BaseMap map in usedMaps)
            {
                if (map.InputAVStream == null || inputs.Contains(map.InputAVStream.BaseInput)) continue;

                issues.Add(new GraphValidationIssue(
                    GraphValidationSeverity.Error,
                    "InputNotAdded",
                    $"The map [{map.MapName}] is used, but its input was not added. " +
                    "Add the input with AddInput and use the maps which it returns.",
                    map.MapName));
            }
        }

        /// <summary>
        /// Filter outputs that are never consumed (not fed to another filter and not mapped to a real
        /// output stream). With <c>AutoSinkUnusedMapOut == false</c> (the default) building throws
        /// "are not bind"; with auto-sink on, ffmpeg appends a nullsink/anullsink. Either way it is
        /// worth surfacing. Severity depends on whether auto-sink is enabled.
        /// </summary>
        static void ValidateDanglingFilterOutputs(
            IFFmpegArg arg,
            List<IFilter> filters,
            List<GraphValidationIssue> issues)
        {
            bool autoSink = arg.FilterGraph.AutoSinkUnusedMapOut;

            foreach (IFilter filter in filters)
            {
                foreach (BaseMap mapOut in filter.MapsOut)
                {
                    if (mapOut.IsMapped) continue;

                    if (autoSink)
                    {
                        issues.Add(new GraphValidationIssue(
                            GraphValidationSeverity.Info,
                            "DanglingFilterOutputAutoSinked",
                            $"Filter \"{filter.FilterName}\" has an unused output [{mapOut.MapName}]. " +
                            "AutoSinkUnusedMapOut is enabled, so a null sink will be appended automatically.",
                            mapOut.MapName));
                    }
                    else
                    {
                        issues.Add(new GraphValidationIssue(
                            GraphValidationSeverity.Error,
                            "DanglingFilterOutput",
                            $"Filter \"{filter.FilterName}\" has an unused output [{mapOut.MapName}]. " +
                            "Building the filtergraph throws \"are not bind\". Map it to an output, " +
                            "feed it to another filter, add a sink, or enable AutoSinkUnusedMapOut.",
                            mapOut.MapName));
                    }
                }
            }
        }
    }
}
