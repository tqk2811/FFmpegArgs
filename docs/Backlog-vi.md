# Backlog FFmpegArgs

## Đợt rà toàn bộ code 2026-12-29 (master sau khi merge dev2.3)

Vị trí dòng tính theo `master` commit 78c1aac, đối chiếu với ffmpeg 8.0.1.

### [Thấp] 6 filter sinh tự động còn theo luật cũ vì gói NuGet không kèm thư viện
- Vấn đề: `derain`, `dnn_classify`, `dnn_detect`, `dnn_processing`, `sr`, `whisper` vẫn có trong `libavfilter/allfilters.c` của ffmpeg n9.0, chỉ thiếu trong bản build của gói 9.0.2 vì cần thư viện ngoài (`configure`: whisper.cpp; các filter còn lại cần một backend DNN: libtensorflow, libopenvino, libtorch hoặc libonnxruntime). Bộ sinh giữ nguyên file cũ nên chúng vẫn theo luật cũ (duration cứng `TimeSpan.Zero..MaxValue`, `<int>` có hằng con chỉ nhận enum). `pp` thì ffmpeg 8.0 đã bỏ hẳn, đã gắn `[Obsolete]`.
- Vị trí: `src/FFmpegArgs.Filters.Generated/Gen/`, bộ sinh in tên các file này ở cuối `src/Autogens/Filter/FiltersGen.cs`.
- Vì sao: muốn sinh lại phải có bản build ffmpeg 9.0 kèm các thư viện đó.
- Ngày ghi: 2026-12-31

### [Thấp] Biên số `ffmpeg -h` in ra nhưng ffmpeg vẫn từ chối
- Vấn đề: review đã chạy thử với 9.0: biên `float.MaxValue` (idet), ±DBL_MAX (`param0`/`param1` của scale), ±6.28319 (deband, biên thật là 2π), 2147483648 (`dither_scale`) bị từ chối vì làm tròn lên.
- Vị trí: `src/FFmpegArgs.Filters.VideoFilters/Filters/DebandFilter.cs:35`, `src/FFmpegArgs.Filters.Generated/Gen/`.
- Vì sao: test đối chiếu bảng `-h` không bắt được. Nên thêm test render cho ffmpeg đọc từng cặp option=giá trị (lượt quét của review mất khoảng 1,5 phút, chia song song được).
- Ngày ghi: 2026-12-30

### [Thấp] 3 filter sinh tự động nhiều input vẫn phải tự khai báo input
- Vấn đề: `HeadphoneFilterGen`, `Lv2FilterGen`, `MergeplanesFilterGen` nhận nhiều input nhưng số input do giá trị option khác quyết định (`map`/`hrir`; plugin; `mapping` hoặc `map0s`..`map3s`), nên bộ sinh không tự đặt được. Các filter N input khác đã tự ghi.
- Vị trí: `_inputsByOtherOptions` trong `src/Autogens/Filter/FiltersGen.cs`.
- Vì sao: đặt thiếu option thì ffmpeg báo sai số input. Muốn tiện hơn thì viết tay lớp riêng.
- Ngày ghi: 2026-12-31

### [Thấp] FFplayRender và FFmpegRender là hai phần chạy tiến trình riêng
- Vấn đề: cùng việc chép stdin, đọc stderr, kill khi huỷ, escape tham số nhưng viết hai lần.
- Vị trí: `src/FFplayArgs/FFplayProcess.cs`, `src/FFplayArgs/ProcessArgumentEscaper.cs`, `src/FFmpegArgs.Executes/ProcessPipeRunner.cs`, `src/FFmpegArgs.Executes/Helpers/CommandLineEscaper.cs`.
- Vì sao: sửa một bên phải nhớ sửa bên kia; cân nhắc gom dùng chung.
- Ngày ghi: 2026-12-29

## Đợt rà API công khai 2026-12-30 (master 9977419)

Hai lượt quét độc lập (Opus, Fable), đối chiếu ffmpeg 8.0.1 chạy thật và bản dump 9.0 trong `docs/dump/`. Không quét `FFmpegArgs.Filters.*`. Mục ghi "đã chạy thử" là đã kiểm bằng API thật hoặc lệnh ffmpeg thật. Chưa quét kỹ: từng member enum và XML doc của `FFmpegArgs.Codec`, encoder phần cứng, phần chạy tiến trình của `FFplayArgs`, target `netstandard2.0`/`net6.0`, Linux, ffmpeg 9.0 thật.

### [Vừa] Không map được data/attachment, và `-map` chỉ có một dạng
- Vấn đề: chỉ có `ImageMap`/`AudioMap`/`SubtitleMap`, sinh `n:v:i`/`n:a:i`/`n:s:i`. Thiếu `n:d`, `n:t`, map cả file (`0`), map trừ (`-0:a:1`), specifier `p:`/`m:key:value`/`#id`; map tuỳ chọn (`0:s:0?`) mới có cho subtitle (`SubtitleMap.Optional()`), chưa có cho video/audio. Người dùng không tự mở rộng được vì constructor `BaseOutput`/`BaseAVStream` là `internal`.
- Vị trí: `src/FFmpegArgs.Cores/Maps/`, `src/FFmpegArgs.Cores/Outputs/BaseOutput.cs:52`.
- Vì sao: giữ font đính kèm của mkv (`0:t`) hoặc map cả file phải dùng chuỗi thô. Đường né hiện có: `AddOption("-map", "0:t")` gọi nhiều lần được.
- Ngày ghi: 2026-12-30

### [Vừa] Chưa có dạng "giữ mọi subtitle của input" (`-map 0:s?`)
- Vấn đề: `subtitleCount` bắt người gọi biết trước số subtitle: khai dư thì ffmpeg báo lỗi, khai thiếu thì mất subtitle mà không báo. `Optional()` đỡ được một phần nhưng làm lệch chỉ số option khi stream không có.
- Vị trí: `src/FFmpegArgs.Cores/Maps/SubtitleMap.cs`. Đường né: `AddOption("-map", "0:s?")` trên output.
- Vì sao: đây là nhu cầu hay gặp nhất khi giữ subtitle của file gốc; dự kiến 3.1.
- Ngày ghi: 2026-12-31

### [Thấp] Map của input chưa thêm vào FFmpegArg ghi ra `-map -1:s:0`
- Vấn đề: tự tạo `SubtitleMap`/`AudioMap` từ input chưa `Add...Input` thì `IndexOfInput` là -1, ffmpeg hiểu là map trừ: có thể exit 0 mà thiếu stream. `Validate()` không báo.
- Vị trí: `src/FFmpegArgs.Cores/Maps/`, `src/FFmpegArgs.Extensions/Validation/GraphValidationExtension.cs`.
- Vì sao: `Validate()` nên báo khi `IndexOfInput < 0`.
- Ngày ghi: 2026-12-31

### [Thấp] `Codec(Codecs.srt)` và `Codec(Codecs.ssa)` bị từ chối trên subtitle output
- Vấn đề: bảng `-codecs` không gắn cờ encoder cho hai tên này nên ném lỗi, dù `Codec("srt")` chạy được. Dùng `Codecs.subrip`/`Codecs.ass` hoặc chuỗi.
- Vị trí: `src/FFmpegArgs.Extensions/StreamSpecifiers/Codecs/CodecOptionsExtension.cs`.
- Vì sao: thông báo lỗi nên gợi ý tên thay thế.
- Ngày ghi: 2026-12-31

### [Vừa] Thiếu option output và per-stream hay dùng
- Vấn đề: đang phải dùng `SetOption` chuỗi thô cho:
  - chất lượng, giới hạn: `-q`/`-qscale`, `-frames` (`Vframes`/`Dframes` đã `[Obsolete]` và chỉ sang `-frames:v`/`-frames:d` nhưng chưa có hàm `Frames`);
  - filter đơn: `-vf`, `-af` (FFplay đã có);
  - metadata: `-metadata`, `-map_metadata`, `-map_chapters`, `-disposition`, `-attach`, `-timecode`;
  - stream: `-force_key_frames`, `-tag`, `-bsf`, `-ch_layout`, `-enc_time_base`, `-autoscale`, `-max_muxing_queue_size`, `-sn` (đã có `An`/`Vn`/`Dn`);
  - codec dùng chung: màu (`-color_primaries`, `-color_trc`, `-colorspace`, `-color_range`), `-strict`, `-flags`, `-profile`, `-level`, `-keyint_min`, `-sc_threshold`;
  - chỉ có ở 9.0: `-mastering_display`, `-content_light`.
- Vị trí: `src/FFmpegArgs.Extensions/InputOutputOptionsExtension.cs`, `src/FFmpegArgs.Extensions/StreamSpecifiers/`.
- Vì sao: đây là nhóm dùng hằng ngày. `-metadata` dùng kho option lặp `AddOption` đã có.
- Ngày ghi: 2026-12-30

### [Vừa] Thiếu option global
- Vấn đề: chưa có `-n` (chỉ có `Y`), `-nostdin`, `-nostats` (`Stats()` chỉ bật được, bản FFplay nhận bool), `-progress`, `-copyts`, `-start_at_zero`, `-xerror`, `-abort_on`, `-copy_unknown`, `-cpuflags`, `-benchmark`, `-vaapi_device`/`-qsv_device`, `-print_graphs*`.
- Vị trí: `src/FFmpegArgs.Extensions/Globals/GlobalOptionsExtension.cs`, `src/FFmpegArgs.Extensions/Globals/AdvancedGlobalOptionsExtension.cs`.
- Vì sao: `-n` là phía ngược lại của `Y`: báo rõ là không ghi đè (`EnsureSuccess()` đã ném `FFmpegOutputExistsException` khi file output có sẵn). `FFmpegRender` đã tự thêm `-nostdin` khi không pipe stdin.
- Ngày ghi: 2026-12-30

### [Vừa] Thiếu option input
- Vấn đề: chưa có `-thread_queue_size` (hay cần với pipe và thiết bị), `-readrate` và các biến thể (đã có `Re`), `-accurate_seek`/`-noaccurate_seek`, `-seek_timestamp`, `-itsscale`, `-autorotate`, `-display_rotation`, `-discard`, `-isync`; nhóm dò format `-probesize`, `-analyzeduration`, `-fflags`; nhóm mạng `-protocol_whitelist`, `-headers`, `-user_agent`, `-reconnect*`, `-rtsp_transport`.
- Vị trí: `src/FFmpegArgs.Extensions/InputOutputOptionsExtension.cs`.
- Vì sao: đọc nguồn mạng hoặc thiết bị đều phải dùng chuỗi thô.
- Ngày ghi: 2026-12-30

### [Vừa] Demuxer và muxer có kiểu còn thiếu phần chính
- Vấn đề: `Image2Demuxer` thiếu `-loop`, `-framerate` (test của repo cũng phải viết `SetOption("-loop", 1)`); `RawvideoDemuxer.Framerate(int)` không nhận `30000/1001`. Chưa có demuxer concat, hls, gif, mpegts, gdigrab, dshow, và chưa có demuxer audio nào. Muxer mới có mp4/mov với riêng `MovFlags`; thiếu hls, segment, dash, tee, mpegts, matroska, gif, image2.
- Vị trí: `src/FFmpegArgs.Inputs.Demuxers/ImageDemuxers/Image2Demuxer.cs:15`, `src/FFmpegArgs.Inputs.Demuxers/ImageDemuxers/RawvideoDemuxer.cs:17`, `src/FFmpegArgs.Outputs.Muxers/ImageMuxers/BaseMp4Muxer.cs:24`, `src/FFmpegArgs.Test.Render/TanersenerSlideShow/Shared.cs:14`.
- Vì sao: nên làm `Loop`/`Framerate` của image2 và muxer hls trước.
- Ngày ghi: 2026-12-30

### [Vừa] Format chỉ nhận enum sinh từ bản build Windows
- Vấn đề: `F`/`Format` không có overload `string`; các lớp pipe và URL bắt buộc truyền enum, không để ffmpeg tự dò. Enum không có thiết bị Linux/macOS: `v4l2`, `x11grab`, `alsa`, `pulse`, `avfoundation`.
- Vị trí: `src/FFmpegArgs.Extensions/InputOutputOptionsExtension.cs:19`, `:29`, `:150`, `:161`; `src/FFmpegArgs.Inputs/VideoUrlInput.cs:14`; `src/FFmpegArgs.Cores/Enums/DemuxingFileFormat.g.cs`.
- Vì sao: thư viện chạy được trên Linux nhưng không gọi được thiết bị ở đó. Sửa: thêm overload `string`, cho `format` của lớp URL là tuỳ chọn.
- Ngày ghi: 2026-12-30

### [Vừa] Thiếu lớp encoder/decoder phổ biến và option mới
- Vấn đề: chưa có lớp cho `libsvtav1`, `libvpx-vp9`, `prores_ks`, `libwebp`, `gif`, `dnxhd`, `mjpeg`, `png`, và decoder `*_cuvid`/`*_qsv`. Lớp đã có thiếu option so với 8.0.1: AMF (`preset`, `latency`, `async_depth`, `forced_idr`), NVENC (`tf_level`, `lookahead_level`, `cbr_padding`, `split_encode_mode`), qsv (`qsv_params`), libx265/libaom (`dolbyvision`).
- Vị trí: `src/FFmpegArgs.Codec/Encoders/`, `src/FFmpegArgs.Codec/Decoders/`.
- Vì sao: có đường né là `Codec("libsvtav1")` cộng `SetOption`. Danh sách option so bằng script, cần kiểm lại từng encoder khi làm.
- Ngày ghi: 2026-12-30

### [Thấp] Tên kiểu dễ hiểu nhầm
- Vấn đề: họ `Image*` thực ra là stream video (`ImageMap`, `ImageInput` = video không tiếng), `Video*` là video kèm audio; `AVSampleFormat` dùng tên hằng C (`AV_SAMPLE_FMT_S16`) trong khi `PixFmt` dùng tên CLI.
- Vị trí: `src/FFmpegArgs.Cores/Maps/`, `src/FFmpegArgs.Cores/Enums/AVSampleFormat.cs:12`.
- Vì sao: `Image*` đổi là breaking rất lớn, chỉ nên giải thích trong README và doc lớp.
- Ngày ghi: 2026-12-30

### [Thấp] XML doc còn thiếu
- Vấn đề: phần lớn lớp ở Cores/Inputs/Outputs có summary rỗng; nhiều hàm video không ghi tên option CLI.
- Vị trí: `src/FFmpegArgs.Cores/`, `src/FFmpegArgs.Inputs/`, `src/FFmpegArgs.Outputs/`; `src/FFmpegArgs.Extensions/StreamSpecifiers/VideoAVStreamOptionsExtension.cs`.
- Vì sao: doc này hiện trong IntelliSense của người dùng package.
- Ngày ghi: 2026-12-30

### [Thấp] API bất đối xứng
- Vấn đề: không có `AudioUrlInput`/`ImageUrlInput` dù output đủ ba loại; subtitle chỉ có bản file (`SubtitleFileInput`/`SubtitleFileOutput`), chưa có pipe/url; concat không có bản audio; `Vcodec` chỉ cho output còn `Acodec` cho cả input; `Aframes` không `[Obsolete]` như `Vframes`/`Dframes`; `Atag` không ràng `IAudio`, không có `Vtag`/`Stag`; `H264_amf_Codec` thiếu overload `Action<...>`; `X265Params` không có overload `string`; `VideoInput` bắt buộc ít nhất một stream audio; `Pass` chặn 1..2 trong khi ffmpeg ghi 1..3; `SetOption` không nhận chuỗi rỗng.
- Vị trí: `src/FFmpegArgs.Inputs/`, `src/FFmpegArgs.Extensions/StreamSpecifiers/AudioAVStreamOptionsExtension.cs:17`, `:49`, `:74`, `src/FFmpegArgs.Extensions/StreamSpecifiers/VideoAVStreamOptionsExtension.cs:95`, `:107`, `src/FFmpegArgs.Codec/Encoders/Images/H264_amf_CodecEncoder.cs:649`, `src/FFmpegArgs.Cores/Inputs/VideoInput.cs:17`, `src/FFmpegArgs.Cores/BaseOption.cs:75`.
- Vì sao: có ở chỗ này thì người dùng chờ có ở chỗ song song.
- Ngày ghi: 2026-12-30
