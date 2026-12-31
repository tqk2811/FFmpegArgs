# FFmpegArgs — Roadmap phát triển

> Đề xuất kế hoạch phát triển dựa trên hiện trạng codebase (xem [CODEBASE_SUMMARY-vi.md](CODEBASE_SUMMARY-vi.md)).
> Phiên bản đang chuẩn bị: **3.0** (đã phát hành: 2.2). Đây là *đề xuất* — thứ tự ưu tiên có thể điều chỉnh theo nhu cầu thực tế.
> Quy ước: **P0** = sửa gấp + chất lượng & hạ tầng (đã gộp P3) · **P1** = hoàn thiện tính năng dở · **P2** = mở rộng độ phủ · **P4** = nâng cao.

---

## Bảng tổng hợp ưu tiên

| Ưu tiên | Mục tiêu | Phiên bản đề xuất | Quy mô |
|---------|----------|-------------------|--------|
| P0 | Sửa bug FFplay (xong) + **chất lượng & hạ tầng gộp từ P3**: symbol package (ưu tiên 1), tài liệu, ép InvariantCulture | 3.0 | Vừa |
| P1 | Hoàn thiện Sinks, FilterStringInput, execute cho FFplay (đã làm) | 3.0 | Vừa |
| P2 | Mở rộng codec audio, demuxer/muxer options, subtitle, làm giàu filter generated (đã làm) | 3.0 | Lớn |
| P4 | hwdownload/hwmap, source-generator hóa autogen, AOT/trim | 3.x | Lớn |

---

## P0 — Sửa gấp, chất lượng & hạ tầng (đã gộp P3, ưu tiên cao)

> Gộp toàn bộ **P3 (chất lượng & hạ tầng)** vào đây.

- [x] **Symbol package** (đã làm, ưu tiên 1): KHÔNG sinh được `.snupkg` thật vì pack qua custom `<NuspecFile>` + `dotnet pack` (SDK bỏ qua symbol package). Thay bằng cách tương đương, tự chứa: `DebugType=embedded` + `EmbedAllSources` + `Microsoft.SourceLink.GitHub` trong [ProjectBuildProperties.targets](../src/ProjectBuildProperties.targets) → PDB (kèm `.cs` nén) nhúng vào DLL; bỏ dòng pack `.pdb` rời khỏi 20 nuspec. Verify: nupkg `lib/<tfm>/` chỉ còn dll+xml, dll có marker `MPDB`. Muốn `.snupkg` thật phải migrate sang SDK-pack.
- [x] **Tài liệu** (đã làm): thêm [EXAMPLES.md](EXAMPLES.md) — ví dụ copy-paste theo nhóm tính năng (filter graph, lavfi input, sink/auto-sink, audio/hardware encoder, muxer/demuxer options, subtitle, pipe, execute, progress & cancellation), link từ [README.MD](../README.MD). DocFX trang API: chưa.
- [x] **Văn hóa Culture** (đã làm): format/parse số bằng `InvariantCulture` ở mọi thư viện; analyzer CA1304/1305/1307/1309/1310/1311 là lỗi build ([ProjectBuildProperties.targets](../src/ProjectBuildProperties.targets)); enum dùng `[Name(...)]` thay `ToString().ToLower()`. Test: [CultureIndependenceTest.cs](../src/FFmpegArgs.Test/CultureIndependenceTest.cs), [CultureInvariantOptionTest.cs](../src/FFmpegArgs.Test/CultureInvariantOptionTest.cs), [TurkishCultureFilterTest.cs](../src/FFmpegArgs.Test/TurkishCultureFilterTest.cs).
- [x] **Sửa bug FFplay** (đã làm): ffplay không có `-filter_complex`/`-filter_complex_script`, nên [FFplayArg.cs](../src/FFplayArgs/FFplayArg.cs) tách `FilterGraph` thành `-vf`/`-af` (đọc từ file: `-/vf`/`-/af`, cần ffplay 7.0 trở lên); test trong [FFplayArgTest.cs](../src/FFmpegArgs.Test/FFplayArgTest.cs) (không cần ffplay, chạy trên CI).
- [x] **Rà soát escaping** (đã làm): **giữ lại** stub `FiltergraphEscapingLv3` (mức process arg) cho tương lai — hiện chưa cần vì thực thi qua `ProcessStartInfo.ArgumentList` (`UseShellExecute=false`, [FFmpegRender.cs:54-61](../src/FFmpegArgs.Executes/FFmpegRender.cs#L54-L61)) nên không có "tầng shell" để escape; filtergraph chỉ cần Lv1 (token) + Lv2 (filter) như ffmpeg docs (dùng tại [BaseFilter.cs:83](../src/FFmpegArgs.Cores/Filters/BaseFilter.cs#L83)). Test assert chuỗi escaped Lv1/Lv2: `FilterValues_AreEscaped` trong [FFplayArgTest.cs](../src/FFmpegArgs.Test/FFplayArgTest.cs) (chưa có ca chứa `\`).
- [x] **Tách unit test khỏi ffmpeg thật** (đã làm): tách thành 2 project — [FFmpegArgs.Test/](../src/FFmpegArgs.Test/) chỉ dựng & kiểm tra chuỗi argument (không chạy ffmpeg, chạy được trên CI) và [FFmpegArgs.Test.Render/](../src/FFmpegArgs.Test.Render/) gồm các test cần ffmpeg + media (`FFmpegArgTest`, `PipeTest`, `AVStreamOptionTest`, `DrawTextTest`, `TanersenerSlideShow`). Bỏ define `Render` ở project không-ffmpeg (đã xoá `Render.cs` bên đó).
- [x] **CI/CD GitHub Actions** (đã làm — phần không-ffmpeg): [ci.yml](../.github/workflows/ci.yml) build + chạy `FFmpegArgs.Test` trên `ubuntu-latest` (.NET 8); đóng gói & publish NuGet khi push tag: [release.yml](../.github/workflows/release.yml). Còn lại: matrix đa target, job tùy chọn cài ffmpeg chạy `FFmpegArgs.Test.Render`.
- [x] **Versioning theo tag** (đã làm): tag `vMAJOR.MINOR.PATCH` là version của mọi gói, đã bỏ GitVersion.

---

## P1 — Hoàn thiện tính năng còn dở (3.0)

- [x] **Sink filters**: có [NullsinkFilter](../src/FFmpegArgs.Filters.VideoSinks/Filters/NullsinkFilter.cs) (`V->|`) và [AnullsinkFilter](../src/FFmpegArgs.Filters.AudioSinks/Filters/AnullsinkFilter.cs) (`A->|`). Không làm `buffersink`/`abuffersink`: chỉ dành cho API libavfilter, dùng trong ffmpeg CLI thì tiến trình treo.
- [x] **`FilterStringInput`** (lavfi, đã làm): kích hoạt lại [FilterStringInput.cs](../src/FFmpegArgs.Inputs/FilterStringInput.cs) theo pattern `GetAllArgs()` token-list của sibling — truyền filter RAW, KHÔNG tự bọc `"` (để `ProcessStartInfo.ArgumentList` / renderer tự quote). Test [FilterStringInputTest.cs](../src/FFmpegArgs.Test/FilterStringInputTest.cs).
- [x] **Execute cho FFplay** (đã làm): [FFplayRender](../src/FFplayArgs/FFplayRender.cs)/[FFplayRenderConfig](../src/FFplayArgs/FFplayRenderConfig.cs); test chạy ffplay thật với SDL dummy driver ở [FFplayRenderTest.cs](../src/FFmpegArgs.Test.Render/FFplayRenderTest.cs). Phần chạy process chưa dùng chung với [FFmpegRender](../src/FFmpegArgs.Executes/FFmpegRender.cs).
- [x] **Hủy tiến trình** (đã làm): xác nhận [FFmpegRender](../src/FFmpegArgs.Executes/FFmpegRender.cs) kill process khi huỷ ở cả Execute/ExecuteAsync ([ProcessPipeRunner.cs](../src/FFmpegArgs.Executes/ProcessPipeRunner.cs)) (kill đúng, không cần sửa logic — dùng Kill chứ không gửi `q` vì gửi `q` cần redirect stdin chỉ có khi pipe). Thêm render test timeout [CancellationRenderTest.cs](../src/FFmpegArgs.Test.Render/CancellationRenderTest.cs) (cancel render 23h sau 800ms → trả về <60s, exit≠0).

---

## P2 — Mở rộng độ phủ (3.0)

- [x] **Audio encoder wrappers** (đã làm): 8 lớp encoder trong [FFmpegArgs.Codec/Encoders/Audios/](../src/FFmpegArgs.Codec/Encoders/Audios/) — aac, libmp3lame, ac3, eac3, flac, alac, libopus, libvorbis (option lấy từ `ffmpeg -h encoder=<name>` thật, dump kèm comment). `libfdk_aac` không có trong build chuẩn (non-free) nên bỏ. 14 test arg-build trong [AudioEncoderTest.cs](../src/FFmpegArgs.Test/AudioEncoderTest.cs).
- [x] **Demuxer/Muxer options** (đã làm — **đã hợp nhất về typed API**): sau merge `features/mux-demux`, 2 hướng (extension generic + typed) đã được gom về một kiểu typed dùng closure `input.XxxDemux(d => …)` / `output.XxxMux(m => …)`. Chi tiết ở mục **[Hợp nhất Demuxer/Muxer](#hợp-nhất-demuxermuxer-typed--extension)** bên dưới. concat/hls/dash sâu hơn: chưa.
- [x] **Subtitle** (đã làm): burn-in (`subtitles`/`ass` video filter) đã có sẵn; thêm `-c:s` (`Scodec`/`CopySubtitle`) + `-sub_charenc` trong [SubtitleAVStreamOptionsExtension.cs](../src/FFmpegArgs.Extensions/StreamSpecifiers/SubtitleAVStreamOptionsExtension.cs). Subtitle stream/map có kiểu như image/audio: [SubtitleMap](../src/FFmpegArgs.Cores/Maps/SubtitleMap.cs), `SubtitleFileInput`/`SubtitleFileOutput`, tham số `subtitleCount` của các input video, map tuỳ chọn `Optional()`; xem mục Subtitles của [EXAMPLES.md](EXAMPLES.md). Chưa có: map data/attachment và các dạng `-map` khác (xem [Backlog-vi.md](Backlog-vi.md)).
- [x] **Làm giàu filter generated** (đã làm — phạm vi thực tế khác đề xuất ban đầu vì phần lớn đã có sẵn):
  - **Loại `N->N`/`|->N`**: các filter quan trọng đã VIẾT TAY từ trước (`concat` N→N; `movie`/`amovie` |→N). Bổ sung **`streamselect`/`astreamselect`** (N→N) viết tay theo mẫu [SplitFilter](../src/FFmpegArgs.Filters.Multimedia/Filters/SplitFilter.cs)/[ConcatFilter](../src/FFmpegArgs.Filters.Multimedia/Filters/ConcatFilter.cs): [StreamSelectFilter.cs](../src/FFmpegArgs.Filters.Multimedia/Filters/StreamSelectFilter.cs) (video, `ImageToImageFilter, ICommandSupport`) + [AStreamSelectFilter.cs](../src/FFmpegArgs.Filters.Multimedia/Filters/AStreamSelectFilter.cs) (audio) — set `inputs`/`map` (chuỗi index cách nhau dấu cách), output count = số index trong `map`. **KHÔNG auto-gen** vì `-filters` xuất `N->N` không mã hóa A/V và `-h full` dùng chung header `(a)streamselect AVOptions:`. Test [StreamSelectFilterTest.cs](../src/FFmpegArgs.Test/StreamSelectFilterTest.cs).
  - **Interface T/S/C**: `ITimelineSupport`/`ISliceThreading` đã tự gắn theo cờ `T`/`S` ([FiltersGen.cs:349-354](../src/Autogens/Filter/FiltersGen.cs#L349-L354), vd [AcrusherFilterGen.g.cs](../src/FFmpegArgs.Filters.Generated/Gen/AcrusherFilterGen.g.cs)). **`ICommandSupport` KHÔNG auto-detect được**: ffmpeg n8.0.1 `-filters` chỉ còn 2 cờ (T, S), đã bỏ cột Command — `docs/dump/NotAutoGen_window.txt` với cờ 3 ký tự (`TSC/..C`) là bản ffmpeg CŨ, đã lỗi thời.
  - **Expression**: nới heuristic `<string>` trong [FilterFunctionGen.cs:321-340](../src/Autogens/Filter/FilterFunctionGen.cs#L321-L340) — `EndsWith("expr")`→`Contains("expr")`, mô tả `Contains("expr")` (⊇ "expression") + thêm tín hiệu `"in radians"` (góc xoay là biểu thức). Re-run generator (live ffmpeg n8.0.1) cho **diff đúng 1 dòng**: `rotate.angle` `String`→`ExpressionValue` ([RotateFilterGen.g.cs:16](../src/FFmpegArgs.Filters.Generated/Gen/RotateFilterGen.g.cs#L16)). Non-breaking nhờ `ExpressionValue` implicit-convert từ string. Generator xác nhận ổn định (re-run không sinh drift formatting). **57/57 test pass**.
- [x] **Đồng bộ ffmpeg version** (đã làm — lên **n8.0.1**): cập nhật 4 dump trong [docs/dump/](dump/) sang `ffmpeg n8.0.1-48-g0592be14ff` (build 20260202) + chạy lại [Autogens](../src/Autogens/Program.cs) (LIVE từ ffmpeg trên PATH, CWD = gốc repo). Diff thực tế **rất nhỏ** vì code generated vốn đã ở 8.0.x: **0 enum đổi** (codec/format giống), chỉ **2 filter `.g.cs`** sửa mojibake µ/° → `&#181;`/`&#176;`. **Version sinh/test: ffmpeg n8.0.1** (khuyến nghị dùng ffmpeg ≥ 8.0). 53/53 test pass. *(Lưu ý: delete-loop ở [FiltersGen.cs:39-42](../src/Autogens/Filter/FiltersGen.cs#L39-L42) vẫn comment → filter bị gỡ ở bản mới sẽ để lại `.g.cs` cũ; lần này không có filter nào bị gỡ.)*
- [x] **Nâng lên ffmpeg n9.0** (đã làm 2026-12-29): sinh lại filter, 3 enum `Codecs`/`DemuxingFileFormat`/`MuxingFileFormat` (`v308`/`v408`/`v410` đã bị ffmpeg bỏ, giữ lại dạng `[Obsolete]`) và dump `docs/dump/` từ `n9.0-2-g03d9533176`; [Autogens](../src/Autogens/Program.cs) và `FFmpegArgs.Test.Render` dùng ffmpeg từ gói NuGet `TqkLibrary.FFmpeg.Gpl3.Tools.Win.x64` thay vì PATH. ffmpeg 9.0 bỏ `-filter_complex_script`, `-vsync`, `-top`: thư viện chuyển sang `-/filter_complex` (cần ffmpeg ≥ 7.0), thêm `FpsMode`, đánh dấu `VSync`/`Top` là `[Obsolete]`. File của filter không có trong bản build này (vd `whisper`) được giữ lại.

---

## P4 — Tính năng nâng cao (3.x)

- [x] ~~**ffprobe wrapper**~~: bỏ, dùng [FFMpegCore](https://github.com/rosenbjerg/FFMpegCore) (`FFProbe.Analyse`).
- [ ] **Chuỗi tăng tốc phần cứng** (đã làm một phần, 3.0): có `-hwaccel`, `-hwaccel_device`, `-hwaccel_output_format`, `-init_hw_device`, `-filter_hw_device`, enum [Hwaccel](../src/FFmpegArgs.Cores/Enums/Hwaccel.cs). Còn lại: `hwdownload`/`hwmap`, format trung gian GPU cho [OpenCLVideoFilters](../src/FFmpegArgs.Filters.OpenCLVideoFilters/) / [VAAPIVideoFilters](../src/FFmpegArgs.Filters.VAAPIVideoFilters/).
- [x] **Validate đồ thị** (đã làm, 3.0): [Validate()](../src/FFmpegArgs.Extensions/Validation/GraphValidationExtension.cs) chỉ đọc, gọi khi cần; báo đầu ra filter bị treo, thiếu input/output.
- [ ] **Autogen bằng Roslyn Source Generator**: chuyển [Autogens](../src/Autogens/) (console app sinh file `.g.cs`) sang incremental source generator để filter generated luôn đồng bộ khi build (giảm rủi ro lệch nguồn).
- [ ] **AOT / trimming friendly**: kiểm tra tương thích NativeAOT/trimming (tránh reflection runtime), gắn annotation phù hợp.
- [ ] **API streaming nâng cao**: helper cho realtime/streaming output (RTMP/SRT/HLS), và pipe đồng thời nhiều stream.

---

## Hợp nhất Demuxer/Muxer (typed ↔ extension)

> Sau khi merge `features/mux-demux`, option demuxer/muxer từng tồn tại **2 hướng song song**. **Đã hợp nhất** về một kiểu API typed dùng coding style closure:
> ```csharp
> imageFileInput.Image2Demux(d => d.StartNumber(5).PatternType(Image2PatternType.glob)); // + -f image2
> videoFileOutput.MovMux(m => m.MovFlags(MovFlag.faststart, MovFlag.empty_moov));         // + -f mov
> videoFileOutput.Mp4Mux(m => m.MovFlags(MovFlag.faststart));                             // + -f mp4
> ```

### Đã thực hiện (✅)

1. **Đặt tên**: extension method dùng hậu tố động từ `Demux`/`Mux`; **class** giữ danh từ `*Demuxer`/`*Muxer`. Đổi 4 extension cũ `Apng/Asf/Dash/RawvideoDemuxer` → `*Demux` (commit `caa296b`).
2. **`Image2Demuxer`** (`-f image2`): `StartNumber`/`PatternType` + enum `Image2PatternType` chuyển vào typed class — [Image2Demuxer.cs](../src/FFmpegArgs.Inputs.Demuxers/ImageDemuxers/Image2Demuxer.cs) (commit `38444b1`).
3. **`MovMuxer` (`-f mov`) + `Mp4Muxer` (`-f mp4`)** — **PA1**: 2 muxer typed riêng, share `-movflags` (enum `MovFlag`) qua [BaseMp4Muxer.cs](../src/FFmpegArgs.Outputs.Muxers/ImageMuxers/BaseMp4Muxer.cs); đây là muxer cụ thể **đầu tiên** (commit `98b823e`).
4. **`-re` giữ generic**: dời `Re()` sang [InputOutputOptionsExtension.cs](../src/FFmpegArgs.Extensions/InputOutputOptionsExtension.cs) (option đọc input tốc độ gốc, áp cho mọi input).
5. **Đã xóa** `MuxerDemuxerOptionsExtension.cs` + **sửa bug** namespace [BaseMuxer.cs](../src/FFmpegArgs.Outputs.Muxers/BaseMuxer.cs) → `FFmpegArgs.Outputs.Muxers` (commit `2a43305`, `b5a884b`).
6. **Test**: [MuxerDemuxerOptionsTest.cs](../src/FFmpegArgs.Test/MuxerDemuxerOptionsTest.cs) viết lại theo API mới (Image2Demux/MovMux/Mp4Mux + `-re`) — **53/53 test pass**.

> **Quyết định `-f` (PA1)**: mỗi muxer typed ép `-f` đúng họ container (`MovMux`→`-f mov`, `Mp4Mux`→`-f mp4`), nhất quán với ctor `BaseMuxer`/`BaseDemuxer` luôn set `-f`. Cả 2 hướng đều **chưa release** nên đổi/di chuyển API an toàn, không phá bản đã phát hành.

### Còn lại
- Thêm demuxer/muxer khác theo cùng mẫu (audio demuxer/muxer, concat/hls/dash muxer…).

---

## Nguyên tắc khi mở rộng

1. **Giữ tính nhất quán API**: filter mới theo đúng mẫu `BaseXToYFilter` + extension `this Map` + `AddMapOut()` (xem [ScaleFilter.cs](../src/FFmpegArgs.Filters.VideoFilters/Filters/ScaleFilter.cs)).
2. **Ưu tiên auto-generate** cho filter đơn giản; chỉ viết tay khi cần expression/validate/nhiều overload.
3. **Mỗi tính năng kèm test build-args** (không cần ffmpeg) để chạy được trên CI.
4. **Tôn trọng multi-target** netstandard2.0 (tránh API chỉ có ở net mới mà không guard `#if`).
5. **Cập nhật [CODEBASE_SUMMARY-vi.md](CODEBASE_SUMMARY-vi.md)** khi thêm project/đổi kiến trúc.
