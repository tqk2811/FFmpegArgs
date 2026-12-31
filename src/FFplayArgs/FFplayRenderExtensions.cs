namespace FFplayArgs
{
    /// <summary>
    /// Render extensions for <see cref="FFplayArg"/>.
    /// </summary>
    public static class FFplayRenderExtensions
    {
        /// <summary>
        /// Render with default <see cref="FFplayRenderConfig"/> (ffplay from PATH/CurrentWorkingDirectory and WorkingDirectory is Current)
        /// </summary>
        /// <param name="ffplayArg"></param>
        /// <returns></returns>
        public static FFplayRender Render(this FFplayArg ffplayArg) => FFplayRender.FromArguments(ffplayArg, new FFplayRenderConfig());
        /// <summary>
        ///
        /// </summary>
        /// <param name="ffplayArg"></param>
        /// <param name="config"></param>
        /// <returns></returns>
        public static FFplayRender Render(this FFplayArg ffplayArg, FFplayRenderConfig config) => FFplayRender.FromArguments(ffplayArg, config);
        /// <summary>
        ///
        /// </summary>
        /// <param name="ffplayArg"></param>
        /// <param name="config"></param>
        /// <returns></returns>
        public static FFplayRender Render(this FFplayArg ffplayArg, Action<FFplayRenderConfig> config) => FFplayRender.FromArguments(ffplayArg, config);

        /// <summary>
        ///
        /// </summary>
        /// <param name="t"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="FFplayRenderException"></exception>
        public static async Task<FFplayRenderResult> EnsureSuccessAsync(this Task<FFplayRenderResult> t)
        {
            if (t == null) throw new ArgumentNullException(nameof(t));
            FFplayRenderResult result = await t.ConfigureAwait(false);
            return result.EnsureSuccess();
        }
    }
}
