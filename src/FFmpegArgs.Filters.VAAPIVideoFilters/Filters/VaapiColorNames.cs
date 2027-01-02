namespace FFmpegArgs.Filters.VAAPIVideoFilters
{
    /// <summary>
    /// The VAAPI filters read colour properties with the libavutil names,
    /// which differ from the names of the -colorspace and -color_trc options for a few values.
    /// </summary>
    internal static class VaapiColorNames
    {
        internal static string ToVaapiName(this Colorspace colorspace)
            => colorspace == Colorspace.rgb ? "gbr" : colorspace.GetEnumAttribute<NameAttribute>().Name;

        internal static string ToVaapiName(this ColorPrimaries primaries)
            => primaries.GetEnumAttribute<NameAttribute>().Name;

        internal static string ToVaapiName(this ColorTrc transfer) => transfer switch
        {
            ColorTrc.gamma22 => "bt470m",
            ColorTrc.gamma28 => "bt470bg",
            _ => transfer.GetEnumAttribute<NameAttribute>().Name,
        };
    }
}
