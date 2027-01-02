# FFmpegArgs — Tóm tắt Codebase

> Tài liệu sinh tự động từ việc đọc codebase (cập nhật: 2026-06-22).
> Phiên bản đang chuẩn bị: **3.0** (đã phát hành: 2.2).
> Link code dùng đường dẫn tương đối từ thư mục `docs/` (prefix `../`).

---

## 1. Tổng quan

**FFmpegArgs** là một thư viện C# kiểu *CLI-wrapper*: nó **sinh chuỗi argument** cho file thực thi `ffmpeg`/`ffplay` bằng một fluent API type-safe, rồi (tùy chọn) chạy tiến trình ffmpeg và đọc tiến độ encode.

Điểm nổi bật so với các wrapper khác: hệ thống **FilterGraph** mô hình hóa `-filter_complex` của ffmpeg — cho phép nối filter dạng chuỗi/đồ thị, tự sinh tên map (`[0:v:0]`, `[f_3]`...) và tự escape ký tự đặc biệt.

- Hỗ trợ input/output dạng **file / url / pipe (stdin/stdout)**.
- Hoạt động trên mọi hệ điều hành nếu chạy được `ffmpeg`.
- **~250 filter viết tay** + **470 filter auto-generate** ≈ **720 filter**.
- Không phụ thuộc NuGet bên ngoài (chỉ dùng BCL).

### Multi-targeting & ngôn ngữ
Cấu hình chung tại [ProjectBuildProperties.targets](../src/ProjectBuildProperties.targets):
- `TargetFrameworks`: **netstandard2.0; net6.0; net8.0**
- `LangVersion`: **12.0**, `Nullable`: **enable**
- `GenerateDocumentationFile`: true, tắt cảnh báo `CS1591`.

---

## 2. Bản đồ Solution (25 project code)

File giải pháp: [FFmpegArgs.sln](../src/FFmpegArgs.sln)

| Nhóm | Project | Vai trò |
|------|---------|---------|
| **Lõi** | `FFmpegArgs.Cores` | Class/interface nền tảng: Option, Map, Stream, Input/Output base, **FilterGraph**, enums, escaping. |
| | `FFmpegArgs` | Entry point: class **`FFmpegArg`** — gom input/output/filtergraph, sinh full commandline. |
| | `FFmpegArgs.Extensions` | Extension method fluent cho global/input/output/per-stream options. |
| **I/O** | `FFmpegArgs.Inputs` | Các loại input cụ thể (File/Url/Pipe/Concat cho Video/Audio/Image). |
| | `FFmpegArgs.Outputs` | Các loại output cụ thể. |
| | `FFmpegArgs.Inputs.Demuxers` | **Typed demuxer** (merge từ `features/mux-demux`): [BaseDemuxer](../src/FFmpegArgs.Inputs.Demuxers/BaseDemuxer.cs) + 5 ImageDemuxer ([Image2](../src/FFmpegArgs.Inputs.Demuxers/ImageDemuxers/Image2Demuxer.cs)/[Apng](../src/FFmpegArgs.Inputs.Demuxers/ImageDemuxers/ApngDemuxer.cs)/[Asf](../src/FFmpegArgs.Inputs.Demuxers/ImageDemuxers/AsfDemuxer.cs)/[Dash](../src/FFmpegArgs.Inputs.Demuxers/ImageDemuxers/DashDemuxer.cs)/[Rawvideo](../src/FFmpegArgs.Inputs.Demuxers/ImageDemuxers/RawvideoDemuxer.cs)) + `DemuxerExtensions`. |
| | `FFmpegArgs.Outputs.Muxers` | **Typed muxer**: [BaseMuxer](../src/FFmpegArgs.Outputs.Muxers/BaseMuxer.cs) → [BaseMp4Muxer](../src/FFmpegArgs.Outputs.Muxers/ImageMuxers/BaseMp4Muxer.cs) → [MovMuxer](../src/FFmpegArgs.Outputs.Muxers/ImageMuxers/MovMuxer.cs) (`-f mov`) / [Mp4Muxer](../src/FFmpegArgs.Outputs.Muxers/ImageMuxers/Mp4Muxer.cs) (`-f mp4`) chia sẻ `-movflags`; `MuxerExtensions` (`MovMux`/`Mp4Mux`). |
| **Thực thi** | `FFmpegArgs.Executes` | `FFmpegRender`, `FFmpegRenderConfig`, `FFmpegRenderResult`, `RenderProgress` — chạy ffmpeg, đọc tiến độ. |
| **Codec** | `FFmpegArgs.Codec` | Wrapper encoder/decoder (H.264 / HEVC / AV1 + nhiều bộ tăng tốc phần cứng). |
| **Filter** | `FFmpegArgs.Filters` | Base filter, attribute, **Expression engine**, interface khả năng. |
| | `.Filters.VideoFilters` (80) | Filter video viết tay, gồm `hwupload`/`hwdownload`/`hwmap`/`hwupload_cuda` để chuyển khung hình giữa CPU và GPU. |
| | `.Filters.AudioFilters` (97) | Filter audio viết tay. |
| | `.Filters.VideoSources` (24) / `.AudioSources` (9) / `.MultimediaSources` (2) | Source filter (sinh khung hình/âm thanh: testsrc, color, sine...). |
| | `.Filters.Multimedia` (7) | Filter đa phương tiện (concat, split, select...). |
| | `.Filters.VideoSinks` (1) / `.AudioSinks` (1) | Sink filter: `nullsink`, `anullsink`. |
| | `.Filters.OpenCLVideoFilters` (17) | Filter tăng tốc OpenCL. |
| | `.Filters.VAAPIVideoFilters` (13) | Filter VAAPI (chưa chạy thử trên thiết bị thật, chỉ đối chiếu với ffmpeg 9.0). |
| | `.Filters.Generated` (567) | Filter **auto-generate** từ `ffmpeg -filters`/`-h filter=<name>`. |
| **ffplay** | `FFplayArgs` | Wrapper `ffplay`: `FFplayArg` (đúng một input, tách `FilterGraph` thành `-vf`/`-af`), option typed theo `ffplay -h`, `FFplayRender` chạy ffplay (pipe stdin, huỷ bằng token, filter script tạm). |
| **Công cụ** | `Autogens` | Console app (net8.0) sinh code: filter `.g.cs`, enum Codecs/Demuxer/Muxer. |
| **Test** | `FFmpegArgs.Test` | MSTest (net8.0) — **không cần ffmpeg**, chỉ dựng & kiểm tra chuỗi argument. Chạy trên CI. |
| | `FFmpegArgs.Test.Aot` | App console (net8.0) publish bằng NativeAOT — **không cần ffmpeg**. Chạy trên CI. |
| | `FFmpegArgs.Test.Render` | MSTest (net8.0) — **cần ffmpeg + media** (FFmpegArg, Pipe, AVStreamOption, DrawText, slideshow). Không chạy CI; define `Render` ở Debug để thực thi ffmpeg. |

---

## 3. Kiến trúc lõi (`FFmpegArgs.Cores`)

### 3.1 Cây kế thừa Option
Mọi thành phần sinh argument đều bắt nguồn từ một dictionary option:

```
BaseOption (Options: Dictionary<key,val>)          -> ../FFmpegArgs.Cores/BaseOption.cs
 └ BaseArgsOption (GetOptionArgs)                   -> ../FFmpegArgs.Cores/BaseArgsOption.cs
    └ BaseArgsOptionFlag (Flags: HashSet)           -> ../FFmpegArgs.Cores/BaseArgsOptionFlag.cs
       └ BaseInputOutput (PipeStream, AVStreamArgs) -> ../FFmpegArgs.Cores/BaseInputOutput.cs
          ├ BaseInput  -> ../FFmpegArgs.Cores/Inputs/BaseInput.cs
          └ BaseOutput -> ../FFmpegArgs.Cores/Outputs/BaseOutput.cs
```
- `SetOption / SetOptionRange / SetFlag` là cách "thoát hiểm" để thêm option chưa có wrapper.

### 3.2 Input / Output / Stream
- Input base: [BaseInput.cs](../src/FFmpegArgs.Cores/Inputs/BaseInput.cs), phân nhánh [ImageInput](../src/FFmpegArgs.Cores/Inputs/ImageInput.cs) / [AudioInput](../src/FFmpegArgs.Cores/Inputs/AudioInput.cs) / [VideoInput](../src/FFmpegArgs.Cores/Inputs/VideoInput.cs) / [SubtitleInput](../src/FFmpegArgs.Cores/Inputs/SubtitleInput.cs) (video = nhiều image stream + audio stream + subtitle stream, mặc định 0 subtitle).
- Output base: [BaseOutput.cs](../src/FFmpegArgs.Cores/Outputs/BaseOutput.cs), tương tự với [VideoOutput](../src/FFmpegArgs.Cores/Outputs/VideoOutput.cs).
- Stream (một luồng `v`/`a`/`s` với index): [BaseAVStream.cs](../src/FFmpegArgs.Cores/Streams/BaseAVStream.cs).
  - `InputAVStream.GetAllArgs()` sinh `-c:v:0 ...` (per-stream codec/option đầu vào).
  - `OutputAVStream.GetAllArgs()` sinh cả `-map [name]` + `-c:v:0 ...` (đầu ra).

### 3.3 Hệ thống Map (kết nối)
[BaseMap.cs](../src/FFmpegArgs.Cores/Maps/BaseMap.cs) là "dây nối" giữa input/filter và filter/output:
- `MapName`: nếu là input → `"{index}:v:{streamIndex}"` (audio `a`, subtitle `s`); nếu là output của filter → tên tự sinh `f_{filterIndex}`.
- `IsInput`, `IsMapped` (đã dùng chưa) — dùng để validate đồ thị.
- Phân loại: [ImageMap](../src/FFmpegArgs.Cores/Maps/ImageMap.cs), [AudioMap](../src/FFmpegArgs.Cores/Maps/AudioMap.cs), [SubtitleMap](../src/FFmpegArgs.Cores/Maps/SubtitleMap.cs), [VideoMap](../src/FFmpegArgs.Cores/Maps/VideoMap.cs) (nhóm image+audio+subtitle maps).
- `SubtitleMap` chỉ có từ input và chỉ nối thẳng tới output: ffmpeg không có filter graph cho subtitle nên không filter nào nhận nó.
- `ImageMap`/`AudioMap`/`SubtitleMap` có `Optional()`: trả về map mới sinh `-map 0:a:0?` (thiếu stream thì ffmpeg bỏ qua thay vì lỗi). Chỉ dùng cho map của input, không đưa vào filter được, và một output phải có ít nhất một map không tuỳ chọn.

### 3.4 FilterGraph — trái tim của thư viện
[FilterGraph.cs](../src/FFmpegArgs.Cores/Filters/FilterGraph.cs) + [BaseFilter.cs](../src/FFmpegArgs.Cores/Filters/BaseFilter.cs) + [FilterChain.cs](../src/FFmpegArgs.Cores/Filters/FilterChain.cs):

1. Mỗi `BaseFilter` khi khởi tạo nhận các map đầu vào, **tự đăng ký** vào `FilterGraph` (`AddFilter`) và tự tạo map đầu ra qua `AddMapOut()`.
2. `GetFilterValue()` sinh `[in1][in2]name=opt1=val1:opt2=val2[out1]` — giá trị một filter.
3. Khi build, `FilterGraph.GetFiltersArgs()`:
   - Kiểm tra không còn map nào "treo" (chưa map vào đâu) → ném lỗi nếu có.
   - Cờ `AutoSinkUnusedMapOut` (mặc định `false`): nếu bật, mọi map out chưa dùng được tự gắn sink (`nullsink`/`anullsink` theo kiểu map qua [AutoSinkFilter](../src/FFmpegArgs.Cores/Filters/AutoSinkFilter.cs)) thay vì ném lỗi "treo". Output thật (đã map ra stream) không bao giờ bị sink; việc bảo đảm command có ≥1 output do `FFmpegArg.GetOutputsArgs` lo (ném "Output is empty").
   - **useChain=true** (mặc định): [FilterChain.BuildChains](../src/FFmpegArgs.Cores/Filters/FilterChain.cs) gộp các filter nối tiếp 1-vào-1-ra thành chuỗi `f1,f2,f3` để rút gọn; nối các chuỗi bằng `;`.
   - **useChain=false**: mỗi filter là một mệnh đề riêng, nối bằng `;`.
4. **Escaping 2 cấp** tại [FilterExtensions.cs](../src/FFmpegArgs.Cores/Extensions/FilterExtensions.cs): Lv1 (giá trị option) + Lv2 (mức filter). *(Lv3 — mức argument — còn bỏ ngỏ, đang comment.)*

### 3.5 Interface đánh dấu khả năng
Hệ thống interface marker phong phú trong [Interfaces/](../src/FFmpegArgs.Cores/Interfaces/) và [FFmpegArgs.Filters/Interfaces/](../src/FFmpegArgs.Filters/Interfaces/):
- Loại media: `IImage`, `IAudio`, `ISubtitle`.
- Codec/stream: `ICodec`, `ICodecEncoder`, `ICodecDecoder`, `IStream`, `IInputStream`, `IOutputStream`...
- Demux/Mux (merge `features/mux-demux`): `IDemux` (← `IInput`), `IMux` (← `IOutput`), `IAudioDemux`/`IImageDemux`, `IAudioMux`/`IImageMux` — ràng buộc cho `Format(...)` và các typed demuxer/muxer.
- Khả năng filter: `ITimelineSupport` (`.Enable("expr")`), `ICommandSupport`, `ISliceThreading`, `IFramesync`, `IResamplerOptions`.
- FilterGraph: `IFilterGraph`, `IImageFilterGraph`, `IAudioFilterGraph`.

---

## 4. Hệ thống Filter

### 4.1 Base & cách viết một filter
- Base type theo cặp vào→ra: `ImageToImageFilter`, `AudioToAudioFilter`, `SourceToImageFilter`, `SourceToAudioFilter`... trong [FFmpegArgs.Filters/BaseFilters/](../src/FFmpegArgs.Filters/BaseFilters/).
- **Expression engine** [FFmpegExpression.cs](../src/FFmpegArgs.Filters/Expressions/FFmpegExpression.cs): parse & validate biểu thức ffmpeg (abs/sin/cos/if/clip...) theo thuật toán shunting-yard, dùng cho các tham số động (vd. `x="(W-w)/2"`).
- Attribute `FloatRangeAttribute` để gắn min/max cho enum option.

Mẫu một filter (vd. [ScaleFilter.cs](../src/FFmpegArgs.Filters.VideoFilters/Filters/ScaleFilter.cs), [OverLayFilter.cs](../src/FFmpegArgs.Filters.VideoFilters/Filters/OverLayFilter.cs), [ColorKeyFilter.cs](../src/FFmpegArgs.Filters.VideoFilters/Filters/ColorKeyFilter.cs)):
```csharp
public class ScaleFilter : ImageToImageFilter, ICommandSupport {
    internal ScaleFilter(ImageMap map) : base("scale", map) { AddMapOut(); }
    public ScaleFilter W(ExpressionValue w) { ... }   // fluent setter
}
public static class ScaleFilterExtension {
    public static ScaleFilter ScaleFilter(this ImageMap m) => new ScaleFilter(m);
}
```
→ Người dùng gọi `map.ScaleFilter().W("iw/3").H("ih/3").MapOut` (lấy map đầu ra), hoặc `.SplitFilter(2).MapsOut` (nhiều đầu ra).

### 4.2 Filter auto-generate
- Project [Autogens](../src/Autogens/Program.cs) chạy **LIVE** `ffmpeg -filters` / `-h filter=<name>` / `-formats` / `-codecs` từ `ffmpeg.exe` của gói NuGet `TqkLibrary.FFmpeg.Gpl3.Tools.Win.x64` (KHÔNG đọc `docs/dump/` — đó chỉ là snapshot backup, hiện là **ffmpeg n9.0-2-g03d9533176**; đổi version ffmpeg thì đổi version gói trong [Autogens.csproj](../src/Autogens/Autogens.csproj)), dùng **Roslyn** (`Microsoft.CodeAnalysis.CSharp`) sinh các file `.g.cs` vào [FFmpegArgs.Filters.Generated/Gen/](../src/FFmpegArgs.Filters.Generated/Gen/) + 3 enum `Codecs`/`DemuxingFileFormat`/`MuxingFileFormat` vào [FFmpegArgs.Cores/Enums/](../src/FFmpegArgs.Cores/Enums/). Regen phải chạy với **CWD = gốc repo** (generator dùng đường dẫn tương đối).
- Generated khác filter viết tay: **chỉ có option cơ bản**, không có validate expression, ít interface, doc lấy từ help text. Ví dụ [HflipFilterGen.g.cs](../src/FFmpegArgs.Filters.Generated/Gen/HflipFilterGen.g.cs).
- Logic sinh: [FiltersGen.cs](../src/Autogens/Filter/FiltersGen.cs); danh sách filter **bị bỏ qua** (loại `N->N`, `|->N`, thiếu doc) ghi tại `docs/dump/NotAutoGen_window.txt`.

---

## 5. Input / Output / Options

- Input cụ thể ([FFmpegArgs.Inputs/](../src/FFmpegArgs.Inputs/)): `VideoFileInput`, `AudioFileInput`, `ImageFileInput`, `SubtitleFileInput`, `*PipeInput`, `*UrlInput`, `VideoFilesConcatInput`, `ImageFilesConcatInput`, `*FilterGraphInput`. *(`FilterStringInput` đang comment toàn bộ — chưa kích hoạt.)*
- Output cụ thể ([FFmpegArgs.Outputs/](../src/FFmpegArgs.Outputs/)): `VideoFileOutput`, `AudioFileOutput`, `ImageFileOutput`, `SubtitleFileOutput`, `*PipeOutput`, `*UrlOutput`.
- Option khai báo qua extension ([FFmpegArgs.Extensions/](../src/FFmpegArgs.Extensions/)): global (`-y`, `-hide_banner`...), input/output (`-f`, `-ss`, `-stream_loop`...), per-stream video/audio/subtitle (`-r`, `-vframes`...). Enum format sinh sẵn: [DemuxingFileFormat.g.cs](../src/FFmpegArgs.Cores/Enums/DemuxingFileFormat.g.cs), [MuxingFileFormat.g.cs](../src/FFmpegArgs.Cores/Enums/MuxingFileFormat.g.cs).

---

## 6. Thực thi (`FFmpegArgs.Executes`)

Luồng: `FFmpegArg.GetFullCommandline()` → `FFmpegRender` → `Execute()`.

- [FFmpegRender.cs](../src/FFmpegArgs.Executes/FFmpegRender.cs): `BuildProcess()` tạo `ProcessStartInfo` (redirect stdin/stdout/stderr), gắn handler parse stderr; `Execute()/ExecuteAsync()` (có/không callback tiến độ, có `CancellationToken`). Hỗ trợ pipe qua `WithStdInStream` / `WithStdOutStream`.
- [FFmpegRenderConfig.cs](../src/FFmpegArgs.Executes/FFmpegRenderConfig.cs): đường dẫn binary (mặc định `"ffmpeg"`), thư mục làm việc, dùng filter-chain hay không, ép dùng filter-script (mặc định file tạm tên duy nhất, ghi lúc Execute và xoá sau khi ffmpeg thoát; đặt `FilterScriptName` thì file được giữ lại), giới hạn độ dài argument (Windows ~32766).
- [FFmpegRenderResult.cs](../src/FFmpegArgs.Executes/FFmpegRenderResult.cs): `ExitCode`, `ErrorDatas`, `EnsureSuccess()` (ném `FFmpegRenderException` nếu exit code khác 0; ném lớp con [FFmpegOutputExistsException](../src/FFmpegArgs.Executes/Exceptions/FFmpegOutputExistsException.cs) nếu file output đã có mà thiếu `-y`, lúc đó ffmpeg vẫn trả 0; `-loglevel quiet`/`panic` thì không dò được).
- [RenderProgress.cs](../src/FFmpegArgs.Executes/RenderProgress.cs): regex parse `frame=/fps=/size=/time=/bitrate=/speed=` từ stderr.

---

## 7. Codec (`FFmpegArgs.Codec`)

39 file wrapper. Base: [BaseCodec.cs](../src/FFmpegArgs.Codec/BaseCodec.cs) → `BaseCodecEncoder` / `BaseCodecDecoder`.

Độ phủ encoder video rất rộng (mới bổ sung HEVC & AV1 gần đây — xem git log):
- **H.264**: libx264, nvenc, vaapi, qsv, mf, amf, libopenh264.
- **HEVC/H.265**: libx265, nvenc, vaapi, qsv, mf, amf.
- **AV1**: libaom-av1, librav1e, nvenc, qsv, vaapi, amf.
- Decoder: H264 / HEVC / AV1 ([Decoders/Images/](../src/FFmpegArgs.Codec/Decoders/Images/)).
- Audio: chủ yếu qua extension ([Encoders/Audios/](../src/FFmpegArgs.Codec/Encoders/Audios/)) — ít wrapper class chuyên biệt.

Mỗi encoder phơi bày enum preset/tune/profile/rate-control... dưới dạng fluent (vd. [IH264_libx264_Encoder.cs](../src/FFmpegArgs.Codec/Encoders/Images/IH264_libx264_Encoder.cs)).

---

## 8. Build / Đóng gói / Test

- **Đóng gói NuGet** bằng PowerShell + `dotnet pack` + `.nuspec` per-project:
  - **Phát hành bằng tag** `vMAJOR.MINOR.PATCH` trên `master`: [release.yml](../.github/workflows/release.yml) chạy test → pack đúng version của tag → GitHub Release → nuget.org qua Trusted Publishing (OIDC, không có API key).
  - **Hotfix một gói** bằng tag `<Gói>/vMAJOR.MINOR.PATCH` (vd `FFmpegArgs.Codec/v2.3.1`): chỉ phát hành gói đó, phụ thuộc `FFmpegArgs.*` giữ ở bản chung gần nhất. Luật của cả hai loại tag nằm ở `Resolve-Release` trong [FunctionModule.psm1](../src/FunctionModule.psm1), cách dùng ở mục Release của [README.MD](../README.MD).
  - Danh sách gói phát hành: `Get-PackageIds` trong [FunctionModule.psm1](../src/FunctionModule.psm1). [NugetAll.ps1](../src/NugetAll.ps1) và [BuildSingle.psm1](../src/BuildSingle.psm1) chỉ pack ở máy vào `artifacts/`, không push.
  - Version truyền qua `-p:Version=...`; không truyền thì là `0.0.0-dev`. [ProjectBuildProperties.targets](../src/ProjectBuildProperties.targets) suy ra `AssemblyVersion = Major.Minor.0.0` và hai token nuspec: `$version$` (version gói) và `$dependencyVersion$` (version các gói `FFmpegArgs.*` nó phụ thuộc; bằng `$version$`, trừ khi hotfix).
  - Đóng gói `.dll/.xml` + README; PDB và source nhúng trong DLL (`DebugType=embedded`, `EmbedAllSources`), không có `.snupkg`.
- **NativeAOT / trimming**: các thư viện build net8.0 với `IsAotCompatible`, cảnh báo IL2xxx/IL3xxx là lỗi build ([ProjectBuildProperties.targets](../src/ProjectBuildProperties.targets)). Reflection chỉ dùng để đọc tên và attribute của enum; lấy các giá trị enum bằng `Enum.GetValues<T>()` (netstandard2.0 dùng bản cũ trong `#if`), không dùng `Enum.GetValues(Type)`.
- **Test** (2 project MSTest và 1 app console, net8.0):
  - [FFmpegArgs.Test/](../src/FFmpegArgs.Test/) — **không phụ thuộc ffmpeg**, chỉ dựng & kiểm tra chuỗi argument (build-args [BuildTest/](../src/FFmpegArgs.Test/BuildTest/), feature [FeatureTest/](../src/FFmpegArgs.Test/FeatureTest/): Expression/Rational, codec, render-progress, escaping...). Chạy được trên CI, không cần `ffmpeg`/media.
  - [FFmpegArgs.Test.Render/](../src/FFmpegArgs.Test.Render/) — **integration chạy ffmpeg thật + media**, ffmpeg lấy từ gói NuGet `TqkLibrary.FFmpeg.Gpl3.Tools.Win.x64` nên chỉ chạy trên Windows x64 (`FFmpegArgTest`, `PipeTest`, `AVStreamOptionTest`, `DrawTextTest`, [TanersenerSlideShow/](../src/FFmpegArgs.Test.Render/TanersenerSlideShow/) + [Resources/](../src/FFmpegArgs.Test.Render/Resources/)). Define `Render` ở Debug để thực thi ffmpeg; không chạy trên CI.
  - [FFmpegArgs.Test.Aot/](../src/FFmpegArgs.Test.Aot/) — app console publish bằng NativeAOT rồi chạy, exit code 0 là đạt; kiểm các chỗ thư viện dùng reflection. Không cần ffmpeg, cần trình biên dịch C++ (trên Windows là workload C++ của Visual Studio).
- **CI** ([.github/workflows/ci.yml](../.github/workflows/ci.yml)): build + chạy `FFmpegArgs.Test`, publish + chạy `FFmpegArgs.Test.Aot` trên `ubuntu-latest` (.NET 8); `release.yml` gọi lại workflow này trước khi pack.
- **Quy ước code** [.editorconfig](../.editorconfig): C# 12, PascalCase, interface prefix `I`, namespace block-scoped, CRLF, indent 4.

---

## 9. Vấn đề / khoảng trống đã ghi nhận

| # | Hạng mục | Trạng thái | Vị trí |
|---|----------|-----------|--------|
| 1 | ~~`FFplayArg` sinh `-filter_complex` mà ffplay không có~~ | **Đã xử lý**: tách thành `-vf`/`-af` (script: `-/vf`, `-/af`) | [FFplayFilters.cs](../src/FFplayArgs/FFplayFilters.cs) |
| 2 | Không có `buffersink`/`abuffersink`: chỉ dành cho API libavfilter, dùng trong ffmpeg CLI thì tiến trình treo | Chủ đích | [NullsinkFilter.cs](../src/FFmpegArgs.Filters.VideoSinks/Filters/NullsinkFilter.cs) |
| 3 | ~~`FilterStringInput` (lavfi) comment toàn bộ~~ | **Đã làm**: kích hoạt lại (token RAW) + test | [FilterStringInput.cs](../src/FFmpegArgs.Inputs/FilterStringInput.cs) |
| 4 | ~~`FFplayArgs` không có lớp execute~~ | **Đã xử lý**: `FFplayRender`, `FFplayRenderConfig`, `FFplayRenderResult` | [FFplayRender.cs](../src/FFplayArgs/FFplayRender.cs) |
| 5 | ~~`Inputs.Demuxers` / `Outputs.Muxers` trùng giữa typed & extension generic + bug namespace `BaseMuxer`~~ | **Đã hợp nhất** về typed API (`input.XxxDemux`/`output.XxxMux`): thêm `Image2Demuxer`, `MovMuxer`/`Mp4Muxer`; dời `-re` sang generic; xóa `MuxerDemuxerOptionsExtension`; sửa namespace `BaseMuxer` | [Image2Demuxer.cs](../src/FFmpegArgs.Inputs.Demuxers/ImageDemuxers/Image2Demuxer.cs), [BaseMp4Muxer.cs](../src/FFmpegArgs.Outputs.Muxers/ImageMuxers/BaseMp4Muxer.cs) |
| 6 | Filter generated thiếu expression/timeline/validate; loại `N->N`, `|->N` bị bỏ qua | Hạn chế độ phủ (đã sinh lại theo ffmpeg n9.0, nhận diện thêm expression) | `docs/dump/NotAutoGen_window.txt` |
| 7 | Escaping Lv3 (mức process arg/shell) | **Giữ stub** (không cần do thực thi qua `ArgumentList`, không qua shell) | [FilterExtensions.cs](../src/FFmpegArgs.Cores/Extensions/FilterExtensions.cs) |
| 8 | ~~Test phụ thuộc nhiều vào ffmpeg thật + media cục bộ~~ | **Đã xử lý**: tách [FFmpegArgs.Test/](../src/FFmpegArgs.Test/) (no-ffmpeg, CI) và [FFmpegArgs.Test.Render/](../src/FFmpegArgs.Test.Render/) (cần ffmpeg) | [ci.yml](../.github/workflows/ci.yml) |

> Việc còn lại nằm ở [ROADMAP-vi.md](ROADMAP-vi.md) và [Backlog-vi.md](Backlog-vi.md).

---

## 10. Cập nhật v2.3 (đợt mở rộng roadmap)

- **Symbol/source debug** ([ProjectBuildProperties.targets](../src/ProjectBuildProperties.targets)): `DebugType=embedded` + `EmbedAllSources` + `Microsoft.SourceLink.GitHub`; mọi nuspec bỏ pack `.pdb` rời. Không dùng `.snupkg` thật được do pack qua custom `<NuspecFile>` (SDK bỏ qua symbol package).
- **lavfi input** `FilterStringInput` (`-f lavfi -i`) — token RAW (không tự bọc `"`).
- **Execute ffplay**: `FFplayRender`/`FFplayRenderConfig`/`FFplayRenderResult` + `Render(this FFplayArg)` trong [FFplayArgs/](../src/FFplayArgs/) (không reference Executes); huỷ bằng token thì kill ffplay và ném `OperationCanceledException`.
- **Cancel**: xác nhận `FFmpegRender` kill process khi cancel (`token.Register(Kill)`) + render test timeout.
- **Audio encoders**: 8 lớp [Encoders/Audios/](../src/FFmpegArgs.Codec/Encoders/Audios/) (aac/libmp3lame/ac3/eac3/flac/alac/libopus/libvorbis), selector `-c:a:0 <name>`.
- **Muxer/demuxer options** — **đã hợp nhất về typed API** (`input.XxxDemux(d => …)` / `output.XxxMux(m => …)`):
  - Demuxer typed [FFmpegArgs.Inputs.Demuxers](../src/FFmpegArgs.Inputs.Demuxers/): 4 ImageDemuxer (Apng/Asf/Dash/Rawvideo) + `Image2Demuxer` (`-start_number`/`-pattern_type`/`-loop`/`-framerate`, ép `-f image2`); `DemuxerExtensions` hậu tố `*Demux` (overload bare + `Action<TDemuxer>`).
  - Muxer typed [FFmpegArgs.Outputs.Muxers](../src/FFmpegArgs.Outputs.Muxers/): `MovMuxer`(`-f mov`)/`Mp4Muxer`(`-f mp4`) chia sẻ `-movflags` (enum `MovFlag`) qua `BaseMp4Muxer`; `MuxerExtensions` (`MovMux`/`Mp4Mux`).
  - `-re` giữ generic ở [InputOutputOptionsExtension.cs](../src/FFmpegArgs.Extensions/InputOutputOptionsExtension.cs); interface `IDemux`/`IMux`/`IAudioDemux`/`IImageDemux`/`IAudioMux`/`IImageMux`; `Format(DemuxingFileFormat/MuxingFileFormat)` ràng buộc `IDemux`/`IMux`, bản nhận `string` cho output nằm riêng ở [OutputFormatExtension.cs](../src/FFmpegArgs.Extensions/OutputFormatExtension.cs) vì trùng chữ ký với bản input; thêm overload `SetOption(Size)` trong [BaseOption.cs](../src/FFmpegArgs.Cores/BaseOption.cs). `MuxerDemuxerOptionsExtension` đã xóa.
- **Subtitle**: stream/map có kiểu theo đúng khuôn audio (`AddSubtitlesInput`, `VideoMap.SubtitleMaps`, `VideoOutput.SubtitleStreams`, codec riêng từng stream), test chạy thật ở [SubtitleRenderTest.cs](../src/FFmpegArgs.Test.Render/FeatureTest/SubtitleRenderTest.cs); option cho cả output/input: `-c:s` (`Scodec`/`CopySubtitle`) + `-sub_charenc` ([SubtitleAVStreamOptionsExtension.cs](../src/FFmpegArgs.Extensions/StreamSpecifiers/SubtitleAVStreamOptionsExtension.cs)); burn-in (`subtitles`/`ass`) đã có sẵn.
- **Culture**: mọi thư viện format/parse số bằng `InvariantCulture`, analyzer culture là lỗi build; enum của filter dùng `[Name(...)]` + `GetEnumAttribute` (vd `FadeType.In`→`in` chứ không `ın`).
- **Tài liệu**: [EXAMPLES.md](EXAMPLES.md) ví dụ theo nhóm tính năng.
- **Đồng bộ ffmpeg version**: filter và 3 enum codec/format đã regen lên **ffmpeg n9.0**, dump `docs/dump/` cập nhật theo.
- **HOÃN** (rủi ro khi không giám sát): `.snupkg` thật (cần migrate SDK-pack).
