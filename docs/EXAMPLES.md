# FFmpegArgs — Examples by feature

Copy‑pasteable C# snippets grouped by feature. See [README.MD](../README.MD) for installation and the
big picture. Every snippet below only *builds the argument string*; add a `Render(...)` call (see
[Execute](#execute-run-ffmpeg--ffplay)) to actually run ffmpeg/ffplay.

> Numbers passed to the API are formatted with `InvariantCulture`, so commands are the same on any machine
> culture (e.g. `vi-VN`, `de-DE`). Strings you interpolate yourself (`$"...{0.5}"`) are not: use
> `FormattableString.Invariant($"...")` for those.

## Table of contents
- [Filter graph](#filter-graph)
- [lavfi string input](#lavfi-string-input)
- [Streams of a video input](#streams-of-a-video-input)
- [Sink filters & auto‑sink](#sink-filters--auto-sink)
- [Audio encoders](#audio-encoders)
- [Hardware video encoders](#hardware-video-encoders)
- [Hardware filter chains](#hardware-filter-chains)
- [Muxer / demuxer options](#muxer--demuxer-options)
- [Formats and devices](#formats-and-devices)
- [Metadata, streams and input options](#metadata-streams-and-input-options)
- [Subtitles](#subtitles)
- [Pipes (stdin / stdout)](#pipes-stdin--stdout)
- [Execute: run ffmpeg / ffplay](#execute-run-ffmpeg--ffplay)
- [Progress & cancellation](#progress--cancellation)

---

## Filter graph

```csharp
using FFmpegArgs;
using FFmpegArgs.Filters.VideoSources;   // NullsrcFilter, ColorFilter
using FFmpegArgs.Filters.VideoFilters;   // ScaleFilter, FpsFilter

FFmpegArg ffmpegArg = new FFmpegArg().OverWriteOutput();

ImageFilterGraphInput filterInput = new ImageFilterGraphInput();
filterInput.FilterGraph
    .ColorFilter().Color(Color.Red).Size(new Size(1280, 720)).MapOut
    .FpsFilter().Fps(25);

ImageMap image = ffmpegArg.AddImagesInput(filterInput).First();
ImageFileOutput output = new ImageFileOutput("out.mp4", image).Duration(TimeSpan.FromSeconds(5));
ffmpegArg.AddOutput(output);

string commandline = string.Join(" ", ffmpegArg.GetFullCommandline());
```

## lavfi string input

Use a raw filtergraph string as an input (`-f lavfi -i "..."`):

```csharp
using FFmpegArgs.Inputs;

FFmpegArg ffmpegArg = new FFmpegArg();
FilterStringInput input = new FilterStringInput("color=c=red:s=1280x720");
ffmpegArg.AddInput(input);
// -> -f lavfi -i color=c=red:s=1280x720   (emitted as a single raw token; quoting is handled by the runner)
```

## Streams of a video input

A `VideoInput` has one video and one audio stream by default. Tell it when the file has no audio:

```csharp
VideoMap video = ffmpegArg.AddVideoInput(new VideoFileInput("silent.mp4", audioStreamCount: 0));
ffmpegArg.AddOutput(new VideoFileOutput("out.mkv", video.ImageMaps, video.AudioMaps));   // video.AudioMaps is empty
// -> -i silent.mp4 -map 0:v:0 out.mkv
```

ffmpeg fails when a mapped stream does not exist. When you do not know whether the file has audio, make the map optional
and ffmpeg skips it. Video, audio and subtitle maps of an input can be optional:

```csharp
VideoMap video = ffmpegArg.AddVideoInput(new VideoFileInput("in.mp4"));
ffmpegArg.AddOutput(new VideoFileOutput("out.mkv", video.ImageMaps, video.AudioMaps.Select(x => x.Optional())));
// -> -i in.mp4 -map 0:v:0 -map 0:a:0? out.mkv
```

Options of a stream belong to its index in the output: if an optional stream is skipped, the next streams of the same type get
the options of the stream before them. Put optional maps last, or give all of them the same options.
An output with only optional maps throws: when ffmpeg skips every map, it selects other streams by itself.
Filters do not take an optional map, because ffmpeg fails when the input of a filter does not exist.

## Sink filters & auto‑sink

A *sink* terminates a branch that you do not want in the output (`V->|` / `A->|`):

```csharp
using FFmpegArgs.Filters.VideoSinks;   // NullsinkFilter
using FFmpegArgs.Filters.AudioSinks;   // AnullsinkFilter

filterGraph.NullsrcFilter().Size(new Size(1280, 720)).MapOut.NullsinkFilter();
// -> nullsrc=s=1280x720,nullsink
```

Or let the graph auto‑attach a sink to every dangling map‑out instead of throwing:

```csharp
FilterGraph graph = new FilterGraph { AutoSinkUnusedMapOut = true };
graph.NullsrcFilter().Size(new Size(320, 240));   // dangling -> auto nullsink
graph.AnullsrcFilter();                            // dangling -> auto anullsink
// -> nullsrc=s=320x240,nullsink;anullsrc,anullsink
```

`AutoSinkUnusedMapOut` only touches *unused* map‑outs; real outputs are never sunk. The command still
needs at least one real output (otherwise `GetOutputsArgs` throws `"Output is empty"`).

## Audio encoders

Dedicated wrappers (parallel to the video encoders) — `aac`, `libmp3lame`, `ac3`, `eac3`, `flac`,
`alac`, `libopus`, `libvorbis`:

```csharp
using FFmpegArgs.Codec.Encoders.Audios;

audioOutputStream.Aac_Codec(e => e.AacCoder(Aac_Coder.fast).AacTns(true));
// -> -c:a:0 aac -aac_coder:a:0 1 ...

audioOutputStream.Opus_libopus_Codec(e => e.Fec(true).PacketLoss(10));
audioOutputStream.Flac_Codec(e => e.MinPartitionOrder(0).MaxPartitionOrder(8));
```

## Hardware video encoders

```csharp
using FFmpegArgs.Codec.Encoders.Images;

imageOutputStream.Hevc_nvenc_Codec(e => e
    .Preset(Hevc_nvenc_Preset.p5)
    .Tune(Hevc_nvenc_Tune.hq)
    .Rc(Hevc_nvenc_RateControl.vbr));
// -> -c:v:0 hevc_nvenc -preset p5 -tune hq -rc vbr
```
Also available: `Av1_nvenc/amf/qsv/vaapi`, `Hevc_amf/mf/qsv/vaapi`, `H264_*`, software `H264_libx264`,
`Hevc_libx265`, `Av1_libaom`, `Av1_librav1e`.

## Hardware filter chains

Create a device, upload the frames to it, run its filters, then download the frames:

```csharp
using FFmpegArgs.Filters.VideoFilters;        // HwuploadFilter, HwdownloadFilter, HwmapFilter
using FFmpegArgs.Filters.OpenCLVideoFilters;  // AvgblurOpenclFilter

FFmpegArg ffmpegArg = new FFmpegArg(true)
    .InitHwDevice(HwDeviceType.opencl, "ocl") // -init_hw_device opencl=ocl
    .FilterHwDevice("ocl");                   // -filter_hw_device ocl, the device of hwupload

ImageMap image = ffmpegArg.AddVideoInput(new VideoFileInput("in.mp4")).ImageMaps.First()
    .FormatFilter(PixFmt.nv12).MapOut
    .HwuploadFilter().MapOut
    .AvgblurOpenclFilter().SizeX(3).MapOut
    .HwdownloadFilter(PixFmt.nv12).MapOut;    // hwdownload,format=pix_fmts=nv12
ffmpegArg.AddOutput(new ImageFileOutput("out.mp4", image));
```

Decode, filter and encode without leaving the GPU:

```csharp
using FFmpegArgs.Codec.Encoders.Images;
using FFmpegArgs.Filters.VAAPIVideoFilters;

FFmpegArg ffmpegArg = new FFmpegArg(true)
    .InitHwDevice(HwDeviceType.vaapi, "va", "/dev/dri/renderD128");

VideoFileInput input = new VideoFileInput("in.mp4")
    .Hwaccel(Hwaccel.vaapi)
    .HwaccelDevice("va")
    .HwaccelOutputFormat(PixFmt.vaapi);
ImageMap image = ffmpegArg.AddVideoInput(input).ImageMaps.First()
    .ScaleVaapiFilter().W(1280).H(720).MapOut;
ImageFileOutput output = new ImageFileOutput("out.mp4", image);
output.ImageStream.H264_vaapi_Codec();
ffmpegArg.AddOutput(output);
```

- `InitHwDeviceFrom(HwDeviceType.opencl, "va", "ocl")` derives a device from an existing one (`opencl=ocl@va`), and
  `HwmapFilter().DeriveDevice(HwDeviceType.opencl)` maps hardware frames to it without a copy through system memory.
- The library does not check where the frames are: a software filter on hardware frames, or the opposite, builds but
  fails in ffmpeg.

## Muxer / demuxer options

Typed muxer/demuxer with the `output.XxxMux(m => …)` / `input.XxxDemux(d => …)` closure style:

```csharp
// Muxer (output): MOV/MP4 family (movenc) flags, additive +flag form
videoFileOutput.MovMux(m => m.MovFlags(MovFlag.faststart, MovFlag.empty_moov));
// -> -f mov -movflags +faststart+empty_moov
videoFileOutput.Mp4Mux(m => m.MovFlags(MovFlag.faststart));
// -> -f mp4 -movflags +faststart

// Demuxer (input)
imageFileInput.Re();                          // -re  (read at native rate / simulate realtime, any input)
imageFileInput.Image2Demux(d => d
    .StartNumber(5)                           // -start_number 5
    .PatternType(Image2PatternType.glob));    // -pattern_type glob   (sets -f image2)
imageFileInput.Image2Demux(d => d
    .Loop(true)                               // -loop 1   (endless, limit the output with Duration)
    .Framerate(new Rational(30000, 1001)));   // -framerate 30000/1001   (or Framerate(25))
```

## Formats and devices

`Format` (or `F`) takes `DemuxingFileFormat` / `MuxingFileFormat`, or a name for a format which these enums do not have, such as the
devices of Linux and macOS:

```csharp
new ImageFileInput("/dev/video0").Format("v4l2");   // -f v4l2 -i /dev/video0
new AudioFileInput("default").Format("alsa");       // -f alsa -i default
new AudioFileOutput("default", audio).Format("alsa");
```

The pipe and url classes also take a name. The pipe classes require a format, `VideoUrlInput` does not: without one, ffmpeg detects it.

```csharp
new VideoPipeInput(inputStream, "mpegts");               // -f mpegts -i pipe:0
new VideoUrlInput(new Uri("https://example.com/a.m3u8"));   // -i https://example.com/a.m3u8
```

## Metadata, streams and input options

Options of an output are for the whole file, options of a stream only for that stream:

```csharp
FFmpegArg ffmpegArg = new FFmpegArg(true).Progress("progress.txt");
VideoMap video = ffmpegArg.AddVideoInput(new VideoFileInput("in.mkv").Fflags(Fflags.genpts).Probesize(10_000_000));

VideoFileOutput output = new VideoFileOutput("out.mp4", video.ImageMaps, video.AudioMaps)
    .Metadata("title", "My video")
    .Metadata("creation_time", "2025-01-01T00:00:00Z")   // UTC
    .MapChapters(-1);                                    // no chapters
output.ImageStream
    .Codec("libx264")
    .Tag("avc1")
    .ForceKeyFramesExpr("gte(t,n_forced*2)")             // a key frame every 2 seconds
    .Bsf("h264_metadata=aud=insert");
output.AudioStream
    .Codec("libmp3lame").Qscale(2)
    .Metadata("language", "vie")
    .Disposition(Disposition.@default);
ffmpegArg.AddOutput(output);
// -> -y -progress progress.txt -fflags +genpts -probesize 10000000 -i in.mkv -map_chapters -1
//    -c:v:0 libx264 -tag:v:0 avc1 -force_key_frames:v:0 expr:gte(t,n_forced*2) -bsf:v:0 h264_metadata=aud=insert -map 0:v:0
//    -c:a:0 libmp3lame -q:a:0 2 -disposition:a:0 default -metadata:s:a:0 language=vie -map 0:a:0
//    -metadata title=My video -metadata creation_time=2025-01-01T00:00:00Z out.mp4
```

One picture of a video. The whole output ends when one of its streams has its number of frames:

```csharp
ImageFileOutput cover = new ImageFileOutput("cover.jpg", image).Frames(StreamType.Video, 1);
cover.ImageStream.Qscale(2);
// -> -i in.mkv -frames:v 1 -q:v:0 2 -map 0:v:0 cover.jpg
```

Colors of a source without color tags: set them on the **input** stream. An encoder ignores `ColorPrimaries` and
`ColorTrc` of the output stream; `Colorspace` and `ColorRange` of the output stream convert the picture.

```csharp
input.ImageStream.ColorPrimaries(ColorPrimaries.bt2020).ColorTrc(ColorTrc.smpte2084).Colorspace(Colorspace.bt2020nc);
// -> -color_primaries:v:0 bt2020 -color_trc:v:0 smpte2084 -colorspace:v:0 bt2020nc -i in.mkv
```

Network input. ffmpeg fails with "Option not found" when these options are on an input of another protocol:

```csharp
new VideoUrlInput(new Uri("https://example.com/in.mkv"), DemuxingFileFormat.matroska)
    .UserAgent("my app/1")
    .Headers("Referer: https://example.com/", "X-Id: 1")
    .Reconnect().ReconnectStreamed().ReconnectOnHttpError("429", "5xx");

new VideoUrlInput(new Uri("rtsp://192.168.1.2/live"), DemuxingFileFormat.rtsp).RtspTransport(RtspTransport.tcp);
```

## Subtitles

Burn‑in (render onto video) with the `subtitles` / `ass` video filters:

```csharp
using FFmpegArgs.Filters.VideoFilters;

imageMap.SubtitlesFilter().Charenc("UTF-8");   // subtitles=...:charenc=UTF-8
imageMap.AssFilter();                          // ass=...
```

Subtitle streams, which the player can turn on and off. Add a subtitle file with `AddSubtitlesInput`, or tell a video input
how many subtitle streams to map (`subtitleCount`, 0 by default), then give the maps to the output:

```csharp
SubtitleMap sub = ffmpegArg.AddSubtitlesInput(new SubtitleFileInput("vi.srt")).First();
VideoMap video = ffmpegArg.AddVideoInput(new VideoFileInput("in.mkv", 1, 1, subtitleCount: 2));   // video.SubtitleMaps

VideoFileOutput output = new VideoFileOutput("out.mp4", video.ImageMaps, video.AudioMaps, [sub]);
output.SubtitleStreams.First()
    .Codec("mov_text")                             // mp4 only takes mov_text, mkv also srt, ass...
    .Metadata("language", "vie");
ffmpegArg.AddOutput(output);
// -> -i vi.srt -i in.mkv -map 1:v:0 -map 1:a:0 -c:s:0 mov_text -metadata:s:s:0 language=vie -map 0:s:0 out.mp4
```

Keep the subtitles of the input next to the new one with `[.. video.SubtitleMaps, sub]`. Before C# 12, use an array instead of `[...]`.
Subtitles cannot go through a filter graph, so filters do not take a `SubtitleMap`.

Keep all subtitles of an input without knowing how many it has, or whether it has any:

```csharp
VideoMap video = ffmpegArg.AddVideoInput(new VideoFileInput("in.mkv"));
VideoFileOutput output = new VideoFileOutput("out.mkv", video.ImageMaps, video.AudioMaps)
    .MapAllSubtitles(video)   // -map 0:s?
    .CopySubtitle();          // one codec for all of them
// -> -i in.mkv -c:s copy -map 0:v:0 -map 0:a:0 -map 0:s? out.mkv
```

Extract a subtitle, or convert a subtitle file:

```csharp
SubtitleMap second = ffmpegArg.AddSubtitlesInput(new SubtitleFileInput("in.mkv", 2)).ElementAt(1);
ffmpegArg.AddOutput(new SubtitleFileOutput("second.srt", second));   // -i in.mkv -map 0:s:1 second.srt
```

Subtitle maps can be [optional](#streams-of-a-video-input) too:

```csharp
new VideoFileOutput("out.mkv", video.ImageMaps, video.AudioMaps, video.SubtitleMaps.Select(x => x.Optional()));
// -> ... -map 0:s:0? -map 0:s:1? out.mkv
```

Options for all subtitle streams of an output or input:

```csharp
output.Scodec("mov_text");    // -c:s mov_text
output.CopySubtitle();        // -c:s copy
input.SubCharenc("CP1252");   // -sub_charenc CP1252
```

## Pipes (stdin / stdout)

```csharp
using FFmpegArgs.Inputs;
using FFmpegArgs.Outputs;

FFmpegArg ffmpegArg = new FFmpegArg();
ImagePipeInput pipeIn = new ImagePipeInput(inputStream, DemuxingFileFormat.rawvideo);
ImageMap image = ffmpegArg.AddImagesInput(pipeIn).First();
ImagePipeOutput pipeOut = new ImagePipeOutput(outputStream, MuxingFileFormat.rawvideo, image);
ffmpegArg.AddOutput(pipeOut);
// FromArguments wires the pipe streams to the process stdin/stdout automatically.
```

## Execute: run ffmpeg / ffplay

```csharp
using FFmpegArgs.Executes;

// ffmpeg (default config resolves "ffmpeg" from PATH)
FFmpegRenderResult result = ffmpegArg
    .Render()
    .Execute()
    .EnsureSuccess();   // throws FFmpegRenderException with the last lines of ffmpeg
```

An existing output file is only overwritten with `new FFmpegArg(overWriteOutput: true)` or `.OverWriteOutput()` (`-y`).
Otherwise ffmpeg does not render but still exits with 0 (with several outputs, it may leave empty files for the ones before it): check it with `EnsureSuccess()`, which throws
`FFmpegOutputExistsException`, not with `ExitCode`. The log levels `quiet` and `panic` hide the message of ffmpeg, so
`EnsureSuccess()` cannot detect it then.

```csharp
using FFplayArgs;

// ffplay (self-contained FFplayRender in the FFplayArgs package)
FFplayArg ffplayArg = new FFplayArg();
// ... add inputs / filtergraph ...
FFplayRenderResult played = FFplayRender.FromArguments(ffplayArg, new FFplayRenderConfig()).Execute();

// or from raw arguments
FFplayRender.FromArgumentsList(new FFplayRenderConfig(),
    "-nodisp", "-autoexit", "-f", "lavfi", "-i", "sine=duration=0.3").Execute();
```

## Progress & cancellation

```csharp
using System.Threading;

using CancellationTokenSource cts = new CancellationTokenSource();
cts.CancelAfter(TimeSpan.FromSeconds(10));   // cancel -> the ffmpeg process is killed

FFmpegRenderResult result = ffmpegArg
    .Render()
    .Execute(progress =>
    {
        Console.WriteLine($"frame={progress.Frame} time={progress.Time} speed={progress.Speed}");
    }, cts.Token);
```

`Execute`/`ExecuteAsync` accept a `CancellationToken`; cancelling kills the ffmpeg/ffplay process
and throws `OperationCanceledException`.
