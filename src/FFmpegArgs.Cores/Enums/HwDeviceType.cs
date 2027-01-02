namespace FFmpegArgs.Cores.Enums
{
    /// <summary>
    /// Hardware device types of ffmpeg, used by <c>-init_hw_device</c> and <c>derive_device</c>.<br></br>
    /// https://ffmpeg.org/ffmpeg.html#Advanced-Video-options
    /// </summary>
    /// <remarks>
    /// The types actually available depend on how the running ffmpeg binary was built.
    /// Use the <c>string</c> overloads for any type not listed here.
    /// </remarks>
    public enum HwDeviceType
    {
        /// <summary>
        /// NVIDIA CUDA.
        /// </summary>
        cuda,
        /// <summary>
        /// Video Acceleration API (Linux).
        /// </summary>
        vaapi,
        /// <summary>
        /// DirectX Video Acceleration 2 (Windows).
        /// </summary>
        dxva2,
        /// <summary>
        /// Intel Quick Sync Video.
        /// </summary>
        qsv,
        /// <summary>
        /// Direct3D 11 Video Acceleration (Windows).
        /// </summary>
        d3d11va,
        /// <summary>
        /// Direct3D 12 Video Acceleration (Windows).
        /// </summary>
        d3d12va,
        /// <summary>
        /// OpenCL.
        /// </summary>
        opencl,
        /// <summary>
        /// Vulkan.
        /// </summary>
        vulkan,
        /// <summary>
        /// AMD Advanced Media Framework.
        /// </summary>
        amf,
        /// <summary>
        /// Video Decode and Presentation API for Unix.
        /// </summary>
        vdpau,
        /// <summary>
        /// Linux Direct Rendering Manager.
        /// </summary>
        drm,
        /// <summary>
        /// Apple VideoToolbox.
        /// </summary>
        videotoolbox,
        /// <summary>
        /// Android MediaCodec.
        /// </summary>
        mediacodec,
    }
}
