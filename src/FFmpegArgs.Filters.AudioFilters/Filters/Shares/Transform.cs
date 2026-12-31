namespace FFmpegArgs.Filters.AudioFilters
{
    /// <summary>
    /// 
    /// </summary>
    public enum Transform
    {
        /// <summary>
        /// direct form I
        /// </summary>
        di,
        /// <summary>
        /// direct form II
        /// </summary>
        dii,
        /// <summary>
        /// transposed direct form II
        /// </summary>
        tdii,
        /// <summary>
        /// lattice-ladder form
        /// </summary>
        latt,
        /// <summary>
        /// transposed direct form I
        /// </summary>
        tdi,
        /// <summary>
        /// state variable filter form
        /// </summary>
        svf,
        /// <summary>
        /// zero-delay filter form
        /// </summary>
        zdf
    }
}
