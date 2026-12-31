# Upgrading from 2.2 to 3.0

Version 3.0 is generated from and tested with **ffmpeg 9.0**. Most changes below fix commands that ffmpeg rejected or misread.
Rebuild your project first: the compiler reports the renamed and removed members. The section [Same code, different behavior](#same-code-different-behavior) lists what the compiler does not report.

## Same code, different behavior

| What | 2.2 | 3.0 |
|---|---|---|
| Canceling `Execute`/`ExecuteAsync` | usually returned a result with a failing exit code | throws `OperationCanceledException` |
| Backslash in a filter option (paths, text) | reached the filter doubled | reaches the filter unchanged; remove your workaround |
| Spaces, tabs and new lines around a filter option | ffmpeg removed them | reach the filter, such as the padding of a `drawtext` text. Trim values that are names, numbers or paths |
| `ConcatDemuxer(file, safe: true)` | wrote `-safe 0` | writes `-safe 1`, ffmpeg then rejects absolute paths. The default command is still `-safe 0` |
| Filter script | always `FS.txt` in the working directory, written by `Render()`, never deleted | temporary file, written by `Execute`, deleted after ffmpeg exits. A name set with `WithFilterScriptName` is kept |
| Long commands on Windows | failed with `Win32Exception` | the filter graph moves to a script automatically, with an option that needs ffmpeg 7 or later |
| stdin | inherited; ffmpeg could wait forever for `[y/N]` | `-nostdin` is added when no stdin stream is set. `FFmpegRender` can no longer run other programs such as ffprobe |
| Output file exists and `OverWriteOutput()` is missing | asked `[y/N]` | ffmpeg does not render and exits with 0 (with several outputs, the ones before it may be left as empty files); `EnsureSuccess()` throws `FFmpegOutputExistsException` (not with `-loglevel quiet` or `panic`, which hide the message of ffmpeg). `new FFmpegArg(true)` overwrites |
| Enum options of encoders | written as numbers | written as names: ffmpeg renumbered some of them, such as the nvenc presets. Tests that compare command lines change |
| `X264Params` with a dictionary | values written as is | values are escaped; do not escape them yourself |
| Expressions with an unknown name | the name was ignored and reached ffmpeg | throws `InvalidTokenExpressionException` |
| `$"..."` passed to an expression, such as `X($"iw*{0.5}")` | numbers followed the culture of the machine, `0,5` on some | always `0.5`, if your project uses C# 10 or later. A `string` built before the call still follows the culture: use `FormattableString.Invariant` |
| `Codec(...)` or a decoder class on an input stream of `FFplayArg` | ffplay failed with "Option not found" | throws `InvalidOperationException`. Use `Vcodec`, `Acodec` or `Codec` of `FFplayArg` |
| Generated filters with several inputs, such as `a.HstackFilterGen(b, c)` | the number of inputs was not written, ffmpeg failed with more than the default | written: `inputs=3`, `nbirs=2` (`afir`), `ref=1` (`bm3d`), `ppsrc=1` (`decimate`, `fieldmatch`), `guidance=on` (`guided`), `reference=1` (`limitdiff`); `premultiply` and `unpremultiply` with one input get `inplace=1`. Too few or too many inputs throw `InvalidRangeException`. A call such as `.inputs(3)` still works. `headphone`, `lv2` and `mergeplanes` still need their own options |
| Values that ffmpeg rejects | often passed | throw `InvalidRangeException` |

## Renamed

- Decoders: `Av1CodecDecoder` and `H264CodecDecoder` are `Av1_CodecDecoder` and `H264_CodecDecoder`; the extension methods `Av1Codec` and `H264Codec` are `Av1_Codec` and `H264_Codec`.
- Encoder enums follow the class: `Libx264_*` is `H264_libx264_*`, `LibOpenH264_*` is `H264_libopenh264_*`.
- Encoder methods follow the ffmpeg option: `RateControl` is `Rc`, `CRF` is `Crf`, `TwoPass` is `_2pass`, `CutOff` is `Cutoff`, `QP`/`AQ`/`SEI` are `Qp`/`Aq`/`Sei`.
- `LogLevel`, `VSyncMethod`, `OutputVStreamTop` moved to the namespace `FFmpegArgs.Cores.Enums`.
- `AdynamicequalizerMode.Cut`/`Boost` are `CutBelow`/`CutAbove`/`BoostBelow`/`BoostAbove`; `AcrossfadeCurve.nofad` is `nofade`; `DatascopeFilter.Mode(Size)` is `Size(Size)`.
- `XfadeFilder` is `XfadeFilter` (the old name still works, but is obsolete).
- `FFmpegRenderException.OutputDatas` is `ErrorDatas`, as in `FFmpegRenderResult`.
- The enum `VideoSizeUtils` is `VideoSizeName`.

## Changed signatures

- `AfirFilter`, `AxcorrelateFilter`, `ConvolveFilter`, `DeconvolveFilter`, `XfadeOpenclFilter` take the second stream that ffmpeg requires.
- `Bm3dFilter.Ref`, `DecimateFilter.Ppsrc`, `ProgramOpenclFilter.Inputs`, `AfirFilter.Nbirs` are replaced by overloads that take the extra streams.
- `Target` takes `TargetType` and `TargetNorm`. `Aspect` only exists on output video streams, `Delay` only on output streams.
- `SwsFlags` is a `[Flags]` enum: combine values with `|`.
- Generated filters: `Ebur128FilterGen`, `AphasemeterFilterGen`, `AiirFilterGen`, `AnequalizerFilterGen`, `AvsynctestFilterGen` have `AudioMapOut` and `ImageMapOut`. Options that take flags use `[Flags]` enums.
- Resampler: mix levels and `DitherScale` take a `float`, `Cheby` a `bool`. `AfirsrcFilter` `Frequency`/`Magnitude`/`Phase` take a `double[]`.
- `Threads` moved from `FFmpegArg` to the streams, because it only limited the decoders of the first input. Use `output.ImageStream.Threads(4)` for the encoder, `input.ImageStream.Threads(4)` for the decoder.
- `IFFmpegArg` has the new members `AddSubtitlesInput` and `AddInput(SubtitleInput)`; only your own implementations of the interface are affected.
- `new Rational()` is gone, use `Rational(num, den)`.
- `F`, `Format` and the pipe and url constructors also take the format as a `string`, so the literal `default` in its place is ambiguous. Name the format instead.
- New extension methods such as `Metadata`, `Tag`, `Bsf`, `Frames` and `Disposition`, and new enums such as `StreamType` and `ColorRange`, can clash with your own of the same name. Remove yours or write the full name.
- `MaxAlloc` takes a `long`; -1 means no limit.
- `Atag` only exists on outputs with audio. `Vtag` and `Stag` are for video and subtitles, `Tag` is for one stream.
- The methods of `Hevc_libx265_CodecEncoder` return the class, so `SetOption` can follow them. The interface `IHevc_libx265_Encoder` is gone.

## Removed

Options that ffmpeg does not have: `LogToDbg` (AMF), `FrameNumber`, `CodecTag`, `HasBFrames`, `BlockAlign`, `RcOverrideCount`, `SliceCount`, `BitsPerCodedSample`, `AdynamicequalizerFilter.Knee`/`Slew`, `BufferFilter.SwsParam`, the resampler channel counts (use the channel layout setters), `AV_SAMPLE_FMT_NONE`, `AV_SAMPLE_FMT_NB`.

`Input(path)` on inputs: it wrote a second `-i` before the one of the input itself, which shifted the stream indexes. Pass the path to the constructor, such as `new VideoFileInput(path)`.

## Obsolete

- `VSync` and `Top`: removed in ffmpeg 9.0. Use `FpsMode` and the `setfield` filter.
- `Timestamp`: writes a wrong time. Use `Metadata("creation_time", "2025-01-01T00:00:00Z")`.
- `Aframes`, `Vframes` and `Dframes`: use `Frames(StreamType.Audio, count)`, `Frames(StreamType.Video, count)` and `Frames(StreamType.Data, count)` of the output, or `Frames(count)` of one stream.
- Old nvenc presets and rate control modes: ffmpeg 8 accepts them, 9.0 does not.
- `PpFilterGen`: ffmpeg 8.0 removed the `pp` filter.
- `PixFmt.xvmc` and `auto` of the generated `out_color_matrix` (`scale`, `scale2ref`): ffmpeg 7.0 and later reject them.
  `ScaleFilter.OutColorMatrix(ScaleColorMatrix.auto)` is rejected too, but the compiler does not warn: `InColorMatrix` takes the same enum.

## Known limits

- `fieldmatch` with a second input (`ppsrc=1`) can crash ffmpeg 8.0.1 and 9.0 (`Assertion fm->got_frame`). It is a bug of ffmpeg: the same command typed by hand crashes too.
- Data and attachment streams cannot be mapped with a typed API yet. Use `AddOption("-map", "0:t:0")` on the output, which can be called many times.
- `Scodec()` and `CopySubtitle()` do not map anything: without subtitle maps they have no effect. Give the maps to the constructor of the output, see [Subtitles](EXAMPLES.md#subtitles).
