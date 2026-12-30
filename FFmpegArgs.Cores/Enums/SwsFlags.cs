namespace FFmpegArgs.Cores.Enums
{
    /// <summary>
    /// https://ffmpeg.org/ffmpeg-scaler.html#sws_005fflags<br/>
    /// Combine at most one scaling algorithm (fast_bilinear, bilinear, bicubic, experimental, neighbor, area, bicublin, gauss, sinc, lanczos, spline) with any of the other flags. ffmpeg rejects two algorithms together.
    /// </summary>
    [Flags]
    public enum SwsFlags
    {
#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member
        fast_bilinear = 1 << 0,
        bilinear = 1 << 1,
        bicubic = 1 << 2,
        experimental = 1 << 3,
        neighbor = 1 << 4,
        area = 1 << 5,
        bicublin = 1 << 6,
        gauss = 1 << 7,
        sinc = 1 << 8,
        lanczos = 1 << 9,
        spline = 1 << 10,
        print_info = 1 << 11,
        accurate_rnd = 1 << 12,
        full_chroma_int = 1 << 13,
        full_chroma_inp = 1 << 14,
        bitexact = 1 << 15,
        error_diffusion = 1 << 16
#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
    }
}
