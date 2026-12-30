namespace FFmpegArgs.Filters.Generated
{
    /// <summary>
    /// .. blend_vulkan      VV-&gt;V      Blend two video frames in Vulkan
    /// </summary>
    public class Blend_vulkanFilterGen : ImageToImageFilter
    {
        internal Blend_vulkanFilterGen(params ImageMap[] inputs) : base("blend_vulkan", inputs)
        {
            AddMapOut();
        }

        /// <summary>
        ///  set component #0 blend mode (from 0 to 39) (default normal)
        /// </summary>
        public Blend_vulkanFilterGen c0_mode(Blend_vulkanFilterGenC0_mode c0_mode) => this.SetOption("c0_mode", c0_mode.GetEnumAttribute<NameAttribute>().Name);
        /// <summary>
        ///  set component #0 blend mode (from 0 to 39) (default normal)
        /// </summary>
        public Blend_vulkanFilterGen c0_mode(int c0_mode) => this.SetOptionRange("c0_mode", c0_mode, 0, 39);
        /// <summary>
        ///  set component #1 blend mode (from 0 to 39) (default normal)
        /// </summary>
        public Blend_vulkanFilterGen c1_mode(Blend_vulkanFilterGenC1_mode c1_mode) => this.SetOption("c1_mode", c1_mode.GetEnumAttribute<NameAttribute>().Name);
        /// <summary>
        ///  set component #1 blend mode (from 0 to 39) (default normal)
        /// </summary>
        public Blend_vulkanFilterGen c1_mode(int c1_mode) => this.SetOptionRange("c1_mode", c1_mode, 0, 39);
        /// <summary>
        ///  set component #2 blend mode (from 0 to 39) (default normal)
        /// </summary>
        public Blend_vulkanFilterGen c2_mode(Blend_vulkanFilterGenC2_mode c2_mode) => this.SetOption("c2_mode", c2_mode.GetEnumAttribute<NameAttribute>().Name);
        /// <summary>
        ///  set component #2 blend mode (from 0 to 39) (default normal)
        /// </summary>
        public Blend_vulkanFilterGen c2_mode(int c2_mode) => this.SetOptionRange("c2_mode", c2_mode, 0, 39);
        /// <summary>
        ///  set component #3 blend mode (from 0 to 39) (default normal)
        /// </summary>
        public Blend_vulkanFilterGen c3_mode(Blend_vulkanFilterGenC3_mode c3_mode) => this.SetOption("c3_mode", c3_mode.GetEnumAttribute<NameAttribute>().Name);
        /// <summary>
        ///  set component #3 blend mode (from 0 to 39) (default normal)
        /// </summary>
        public Blend_vulkanFilterGen c3_mode(int c3_mode) => this.SetOptionRange("c3_mode", c3_mode, 0, 39);
        /// <summary>
        ///  set blend mode for all components (from -1 to 39) (default -1)
        /// </summary>
        public Blend_vulkanFilterGen all_mode(Blend_vulkanFilterGenAll_mode all_mode) => this.SetOption("all_mode", all_mode.GetEnumAttribute<NameAttribute>().Name);
        /// <summary>
        ///  set blend mode for all components (from -1 to 39) (default -1)
        /// </summary>
        public Blend_vulkanFilterGen all_mode(int all_mode) => this.SetOptionRange("all_mode", all_mode, -1, 39);
        /// <summary>
        ///  set color component #0 opacity (from 0 to 1) (default 1)
        /// </summary>
        public Blend_vulkanFilterGen c0_opacity(float c0_opacity) => this.SetOptionRange("c0_opacity", c0_opacity, 0, 1);
        /// <summary>
        ///  set color component #1 opacity (from 0 to 1) (default 1)
        /// </summary>
        public Blend_vulkanFilterGen c1_opacity(float c1_opacity) => this.SetOptionRange("c1_opacity", c1_opacity, 0, 1);
        /// <summary>
        ///  set color component #2 opacity (from 0 to 1) (default 1)
        /// </summary>
        public Blend_vulkanFilterGen c2_opacity(float c2_opacity) => this.SetOptionRange("c2_opacity", c2_opacity, 0, 1);
        /// <summary>
        ///  set color component #3 opacity (from 0 to 1) (default 1)
        /// </summary>
        public Blend_vulkanFilterGen c3_opacity(float c3_opacity) => this.SetOptionRange("c3_opacity", c3_opacity, 0, 1);
        /// <summary>
        ///  set opacity for all color components (from 0 to 1) (default 1)
        /// </summary>
        public Blend_vulkanFilterGen all_opacity(float all_opacity) => this.SetOptionRange("all_opacity", all_opacity, 0, 1);
    }

    /// <summary>
    ///  set component #0 blend mode (from 0 to 39) (default normal)
    /// </summary>
    public enum Blend_vulkanFilterGenC0_mode
    {
        /// <summary>
        /// addition        1            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("addition")]
        addition = 1,
        /// <summary>
        /// addition128     28           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("addition128")]
        addition128 = 28,
        /// <summary>
        /// grainmerge      28           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("grainmerge")]
        grainmerge = 28,
        /// <summary>
        /// and             2            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("and")]
        and = 2,
        /// <summary>
        /// average         3            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("average")]
        average = 3,
        /// <summary>
        /// burn            4            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("burn")]
        burn = 4,
        /// <summary>
        /// darken          5            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("darken")]
        darken = 5,
        /// <summary>
        /// difference      6            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("difference")]
        difference = 6,
        /// <summary>
        /// difference128   7            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("difference128")]
        difference128 = 7,
        /// <summary>
        /// grainextract    7            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("grainextract")]
        grainextract = 7,
        /// <summary>
        /// divide          8            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("divide")]
        divide = 8,
        /// <summary>
        /// dodge           9            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("dodge")]
        dodge = 9,
        /// <summary>
        /// exclusion       10           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("exclusion")]
        exclusion = 10,
        /// <summary>
        /// extremity       32           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("extremity")]
        extremity = 32,
        /// <summary>
        /// freeze          31           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("freeze")]
        freeze = 31,
        /// <summary>
        /// glow            27           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("glow")]
        glow = 27,
        /// <summary>
        /// hardlight       11           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("hardlight")]
        hardlight = 11,
        /// <summary>
        /// hardmix         25           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("hardmix")]
        hardmix = 25,
        /// <summary>
        /// heat            30           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("heat")]
        heat = 30,
        /// <summary>
        /// lighten         12           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("lighten")]
        lighten = 12,
        /// <summary>
        /// linearlight     26           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("linearlight")]
        linearlight = 26,
        /// <summary>
        /// multiply        13           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("multiply")]
        multiply = 13,
        /// <summary>
        /// multiply128     29           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("multiply128")]
        multiply128 = 29,
        /// <summary>
        /// negation        14           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("negation")]
        negation = 14,
        /// <summary>
        /// normal          0            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("normal")]
        normal = 0,
        /// <summary>
        /// or              15           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("or")]
        or = 15,
        /// <summary>
        /// overlay         16           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("overlay")]
        overlay = 16,
        /// <summary>
        /// phoenix         17           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("phoenix")]
        phoenix = 17,
        /// <summary>
        /// pinlight        18           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("pinlight")]
        pinlight = 18,
        /// <summary>
        /// reflect         19           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("reflect")]
        reflect = 19,
        /// <summary>
        /// screen          20           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("screen")]
        screen = 20,
        /// <summary>
        /// softlight       21           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("softlight")]
        softlight = 21,
        /// <summary>
        /// subtract        22           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("subtract")]
        subtract = 22,
        /// <summary>
        /// vividlight      23           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("vividlight")]
        vividlight = 23,
        /// <summary>
        /// xor             24           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("xor")]
        xor = 24,
        /// <summary>
        /// softdifference  33           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("softdifference")]
        softdifference = 33,
        /// <summary>
        /// geometric       34           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("geometric")]
        geometric = 34,
        /// <summary>
        /// harmonic        35           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("harmonic")]
        harmonic = 35,
        /// <summary>
        /// bleach          36           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("bleach")]
        bleach = 36,
        /// <summary>
        /// stain           37           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("stain")]
        stain = 37,
        /// <summary>
        /// interpolate     38           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("interpolate")]
        interpolate = 38,
        /// <summary>
        /// hardoverlay     39           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("hardoverlay")]
        hardoverlay = 39
    }

    /// <summary>
    ///  set component #1 blend mode (from 0 to 39) (default normal)
    /// </summary>
    public enum Blend_vulkanFilterGenC1_mode
    {
        /// <summary>
        /// addition        1            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("addition")]
        addition = 1,
        /// <summary>
        /// addition128     28           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("addition128")]
        addition128 = 28,
        /// <summary>
        /// grainmerge      28           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("grainmerge")]
        grainmerge = 28,
        /// <summary>
        /// and             2            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("and")]
        and = 2,
        /// <summary>
        /// average         3            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("average")]
        average = 3,
        /// <summary>
        /// burn            4            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("burn")]
        burn = 4,
        /// <summary>
        /// darken          5            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("darken")]
        darken = 5,
        /// <summary>
        /// difference      6            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("difference")]
        difference = 6,
        /// <summary>
        /// difference128   7            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("difference128")]
        difference128 = 7,
        /// <summary>
        /// grainextract    7            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("grainextract")]
        grainextract = 7,
        /// <summary>
        /// divide          8            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("divide")]
        divide = 8,
        /// <summary>
        /// dodge           9            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("dodge")]
        dodge = 9,
        /// <summary>
        /// exclusion       10           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("exclusion")]
        exclusion = 10,
        /// <summary>
        /// extremity       32           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("extremity")]
        extremity = 32,
        /// <summary>
        /// freeze          31           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("freeze")]
        freeze = 31,
        /// <summary>
        /// glow            27           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("glow")]
        glow = 27,
        /// <summary>
        /// hardlight       11           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("hardlight")]
        hardlight = 11,
        /// <summary>
        /// hardmix         25           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("hardmix")]
        hardmix = 25,
        /// <summary>
        /// heat            30           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("heat")]
        heat = 30,
        /// <summary>
        /// lighten         12           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("lighten")]
        lighten = 12,
        /// <summary>
        /// linearlight     26           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("linearlight")]
        linearlight = 26,
        /// <summary>
        /// multiply        13           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("multiply")]
        multiply = 13,
        /// <summary>
        /// multiply128     29           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("multiply128")]
        multiply128 = 29,
        /// <summary>
        /// negation        14           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("negation")]
        negation = 14,
        /// <summary>
        /// normal          0            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("normal")]
        normal = 0,
        /// <summary>
        /// or              15           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("or")]
        or = 15,
        /// <summary>
        /// overlay         16           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("overlay")]
        overlay = 16,
        /// <summary>
        /// phoenix         17           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("phoenix")]
        phoenix = 17,
        /// <summary>
        /// pinlight        18           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("pinlight")]
        pinlight = 18,
        /// <summary>
        /// reflect         19           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("reflect")]
        reflect = 19,
        /// <summary>
        /// screen          20           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("screen")]
        screen = 20,
        /// <summary>
        /// softlight       21           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("softlight")]
        softlight = 21,
        /// <summary>
        /// subtract        22           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("subtract")]
        subtract = 22,
        /// <summary>
        /// vividlight      23           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("vividlight")]
        vividlight = 23,
        /// <summary>
        /// xor             24           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("xor")]
        xor = 24,
        /// <summary>
        /// softdifference  33           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("softdifference")]
        softdifference = 33,
        /// <summary>
        /// geometric       34           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("geometric")]
        geometric = 34,
        /// <summary>
        /// harmonic        35           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("harmonic")]
        harmonic = 35,
        /// <summary>
        /// bleach          36           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("bleach")]
        bleach = 36,
        /// <summary>
        /// stain           37           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("stain")]
        stain = 37,
        /// <summary>
        /// interpolate     38           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("interpolate")]
        interpolate = 38,
        /// <summary>
        /// hardoverlay     39           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("hardoverlay")]
        hardoverlay = 39
    }

    /// <summary>
    ///  set component #2 blend mode (from 0 to 39) (default normal)
    /// </summary>
    public enum Blend_vulkanFilterGenC2_mode
    {
        /// <summary>
        /// addition        1            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("addition")]
        addition = 1,
        /// <summary>
        /// addition128     28           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("addition128")]
        addition128 = 28,
        /// <summary>
        /// grainmerge      28           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("grainmerge")]
        grainmerge = 28,
        /// <summary>
        /// and             2            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("and")]
        and = 2,
        /// <summary>
        /// average         3            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("average")]
        average = 3,
        /// <summary>
        /// burn            4            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("burn")]
        burn = 4,
        /// <summary>
        /// darken          5            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("darken")]
        darken = 5,
        /// <summary>
        /// difference      6            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("difference")]
        difference = 6,
        /// <summary>
        /// difference128   7            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("difference128")]
        difference128 = 7,
        /// <summary>
        /// grainextract    7            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("grainextract")]
        grainextract = 7,
        /// <summary>
        /// divide          8            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("divide")]
        divide = 8,
        /// <summary>
        /// dodge           9            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("dodge")]
        dodge = 9,
        /// <summary>
        /// exclusion       10           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("exclusion")]
        exclusion = 10,
        /// <summary>
        /// extremity       32           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("extremity")]
        extremity = 32,
        /// <summary>
        /// freeze          31           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("freeze")]
        freeze = 31,
        /// <summary>
        /// glow            27           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("glow")]
        glow = 27,
        /// <summary>
        /// hardlight       11           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("hardlight")]
        hardlight = 11,
        /// <summary>
        /// hardmix         25           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("hardmix")]
        hardmix = 25,
        /// <summary>
        /// heat            30           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("heat")]
        heat = 30,
        /// <summary>
        /// lighten         12           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("lighten")]
        lighten = 12,
        /// <summary>
        /// linearlight     26           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("linearlight")]
        linearlight = 26,
        /// <summary>
        /// multiply        13           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("multiply")]
        multiply = 13,
        /// <summary>
        /// multiply128     29           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("multiply128")]
        multiply128 = 29,
        /// <summary>
        /// negation        14           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("negation")]
        negation = 14,
        /// <summary>
        /// normal          0            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("normal")]
        normal = 0,
        /// <summary>
        /// or              15           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("or")]
        or = 15,
        /// <summary>
        /// overlay         16           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("overlay")]
        overlay = 16,
        /// <summary>
        /// phoenix         17           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("phoenix")]
        phoenix = 17,
        /// <summary>
        /// pinlight        18           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("pinlight")]
        pinlight = 18,
        /// <summary>
        /// reflect         19           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("reflect")]
        reflect = 19,
        /// <summary>
        /// screen          20           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("screen")]
        screen = 20,
        /// <summary>
        /// softlight       21           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("softlight")]
        softlight = 21,
        /// <summary>
        /// subtract        22           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("subtract")]
        subtract = 22,
        /// <summary>
        /// vividlight      23           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("vividlight")]
        vividlight = 23,
        /// <summary>
        /// xor             24           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("xor")]
        xor = 24,
        /// <summary>
        /// softdifference  33           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("softdifference")]
        softdifference = 33,
        /// <summary>
        /// geometric       34           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("geometric")]
        geometric = 34,
        /// <summary>
        /// harmonic        35           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("harmonic")]
        harmonic = 35,
        /// <summary>
        /// bleach          36           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("bleach")]
        bleach = 36,
        /// <summary>
        /// stain           37           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("stain")]
        stain = 37,
        /// <summary>
        /// interpolate     38           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("interpolate")]
        interpolate = 38,
        /// <summary>
        /// hardoverlay     39           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("hardoverlay")]
        hardoverlay = 39
    }

    /// <summary>
    ///  set component #3 blend mode (from 0 to 39) (default normal)
    /// </summary>
    public enum Blend_vulkanFilterGenC3_mode
    {
        /// <summary>
        /// addition        1            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("addition")]
        addition = 1,
        /// <summary>
        /// addition128     28           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("addition128")]
        addition128 = 28,
        /// <summary>
        /// grainmerge      28           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("grainmerge")]
        grainmerge = 28,
        /// <summary>
        /// and             2            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("and")]
        and = 2,
        /// <summary>
        /// average         3            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("average")]
        average = 3,
        /// <summary>
        /// burn            4            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("burn")]
        burn = 4,
        /// <summary>
        /// darken          5            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("darken")]
        darken = 5,
        /// <summary>
        /// difference      6            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("difference")]
        difference = 6,
        /// <summary>
        /// difference128   7            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("difference128")]
        difference128 = 7,
        /// <summary>
        /// grainextract    7            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("grainextract")]
        grainextract = 7,
        /// <summary>
        /// divide          8            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("divide")]
        divide = 8,
        /// <summary>
        /// dodge           9            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("dodge")]
        dodge = 9,
        /// <summary>
        /// exclusion       10           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("exclusion")]
        exclusion = 10,
        /// <summary>
        /// extremity       32           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("extremity")]
        extremity = 32,
        /// <summary>
        /// freeze          31           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("freeze")]
        freeze = 31,
        /// <summary>
        /// glow            27           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("glow")]
        glow = 27,
        /// <summary>
        /// hardlight       11           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("hardlight")]
        hardlight = 11,
        /// <summary>
        /// hardmix         25           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("hardmix")]
        hardmix = 25,
        /// <summary>
        /// heat            30           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("heat")]
        heat = 30,
        /// <summary>
        /// lighten         12           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("lighten")]
        lighten = 12,
        /// <summary>
        /// linearlight     26           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("linearlight")]
        linearlight = 26,
        /// <summary>
        /// multiply        13           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("multiply")]
        multiply = 13,
        /// <summary>
        /// multiply128     29           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("multiply128")]
        multiply128 = 29,
        /// <summary>
        /// negation        14           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("negation")]
        negation = 14,
        /// <summary>
        /// normal          0            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("normal")]
        normal = 0,
        /// <summary>
        /// or              15           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("or")]
        or = 15,
        /// <summary>
        /// overlay         16           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("overlay")]
        overlay = 16,
        /// <summary>
        /// phoenix         17           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("phoenix")]
        phoenix = 17,
        /// <summary>
        /// pinlight        18           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("pinlight")]
        pinlight = 18,
        /// <summary>
        /// reflect         19           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("reflect")]
        reflect = 19,
        /// <summary>
        /// screen          20           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("screen")]
        screen = 20,
        /// <summary>
        /// softlight       21           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("softlight")]
        softlight = 21,
        /// <summary>
        /// subtract        22           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("subtract")]
        subtract = 22,
        /// <summary>
        /// vividlight      23           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("vividlight")]
        vividlight = 23,
        /// <summary>
        /// xor             24           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("xor")]
        xor = 24,
        /// <summary>
        /// softdifference  33           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("softdifference")]
        softdifference = 33,
        /// <summary>
        /// geometric       34           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("geometric")]
        geometric = 34,
        /// <summary>
        /// harmonic        35           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("harmonic")]
        harmonic = 35,
        /// <summary>
        /// bleach          36           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("bleach")]
        bleach = 36,
        /// <summary>
        /// stain           37           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("stain")]
        stain = 37,
        /// <summary>
        /// interpolate     38           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("interpolate")]
        interpolate = 38,
        /// <summary>
        /// hardoverlay     39           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("hardoverlay")]
        hardoverlay = 39
    }

    /// <summary>
    ///  set blend mode for all components (from -1 to 39) (default -1)
    /// </summary>
    public enum Blend_vulkanFilterGenAll_mode
    {
        /// <summary>
        /// addition        1            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("addition")]
        addition = 1,
        /// <summary>
        /// addition128     28           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("addition128")]
        addition128 = 28,
        /// <summary>
        /// grainmerge      28           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("grainmerge")]
        grainmerge = 28,
        /// <summary>
        /// and             2            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("and")]
        and = 2,
        /// <summary>
        /// average         3            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("average")]
        average = 3,
        /// <summary>
        /// burn            4            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("burn")]
        burn = 4,
        /// <summary>
        /// darken          5            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("darken")]
        darken = 5,
        /// <summary>
        /// difference      6            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("difference")]
        difference = 6,
        /// <summary>
        /// difference128   7            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("difference128")]
        difference128 = 7,
        /// <summary>
        /// grainextract    7            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("grainextract")]
        grainextract = 7,
        /// <summary>
        /// divide          8            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("divide")]
        divide = 8,
        /// <summary>
        /// dodge           9            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("dodge")]
        dodge = 9,
        /// <summary>
        /// exclusion       10           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("exclusion")]
        exclusion = 10,
        /// <summary>
        /// extremity       32           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("extremity")]
        extremity = 32,
        /// <summary>
        /// freeze          31           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("freeze")]
        freeze = 31,
        /// <summary>
        /// glow            27           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("glow")]
        glow = 27,
        /// <summary>
        /// hardlight       11           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("hardlight")]
        hardlight = 11,
        /// <summary>
        /// hardmix         25           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("hardmix")]
        hardmix = 25,
        /// <summary>
        /// heat            30           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("heat")]
        heat = 30,
        /// <summary>
        /// lighten         12           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("lighten")]
        lighten = 12,
        /// <summary>
        /// linearlight     26           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("linearlight")]
        linearlight = 26,
        /// <summary>
        /// multiply        13           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("multiply")]
        multiply = 13,
        /// <summary>
        /// multiply128     29           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("multiply128")]
        multiply128 = 29,
        /// <summary>
        /// negation        14           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("negation")]
        negation = 14,
        /// <summary>
        /// normal          0            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("normal")]
        normal = 0,
        /// <summary>
        /// or              15           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("or")]
        or = 15,
        /// <summary>
        /// overlay         16           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("overlay")]
        overlay = 16,
        /// <summary>
        /// phoenix         17           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("phoenix")]
        phoenix = 17,
        /// <summary>
        /// pinlight        18           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("pinlight")]
        pinlight = 18,
        /// <summary>
        /// reflect         19           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("reflect")]
        reflect = 19,
        /// <summary>
        /// screen          20           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("screen")]
        screen = 20,
        /// <summary>
        /// softlight       21           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("softlight")]
        softlight = 21,
        /// <summary>
        /// subtract        22           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("subtract")]
        subtract = 22,
        /// <summary>
        /// vividlight      23           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("vividlight")]
        vividlight = 23,
        /// <summary>
        /// xor             24           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("xor")]
        xor = 24,
        /// <summary>
        /// softdifference  33           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("softdifference")]
        softdifference = 33,
        /// <summary>
        /// geometric       34           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("geometric")]
        geometric = 34,
        /// <summary>
        /// harmonic        35           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("harmonic")]
        harmonic = 35,
        /// <summary>
        /// bleach          36           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("bleach")]
        bleach = 36,
        /// <summary>
        /// stain           37           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("stain")]
        stain = 37,
        /// <summary>
        /// interpolate     38           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("interpolate")]
        interpolate = 38,
        /// <summary>
        /// hardoverlay     39           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("hardoverlay")]
        hardoverlay = 39
    }

    public static partial class FilterGeneratedExtensions
    {
        /// <summary>
        /// Blend two video frames in Vulkan
        /// </summary>
        public static Blend_vulkanFilterGen Blend_vulkanFilterGen(this ImageMap input0, ImageMap input1) => new Blend_vulkanFilterGen(input0, input1);
    }
}