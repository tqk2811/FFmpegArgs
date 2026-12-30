namespace FFmpegArgs.Filters.Generated
{
    /// <summary>
    /// .S astats            A-&gt;A       Show time domain statistics about audio frames.
    /// </summary>
    public class AstatsFilterGen : AudioToAudioFilter, ISliceThreading
    {
        internal AstatsFilterGen(AudioMap input) : base("astats", input)
        {
            AddMapOut();
        }

        /// <summary>
        ///  set the window length (from 0 to 10) (default 0.05)
        /// </summary>
        public AstatsFilterGen length(double length) => this.SetOptionRange("length", length, 0, 10);
        /// <summary>
        ///  inject metadata in the filtergraph (default false)
        /// </summary>
        public AstatsFilterGen metadata(bool metadata) => this.SetOption("metadata", metadata.ToFFmpegFlag());
        /// <summary>
        ///  Set the number of frames over which cumulative stats are calculated before being reset (from 0 to INT_MAX) (default 0)
        /// </summary>
        public AstatsFilterGen reset(int reset) => this.SetOptionRange("reset", reset, 0, INT_MAX);
        /// <summary>
        ///  Select the parameters which are measured per channel (default all+Bit_depth+Crest_factor+DC_offset+Dynamic_range+Entropy+Flat_factor+Max_difference+Max_level+Mean_difference+Min_difference+Min_level+Noise_floor+Noise_floor_count+Number_of_Infs+Number_of_NaNs+Number_of_denormals+Number_of_samples+Peak_count+Peak_level+RMS_difference+RMS_level+RMS_peak+RMS_trough+Zero_crossings+Zero_crossings_rate+Abs_Peak_count)
        /// </summary>
        public AstatsFilterGen measure_perchannel(AstatsFilterGenMeasure_perchannel measure_perchannel) => this.SetOption("measure_perchannel", measure_perchannel.ToFlagNames());
        /// <summary>
        ///  Select the parameters which are measured overall (default all+Bit_depth+Crest_factor+DC_offset+Dynamic_range+Entropy+Flat_factor+Max_difference+Max_level+Mean_difference+Min_difference+Min_level+Noise_floor+Noise_floor_count+Number_of_Infs+Number_of_NaNs+Number_of_denormals+Number_of_samples+Peak_count+Peak_level+RMS_difference+RMS_level+RMS_peak+RMS_trough+Zero_crossings+Zero_crossings_rate+Abs_Peak_count)
        /// </summary>
        public AstatsFilterGen measure_overall(AstatsFilterGenMeasure_overall measure_overall) => this.SetOption("measure_overall", measure_overall.ToFlagNames());
    }

    /// <summary>
    ///  Select the parameters which are measured per channel (default all+Bit_depth+Crest_factor+DC_offset+Dynamic_range+Entropy+Flat_factor+Max_difference+Max_level+Mean_difference+Min_difference+Min_level+Noise_floor+Noise_floor_count+Number_of_Infs+Number_of_NaNs+Number_of_denormals+Number_of_samples+Peak_count+Peak_level+RMS_difference+RMS_level+RMS_peak+RMS_trough+Zero_crossings+Zero_crossings_rate+Abs_Peak_count)
    /// </summary>
    [Flags]
    public enum AstatsFilterGenMeasure_perchannel
    {
        /// <summary>
        /// none                         ..F.A......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("none")]
        none = 0,
        /// <summary>
        /// all                          ..F.A......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("all")]
        all = 1,
        /// <summary>
        /// Bit_depth                    ..F.A......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("Bit_depth")]
        Bit_depth = 2,
        /// <summary>
        /// Crest_factor                 ..F.A......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("Crest_factor")]
        Crest_factor = 4,
        /// <summary>
        /// DC_offset                    ..F.A......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("DC_offset")]
        DC_offset = 8,
        /// <summary>
        /// Dynamic_range                ..F.A......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("Dynamic_range")]
        Dynamic_range = 16,
        /// <summary>
        /// Entropy                      ..F.A......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("Entropy")]
        Entropy = 32,
        /// <summary>
        /// Flat_factor                  ..F.A......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("Flat_factor")]
        Flat_factor = 64,
        /// <summary>
        /// Max_difference               ..F.A......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("Max_difference")]
        Max_difference = 128,
        /// <summary>
        /// Max_level                    ..F.A......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("Max_level")]
        Max_level = 256,
        /// <summary>
        /// Mean_difference              ..F.A......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("Mean_difference")]
        Mean_difference = 512,
        /// <summary>
        /// Min_difference               ..F.A......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("Min_difference")]
        Min_difference = 1024,
        /// <summary>
        /// Min_level                    ..F.A......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("Min_level")]
        Min_level = 2048,
        /// <summary>
        /// Noise_floor                  ..F.A......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("Noise_floor")]
        Noise_floor = 4096,
        /// <summary>
        /// Noise_floor_count              ..F.A......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("Noise_floor_count")]
        Noise_floor_count = 8192,
        /// <summary>
        /// Number_of_Infs               ..F.A......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("Number_of_Infs")]
        Number_of_Infs = 16384,
        /// <summary>
        /// Number_of_NaNs               ..F.A......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("Number_of_NaNs")]
        Number_of_NaNs = 32768,
        /// <summary>
        /// Number_of_denormals              ..F.A......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("Number_of_denormals")]
        Number_of_denormals = 65536,
        /// <summary>
        /// Number_of_samples              ..F.A......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("Number_of_samples")]
        Number_of_samples = 131072,
        /// <summary>
        /// Peak_count                   ..F.A......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("Peak_count")]
        Peak_count = 262144,
        /// <summary>
        /// Peak_level                   ..F.A......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("Peak_level")]
        Peak_level = 524288,
        /// <summary>
        /// RMS_difference               ..F.A......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("RMS_difference")]
        RMS_difference = 1048576,
        /// <summary>
        /// RMS_level                    ..F.A......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("RMS_level")]
        RMS_level = 2097152,
        /// <summary>
        /// RMS_peak                     ..F.A......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("RMS_peak")]
        RMS_peak = 4194304,
        /// <summary>
        /// RMS_trough                   ..F.A......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("RMS_trough")]
        RMS_trough = 8388608,
        /// <summary>
        /// Zero_crossings               ..F.A......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("Zero_crossings")]
        Zero_crossings = 16777216,
        /// <summary>
        /// Zero_crossings_rate              ..F.A......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("Zero_crossings_rate")]
        Zero_crossings_rate = 33554432,
        /// <summary>
        /// Abs_Peak_count               ..F.A......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("Abs_Peak_count")]
        Abs_Peak_count = 67108864
    }

    /// <summary>
    ///  Select the parameters which are measured overall (default all+Bit_depth+Crest_factor+DC_offset+Dynamic_range+Entropy+Flat_factor+Max_difference+Max_level+Mean_difference+Min_difference+Min_level+Noise_floor+Noise_floor_count+Number_of_Infs+Number_of_NaNs+Number_of_denormals+Number_of_samples+Peak_count+Peak_level+RMS_difference+RMS_level+RMS_peak+RMS_trough+Zero_crossings+Zero_crossings_rate+Abs_Peak_count)
    /// </summary>
    [Flags]
    public enum AstatsFilterGenMeasure_overall
    {
        /// <summary>
        /// none                         ..F.A......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("none")]
        none = 0,
        /// <summary>
        /// all                          ..F.A......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("all")]
        all = 1,
        /// <summary>
        /// Bit_depth                    ..F.A......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("Bit_depth")]
        Bit_depth = 2,
        /// <summary>
        /// Crest_factor                 ..F.A......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("Crest_factor")]
        Crest_factor = 4,
        /// <summary>
        /// DC_offset                    ..F.A......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("DC_offset")]
        DC_offset = 8,
        /// <summary>
        /// Dynamic_range                ..F.A......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("Dynamic_range")]
        Dynamic_range = 16,
        /// <summary>
        /// Entropy                      ..F.A......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("Entropy")]
        Entropy = 32,
        /// <summary>
        /// Flat_factor                  ..F.A......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("Flat_factor")]
        Flat_factor = 64,
        /// <summary>
        /// Max_difference               ..F.A......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("Max_difference")]
        Max_difference = 128,
        /// <summary>
        /// Max_level                    ..F.A......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("Max_level")]
        Max_level = 256,
        /// <summary>
        /// Mean_difference              ..F.A......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("Mean_difference")]
        Mean_difference = 512,
        /// <summary>
        /// Min_difference               ..F.A......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("Min_difference")]
        Min_difference = 1024,
        /// <summary>
        /// Min_level                    ..F.A......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("Min_level")]
        Min_level = 2048,
        /// <summary>
        /// Noise_floor                  ..F.A......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("Noise_floor")]
        Noise_floor = 4096,
        /// <summary>
        /// Noise_floor_count              ..F.A......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("Noise_floor_count")]
        Noise_floor_count = 8192,
        /// <summary>
        /// Number_of_Infs               ..F.A......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("Number_of_Infs")]
        Number_of_Infs = 16384,
        /// <summary>
        /// Number_of_NaNs               ..F.A......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("Number_of_NaNs")]
        Number_of_NaNs = 32768,
        /// <summary>
        /// Number_of_denormals              ..F.A......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("Number_of_denormals")]
        Number_of_denormals = 65536,
        /// <summary>
        /// Number_of_samples              ..F.A......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("Number_of_samples")]
        Number_of_samples = 131072,
        /// <summary>
        /// Peak_count                   ..F.A......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("Peak_count")]
        Peak_count = 262144,
        /// <summary>
        /// Peak_level                   ..F.A......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("Peak_level")]
        Peak_level = 524288,
        /// <summary>
        /// RMS_difference               ..F.A......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("RMS_difference")]
        RMS_difference = 1048576,
        /// <summary>
        /// RMS_level                    ..F.A......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("RMS_level")]
        RMS_level = 2097152,
        /// <summary>
        /// RMS_peak                     ..F.A......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("RMS_peak")]
        RMS_peak = 4194304,
        /// <summary>
        /// RMS_trough                   ..F.A......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("RMS_trough")]
        RMS_trough = 8388608,
        /// <summary>
        /// Zero_crossings               ..F.A......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("Zero_crossings")]
        Zero_crossings = 16777216,
        /// <summary>
        /// Zero_crossings_rate              ..F.A......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("Zero_crossings_rate")]
        Zero_crossings_rate = 33554432,
        /// <summary>
        /// Abs_Peak_count               ..F.A......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("Abs_Peak_count")]
        Abs_Peak_count = 67108864
    }

    public static partial class FilterGeneratedExtensions
    {
        /// <summary>
        /// Show time domain statistics about audio frames.
        /// </summary>
        public static AstatsFilterGen AstatsFilterGen(this AudioMap input0) => new AstatsFilterGen(input0);
    }
}