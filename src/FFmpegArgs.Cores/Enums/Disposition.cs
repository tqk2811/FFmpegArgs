namespace FFmpegArgs.Cores.Enums
{
    /// <summary>
    /// Role of a stream (<c>-disposition</c>), combine values with |<br></br>
    /// https://ffmpeg.org/ffmpeg.html#Main-options
    /// </summary>
    [Flags]
    public enum Disposition
    {
        /// <summary>
        /// No disposition, written as 0
        /// </summary>
        none = 0,
        /// <summary>
        /// The stream that a player selects by default
        /// </summary>
        @default = 0x1,
        /// <summary>
        /// Dubbed
        /// </summary>
        dub = 0x2,
        /// <summary>
        /// In the original language
        /// </summary>
        original = 0x4,
        /// <summary>
        /// Commentary
        /// </summary>
        comment = 0x8,
        /// <summary>
        /// Lyrics
        /// </summary>
        lyrics = 0x10,
        /// <summary>
        /// Karaoke
        /// </summary>
        karaoke = 0x20,
        /// <summary>
        /// Shown even if the user did not ask for subtitles
        /// </summary>
        forced = 0x40,
        /// <summary>
        /// For hearing impaired audiences
        /// </summary>
        hearing_impaired = 0x80,
        /// <summary>
        /// For visually impaired audiences
        /// </summary>
        visual_impaired = 0x100,
        /// <summary>
        /// Audio without voices
        /// </summary>
        clean_effects = 0x200,
        /// <summary>
        /// A picture such as a cover art, not a video
        /// </summary>
        attached_pic = 0x400,
        /// <summary>
        /// Sparse thumbnails with times, used together with attached_pic
        /// </summary>
        timed_thumbnails = 0x800,
        /// <summary>
        /// Sound that is not a part of the scene
        /// </summary>
        non_diegetic = 0x1000,
        /// <summary>
        /// Subtitles with captions of the sound
        /// </summary>
        captions = 0x10000,
        /// <summary>
        /// Subtitles with descriptions of the picture
        /// </summary>
        descriptions = 0x20000,
        /// <summary>
        /// Data for the application, not for the user
        /// </summary>
        metadata = 0x40000,
        /// <summary>
        /// Audio that has to be mixed with another stream
        /// </summary>
        dependent = 0x80000,
        /// <summary>
        /// A still image
        /// </summary>
        still_image = 0x100000,
        /// <summary>
        /// A video with several layers, such as stereoscopic video
        /// </summary>
        multilayer = 0x200000,
    }
}
