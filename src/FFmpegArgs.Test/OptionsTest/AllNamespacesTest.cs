using FFmpegArgs.Codec.Decoders.Audios;
using FFmpegArgs.Codec.Decoders.Images;
using FFmpegArgs.Codec.Decoders;
using FFmpegArgs.Codec.Encoders.Audios;
using FFmpegArgs.Codec.Encoders.Images;
using FFmpegArgs.Codec.Encoders;
using FFmpegArgs.Codec.Interfaces;
using FFmpegArgs.Codec;
using FFmpegArgs.Cores.Attributes;
using FFmpegArgs.Cores.Enums;
using FFmpegArgs.Cores.Exceptions;
using FFmpegArgs.Cores.Extensions;
using FFmpegArgs.Cores.Filters;
using FFmpegArgs.Cores.Inputs;
using FFmpegArgs.Cores.Interfaces;
using FFmpegArgs.Cores.Maps;
using FFmpegArgs.Cores.Outputs;
using FFmpegArgs.Cores.Streams;
using FFmpegArgs.Cores.Utils;
using FFmpegArgs.Cores;
using FFmpegArgs.Executes.Exceptions;
using FFmpegArgs.Executes.Helpers;
using FFmpegArgs.Executes;
using FFmpegArgs.Filters.Attributes;
using FFmpegArgs.Filters.AudioFilters;
using FFmpegArgs.Filters.AudioSinks;
using FFmpegArgs.Filters.AudioSources;
using FFmpegArgs.Filters.BaseFilters;
using FFmpegArgs.Filters.Exceptions;
using FFmpegArgs.Filters.Expressions;
using FFmpegArgs.Filters.Generated;
using FFmpegArgs.Filters.Multimedia;
using FFmpegArgs.Filters.OpenCLVideoFilters;
using FFmpegArgs.Filters.VAAPIVideoFilters;
using FFmpegArgs.Filters.VideoFilters;
using FFmpegArgs.Filters.VideoSinks;
using FFmpegArgs.Filters.VideoSources;
using FFmpegArgs.Filters;
using FFmpegArgs.Inputs.Demuxers;
using FFmpegArgs.Inputs;
using FFmpegArgs.Outputs.Muxers;
using FFmpegArgs.Outputs;
using FFmpegArgs;
using FFplayArgs.Enums;
using FFplayArgs;

namespace FFmpegArgs.Test.OptionsTest
{
    /// <summary>
    /// The names of the new options are clear when every namespace of the library is used
    /// </summary>
    [TestClass]
    public class AllNamespacesTest
    {
        [TestMethod]
        public void EveryOption_Compiles()
        {
            FFmpegArg ffmpegArg = new FFmpegArg().NoStats().Stats().Progress("a.txt").Copyts().Xerror();
            VideoFileInput input = new VideoFileInput("a.mkv", subtitleCount: 1)
                .ThreadQueueSize(1).Probesize(32).AnalyzeDuration(TimeSpan.Zero).Fflags(Fflags.genpts).UserAgent("a").Headers("a: b")
                .Reconnect().ReconnectAtEof().ReconnectStreamed().ReconnectOnNetworkError().ReconnectOnHttpError("4xx")
                .ReconnectDelayMax(1).ReconnectMaxRetries(1).ReconnectDelayTotalMax(1).RtspTransport(RtspTransport.tcp);
            input.ImageStream.ColorPrimaries(ColorPrimaries.bt709).ColorTrc(ColorTrc.bt709).Colorspace(Colorspace.bt709).ColorRange(ColorRange.tv);
            VideoMap video = ffmpegArg.AddVideoInput(input);

            VideoFileOutput output = new VideoFileOutput("b.mkv", video.ImageMaps, video.AudioMaps, video.SubtitleMaps)
                .Frames(StreamType.Video, 1).Vtag("a").Atag("a").Stag("a").Metadata("a", "b").MapMetadata(0).MapMetadata("0:g").MapChapters(0);
            output.ImageStream.Frames(1).Tag("a").Metadata("a", "b").MapMetadata("0:g").MapMetadata(video.ImageMaps.First())
                .Disposition(Disposition.none).Bsf("null").ForceKeyFrames(TimeSpan.Zero).ForceKeyFramesExpr("1").Qscale(1)
                .ColorPrimaries(ColorPrimaries.bt709).ColorTrc(ColorTrc.bt709).Colorspace(Colorspace.bt709).ColorRange(ColorRange.tv);
            output.AudioStream.Frames(1).Tag("a").Metadata("a", "b").Disposition(Disposition.none).Bsf("null").Qscale(1);
            output.SubtitleStream.Frames(1).Tag("a").Metadata("a", "b").Disposition(Disposition.none).Bsf("null");
            ffmpegArg.AddOutput(output);

            Assert.AreNotEqual(0, ffmpegArg.GetFullCommandline().Count());
        }
    }
}
