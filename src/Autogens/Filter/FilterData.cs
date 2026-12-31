using System;
using System.Collections.Generic;
using System.Linq;

namespace Autogens.Filter
{
    /// <summary>
    /// An option of a filter, from "ffmpeg -h filter=".
    /// </summary>
    internal class FilterData
    {
        public required string Name { get; init; }
        /// <summary>
        /// Type of the option, or of its items when <see cref="IsArray"/>
        /// </summary>
        public required string Type { get; init; }
        public required bool IsArray { get; init; }
        /// <summary>
        /// libavutil\opt.h
        /// EDFVASXRBTP
        /// E               AV_OPT_FLAG_ENCODING_PARAM
        ///  D              AV_OPT_FLAG_DECODING_PARAM
        ///   F             AV_OPT_FLAG_FILTERING_PARAM
        ///    V            AV_OPT_FLAG_VIDEO_PARAM
        ///     A           AV_OPT_FLAG_AUDIO_PARAM
        ///      S          AV_OPT_FLAG_SUBTITLE_PARAM
        ///       X         AV_OPT_FLAG_EXPORT
        ///        R        AV_OPT_FLAG_READONLY
        ///         B       AV_OPT_FLAG_BSF_PARAM
        ///          T      AV_OPT_FLAG_RUNTIME_PARAM
        ///           P     AV_OPT_FLAG_DEPRECATED
        /// </summary>
        public required string Flag { get; init; }
        public required string Description { get; init; }
        public required string Line { get; init; }
        public string? Min { get; init; }
        public string? Max { get; init; }
        public List<FilterConst> Consts { get; } = new List<FilterConst>();

        /// <summary>
        /// ffmpeg only exports the value, setting it is an error.
        /// </summary>
        public bool IsReadOnly => Flag[7] == 'R';

        /// <summary>
        /// Throws when the option has no range, a number option always has one.
        /// </summary>
        public (string Min, string Max) GetRange()
            => (Min ?? throw new InvalidOperationException($"No range: {Line}"), Max ?? throw new InvalidOperationException($"No range: {Line}"));

        /// <summary>
        /// ffmpeg declares an alias as a second option, identical but for the name.
        /// </summary>
        public bool IsShortAliasOf(FilterData other)
            => Name.Length < other.Name.Length
                && other.Name.StartsWith(Name, StringComparison.Ordinal)
                && Type == other.Type
                && IsArray == other.IsArray
                && Flag == other.Flag
                && Description == other.Description
                && Consts.SequenceEqual(other.Consts);
    }
}
