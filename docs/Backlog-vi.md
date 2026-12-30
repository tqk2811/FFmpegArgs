# Backlog FFmpegArgs

## Đợt rà sâu 2026-11-30 (theo nhánh dev2.4, commit 2b06b6e)

Vị trí dòng trong các mục dưới tính theo nhánh dev2.4.

### [Vừa] Input() sinh thêm một `-i` thứ hai
- Vấn đề: `Input(path)` đặt option `-i`, trong khi mọi lớp input đã tự phát `-i` của mình, nên lệnh có HAI input: `-i path ... -i <input của lớp>`. Option đứng sau `path` dồn sang input thứ hai, và chỉ số input trong các map (`[0:v:0]`...) lệch.
- Vị trí: `FFmpegArgs.Extensions/InputOutputOptionsExtension.cs:41`; nơi dùng duy nhất trong repo là `FFmpegArgs.Test/BuildTest/BuildTestExtension.cs:44`.
- Vì sao: extension này không có cách dùng đúng. Cần quyết định: bỏ hẳn (hoặc `[Obsolete]`), hay cho nó thay đường dẫn của input.
- Ngày ghi: 2026-11-30

### [Vừa] Range duration của filter sinh tự động cấm giá trị âm
- Vấn đề: ở filter sinh tự động, option `<duration>` bị cứng range `TimeSpan.Zero..TimeSpan.MaxValue`, bỏ qua range thật và chặn duration âm hợp lệ (vd default -0.000001, trim start/end timestamp âm).
- Vị trí: bộ sinh `Autogens/Filter/FilterFunctionGen.cs:93-109`, 53 chỗ dùng, vd `FFmpegArgs.Filters.Generated/Gen/TrimFilterGen.g.cs:16`.
- Vì sao: không đặt được giá trị âm.
- Ngày ghi: 2026-11-30

## Đợt rà toàn bộ code 2026-12-29 (master sau khi merge dev2.3)

Vị trí dòng tính theo `master` commit 78c1aac, đối chiếu với ffmpeg 8.0.1.

### [Thấp] File output đã có mà quên Y() thì ffmpeg vẫn trả exit code 0
- Vấn đề: ffmpeg in "File '...' already exists. Exiting." rồi thoát với mã 0 (đã chạy thử với ffmpeg 9.0), nên `EnsureSuccess()` không ném lỗi dù không render gì.
- Vị trí: `FFmpegArgs.Executes/FFmpegRenderResult.cs` (`EnsureSuccess`).
- Vì sao: render bị bỏ qua mà code gọi tưởng là xong. Cần quyết định có dò dòng thông báo đó trong stderr không; hiện chỉ ghi trong doc của `Execute`.
- Ngày ghi: 2026-12-30

### [Vừa] Threads() trên FFmpegArg không tới encoder
- Vấn đề: `-threads` đứng trước `-i` nên áp cho input đầu tiên.
- Vị trí: `FFmpegArgs.Extensions/Globals/AdvancedGlobalOptionsExtension.cs:101`.
- Vì sao: Không có tác dụng như tên gọi. Sửa: chuyển sang option output/stream.
- Ngày ghi: 2026-12-29

### [Vừa] Chuỗi nội suy vào ExpressionValue vẫn theo culture
- Vấn đề: Trên vi-VN `$"if(gt(t,1),{0.5})"` thành `if(gt(t,1),0,5)` vì C# chọn toán tử nhận `string`, không chọn `FormattableString`.
- Vị trí: `FFmpegArgs.Filters/Expressions/ExpressionValue.cs:73-74`; mẫu dùng ở `FFmpegArgs.Test.Render/TanersenerSlideShow/PushFilm.cs:112`.
- Vì sao: Sai âm thầm. Sửa: interpolated string handler, hoặc bắt dùng `Invariant`.
- Ngày ghi: 2026-12-29

### [Thấp] 7 filter sinh tự động không có trong ffmpeg của gói NuGet
- Vấn đề: `derain`, `dnn_classify`, `dnn_detect`, `dnn_processing`, `pp`, `sr`, `whisper` không có trong `ffmpeg -filters` của gói 9.0.2 nên bộ sinh không sinh lại được; file cũ được giữ nguyên, vẫn theo luật cũ (duration cứng `TimeSpan.Zero..MaxValue`, `<int>` có hằng con chỉ nhận enum).
- Vị trí: `FFmpegArgs.Filters.Generated/Gen/`, bộ sinh in tên các file này ở cuối `Autogens/Filter/FiltersGen.cs`.
- Vì sao: Chưa rõ filter nào ffmpeg đã bỏ hẳn (nên xoá hoặc `[Obsolete]`) và filter nào chỉ thiếu vì bản build không kèm thư viện (nên sinh từ bản build khác).
- Ngày ghi: 2026-12-30

### [Thấp] Range và enum cũ hơn ffmpeg 8.0.1
- Vấn đề: Nhiều range rộng hoặc hẹp hơn, enum thiếu giá trị mới (Xfade, Afade, Transform, PixFmt, ChannelLayout, NVENC/AMF); H264_nvenc RateControl dùng hằng deprecated.
- Vị trí: Chủ yếu ở `FFmpegArgs.Filters.VideoFilters/Filters/`, `FFmpegArgs.Filters.AudioFilters/Filters/`, `FFmpegArgs.Codec/Encoders/Images/`.
- Vì sao: Giá trị hợp lệ bị chặn, hoặc giá trị sai chỉ bị ffmpeg báo. Nên đối chiếu bằng script với `ffmpeg -h` và đưa thành test.
- Ngày ghi: 2026-12-29

### [Thấp] Lỗi nhỏ ở phần lõi
- Vấn đề: Trùng map trong cùng một lời gọi không bị chặn; `LogLevel.level`/`repeat` không có tác dụng.
- Vị trí: `FFmpegArgs.Cores/Outputs/BaseOutput.cs:37`, `FFmpegArgs.Cores/Filters/BaseFilter.cs:48`, `FFmpegArgs.Extensions/Globals/GlobalOptionsExtension.cs:30`.
- Vì sao: Sai trong trường hợp ít gặp.
- Ngày ghi: 2026-12-29

### [Thấp] FFplayRender và FFmpegRender là hai phần chạy tiến trình riêng
- Vấn đề: cùng việc chép stdin, đọc stderr, kill khi huỷ, escape tham số nhưng viết hai lần.
- Vị trí: `FFplayArgs/FFplayProcess.cs`, `FFplayArgs/ProcessArgumentEscaper.cs`, `FFmpegArgs.Executes/ProcessPipeRunner.cs`, `FFmpegArgs.Executes/Helpers/CommandLineEscaper.cs`.
- Vì sao: sửa một bên phải nhớ sửa bên kia; cân nhắc gom dùng chung.
- Ngày ghi: 2026-12-29

### [Thấp] Codec() đặt trên stream của input không dùng được với ffplay
- Vấn đề: sinh `-c:v:0`, ffplay báo "Option not found". Phải dùng `Vcodec`/`Acodec`/`Codec` của `FFplayArg`.
- Vị trí: `FFplayArgs/FFplayArg.cs` (`GetInputsArgs`).
- Vì sao: nên báo lỗi rõ ngay khi dựng lệnh.
- Ngày ghi: 2026-12-29

## Đợt rà API công khai 2026-12-30 (master 9977419)

Hai lượt quét độc lập (Opus, Fable), đối chiếu ffmpeg 8.0.1 chạy thật và bản dump 9.0 trong `docs/dump/`. Không quét `FFmpegArgs.Filters.*`. Mục ghi "đã chạy thử" là đã kiểm bằng API thật hoặc lệnh ffmpeg thật. Chưa quét kỹ: từng member enum và XML doc của `FFmpegArgs.Codec`, encoder phần cứng, phần chạy tiến trình của `FFplayArgs`, target `netstandard2.0`/`net6.0`, Linux, ffmpeg 9.0 thật.

### [Vừa] Không map được subtitle/data/attachment, và `-map` chỉ có một dạng
- Vấn đề: chỉ có `ImageMap`/`AudioMap`, sinh `n:v:i`/`n:a:i`. Thiếu `n:s:i`, `n:d`, `n:t`, map cả file (`0`), map tuỳ chọn (`0:a:0?`), map trừ (`-0:a:1`), specifier `p:`/`m:key:value`/`#id`. Người dùng không tự mở rộng được vì constructor `BaseOutput`/`BaseAVStream` là `internal`.
- Vị trí: `FFmpegArgs.Cores/Maps/ImageMap.cs:33`, `FFmpegArgs.Cores/Maps/AudioMap.cs:31`, `FFmpegArgs.Cores/Outputs/BaseOutput.cs:34`.
- Vì sao: thiếu sót được cả hai lượt quét xếp cần dùng nhiều nhất. Lưu ý `docs/ROADMAP-vi.md` mục Subtitle đang ghi HOÃN vì là thay đổi kiến trúc lớn, nên cần chủ dự án quyết. Đường né hiện có: `AddOption("-map", "0:s:0")` gọi nhiều lần được.
- Ngày ghi: 2026-12-30

### [Vừa] Thiếu option output và per-stream hay dùng
- Vấn đề: đang phải dùng `SetOption` chuỗi thô cho:
  - chất lượng, giới hạn: `-q`/`-qscale`, `-frames` (`Vframes`/`Dframes` đã `[Obsolete]` và chỉ sang `-frames:v`/`-frames:d` nhưng chưa có hàm `Frames`);
  - filter đơn: `-vf`, `-af` (FFplay đã có);
  - metadata: `-metadata`, `-map_metadata`, `-map_chapters`, `-disposition`, `-attach`, `-timecode`;
  - stream: `-force_key_frames`, `-tag`, `-bsf`, `-ch_layout`, `-enc_time_base`, `-autoscale`, `-max_muxing_queue_size`, `-sn` (đã có `An`/`Vn`/`Dn`);
  - codec dùng chung: màu (`-color_primaries`, `-color_trc`, `-colorspace`, `-color_range`), `-strict`, `-flags`, `-threads`, `-profile`, `-level`, `-keyint_min`, `-sc_threshold`;
  - chỉ có ở 9.0: `-mastering_display`, `-content_light`.
- Vị trí: `FFmpegArgs.Extensions/InputOutputOptionsExtension.cs`, `FFmpegArgs.Extensions/StreamSpecifiers/`.
- Vì sao: đây là nhóm dùng hằng ngày. `-metadata` dùng kho option lặp `AddOption` đã có; làm `-threads` theo stream sẽ đóng luôn mục "Threads() trên FFmpegArg không tới encoder".
- Ngày ghi: 2026-12-30

### [Vừa] Thiếu option global
- Vấn đề: chưa có `-n` (chỉ có `Y`), `-nostdin`, `-nostats` (`Stats()` chỉ bật được, bản FFplay nhận bool), `-progress`, `-copyts`, `-start_at_zero`, `-xerror`, `-abort_on`, `-copy_unknown`, `-cpuflags`, `-benchmark`, `-vaapi_device`/`-qsv_device`, `-print_graphs*`. `MaxAlloc` nhận `int` nên giới hạn 2 GiB.
- Vị trí: `FFmpegArgs.Extensions/Globals/GlobalOptionsExtension.cs`, `FFmpegArgs.Extensions/Globals/AdvancedGlobalOptionsExtension.cs`.
- Vì sao: `-n` liên quan trực tiếp mục "File output đã có mà quên Y() thì ffmpeg vẫn trả exit code 0". `FFmpegRender` đã tự thêm `-nostdin` khi không pipe stdin.
- Ngày ghi: 2026-12-30

### [Vừa] Thiếu option input
- Vấn đề: chưa có `-thread_queue_size` (hay cần với pipe và thiết bị), `-readrate` và các biến thể (đã có `Re`), `-accurate_seek`/`-noaccurate_seek`, `-seek_timestamp`, `-itsscale`, `-autorotate`, `-display_rotation`, `-discard`, `-isync`; nhóm dò format `-probesize`, `-analyzeduration`, `-fflags`; nhóm mạng `-protocol_whitelist`, `-headers`, `-user_agent`, `-reconnect*`, `-rtsp_transport`.
- Vị trí: `FFmpegArgs.Extensions/InputOutputOptionsExtension.cs`.
- Vì sao: đọc nguồn mạng hoặc thiết bị đều phải dùng chuỗi thô.
- Ngày ghi: 2026-12-30

### [Vừa] Demuxer và muxer có kiểu còn thiếu phần chính
- Vấn đề: `Image2Demuxer` thiếu `-loop`, `-framerate` (test của repo cũng phải viết `SetOption("-loop", 1)`); `RawvideoDemuxer.Framerate(int)` không nhận `30000/1001`. Chưa có demuxer concat, hls, gif, mpegts, gdigrab, dshow, và chưa có demuxer audio nào. Muxer mới có mp4/mov với riêng `MovFlags`; thiếu hls, segment, dash, tee, mpegts, matroska, gif, image2.
- Vị trí: `FFmpegArgs.Inputs.Demuxers/ImageDemuxers/Image2Demuxer.cs:15`, `FFmpegArgs.Inputs.Demuxers/ImageDemuxers/RawvideoDemuxer.cs:17`, `FFmpegArgs.Outputs.Muxers/ImageMuxers/BaseMp4Muxer.cs:24`, `FFmpegArgs.Test.Render/TanersenerSlideShow/Shared.cs:14`.
- Vì sao: nên làm `Loop`/`Framerate` của image2 và muxer hls trước.
- Ngày ghi: 2026-12-30

### [Vừa] Format chỉ nhận enum sinh từ bản build Windows
- Vấn đề: `F`/`Format` không có overload `string`; các lớp pipe và URL bắt buộc truyền enum, không để ffmpeg tự dò. Enum không có thiết bị Linux/macOS: `v4l2`, `x11grab`, `alsa`, `pulse`, `avfoundation`.
- Vị trí: `FFmpegArgs.Extensions/InputOutputOptionsExtension.cs:19`, `:29`, `:150`, `:161`; `FFmpegArgs.Inputs/VideoUrlInput.cs:14`; `FFmpegArgs.Cores/Enums/DemuxingFileFormat.g.cs`.
- Vì sao: thư viện chạy được trên Linux nhưng không gọi được thiết bị ở đó. Sửa: thêm overload `string`, cho `format` của lớp URL là tuỳ chọn.
- Ngày ghi: 2026-12-30

### [Vừa] Thiếu lớp encoder/decoder phổ biến và option mới
- Vấn đề: chưa có lớp cho `libsvtav1`, `libvpx-vp9`, `prores_ks`, `libwebp`, `gif`, `dnxhd`, `mjpeg`, `png`, và decoder `*_cuvid`/`*_qsv`. Lớp đã có thiếu option so với 8.0.1: AMF (`preset`, `latency`, `async_depth`, `forced_idr`), NVENC (`tf_level`, `lookahead_level`, `cbr_padding`, `split_encode_mode`), qsv (`qsv_params`), libx265/libaom (`dolbyvision`).
- Vị trí: `FFmpegArgs.Codec/Encoders/`, `FFmpegArgs.Codec/Decoders/`.
- Vì sao: có đường né là `Codec("libsvtav1")` cộng `SetOption`. Danh sách option so bằng script, cần kiểm lại từng encoder khi làm.
- Ngày ghi: 2026-12-30

### [Thấp] Tên kiểu dễ hiểu nhầm
- Vấn đề: họ `Image*` thực ra là stream video (`ImageMap`, `ImageInput` = video không tiếng), `Video*` là video kèm audio; `VideoSizeUtils` là enum tên kích thước chứ không phải lớp tiện ích; `AVSampleFormat` dùng tên hằng C (`AV_SAMPLE_FMT_S16`) trong khi `PixFmt` dùng tên CLI; `FFmpegRenderException.OutputDatas` lệch `FFmpegRenderResult.ErrorDatas`.
- Vị trí: `FFmpegArgs.Cores/Maps/`, `FFmpegArgs.Cores/Enums/VideoSizeUtils.cs:6`, `FFmpegArgs.Cores/Enums/AVSampleFormat.cs:12`, `FFmpegArgs.Executes/Exceptions/FFmpegRenderException.cs:15`.
- Vì sao: `Image*` đổi là breaking rất lớn, chỉ nên giải thích trong README và doc lớp.
- Ngày ghi: 2026-12-30

### [Thấp] Tên tham số chép nhầm hoặc vô nghĩa
- Vấn đề: `FFmpegRenderException(int ExitCode, ...)` → `exitCode`.
- Vị trí: `FFmpegArgs.Executes/Exceptions/FFmpegRenderException.cs:21`.
- Vì sao: chỉ ảnh hưởng người gọi bằng tham số đặt tên.
- Ngày ghi: 2026-12-30

### [Thấp] XML doc sai hoặc thiếu
- Vấn đề: `DitherScale` chép nhầm doc số kênh; `InChannelLayout`/`OutChannelLayout` dùng chung doc; phần lớn lớp ở Cores/Inputs/Outputs có summary rỗng; nhiều hàm video không ghi tên option CLI.
- Vị trí: `FFmpegArgs.Filters/Interfaces/IResamplerOptions.cs:57-64`, `:95`; `FFmpegArgs.Cores/`, `FFmpegArgs.Inputs/`, `FFmpegArgs.Outputs/`; `FFmpegArgs.Extensions/StreamSpecifiers/VideoAVStreamOptionsExtension.cs`.
- Vì sao: doc này hiện trong IntelliSense của người dùng package.
- Ngày ghi: 2026-12-30

### [Thấp] API bất đối xứng
- Vấn đề: không có `AudioUrlInput`/`ImageUrlInput` dù output đủ ba loại; concat không có bản audio; `Vcodec` chỉ cho output còn `Acodec` cho cả input; `Aframes` không `[Obsolete]` như `Vframes`/`Dframes`; `Atag` không ràng `IAudio`, không có `Vtag`/`Stag`; `H264_amf_Codec` thiếu overload `Action<...>`; `X265Params` không có overload `string`; hàm của `Hevc_libx265_CodecEncoder` trả interface nên không nối tiếp `SetOption` được; `VideoInput` bắt buộc ít nhất một stream audio; `Pass` chặn 1..2 trong khi ffmpeg ghi 1..3; `SetOption` không nhận chuỗi rỗng.
- Vị trí: `FFmpegArgs.Inputs/`, `FFmpegArgs.Extensions/StreamSpecifiers/AudioAVStreamOptionsExtension.cs:17`, `:49`, `:74`, `FFmpegArgs.Extensions/StreamSpecifiers/VideoAVStreamOptionsExtension.cs:95`, `:107`, `FFmpegArgs.Codec/Encoders/Images/H264_amf_CodecEncoder.cs:649`, `IHevc_libx265_Encoder.cs:78-111`, `FFmpegArgs.Cores/Inputs/VideoInput.cs:17`, `FFmpegArgs.Cores/BaseOption.cs:75`.
- Vì sao: có ở chỗ này thì người dùng chờ có ở chỗ song song.
- Ngày ghi: 2026-12-30

### [Thấp] Range và kiểu lệch ffmpeg ở phần viết tay
- Vấn đề: để lọt giá trị ffmpeg từ chối: `Threads(-1)` của filter. Resampler: `CenterMixLevel`/`SurroundMixLevel`/`LfeMixLevel` nhận `int` và `DitherScale` nhận `bool` trong khi ffmpeg dùng float; `PhaseShift` 0..30 (thật 0..24); `FirstPts` cấm số âm.
- Vị trí: `FFmpegArgs.Filters/Interfaces/ISliceThreading.cs:22`, `FFmpegArgs.Filters/Interfaces/IResamplerOptions.cs:68-153`.
- Vì sao: lỗi chỉ lộ khi chạy ffmpeg. Lấy range theo `ffmpeg -h full`.
- Ngày ghi: 2026-12-30

### [Thấp] Thông báo lỗi khó hiểu
- Vấn đề: `FFmpegRenderException` không có message (nên ghi exit code và vài dòng stderr cuối); `FFmpegExpression.Check("1,2")` ném "Sequence contains no elements"; các hàm `XxxCodec(stream, Action)` không kiểm `action` null.
- Vị trí: `FFmpegArgs.Executes/Exceptions/FFmpegRenderException.cs:21`, `FFmpegArgs.Filters/Expressions/FFmpegExpression.cs:279`, `FFmpegArgs.Codec/Decoders/Images/Av1_CodecDecoder.cs:37`.
- Vì sao: người dùng không biết sai ở đâu.
- Ngày ghi: 2026-12-30

### [Thấp] LogLevel() của FFplayArg bỏ qua cờ level/repeat
- Vấn đề: ghi số `(int)logLevel`, nên `LogLevel.level | LogLevel.info` thành `-v 36`, ffplay không thêm tiền tố `[info]`. `FFmpegArg.LogLevel` đã sửa bằng `ToFFmpegLogLevel()` (ghi `level+32`).
- Vị trí: hàm `LogLevel` của `FFplayArgs` (`FFplayMainOptionsExtension`).
- Vì sao: sửa bằng cách gọi `LogLevelExtensions.ToFFmpegLogLevel`.
- Ngày ghi: 2026-12-30
