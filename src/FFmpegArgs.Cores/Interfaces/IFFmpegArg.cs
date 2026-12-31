namespace FFmpegArgs.Cores.Interfaces
{
    /// <summary>
    /// 
    /// </summary>
    public interface IFFmpegArg : IBaseFFArg
    {

        /// <summary>
        /// 
        /// </summary>
        IEnumerable<BaseOutput> Outputs { get; }


        /// <summary>
        /// 
        /// </summary>
        FilterGraph FilterGraph { get; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="audio"></param>
        /// <returns></returns>
        IEnumerable<AudioMap> AddInput(AudioInput audio);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="image"></param>
        /// <returns></returns>
        IEnumerable<ImageMap> AddInput(ImageInput image);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="video"></param>
        /// <returns></returns>
        VideoMap AddInput(VideoInput video);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="subtitle"></param>
        /// <returns></returns>
        IEnumerable<SubtitleMap> AddInput(SubtitleInput subtitle);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="audio"></param>
        /// <returns></returns>
        IEnumerable<AudioMap> AddAudiosInput(AudioInput audio);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="image"></param>
        /// <returns></returns>
        IEnumerable<ImageMap> AddImagesInput(ImageInput image);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="video"></param>
        /// <returns></returns>
        VideoMap AddVideoInput(VideoInput video);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="subtitle"></param>
        /// <returns></returns>
        IEnumerable<SubtitleMap> AddSubtitlesInput(SubtitleInput subtitle);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="output"></param>
        void AddOutput(BaseOutput output);


        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerable<string> GetGlobalArgs();

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerable<string> GetInputsArgs();

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerable<string> GetOutputsArgs();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="useChain"></param>
        /// <returns></returns>
        IEnumerable<string> GetFullCommandline(bool useChain = true);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="script_name_or_path"></param>
        /// <returns></returns>
        IEnumerable<string> GetFullCommandlineWithFilterScript(string script_name_or_path);

    }
}
