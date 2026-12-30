# Backlog FFmpegArgs

### [Cao] Stats(filename) của libx264 làm ffmpeg ghi đè file được truyền vào
- Vấn đề: `-stats` trùng option global bật/tắt của ffmpeg, nên tên file theo sau bị hiểu là một file output. Đã chạy thử với `-y`: `-c:v:0 libx264 -stats:v:0 victim.mkv o3.mp4` trả exit 0 và ghi đè `victim.mkv` có sẵn (18074 còn 8037 byte). Đuôi file ffmpeg không nhận ra (`x.log`) thì cả lệnh lỗi.
- Vị trí: `FFmpegArgs.Codec/Encoders/Images/IH264_libx264_Encoder.cs:575`.
- Vì sao: mất dữ liệu người dùng mà không báo lỗi; hàm không có cách dùng đúng. Sửa: `[Obsolete(error: true)]` hoặc bỏ, chỉ sang `PassLogFile` hoặc `X264Params("stats=...")`.
- Ngày ghi: 2026-12-30

### [Vừa] Setter FilterScriptName kiểm giá trị cũ thay vì value
- Vấn đề: `if (string.IsNullOrWhiteSpace(FilterScriptName))` kiểm thuộc tính hiện tại (luôn là "FS.txt") chứ không kiểm `value`, nên gán null/rỗng vẫn lọt và sau đó `Path.Combine` lỗi.
- Vị trí: `FFmpegArgs.Executes/FFmpegRenderConfig.cs:40` (setter `FilterScriptName`).
- Vì sao: validation vô hiệu; sửa thành kiểm `value`.
- Ngày: 2026-11-30

### [Vừa] File filter script dùng tên cố định, render song song ghi đè nhau
- Vấn đề: `FromArguments(IFFmpegArg, ...)` ghi script vào `WorkingDirectory/FilterScriptName` (mặc định `FS.txt` ở thư mục hiện tại) và không bao giờ xoá. Hai render cùng lúc dùng cấu hình mặc định ghi đè file của nhau trước khi ffmpeg đọc.
- Vị trí: `FFmpegArgs.Executes/FFmpegRender.cs:256-264`.
- Vì sao: render ra kết quả sai filter khi chạy song song; file rác tồn đọng. Nên dùng tên tạm duy nhất và xoá sau khi tiến trình thoát.
- Ngày: 2026-11-30

### [Thấp] Execute(onEncodingProgress) cộng dồn handler mỗi lần gọi
- Vấn đề: overload nhận callback `+=` vào event và không bao giờ gỡ; gọi lại trên cùng `FFmpegRender` thì callback cũ vẫn chạy.
- Vị trí: `FFmpegArgs.Executes/FFmpegRender.cs:160`, `FFmpegArgs.Executes/FFmpegRender.cs:195`.
- Vì sao: callback chạy lặp, giữ tham chiếu ngoài ý muốn. Gỡ trong `finally`.
- Ngày: 2026-11-30

### [Thấp] Kiểm tra cấu hình chưa nhất quán
- Vấn đề: `FromArgumentsList(Action<FFmpegRenderConfig>, ...)` không kiểm `config` null (NRE thay vì `ArgumentNullException`); `ArgumentsMaxLength` không đặt lại được về -1 (không giới hạn); `FFmpegBinaryPath` mặc định `"ffmpeg"` (tra PATH) nhưng setter đòi `File.Exists` nên không gán lại được tên trong PATH.
- Vị trí: `FFmpegArgs.Executes/FFmpegRender.cs:339-344`, `FFmpegArgs.Executes/FFmpegRenderConfig.cs` (setter `ArgumentsMaxLength`, `FFmpegBinaryPath`).
- Vì sao: API khó dùng, lỗi khó hiểu.
- Ngày: 2026-11-30

### [Thấp] Thiếu test cho FFmpegRender
- Vấn đề: chưa có test cho filter script (pipe stdin/stdout và huỷ bằng token đã có `FFmpegArgs.Test.Render/ProcessTest/FFmpegRenderPipeTest.cs`, RenderProgress dưới culture khác đã có `FFmpegArgs.Test/CultureIndependenceTest.cs`).
- Vị trí: `FFmpegArgs.Test/`.
- Vì sao: lỗi filter script ở trên không được test chặn.
- Ngày: 2026-11-30

## Đợt rà sâu 2026-11-30 (theo nhánh dev2.4, commit 2b06b6e)

Vị trí dòng trong các mục dưới tính theo nhánh dev2.4.

### [Vừa] Input() sinh thêm một `-i` thứ hai
- Vấn đề: `Input(path)` đặt option `-i`, trong khi mọi lớp input đã tự phát `-i` của mình, nên lệnh có HAI input: `-i path ... -i <input của lớp>`. Option đứng sau `path` dồn sang input thứ hai, và chỉ số input trong các map (`[0:v:0]`...) lệch.
- Vị trí: `FFmpegArgs.Extensions/InputOutputOptionsExtension.cs:41`; nơi dùng duy nhất trong repo là `FFmpegArgs.Test/BuildTest/BuildTestExtension.cs:44`.
- Vì sao: extension này không có cách dùng đúng. Cần quyết định: bỏ hẳn (hoặc `[Obsolete]`), hay cho nó thay đường dẫn của input.
- Ngày ghi: 2026-11-30

### [Vừa] FiltergraphEscapingLv1 nhân backslash lên 8 cho mọi option filter
- Vấn đề: Lv1 thay `\` bằng 8 backslash, Lv2 không đụng backslash trơn. Sau 2 tầng unescape của ffmpeg (filtergraph rồi option) còn lại 2 backslash thật. Theo tài liệu "Notes on filtergraph escaping", 2 tầng chỉ cần 4; 8 chỉ đúng cho `drawtext text` (có tầng expansion thứ 3). Với giá trị khác (đường dẫn `movie`/`subtitles`/`fontfile`, chuỗi UNC `\server\share`, regex...) giá trị nhận được bị nhân đôi backslash.
- Vị trí: `FFmpegArgs.Cores/Extensions/FilterExtensions.cs:15`, áp chung ở `FFmpegArgs.Cores/Filters/BaseFilter.cs:83` (dòng `GetFilterOptions`).
- Vì sao: giá trị filter chứa `\` bị sai (UNC path hỏng, text có `\` hiển thị đôi ở filter không phải drawtext). Sửa: Lv1 dùng `\` (2), Lv2 thoát mọi `\` thành `\`; tầng expansion của drawtext tự thêm ở DrawTextFilter. Cần test so khớp chuỗi escape với ví dụ trong tài liệu ffmpeg.
- Ngày ghi: 2026-11-30

### [Vừa] ConcatDemuxer: tham số safe bị đảo nghĩa
- Vấn đề: `if (safe) result.SetOption("-safe", "0");` mặc định `safe = true` lại TẮT chế độ safe của demuxer concat (`-safe 0` cho phép mọi đường dẫn), còn `safe=false` thì giữ mặc định safe=1 của ffmpeg.
- Vị trí: `FFmpegArgs.Inputs/VideoFilesConcatInput.cs:26`, `FFmpegArgs.Inputs/ImageFilesConcatInput.cs:31`.
- Vì sao: ngược với tên tham số; người gọi đặt `safe:false` để dùng đường dẫn tuyệt đối lại bị ffmpeg từ chối "Unsafe file name". Sửa: `SetOption("-safe", safe ? "1" : "0")` hoặc đổi tên tham số.
- Ngày ghi: 2026-11-30

### [Vừa] TimeSpan từ 1 ngày trở lên format thành "d.hh:mm:ss" mà ffmpeg không parse được, và range cấm giá trị âm
- Vấn đề: `SetOptionRange(TimeSpan)` -> `SetOption(object)` -> `TimeSpan.ToString(null, Invariant)` ("c") cho ra `1.02:00:00` khi từ 24h trở lên; ffmpeg (`av_parse_time`) cần `HH:MM:SS` (giờ được > 24) hoặc số giây. Range cho phép tới `TimeSpan.MaxValue`. Ở filter sinh tự động, option `<duration>` còn bị cứng range `TimeSpan.Zero..TimeSpan.MaxValue`, bỏ qua range thật và chặn duration âm hợp lệ (vd default -0.000001, trim start/end timestamp âm).
- Vị trí: `FFmpegArgs.Cores/BaseOption.cs:136-138` và `FFmpegArgs.Cores/BaseOption.cs:299-314` (dùng bởi `-t`, `-ss`, `-to`, `-itsoffset`... ở `FFmpegArgs.Extensions/InputOutputOptionsExtension.cs`); bộ sinh `Autogens/Filter/FilterFunctionGen.cs:93-109`, 53 chỗ dùng, vd `FFmpegArgs.Filters.Generated/Gen/TrimFilterGen.g.cs:16`.
- Vì sao: `-t`/`-ss` và duration filter dài hơn 1 ngày sinh lệnh ffmpeg lỗi; không đặt được giá trị âm. Sửa: format TimeSpan riêng `TotalSeconds.ToString("0.######", Invariant)` hoặc `{(int)TotalHours}:mm:ss.ffffff`, bỏ chặn âm.
- Ngày ghi: 2026-11-30

### [Vừa] Av1CodecDecoder.OperatingPoint thiếu dấu `-` ở tên option

- Vấn đề: key là `"operating_point"` thay vì `"-operating_point"`; mọi option khác trong project đều có `-`, nên dòng lệnh sinh ra có token `operating_point 3` mà ffmpeg hiểu thành tên file (lỗi hoặc ghi ra file lạ).
- Vị trí: `FFmpegArgs.Codec/Decoders/Images/Av1CodecDecoder.cs:25`
- Vì sao: comment AVOptions ở đầu file ghi `-operating_point`; sửa thành `"-operating_point"` và thêm test dựng args.
- Ngày ghi: 2026-11-30

### [Vừa] libopenh264 RcMode chặn range -1..1, enum có buffer=2/timestamp=3 nên luôn ném lỗi

- Vấn đề: `SetOptionRange("-rc_mode", (int)rcMode, -1, 1)` trong khi enum `LibOpenH264_RcMode` có `buffer = 2`, `timestamp = 3`; gọi với 2 giá trị này ném `InvalidRangeException`.
- Vị trí: `FFmpegArgs.Codec/Encoders/Images/H264_libopenh264_CodecEncoder.cs:85`
- Vì sao: header ghi `-rc_mode (from -1 to 3)`; sửa max thành 3.
- Ngày ghi: 2026-11-30

### [Vừa] BufferFilter.Height ghi vào option "width"

- Vấn đề: `Height(int height)` gọi `SetOptionRange("width", height, ...)`, nên giá trị height ghi đè lên width và option height không bao giờ được đặt.
- Vị trí: `FFmpegArgs.Filters.VideoSources/Filters/BufferFilter.cs:39`
- Vì sao: lỗi chép-dán, khiến buffer source nhận sai kích thước. Sửa: đổi thành `"height"`.
- Ngày ghi: 2026-11-30

### [Vừa] DilationOpenclFilter.Threshold2 ghi vào "threshold0"

- Vấn đề: `Threshold2` gọi `SetOptionRange("threshold0", threshold2, ...)`, nên đè lên threshold0 còn threshold2 không được đặt. ErosionOpenclFilter cùng chỗ thì đúng.
- Vị trí: `FFmpegArgs.Filters.OpenCLVideoFilters/Filters/DilationOpenclFilter.cs:40`
- Vì sao: lỗi chép-dán. Sửa: đổi thành `"threshold2"`.
- Ngày ghi: 2026-11-30

### [Vừa] AdynamicequalizerFilter.Range ghi vào option "attack"

- Vấn đề: `Range(double attack)` gọi `SetOptionRange("attack", attack, 0, 200)`. Doc comment là "max allowed cut/boost" tức option `range` của FFmpeg, vậy mà code lại đặt attack (giá trị tới 200 ms) và không bao giờ đặt range.
- Vị trí: `FFmpegArgs.Filters.AudioFilters/Filters/AdynamicequalizerFilter.cs:117-118`
- Vì sao: lỗi chép-dán từ hàm Attack. Sửa: đổi option và tên tham số thành `"range"`.
- Ngày ghi: 2026-11-30

### [Vừa] ColorspaceFilter.Trc ghi vào option "str"

- Vấn đề: `Trc(...)` đặt option `"str"`, trong khi option output transfer của filter colorspace tên là `trc`. Option `str` không tồn tại nên FFmpeg báo lỗi "Option not found".
- Vị trí: `FFmpegArgs.Filters.VideoFilters/Filters/ColorspaceFilter.cs:33`
- Vì sao: gõ nhầm tên. Sửa: đổi thành `"trc"`.
- Ngày ghi: 2026-11-30

### [Vừa] AiirFilter.Channel chặn khoảng 0..1 thay vì 0..1024

- Vấn đề: doc ghi "(from 0 to 1024)", còn code gọi `SetOptionRange("channel", channel, 0, 1)`, nên mọi kênh lớn hơn 1 bị ném exception.
- Vị trí: `FFmpegArgs.Filters.AudioFilters/Filters/AiirFilter.cs:160`
- Vì sao: không chọn được kênh IR thứ 3 trở đi. Sửa: đổi max thành 1024.
- Ngày ghi: 2026-11-30

### [Vừa] Option kiểu `<flags>` không ghép được nhiều cờ, và ghép bằng `|` gây NullReferenceException

- Vấn đề: `<flags>` được sinh thành enum thường (không `[Flags]`, giá trị ngầm 0,1,2,... vì dòng con của flags không có cột số), method nhận đúng một giá trị và render `GetEnumAttribute<NameAttribute>().Name`. Ghép `A | B` cho ra giá trị không có member, `GetEnumAttribute` trả null nên NRE; ffmpeg cần dạng `a+b`.
- Vị trí: `Autogens/Filter/FilterFunctionGen.cs:275-287`, `Autogens/Filter/FilterFunctionGen.cs:387-390`; mẫu `FFmpegArgs.Filters.Generated/Gen/DrawtextFilterGen.g.cs:160` (`ft_load_flags`).
- Vì sao: không đặt được tổ hợp cờ (vd ft_load_flags, flags của nhiều filter). Sửa: sinh `[Flags]` với giá trị lũy thừa 2 và render bằng cách nối tên các bit đã bật bằng `+`, hoặc nhận `params TEnum[]`.
- Ngày ghi: 2026-11-30

### [Vừa] Hằng `DBL_MIN` định nghĩa sai (= double.MinValue) nên range check bị nới

- Vấn đề: ffmpeg in `DBL_MIN` theo nghĩa C (số dương nhỏ nhất ~2.2e-308), nhưng `BaseOption.DBL_MIN = double.MinValue` (-1.79e308). Range "from DBL_MIN to DBL_MAX" vì thế chấp nhận cả số âm. `FLT_MIN = 0` cũng lệch nhẹ (nhận 0).
- Vị trí: `FFmpegArgs.Cores/BaseOption.cs:39` (và `:31`); dùng ở `FFmpegArgs.Filters.Generated/Gen/TonemapFilterGen.g.cs:20`, `Gen/Tonemap_openclFilterGen.g.cs`, `Gen/ShowfreqsFilterGen.g.cs:60`.
- Vì sao: giá trị âm lọt qua kiểm tra rồi ffmpeg mới báo lỗi. Sửa: `DBL_MIN = double.Epsilon`/`2.2250738585072014E-308`, `FLT_MIN = 1.17549435E-38f`.
- Ngày ghi: 2026-11-30

### [Thấp] Rational() mặc định là 0/0, Value = NaN
- Vấn đề: ctor không tham số để `Numerator = Denominator = 0`; `ToString()` ra `0/0` truyền thẳng cho `-r`/`-aspect` không kiểm (chỉ filter gọi `Check`).
- Vị trí: `FFmpegArgs.Cores/Utils/Rational.cs:29`, `FFmpegArgs.Extensions/StreamSpecifiers/VideoAVStreamOptionsExtension.cs:30`.
- Vì sao: giá trị vô nghĩa lọt xuống ffmpeg. Sửa: bỏ ctor rỗng hoặc chặn mẫu số 0 trong ctor.
- Ngày ghi: 2026-11-30

### [Thấp] NVENC Gpu() chặn giá trị -1 (any) và -2 (list) mà ffmpeg cho phép

- Vấn đề: cả ba encoder nvenc dùng range 0..INT_MAX; không đặt lại được `any` (-1) hay `list` (-2). Summary XML cũng ghi sai "from 0".
- Vị trí: `FFmpegArgs.Codec/Encoders/Images/H264_nvenc_CodecEncoder.cs:221`, `FFmpegArgs.Codec/Encoders/Images/Hevc_nvenc_CodecEncoder.cs:195`, `FFmpegArgs.Codec/Encoders/Images/Av1_nvenc_CodecEncoder.cs:172`
- Vì sao: header ghi `(from -2 to INT_MAX)` kèm hằng any=-1/list=-2; đổi min thành -2, hoặc thêm overload/enum cho any/list.
- Ngày ghi: 2026-11-30

### [Thấp] Hevc_nvenc Profile range/summary 0..2 lệch với ffmpeg 0..3

- Vấn đề: code và summary ghi 0..2, comment đầu file ghi 0..4, còn ffmpeg 8.0.1 (`-h encoder=hevc_nvenc`) ghi 0..3 với `mv` = 3. Enum hiện chỉ có 3 giá trị nên chưa gây lỗi, nhưng nếu thêm profile mới (vd mv) vào enum thì bị chặn nhầm.
- Vị trí: `FFmpegArgs.Codec/Encoders/Images/Hevc_nvenc_CodecEncoder.cs:147`
- Vì sao: giữ range khớp ffmpeg; đổi max thành 3, hoặc kiểm bằng `Enum.IsDefined`.
- Ngày ghi: 2026-11-30

### [Thấp] Librav1e tiles/tile-rows/tile-columns chặn ở INT_MAX trong khi option là int64

- Vấn đề: tham số kiểu `int`, max INT_MAX; header ghi `(from -1 to I64_MAX)`. Thực tế không ai cần hơn INT_MAX, nên chỉ lệch về tài liệu.
- Vị trí: `FFmpegArgs.Codec/Encoders/Images/Librav1e_CodecEncoder.cs:39`, `:45`, `:51`
- Vì sao: ghi rõ trong summary, hoặc bỏ qua.
- Ngày ghi: 2026-11-30

### [Thấp] Ghép dictionary key=value cho -x264opts/-x264-params/-x265-params/-aom-params/-rav1e-params không escape

- Vấn đề: `string.Join(":", ...$"{Key}={Value}")` không escape `:`/`=`/`,` có trong value (vd đường dẫn `C:\...` của `stats`/`zones`), nên ffmpeg/encoder tách sai cặp.
- Vị trí: `FFmpegArgs.Codec/Encoders/Images/IH264_libx264_Encoder.cs:368`, `:680`; `FFmpegArgs.Codec/Encoders/Images/IHevc_libx265_Encoder.cs:111`; `FFmpegArgs.Codec/Encoders/Images/ILibaomAv1Encoder.cs:418`; `FFmpegArgs.Codec/Encoders/Images/Librav1e_CodecEncoder.cs:57`
- Vì sao: av_dict_parse_string hỗ trợ escape bằng `\`; escape `:`,`=`,`\` trong key/value (hoặc ném lỗi khi gặp ký tự cấm).
- Ngày ghi: 2026-11-30

### [Thấp] Thiếu test dựng args cho FFmpegArgs.Codec

- Vấn đề: không có test nào so tên/range option với header AVOptions, nên lỗi như thiếu `-` và range rc_mode lọt qua.
- Vị trí: `FFmpegArgs.Codec/` (toàn project)
- Vì sao: thêm test kiểu bảng: gọi từng setter với giá trị biên, rồi assert chuỗi args; có thể sinh test tự động từ comment header.
- Ngày ghi: 2026-11-30

Ghi chú đã kiểm, không phải lỗi: định dạng số qua `SetOption(object)` đã dùng InvariantCulture (FFmpegArgs.Cores/BaseOption.cs); mọi enum đều ép `(int)` trước khi set, trừ Preset/Tune/Profile của libx264 (tên enum khớp chuỗi ffmpeg) và Sei của vaapi (dùng `[Name]`, không có member 0); giá trị enum khớp các hằng trong header (đã so tự động).

### [Thấp] Khoảng kiểm tra lệch doc: BitplanenoiseFilter.Bitplane, AlimiterFilter.Attack

- Vấn đề: Bitplane doc ghi 1..16 nhưng code cho phép 0, nên giá trị 0 lọt qua rồi FFmpeg mới báo lỗi. Attack doc ghi 0.1..80 nhưng code cho 0.01.
- Vị trí: `FFmpegArgs.Filters.VideoFilters/Filters/BitplanenoiseFilter.cs:20`, `FFmpegArgs.Filters.AudioFilters/Filters/AlimiterFilter.cs:55`
- Vì sao: bước kiểm tra phía C# không chặn được giá trị sai. Sửa: chỉnh min theo doc (1 và 0.1).
- Ngày ghi: 2026-11-30

### [Thấp] Thiếu test chặn lỗi tên option chép-dán

- Vấn đề: không có test nào đối chiếu tên option mà các setter sinh ra, nên các lỗi chép-dán ở trên lọt qua.
- Vị trí: `FFmpegArgs.Test`
- Vì sao: thêm test đơn giản cho từng setter (gọi setter rồi assert chuỗi `name=value` sinh ra), hoặc test reflection so tên method với key option.
- Ngày ghi: 2026-11-30

### [Thấp] `<int>` có hằng con bị ép sang enum, mất khả năng truyền số

- Vấn đề: hễ `<int>` có dòng con là sinh enum và method chỉ nhận enum; với option mà hằng chỉ là giá trị đặc biệt (vd `-1 auto`) thì không truyền được số khác trong range. Range `from..to` cũng bị bỏ.
- Vị trí: `Autogens/Filter/FilterFunctionGen.cs:257-273`; mẫu `FFmpegArgs.Filters.Generated/Gen/AcrossfadeFilterGen.g.cs` (`c1`/`c2`, range -1..22).
- Vì sao: thiếu tính năng; sửa bằng cách sinh thêm overload `int` dùng `SetOptionRange`.
- Ngày ghi: 2026-11-30

### [Thấp] Lọc alias chỉ xét nhóm đúng 2 phần tử; key trùng sau `FixNameRule` bị ghi đè im lặng

- Vấn đề: `GroupBy(Description).Where(Count()==2)` bỏ sót alias nhóm 3+; còn có thể xoá nhầm 2 option khác nhau trùng mô tả nếu tên này là tiền tố tên kia. Trong `GenEnum`, `pairs[fieldName.FixNameRule()] = ...` ghi đè member khi hai hằng (vd `a-b` và `a_b`) cùng tên sau chuẩn hoá. `UpperFirst` dùng cho tên enum không qua `FixNameRule` (tên option có `-` sẽ sinh identifier lỗi).
- Vị trí: `Autogens/Filter/FiltersGen.cs:139-145`, `Autogens/Filter/FilterFunctionGen.cs:362`, `Autogens/Filter/FilterFunctionGen.cs:396`.
- Vì sao: hiện build qua nhưng dễ vỡ khi cập nhật ffmpeg; nên log cảnh báo khi trùng.
- Ngày ghi: 2026-11-30

### [Thấp] Generator dễ vỡ khi đọc output ffmpeg

- Vấn đề: `GetDoc` dùng do/while nên `ReadLine()` có thể trả `null` vào danh sách (FormatsGen/CodecGen nhận null); không redirect/không đọc stderr, không `WaitForExit`, không kiểm exit code; `Skip(12)` header cố định; regex `[0-9A-z<>-]` (A-z gồm cả `[\]^_\``); `Min/Max` null (option số không có "from..to") làm `IdentifierName(null)` ném lỗi; file `.g.cs` cũ không bị xoá (đoạn xoá bị comment) nên filter đã bỏ khỏi ffmpeg vẫn còn; type lạ (`<dictionary>`, `<binary>`, `<uint>`, `<uint64>`) rơi về `string` chỉ với `Console.WriteLine`.
- Vị trí: `Autogens/Program.cs:25-41`, `Autogens/Codec/CodecGen.cs:27`, `Autogens/Filter/FilterData.cs:21`, `Autogens/Filter/FiltersGen.cs:39-42`, `Autogens/Filter/FilterFunctionGen.cs:342-345`.
- Vì sao: tái sinh với bản ffmpeg khác có thể ra code thiếu/sai mà không báo lỗi. Sửa: đọc tới `null`, xoá `Gen/*.g.cs` trước khi sinh, ném lỗi khi thiếu range.
- Ngày ghi: 2026-11-30

### [Thấp] Thiếu test cho FFmpegArgs.Filters.Generated

- Vấn đề: Test và Test.Render có reference tới project Generated nhưng mới có test cho multi-input (`FFmpegArgs.Test/FFmpeg9Test.cs`); các mẫu rủi ro khác (flags, duration, range hằng) không được kiểm.
- Vị trí: `FFmpegArgs.Test/FFmpegArgs.Test.csproj:35`, `FFmpegArgs.Test.Render/FFmpegArgs.Test.Render.csproj:35`.
- Vì sao: lỗi generator lọt ra package mà không ai biết. Nên thêm vài test snapshot chuỗi filter cho drawtext flags, trim duration.
- Ngày ghi: 2026-11-30

## Đợt rà toàn bộ code 2026-12-29 (master sau khi merge dev2.3)

Vị trí dòng tính theo `master` commit 78c1aac, đối chiếu với ffmpeg 8.0.1.

### [Vừa] File output đã có mà quên Y() thì có thể treo
- Vấn đề: ffmpeg chờ trả lời [y/N] trên stdin kế thừa từ tiến trình cha.
- Vị trí: `FFmpegArgs.Executes/FFmpegRender.cs:50`.
- Vì sao: Sửa: thêm `-nostdin` khi không pipe stdin.
- Ngày ghi: 2026-12-29

### [Vừa] ShortestBufDuration luôn bị ffmpeg từ chối
- Vấn đề: Sinh `00:00:01`, option này chỉ nhận số giây.
- Vị trí: `FFmpegArgs.Extensions/InputOutputOptionsExtension.cs:227`.
- Vì sao: Sửa: truyền số giây.
- Ngày ghi: 2026-12-29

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

### [Vừa] Biểu thức có atan2 luôn bị từ chối
- Vấn đề: Regex tách `atan2` thành `atan` + `2`. Ngược lại, token lạ bị bỏ qua nên tên gõ sai vẫn lọt.
- Vị trí: `FFmpegArgs.Filters/Expressions/FFmpegExpression.cs:249`.
- Vì sao: Sửa: `[A-Za-z_][A-Za-z0-9_]*`. Siết token lạ thì phải sửa trước danh sách biến ở `ASelectFilter.cs:22`, `DrawTextFilter.cs:70`, PadOpencl.
- Ngày ghi: 2026-12-29

### [Vừa] IEnumerable lazy truyền vào VideoOutput bị duyệt 2 lần
- Vấn đề: `maps.Select(m => m.AvgblurFilter().MapOut)` tạo filter 2 lần rồi ném "are not bind".
- Vị trí: `FFmpegArgs.Cores/Outputs/VideoOutput.cs:71-74`; cùng mẫu ở `VideoMap.cs:28-38`.
- Vì sao: Sửa: `ToArray()` một lần.
- Ngày ghi: 2026-12-29

### [Vừa] Filter viết tay thiếu input nên không dùng được
- Vấn đề: `arnndn` khai tên rỗng (luôn ném lỗi). `axcorrelate`, `afir`, `convolve`, `deconvolve`, `xfade_opencl` nhận 1 input trong khi ffmpeg cần 2. `Bm3d.Ref(true)`, `Decimate.Ppsrc(true)`, `ProgramOpencl.Inputs(>1)` không có cách truyền input thứ hai.
- Vị trí: `FFmpegArgs.Filters.AudioFilters/Filters/ArnndnFilter.cs:15`, `FFmpegArgs.Filters.AudioFilters/Filters/AxcorrelateFilter.cs:16`, `FFmpegArgs.Filters.AudioFilters/Filters/AfirFilter.cs:33`, `FFmpegArgs.Filters.VideoFilters/Filters/ConvolveFilter.cs:17`, `FFmpegArgs.Filters.VideoFilters/Filters/DeconvolveFilter.cs:17`, `FFmpegArgs.Filters.OpenCLVideoFilters/Filters/XfadeOpenclFilter.cs:27`, `ProgramOpenclFilter.cs:42`, `FFmpegArgs.Filters.VideoFilters/Filters/Bm3dFilter.cs:88`, `FFmpegArgs.Filters.VideoFilters/Filters/DecimateFilter.cs:54`.
- Vì sao: Các filter này luôn lỗi.
- Ngày ghi: 2026-12-29

### [Vừa] Filter viết tay sai tên option hoặc giá trị
- Vấn đề: Codecview `mf`→`mv`, `_if/_pf/_bf`→`if/pf/bf`; Chromashift `_warp`→`_wrap`; Acrossfade `nofad`→`nofade`; Adynamicequalizer mode `cut/boost`→`cutbelow/cutabove/boostbelow/boostabove`, `knee`/`slew` đã bị bỏ; Blackdetect `d` phải là số giây; Bm3d `block` 4..6→8..64; Buffer `sws_param` đã bị bỏ; `ForceStyle` không có ở `ass`; resampler `icl/ocl`→`ichl/ochl`, `ich/och/uch` đã bị bỏ, `cheby` là boolean.
- Vị trí: `FFmpegArgs.Filters.VideoFilters/Filters/CodecviewFilter.cs:19`, `:40`, `FFmpegArgs.Filters.VideoFilters/Filters/ChromashiftFilter.cs:65`, `FFmpegArgs.Filters.AudioFilters/Filters/AcrossfadeFilter.cs:167`, `FFmpegArgs.Filters.AudioFilters/Filters/AdynamicequalizerFilter.cs:94`, `:126`, `:134`, `FFmpegArgs.Filters.VideoFilters/Filters/BlackdetectFilter.cs:20`, `FFmpegArgs.Filters.VideoFilters/Filters/Bm3dFilter.cs:28`, `FFmpegArgs.Filters.VideoSources/Filters/BufferFilter.cs:75`, `FFmpegArgs.Filters.VideoFilters/Filters/Shares/BaseSubtitlesFilter.cs:80`, `:90`, `FFmpegArgs.Filters/Interfaces/IResamplerOptions.cs:19-29`, `:59-64`, `:144`.
- Vì sao: ffmpeg 8.0.1 từ chối lệnh.
- Ngày ghi: 2026-12-29

### [Vừa] Encoder phát giá trị không còn đúng với ffmpeg 8
- Vấn đề: H264_nvenc `high444p` = 3, nay là 5 (3 là high10) nên encoder không mở được; `log_to_dbg` của 3 encoder AMF đã bị bỏ; Av1_amf `Level.auto` = 0, nay là -1 (0 là level 2.0).
- Vị trí: `FFmpegArgs.Codec/Encoders/Images/H264_nvenc_CodecEncoder.cs:167`, `:574`; `FFmpegArgs.Codec/Encoders/Images/Av1_amf_CodecEncoder.cs:211`, `:109`, `:312`; `FFmpegArgs.Codec/Encoders/Images/H264_amf_CodecEncoder.cs:346`; `FFmpegArgs.Codec/Encoders/Images/Hevc_amf_CodecEncoder.cs:242`.
- Vì sao: Sửa: phát tên thay cho số để không phụ thuộc phiên bản.
- Ngày ghi: 2026-12-29

### [Vừa] Bộ sinh filter đọc `-h full` nên lấy nhầm và bỏ sót
- Vấn đề: `ZmqFilterGen` lấy option của protocol zmq; 88 filter bị bỏ sót (mục AVOptions dùng tên chung như "erosion/dilation", hoặc filter không có option); output lẫn audio/video (`ebur128`, `aphasemeter`, `aiir`, `anequalizer`, `avsynctest`) bị gán sai kiểu map.
- Vị trí: `Autogens/Filter/FiltersGen.cs:53-57`, `:87-107`, `:180-212`.
- Vì sao: Sửa: đọc `-h filter=<name>` cho từng filter.
- Ngày ghi: 2026-12-29

### [Thấp] Range và enum cũ hơn ffmpeg 8.0.1
- Vấn đề: Nhiều range rộng hoặc hẹp hơn, enum thiếu giá trị mới (Xfade, Afade, Transform, PixFmt, ChannelLayout, NVENC/AMF); class sinh tự động thiếu option framesync; H264_nvenc RateControl dùng hằng deprecated.
- Vị trí: Chủ yếu ở `FFmpegArgs.Filters.VideoFilters/Filters/`, `FFmpegArgs.Filters.AudioFilters/Filters/`, `FFmpegArgs.Codec/Encoders/Images/`, `FFmpegArgs.Filters.Generated/Gen/`.
- Vì sao: Giá trị hợp lệ bị chặn, hoặc giá trị sai chỉ bị ffmpeg báo. Nên đối chiếu bằng script với `ffmpeg -h` và đưa thành test.
- Ngày ghi: 2026-12-29

### [Thấp] Lỗi nhỏ ở phần lõi và phần chạy
- Vấn đề: Trùng map trong cùng một lời gọi không bị chặn; mất progress khi speed từ 1000x; `IsForceUseScript` khi không có filter báo sai "argument too long"; `LogLevel.level`/`repeat` không có tác dụng; huỷ khi không có pipe trả ExitCode -1 thay vì `OperationCanceledException`.
- Vị trí: `FFmpegArgs.Cores/Outputs/BaseOutput.cs:37`, `FFmpegArgs.Cores/Filters/BaseFilter.cs:48`, `FFmpegArgs.Executes/RenderProgress.cs:9`, `FFmpegArgs.Executes/FFmpegRender.cs:308-311`, `FFmpegArgs.Extensions/Globals/GlobalOptionsExtension.cs:30`.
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

### [Thấp] Test DestinationThrows (async) thỉnh thoảng hỏng khi máy bận
- Vấn đề: báo "ffmpeg is still running" vì file output còn bị giữ ngay sau khi `ExecuteAsync` ném lỗi. Gặp 1 lần khi chạy song song với `dotnet pack`, chạy lại thì đạt.
- Vị trí: `FFmpegArgs.Test.Render/ProcessTest/FFmpegRenderPipeTest.cs:58`, `FFmpegArgs.Executes/ProcessPipeRunner.cs:119`.
- Vì sao: chưa rõ do code trả về trước khi tiến trình thoát hẳn hay do test kiểm quá sớm. Cần xem đường async có chờ tiến trình thoát sau khi kill không.
- Ngày ghi: 2026-12-29

## Đợt rà API công khai 2026-12-30 (master 9977419)

Hai lượt quét độc lập (Opus, Fable), đối chiếu ffmpeg 8.0.1 chạy thật và bản dump 9.0 trong `.other/`. Không quét `FFmpegArgs.Filters.*`. Mục ghi "đã chạy thử" là đã kiểm bằng API thật hoặc lệnh ffmpeg thật. Chưa quét kỹ: từng member enum và XML doc của `FFmpegArgs.Codec`, encoder phần cứng, phần chạy tiến trình của `FFplayArgs`, target `netstandard2.0`/`net6.0`, Linux, ffmpeg 9.0 thật.

### [Vừa] Scodec()/CopySubtitle() không có tác dụng, phụ đề mất mà không báo lỗi
- Vấn đề: mọi output luôn phát `-map` cho từng stream video/audio nên ffmpeg tắt tự chọn stream, còn thư viện không có cách map phụ đề. Đã chạy thử: `-map 0:v:0 -map 0:a:0 -c:s copy` trả exit 0, output chỉ có video và audio.
- Vị trí: `FFmpegArgs.Extensions/StreamSpecifiers/SubtitleAVStreamOptionsExtension.cs:20`, `:27`; nguyên nhân ở `FFmpegArgs.Cores/Streams/Outputs/OutputAVStream.cs:35`. Test `FFmpegArgs.Test/SubtitleOptionsTest.cs` chỉ kiểm chuỗi tham số.
- Vì sao: hai hàm hiện không có cách dùng đúng nếu không tự thêm `SetOption("-map", "0:s:0")`. Sửa tận gốc ở mục "Không map được subtitle/data/attachment"; trước mắt ghi rõ trong XML doc.
- Ngày ghi: 2026-12-30

### [Vừa] Không map được subtitle/data/attachment, và `-map` chỉ có một dạng
- Vấn đề: chỉ có `ImageMap`/`AudioMap`, sinh `n:v:i`/`n:a:i`. Thiếu `n:s:i`, `n:d`, `n:t`, map cả file (`0`), map tuỳ chọn (`0:a:0?`), map trừ (`-0:a:1`), specifier `p:`/`m:key:value`/`#id`. Người dùng không tự mở rộng được vì constructor `BaseOutput`/`BaseAVStream` là `internal`.
- Vị trí: `FFmpegArgs.Cores/Maps/ImageMap.cs:33`, `FFmpegArgs.Cores/Maps/AudioMap.cs:31`, `FFmpegArgs.Cores/Outputs/BaseOutput.cs:34`.
- Vì sao: thiếu sót được cả hai lượt quét xếp cần dùng nhiều nhất. Lưu ý `.docs/ROADMAP-vi.md` mục Subtitle đang ghi HOÃN vì là thay đổi kiến trúc lớn, nên cần chủ dự án quyết. Bước nhỏ có thể làm trước: `Map(string)` gọi nhiều lần được.
- Ngày ghi: 2026-12-30

### [Vừa] Option được phép lặp bị ghi đè âm thầm
- Vấn đề: option lưu trong `Dictionary`, mỗi tên chỉ giữ giá trị cuối. Đã chạy thử: `InitHwDevice("d3d11va=a").InitHwDevice("vulkan=b")` chỉ còn `-init_hw_device vulkan=b`. `SetOption` cho `-metadata`, `-map`, `-attach` cũng vậy.
- Vị trí: `FFmpegArgs.Cores/BaseOption.cs:79`, `FFmpegArgs.Extensions/Globals/AdvancedGlobalOptionsExtension.cs:125`.
- Vì sao: chặn đường làm `-metadata`, `-map` nhiều lần. Sửa: thêm kho option lặp giữ thứ tự (vd `AddOption(key, value)`), `InitHwDevice` dùng kho này.
- Ngày ghi: 2026-12-30

### [Vừa] SwsFlags ghép bằng `|` ra cờ khác, không báo lỗi
- Vấn đề: `SwsFlags` là enum thường, không phải `[Flags]`. Đã chạy thử: `SwsFlags.bicubic | SwsFlags.accurate_rnd` sinh `-sws_flags full_chroma_inp`. ffmpeg cần dạng `bicubic+accurate_rnd`.
- Vị trí: `FFmpegArgs.Cores/Enums/SwsFlags.cs:6`, `FFmpegArgs.Extensions/StreamSpecifiers/VideoAVStreamOptionsExtension.cs:146`.
- Vì sao: sai âm thầm. Sửa: nhận `params SwsFlags[]` rồi nối bằng `+`. Cùng họ với mục "Option kiểu `<flags>`..." của bộ sinh filter.
- Ngày ghi: 2026-12-30

### [Vừa] URL input/output bị đổi vì dùng Uri.ToString()
- Vấn đề: `Uri.ToString()` bỏ escape. Đã chạy thử trên .NET 8: `http://h/a%20b/...` thành `http://h/a b/...`. Trên .NET Framework cả `%2B`, `%3D`, `%2F` cũng bị giải mã, làm hỏng URL có chữ ký.
- Vị trí: `FFmpegArgs.Inputs/VideoUrlInput.cs:32`, `FFmpegArgs.Outputs/AudioUrlOutput.cs:56`, `FFmpegArgs.Outputs/ImageUrlOutput.cs:56`, `FFmpegArgs.Outputs/VideoUrlOutput.cs:61`.
- Vì sao: ffmpeg nhận URL khác URL người dùng đưa. Sửa: dùng `AbsoluteUri`.
- Ngày ghi: 2026-12-30

### [Vừa] Target() nhận MuxingFileFormat nên hầu hết giá trị đều sai
- Vấn đề: `-target` chỉ nhận `vcd|svcd|dvd|dv|dv50`, có thể kèm tiền tố `pal-|ntsc-|film-`. Đã chạy thử: `-target mp4` bị từ chối. Không truyền được `dv50` hay tiền tố.
- Vị trí: `FFmpegArgs.Extensions/InputOutputOptionsExtension.cs:193`.
- Vì sao: kiểu tham số gợi ý giá trị không dùng được. Sửa: enum `TargetType` riêng hoặc overload `string type`; `[Obsolete]` overload cũ.
- Ngày ghi: 2026-12-30

### [Vừa] ItsOffset() chặn giá trị âm
- Vấn đề: range bắt đầu từ `TimeSpan.Zero`, đã chạy thử `-1s` ném `InvalidRangeException`; ffmpeg nhận `-itsoffset -00:00:01` bình thường. Thông báo lỗi còn in `TimeSpan.MaxValue` thành `02:48:05.477`.
- Vị trí: `FFmpegArgs.Extensions/InputOutputOptionsExtension.cs:74`, `FFmpegArgs.Cores/BaseOption.cs:312`.
- Vì sao: kéo sớm một input để khớp tiếng là cách dùng phổ biến. Sửa: min = `TimeSpan.MinValue`, thông báo in `TotalSeconds`.
- Ngày ghi: 2026-12-30

### [Vừa] Aspect() gọi được trên stream input nhưng ffmpeg từ chối
- Vấn đề: constraint là `BaseAVStream`, trong khi `-aspect` chỉ là option output. Đã chạy thử: `-aspect:v:0 4:3 -i in.mkv` báo "cannot be applied to input url".
- Vị trí: `FFmpegArgs.Extensions/StreamSpecifiers/VideoAVStreamOptionsExtension.cs:75`.
- Vì sao: compiler chặn được mà đang để lọt. Sửa: constraint `ImageOutputAVStream`.
- Ngày ghi: 2026-12-30

### [Vừa] ErrorDatas của FFmpegRender hỏng chữ có dấu
- Vấn đề: không đặt `StandardErrorEncoding`, nên .NET giải mã theo code page console trong khi ffmpeg ghi UTF-8. Đã chạy thử với code page 437: tên file `không có.mkv` bị hỏng; với 65001 thì đúng. `FFplayArgs/FFplayRender.cs:66` đã đặt đúng.
- Vị trí: `FFmpegArgs.Executes/FFmpegRender.cs:45`.
- Vì sao: thông báo lỗi khó đọc trên máy không dùng UTF-8. Sửa: `StandardErrorEncoding = Encoding.UTF8`.
- Ngày ghi: 2026-12-30

### [Vừa] Timestamp() ghi sai giờ
- Vấn đề: bỏ qua `DateTime.Kind`, và bản thân `-timestamp` của ffmpeg 8.0.1 trừ thêm một lần múi giờ máy. Đã chạy thử trên máy UTC+7: `2025-01-01 00:00:00` kiểu Utc ghi thành `2024-12-31T10:00:00Z`, lệch 14 giờ. Thêm hậu tố `Z` vẫn lệch 7 giờ.
- Vị trí: `FFmpegArgs.Extensions/InputOutputOptionsExtension.cs:183`, `FFmpegArgs.Extensions/UtilsExtension.cs:95`.
- Vì sao: metadata sai âm thầm; ffmpeg cũng đã đánh dấu `-timestamp` deprecated. Sửa: `[Obsolete]`, thay bằng `-metadata creation_time=<UTC có Z>` (đã chạy thử, ra đúng giờ).
- Ngày ghi: 2026-12-30

### [Vừa] BQfactor/BQoffset chặn cả giá trị mặc định của ffmpeg
- Vấn đề: range 0..1 trong khi ffmpeg mặc định 1.25; đã chạy thử `BQfactor(1.25f)` ném lỗi, ffmpeg thì nhận. Cùng nhóm: `Bf` tối đa 16 (ffmpeg INT_MAX), `Qblur` 0..1 (ffmpeg -1..FLT_MAX), `Qcomp` 0..1 (chỉ là khuyến nghị).
- Vị trí: `FFmpegArgs.Extensions/StreamSpecifiers/Codecs/ImageCodecOptionsExtension.cs:142`, `:158`, `:131`, `:85`, `:74`.
- Vì sao: giá trị hợp lệ bị chặn. Sửa: lấy range theo `ffmpeg -h full`, giữ khuyến nghị trong doc.
- Ngày ghi: 2026-12-30

### [Vừa] Bảy hàm ở CodecOptionsExtension phát option không tồn tại
- Vấn đề: `FrameNumber`, `CodecTag`, `HasBFrames`, `BlockAlign`, `RcOverrideCount`, `SliceCount`, `BitsPerCodedSample`: đã chạy thử cả bảy, ffmpeg 8.0.1 báo "Option not found". Dump 9.0 cũng không có.
- Vị trí: `FFmpegArgs.Extensions/StreamSpecifiers/Codecs/CodecOptionsExtension.cs:70-143`.
- Vì sao: gọi là lệnh hỏng. Sửa: `[Obsolete]` hoặc bỏ. Với codec tag thì thay bằng `-tag`.
- Ngày ghi: 2026-12-30

### [Vừa] Lệnh quá dài không tự chuyển sang filter script
- Vấn đề: doc ghi "Window default: 32766" nhưng mặc định luôn là -1. Đã chạy thử 8000 filter với cấu hình mặc định: `Win32Exception: The filename or extension is too long`. Khi có đặt giới hạn thì phép đếm bỏ qua dấu cách và dấu nháy nên đếm thiếu.
- Vị trí: `FFmpegArgs.Executes/FFmpegRenderConfig.cs:51-64`, `FFmpegArgs.Executes/FFmpegRender.cs:256`; cùng doc ở `FFplayArgs/FFplayRenderConfig.cs:60-73`.
- Vì sao: code không làm như doc. Sửa: mặc định 32766 trên Windows, đo độ dài sau khi escape.
- Ngày ghi: 2026-12-30

### [Vừa] Image2PatternType.glob_sequence không còn trong ffmpeg 9.0
- Vấn đề: dump 9.0 chỉ còn `glob`, `sequence`, `none`; enum chưa `[Obsolete]`.
- Vị trí: `FFmpegArgs.Inputs.Demuxers/ImageDemuxers/Image2Demuxer.cs:57`.
- Vì sao: enum chưa có trong tag phát hành nào (mới nhất v2.2.0), nên bỏ hẳn trước bản phát hành kế tiếp thì chưa phải breaking change.
- Ngày ghi: 2026-12-30

### [Vừa] FromFilesSearch("*.png") không chạy như doc
- Vấn đề: doc lấy ví dụ `*.png` nhưng dòng đặt `-pattern_type glob` bị comment, nên hàm chỉ truyền thẳng chuỗi như một tên file. Trên Windows ffmpeg không hỗ trợ glob; Linux chưa chạy thử.
- Vị trí: `FFmpegArgs.Inputs/ImageFilesConcatInput.cs:43`, `FFmpegArgs.Inputs/VideoFilesConcatInput.cs:39`.
- Vì sao: ví dụ trong doc không dùng được. Sửa: tự đặt `-f image2 -pattern_type glob` khi mẫu có `*`/`?`, hoặc bỏ ví dụ. Tên cũng gây hiểu nhầm vì không liên quan concat, đề xuất `FromPattern`.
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
- Vì sao: đây là nhóm dùng hằng ngày. `-metadata` cần làm kho option lặp trước; làm `-threads` theo stream sẽ đóng luôn mục "Threads() trên FFmpegArg không tới encoder".
- Ngày ghi: 2026-12-30

### [Vừa] Thiếu option global
- Vấn đề: chưa có `-n` (chỉ có `Y`), `-nostdin`, `-nostats` (`Stats()` chỉ bật được, bản FFplay nhận bool), `-progress`, `-copyts`, `-start_at_zero`, `-xerror`, `-abort_on`, `-copy_unknown`, `-cpuflags`, `-benchmark`, `-vaapi_device`/`-qsv_device`, `-print_graphs*`. `MaxAlloc` nhận `int` nên giới hạn 2 GiB.
- Vị trí: `FFmpegArgs.Extensions/Globals/GlobalOptionsExtension.cs`, `FFmpegArgs.Extensions/Globals/AdvancedGlobalOptionsExtension.cs`.
- Vì sao: `-n` và `-nostdin` liên quan trực tiếp mục "File output đã có mà quên Y() thì có thể treo".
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

### [Thấp] Tên enum chưa phát hành lệch CLI, nên đổi trước bản kế tiếp
- Vấn đề: `FrameRateMode` → `FpsMode` (`-fps_mode`); `HardwareAccel` → `Hwaccel` (`-hwaccel`), enum này còn thiếu giá trị `amf`.
- Vị trí: `FFmpegArgs.Extensions/StreamSpecifiers/VideoAVStreamOptionsExtension.cs:224`, `FFmpegArgs.Cores/Enums/HardwareAccel.cs:11`.
- Vì sao: đã kiểm, cả hai chưa có trong tag nào nên đổi bây giờ không phải breaking change; phát hành rồi thì phải giữ tên cũ.
- Ngày ghi: 2026-12-30

### [Thấp] Tên hàm lệch CLI
- Vấn đề: đổi là breaking change, nên thêm tên mới và `[Obsolete]` tên cũ.
  - `RateControl` → `Rc` (`-rc`), `RateControlLookahead` → `RcLookahead` (`-rc-lookahead`): các encoder nvenc và amf. `RateControl` của `*_mf` đã khớp `-rate_control`, giữ nguyên.
  - `RCLookahead` → `RcLookahead`, `EightByEightDCT` → `_8x8dct` (`-8x8dct`): libx264.
  - `TwoPass` → `_2pass` (`-2pass`): h264/hevc nvenc.
  - `EnableErrorResilience` → `EnableEr` (`-enable_er`): decoder h264.
  - `CutOff` → `Cutoff` (`-cutoff`).
  - Một option viết nhiều kiểu: `Crf`/`CRF`, `ForcedIdr`/`ForcedIDR`, `UDU_SEI`/`UduSEI`, `QpI`/`QPI`. Thống nhất PascalCase theo từng từ của CLI.
  - Tên lớp: `H264_libx264_CodecEncoder` nhưng `Libx265_CodecEncoder`, `H264CodecDecoder`.
- Vị trí: `FFmpegArgs.Codec/Encoders/Images/H264_nvenc_CodecEncoder.cs:181`, `:189`, `:212`; `Hevc_nvenc_CodecEncoder.cs:164`, `:170`, `:188`; `Av1_nvenc_CodecEncoder.cs:135`, `:189`; `H264_amf_CodecEncoder.cs:161`; `Hevc_amf_CodecEncoder.cs:121`; `IH264_libx264_Encoder.cs:431`, `:503`, `:615`, `:663`; `IHevc_libx265_Encoder.cs:78`, `:102`; `FFmpegArgs.Codec/Decoders/Images/H264CodecDecoder.cs:46`; `FFmpegArgs.Extensions/StreamSpecifiers/Codecs/AudioCodecOptionsExtension.cs:84`.
- Vì sao: chủ dự án ưu tiên tên khớp option CLI.
- Ngày ghi: 2026-12-30

### [Thấp] Tên dài song song với tên CLI: giữ hay bỏ
- Vấn đề: `Fps`/`R`, `OverWriteOutput`/`Y`, `Duration`/`T`, `ToPosition`/`To`, `SsPosition`/`Ss`, `Format`/`F`. Cả hai làm cùng một việc, doc giống hệt nhau. `Fps` còn dễ nhầm với `-fpsmax` và filter `fps`.
- Vị trí: `FFmpegArgs.Extensions/StreamSpecifiers/VideoAVStreamOptionsExtension.cs:40`, `FFmpegArgs.Extensions/Globals/GlobalOptionsExtension.cs:54`, `FFmpegArgs.Extensions/InputOutputOptionsExtension.cs:29`, `:161`, `:250`, `:269`, `:288`.
- Vì sao: cần chủ dự án chọn: `[Obsolete]` tên dài, hoặc giữ làm bí danh và ghi rõ "alias of -r" trong doc.
- Ngày ghi: 2026-12-30

### [Thấp] Tên kiểu dễ hiểu nhầm
- Vấn đề: họ `Image*` thực ra là stream video (`ImageMap`, `ImageInput` = video không tiếng), `Video*` là video kèm audio; `VideoSizeUtils` là enum tên kích thước chứ không phải lớp tiện ích; `AVSampleFormat` dùng tên hằng C (`AV_SAMPLE_FMT_S16`) trong khi `PixFmt` dùng tên CLI; `FFmpegRenderException.OutputDatas` lệch `FFmpegRenderResult.ErrorDatas`.
- Vị trí: `FFmpegArgs.Cores/Maps/`, `FFmpegArgs.Cores/Enums/VideoSizeUtils.cs:6`, `FFmpegArgs.Cores/Enums/AVSampleFormat.cs:12`, `FFmpegArgs.Executes/Exceptions/FFmpegRenderException.cs:15`.
- Vì sao: `Image*` đổi là breaking rất lớn, chỉ nên giải thích trong README và doc lớp.
- Ngày ghi: 2026-12-30

### [Thấp] Tên tham số chép nhầm hoặc vô nghĩa
- Vấn đề: `Qblur(float qcomp)` → `qblur`; `BlockAlign(int has_b_frames)` → `block_align`; `Ar(int hz)` → `rate`; `StreamLoop(int number)` → `loop_count`; `Target(format)` → `type`; `FFmpegRenderException(int ExitCode, ...)` → `exitCode`; `IFFmpegArg.AddAudiosInput(sound)` lệch `FFmpegArg.AddAudiosInput(audio)`.
- Vị trí: `FFmpegArgs.Extensions/StreamSpecifiers/Codecs/ImageCodecOptionsExtension.cs:85`, `CodecOptionsExtension.cs:112`, `AudioCodecOptionsExtension.cs:64`; `FFmpegArgs.Extensions/InputOutputOptionsExtension.cs:51`, `:193`; `FFmpegArgs.Executes/Exceptions/FFmpegRenderException.cs:21`; `FFmpegArgs.Cores/Interfaces/IFFmpegArg.cs:46`.
- Vì sao: chỉ ảnh hưởng người gọi bằng tham số đặt tên.
- Ngày ghi: 2026-12-30

### [Thấp] XML doc sai hoặc thiếu
- Vấn đề: `SetOption(key, Size)` ghi `throwIfDuplicate` mặc định true, thật là false; `Acodec` ghi "et the audio codec"; `DitherScale` chép nhầm doc số kênh; `InChannelLayout`/`OutChannelLayout` dùng chung doc; `VSyncMethod.auto` ghi "between 1 and 2"; `LogLevel` và phần lớn lớp ở Cores/Inputs/Outputs có summary rỗng; nhiều hàm video không ghi tên option CLI; vài doc công khai là tiếng Việt không dấu.
- Vị trí: `FFmpegArgs.Cores/BaseOption.cs:91`, `FFmpegArgs.Extensions/StreamSpecifiers/AudioAVStreamOptionsExtension.cs:43`, `FFmpegArgs.Filters/Interfaces/IResamplerOptions.cs:57-64`, `:95`, `FFmpegArgs.Extensions/Globals/AdvancedGlobalOptionsExtension.cs:165`, `FFmpegArgs.Extensions/Globals/GlobalOptionsExtension.cs:22`, `FFmpegArgs.Cores/Filters/FilterGraph.cs:22`.
- Vì sao: doc này hiện trong IntelliSense của người dùng package.
- Ngày ghi: 2026-12-30

### [Thấp] API bất đối xứng
- Vấn đề: không có `AudioUrlInput`/`ImageUrlInput` dù output đủ ba loại; concat không có bản audio; `Vcodec` chỉ cho output còn `Acodec` cho cả input; `Aframes` không `[Obsolete]` như `Vframes`/`Dframes`; `Atag` không ràng `IAudio`, không có `Vtag`/`Stag`; `H264_amf_Codec` thiếu overload `Action<...>`; `X265Params` không có overload `string`; hàm của `Libx265_CodecEncoder` trả interface nên không nối tiếp `SetOption` được; `VideoInput` bắt buộc ít nhất một stream audio; `Pass` chặn 1..2 trong khi ffmpeg ghi 1..3; `SetOption` không nhận chuỗi rỗng.
- Vị trí: `FFmpegArgs.Inputs/`, `FFmpegArgs.Extensions/StreamSpecifiers/AudioAVStreamOptionsExtension.cs:17`, `:49`, `:74`, `FFmpegArgs.Extensions/StreamSpecifiers/VideoAVStreamOptionsExtension.cs:95`, `:107`, `FFmpegArgs.Codec/Encoders/Images/H264_amf_CodecEncoder.cs:649`, `IHevc_libx265_Encoder.cs:78-111`, `FFmpegArgs.Cores/Inputs/VideoInput.cs:17`, `FFmpegArgs.Cores/BaseOption.cs:75`.
- Vì sao: có ở chỗ này thì người dùng chờ có ở chỗ song song.
- Ngày ghi: 2026-12-30

### [Thấp] Range và kiểu lệch ffmpeg ở phần viết tay
- Vấn đề: để lọt giá trị ffmpeg từ chối: `FilterThreads(-1)`, `Ar(-1)`, `FrameSize(-1)`, `StatsPeriod(0)`, `B(-5)`, `Bufsize` trên INT_MAX, `Threads(-1)` của filter; `AVSampleFormat.AV_SAMPLE_FMT_NB`/`_NONE` không phải format dùng được. Resampler: `CenterMixLevel`/`SurroundMixLevel`/`LfeMixLevel` nhận `int` và `DitherScale` nhận `bool` trong khi ffmpeg dùng float; `PhaseShift` 0..30 (thật 0..24); `FirstPts` cấm số âm.
- Vị trí: `FFmpegArgs.Extensions/Globals/GlobalOptionsExtension.cs:79`, `FFmpegArgs.Extensions/Globals/AdvancedGlobalOptionsExtension.cs:83`, `FFmpegArgs.Extensions/StreamSpecifiers/Codecs/AudioCodecOptionsExtension.cs:64`, `:96`, `CodecOptionsExtension.cs:45-52`, `FFmpegArgs.Cores/Enums/AVSampleFormat.cs:12`, `:64`, `FFmpegArgs.Filters/Interfaces/ISliceThreading.cs:22`, `FFmpegArgs.Filters/Interfaces/IResamplerOptions.cs:68-153`.
- Vì sao: lỗi chỉ lộ khi chạy ffmpeg. Lấy range theo `ffmpeg -h full`.
- Ngày ghi: 2026-12-30

### [Thấp] UseFilterChain(false) bị bỏ qua khi dùng filter script
- Vấn đề: nhánh ghi script gọi cứng `GetFiltersArgs(true, true)`. Đã chạy thử: script vẫn là `[0:v:0]hflip,vflip[f_1]`.
- Vị trí: `FFmpegArgs.Executes/FFmpegRender.cs:258`.
- Vì sao: cấu hình không có tác dụng. Sửa: truyền `config.IsUseFilterChain`.
- Ngày ghi: 2026-12-30

### [Thấp] Flag đặt trên một stream mất stream specifier
- Vấn đề: đã chạy thử `ImageStreams.First().SetFlag("-copyinkf")` sinh `-copyinkf` thay vì `-copyinkf:v:0`, nên áp cho mọi stream.
- Vị trí: `FFmpegArgs.Cores/Streams/Outputs/OutputAVStream.cs:31-34`, `FFmpegArgs.Cores/Streams/Inputs/InputAVStream.cs:30-33`.
- Vì sao: thư viện chưa tự gọi, nhưng sẽ vướng khi thêm `Autorotate`, `Copyinkf`.
- Ngày ghi: 2026-12-30

### [Thấp] Dòng tiến độ có N/A hoặc thời gian âm bị coi là lỗi
- Vấn đề: ffmpeg 8 in `time=N/A bitrate=N/A speed=N/A` ở các dòng đầu; `FromProgressString` trả null (đã chạy thử) nên dòng rơi vào `ErrorDatas` và mất cả `Frame`.
- Vị trí: `FFmpegArgs.Executes/RenderProgress.cs:9`, `FFmpegArgs.Executes/FFmpegRender.cs:81-84`.
- Vì sao: `ErrorDatas` lẫn dòng không phải lỗi. Sửa: nhận `N/A` và dấu âm; về lâu dài đọc `-progress`.
- Ngày ghi: 2026-12-30

### [Thấp] Thông báo lỗi khó hiểu
- Vấn đề: `FFmpegRenderException` không có message (nên ghi exit code và vài dòng stderr cuối); `AudioFilterGraphInput` ném `NullReferenceException` ghi nhầm tên `ImageFilterGraphInput`; `GetEnumAttribute` với giá trị enum không khai báo ném `ArgumentNullException: name`; `FFmpegExpression.Check("1,2")` ném "Sequence contains no elements"; các hàm `XxxCodec(stream, Action)` không kiểm `action` null.
- Vị trí: `FFmpegArgs.Executes/Exceptions/FFmpegRenderException.cs:21`, `FFmpegArgs.Inputs/AudioFilterGraphInput.cs:45`, `FFmpegArgs.Cores/Attributes/AttributeExtensions.cs:17-19`, `FFmpegArgs.Filters/Expressions/FFmpegExpression.cs:279`, `FFmpegArgs.Codec/Decoders/Images/Av1CodecDecoder.cs:37`.
- Vì sao: người dùng không biết sai ở đâu.
- Ngày ghi: 2026-12-30
