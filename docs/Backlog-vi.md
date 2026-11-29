# Backlog FFmpegArgs

### [Cao] Deadlock khi dùng đồng thời pipe stdin và stdout
- Vấn đề: `Execute`/`ExecuteAsync` chép HẾT stdin vào tiến trình rồi mới bắt đầu đọc stdout. ffmpeg ghi ra stdout trong lúc còn đọc stdin; buffer pipe stdout đầy thì ffmpeg chặn ghi, ngừng đọc stdin, còn ta chặn ở bước chép stdin, hai bên chờ nhau mãi.
- Vị trí: `FFmpegArgs.Executes/FFmpegRender.cs:187-202` (sync), `FFmpegArgs.Executes/FFmpegRender.cs:247-262` (async).
- Vì sao: render pipe-in/pipe-out (luồng chuyển mã qua stream) treo với dữ liệu vượt vài chục KB. Cần chép stdin và stdout song song (2 task) rồi mới chờ exit.
- Ngày: 2026-11-30

### [Cao] RenderProgress parse số theo culture hiện tại
- Vấn đề: `double.Parse`/`float.Parse` không truyền `CultureInfo.InvariantCulture`. Trên máy culture dùng dấu phẩy thập phân (vi-VN, de-DE, tr-TR…) "489.5" bị parse sai (4895) hoặc ném lỗi; lỗi bị `catch` nuốt nên progress trả `null`, dòng progress bị đẩy vào `ErrorDatas`.
- Vị trí: `FFmpegArgs.Executes/RenderProgress.cs:27-35`.
- Vì sao: sai dữ liệu tiến độ/tốc độ trên máy người dùng không phải en-US. Test `FFmpegArgs.Test/RenderProgressTest.cs` không chạy dưới culture khác nên không bắt được.
- Ngày: 2026-11-30

### [Vừa] Setter FilterScriptName kiểm giá trị cũ thay vì value
- Vấn đề: `if (string.IsNullOrWhiteSpace(FilterScriptName))` kiểm thuộc tính hiện tại (luôn là "FS.txt") chứ không kiểm `value`, nên gán null/rỗng vẫn lọt và sau đó `Path.Combine` lỗi.
- Vị trí: `FFmpegArgs.Executes/FFmpegRenderConfig.cs:40` (setter `FilterScriptName`).
- Vì sao: validation vô hiệu; sửa thành kiểm `value`.
- Ngày: 2026-11-30

### [Vừa] File filter script dùng tên cố định, render song song ghi đè nhau
- Vấn đề: `FromArguments(IFFmpegArg, ...)` ghi script vào `WorkingDirectory/FilterScriptName` (mặc định `FS.txt` ở thư mục hiện tại) và không bao giờ xoá. Hai render cùng lúc dùng cấu hình mặc định ghi đè file của nhau trước khi ffmpeg đọc.
- Vị trí: `FFmpegArgs.Executes/FFmpegRender.cs:308-316`.
- Vì sao: render ra kết quả sai filter khi chạy song song; file rác tồn đọng. Nên dùng tên tạm duy nhất và xoá sau khi tiến trình thoát.
- Ngày: 2026-11-30

### [Vừa] ExecuteAsync (netstandard) có thể trả kết quả trước khi đọc xong stderr; lỗi stdout bị nuốt
- Vấn đề: nhánh `!NET5_0_OR_GREATER` chờ sự kiện `Exited`, không chờ EOF của `ErrorDataReceived` (khác `WaitForExit()`), nên `ErrorDatas` có thể thiếu dòng cuối, và handler vẫn `Add` vào `List` không khoá sau khi đã trả kết quả. Ngoài ra lỗi chép stdout (kể cả `OperationCanceledException` khi huỷ) chỉ `Debug.WriteLine` rồi bỏ qua; `WaitForExitAsync()` không nhận token.
- Vị trí: `FFmpegArgs.Executes/FFmpegRender.cs:234-268`, `FFmpegArgs.Executes/FFmpegRender.cs:79-90`.
- Vì sao: `FFmpegRenderException` thiếu thông tin lỗi; người gọi không biết output bị cụt. Nên gọi thêm `WaitForExit()` sau `Exited` hoặc chờ `e.Data == null`, và ném lại lỗi stdout.
- Ngày: 2026-11-30

### [Vừa] Ghép tham số cho netstandard không escape đúng
- Vấn đề: chỉ bọc ngoặc kép khi tham số chứa dấu cách; không xử lý tab, dấu `"` bên trong, backslash trước dấu `"`, hoặc chuỗi rỗng (bị mất tham số).
- Vị trí: `FFmpegArgs.Executes/FFmpegRender.cs:63-67`.
- Vì sao: đường dẫn/filter chứa ký tự đặc biệt cho ra dòng lệnh sai trên .NET Framework/netstandard. Nên escape theo quy tắc `CommandLineToArgvW`.
- Ngày: 2026-11-30

### [Thấp] Execute(onEncodingProgress) cộng dồn handler mỗi lần gọi
- Vấn đề: overload nhận callback `+=` vào event và không bao giờ gỡ; gọi lại trên cùng `FFmpegRender` thì callback cũ vẫn chạy.
- Vị trí: `FFmpegArgs.Executes/FFmpegRender.cs:165`, `FFmpegArgs.Executes/FFmpegRender.cs:218`.
- Vì sao: callback chạy lặp, giữ tham chiếu ngoài ý muốn. Gỡ trong `finally`.
- Ngày: 2026-11-30

### [Thấp] Kiểm tra cấu hình chưa nhất quán
- Vấn đề: `FromArgumentsList(Action<FFmpegRenderConfig>, ...)` không kiểm `config` null (NRE thay vì `ArgumentNullException`); `ArgumentsMaxLength` không đặt lại được về -1 (không giới hạn); `FFmpegBinaryPath` mặc định `"ffmpeg"` (tra PATH) nhưng setter đòi `File.Exists` nên không gán lại được tên trong PATH.
- Vị trí: `FFmpegArgs.Executes/FFmpegRender.cs:391-396`, `FFmpegArgs.Executes/FFmpegRenderConfig.cs` (setter `ArgumentsMaxLength`, `FFmpegBinaryPath`).
- Vì sao: API khó dùng, lỗi khó hiểu.
- Ngày: 2026-11-30

### [Thấp] FFplayRender lặp lại cùng mẫu chạy tiến trình
- Vấn đề: `FFplayArgs/FFplayRender.cs` chép lại logic của `FFmpegRender` (handler stderr, `token.Register(Kill)`, chép stdin rồi chờ exit) nên mang cùng các lỗi ở trên.
- Vị trí: `FFplayArgs/FFplayRender.cs:127-174`.
- Vì sao: sửa ở `FFmpegRender` phải nhớ sửa cả đây; cân nhắc gom phần chạy tiến trình dùng chung.
- Ngày: 2026-11-30

### [Thấp] Thiếu test cho FFmpegRender
- Vấn đề: chưa có test cho luồng pipe stdin/stdout, huỷ bằng token, filter script và RenderProgress dưới culture khác en-US.
- Vị trí: `FFmpegArgs.Test/`.
- Vì sao: các lỗi [Cao] ở trên không được test chặn.
- Ngày: 2026-11-30

## Đợt rà sâu 2026-11-30 (theo nhánh dev2.4, commit 2b06b6e)

Vị trí dòng trong các mục dưới tính theo nhánh dev2.4.

### [Cao] Rational format/parse theo culture hiện tại
- Vấn đề: `ToStringSlash`/`ToStringColon` nội suy `double` (`$"{Numerator}/{Denominator}"`) và `_Parse` dùng `double.TryParse` không truyền culture. `Rational` không phải `IFormattable` nên `SetOption(object)` rơi vào `ToString()` cũng theo culture. Trên vi-VN/de-DE `Rational 29.97` ra `-r 29,97/1`; `Rational.Parse("29.97/1")` ra 2997.
- Vị trí: `FFmpegArgs.Cores/Utils/Rational.cs:113`, `FFmpegArgs.Cores/Utils/Rational.cs:119`, `FFmpegArgs.Cores/Utils/Rational.cs:88-89`; dùng ở `FFmpegArgs.Extensions/StreamSpecifiers/VideoAVStreamOptionsExtension.cs:30,41,52,76` (`-r`, `-fpsmax`, `-aspect`) và các filter (`FpsFilter`, `ZoompanFilter`, `SetDarFilter`...).
- Vì sao: ffmpeg nhận fps/aspect sai hoặc báo lỗi trên máy không phải en-US. Sửa: format bằng `ToString("R", CultureInfo.InvariantCulture)` (hoặc cho `Rational` implement `IFormattable`), parse bằng `NumberStyles.Float, CultureInfo.InvariantCulture`; thêm test dưới culture vi-VN.
- Ngày ghi: 2026-11-30

### [Cao] Input()/Timestamp() tự bọc dấu ngoặc kép vào giá trị tham số
- Vấn đề: `Input()` trả `"\"{input}\""` khi đường dẫn có dấu cách; `Timestamp()` luôn bọc `"..."`. Trên .NET 5+ tham số đi qua `ProcessStartInfo.ArgumentList` nên dấu `"` thành một phần giá trị: ffmpeg mở file tên `"C:\My Video.mp4"` (không tồn tại) và parse `-timestamp "2026-..."` lỗi. Trên netstandard, bộ ghép ở `FFmpegRender.cs:65` lại bọc thêm một lần nữa (chuỗi có dấu cách) thành `""..."" ` hỏng.
- Vị trí: `FFmpegArgs.Extensions/InputOutputOptionsExtension.cs:41`, `FFmpegArgs.Extensions/InputOutputOptionsExtension.cs:132`.
- Vì sao: input đường dẫn có dấu cách và `-timestamp` luôn hỏng. Sửa: truyền giá trị thô, để tầng chạy tiến trình lo quoting (kèm mục backlog escape netstandard).
- Ngày ghi: 2026-11-30

### [Cao] Filter nhiều input động (N->A, N->V) chỉ nhận được 1 input

- Vấn đề: với kiểu `N->...`, `InputCount` = 0 nên extension sinh ra `this AudioMap input` / `this ImageMap input` (một input), trong khi ctor `params AudioMap[] inputs` lại là `internal`. Người dùng không có cách nào truyền 2+ input cho amix, hstack_qsv, hstack_vaapi, ... (78 file có `params`).
- Vị trí: `Autogens/Filter/FiltersGen.cs:276-284` (nhánh `InputCount == 0` dùng chung cho `|->` và `N->`); mẫu sinh ra `FFmpegArgs.Filters.Generated/Gen/AmixFilterGen.g.cs:62`, `FFmpegArgs.Filters.Generated/Gen/Hstack_qsvFilterGen.g.cs:32`.
- Vì sao: các filter trộn/ghép (amix, *stack, ...) dùng qua bản Generated là vô dụng. Sửa: khi `inputType` không phải interface thì sinh `this TMap input0, params TMap[] others` (hoặc `this IEnumerable<TMap>`).
- Ngày ghi: 2026-11-30

### [Vừa] FiltergraphEscapingLv1 nhân backslash lên 8 cho mọi option filter
- Vấn đề: Lv1 thay `\` bằng 8 backslash, Lv2 không đụng backslash trơn. Sau 2 tầng unescape của ffmpeg (filtergraph rồi option) còn lại 2 backslash thật. Theo tài liệu "Notes on filtergraph escaping", 2 tầng chỉ cần 4; 8 chỉ đúng cho `drawtext text` (có tầng expansion thứ 3). Với giá trị khác (đường dẫn `movie`/`subtitles`/`fontfile`, chuỗi UNC `\server\share`, regex...) giá trị nhận được bị nhân đôi backslash.
- Vị trí: `FFmpegArgs.Cores/Extensions/FilterExtensions.cs:15`, áp chung ở `FFmpegArgs.Cores/Filters/BaseFilter.cs:83` (dòng `GetFilterOptions`).
- Vì sao: giá trị filter chứa `\` bị sai (UNC path hỏng, text có `\` hiển thị đôi ở filter không phải drawtext). Sửa: Lv1 dùng `\` (2), Lv2 thoát mọi `\` thành `\`; tầng expansion của drawtext tự thêm ở DrawTextFilter. Cần test so khớp chuỗi escape với ví dụ trong tài liệu ffmpeg.
- Ngày ghi: 2026-11-30

### [Vừa] ConcatDemuxer: tham số safe bị đảo nghĩa
- Vấn đề: `if (safe) result.SetOption("-safe", "0");` mặc định `safe = true` lại TẮT chế độ safe của demuxer concat (`-safe 0` cho phép mọi đường dẫn), còn `safe=false` thì giữ mặc định safe=1 của ffmpeg.
- Vị trí: `FFmpegArgs.Inputs/VideoFilesConcatInput.cs:26`.
- Vì sao: ngược với tên tham số; người gọi đặt `safe:false` để dùng đường dẫn tuyệt đối lại bị ffmpeg từ chối "Unsafe file name". Sửa: `SetOption("-safe", safe ? "1" : "0")` hoặc đổi tên tham số.
- Ngày ghi: 2026-11-30

### [Vừa] FFplayArg sinh -filter_complex mà ffplay không hỗ trợ
- Vấn đề: `GetFullCommandline`/`GetFullCommandlineWithFilterScript` của FFplay xuất `-filter_complex` / `-filter_complex_script`; ffplay chỉ có `-vf`/`-af` (và chỉ một input) nên báo "Unrecognized option". `AddVideoInput` cũng cho thêm nhiều input dù ffplay chỉ nhận một.
- Vị trí: `FFplayArgs/FFplayArg.cs:120-127`, `FFplayArgs/FFplayArg.cs:152`.
- Vì sao: mọi FFplayArg có filter đều không chạy được. Sửa: sinh `-vf`/`-af` (hoặc input `-f lavfi`), chặn >1 input.
- Ngày ghi: 2026-11-30

### [Vừa] ToFFmpegDate phụ thuộc culture (dấu ':' là time separator)
- Vấn đề: `dateTime.ToString("yyyy-MM-dd HH:mm:ss")` không truyền `CultureInfo.InvariantCulture`; trong custom format `:` được thay bằng `TimeSeparator` của culture và lịch có thể không phải Gregorian (th-TH ra năm Phật lịch 2569, ar-SA lịch Hijri).
- Vị trí: `FFmpegArgs.Extensions/UtilsExtension.cs:96`.
- Vì sao: `-timestamp` sai trên máy culture lịch khác. Sửa: thêm `CultureInfo.InvariantCulture`.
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

### [Vừa] ExpressionValue format số theo culture hiện tại

- Vấn đề: các constructor `ExpressionValue(float/double/decimal)` gọi `value.ToString()` không truyền culture, nên trên máy de-DE/vi-VN `0.5` ra thành `0,5`. Dấu phẩy là ký tự phân tách option của FFmpeg, nên filter graph sinh ra sai.
- Vị trí: `FFmpegArgs.Filters/Expressions/ExpressionValue.cs:52-63`
- Vì sao: mọi filter nhận `ExpressionValue` từ số thực (overlay x/y, eval, select…) đều bị ảnh hưởng. Sửa: `value.ToString(CultureInfo.InvariantCulture)` (số nguyên cũng nên dùng như vậy cho nhất quán).
- Ngày ghi: 2026-11-30

### [Vừa] Danh sách số thực ghép bằng string.Join theo culture hiện tại (aecho, chorus, adelay)

- Vấn đề: `string.Join("|", double[]/float)` và `TotalMilliseconds.ToString()` dùng culture hiện tại, nên ra `0,5|0,3`.
- Vị trí: `FFmpegArgs.Filters.AudioFilters/Filters/AechoFilter.cs:50`, `FFmpegArgs.Filters.AudioFilters/Filters/AechoFilter.cs:68`, `FFmpegArgs.Filters.AudioFilters/Filters/ChorusFilter.cs:47-50`, `FFmpegArgs.Filters.AudioFilters/Filters/AdelayFilter.cs:25`
- Vì sao: dấu `,` làm vỡ cú pháp filtergraph hoặc FFmpeg đọc sai giá trị. Sửa: chuyển từng phần tử bằng `ToString(CultureInfo.InvariantCulture)` trước khi Join.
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

### [Thấp] Map đầu ra filter có thể gán cho nhiều output / sau khi đã dùng làm input filter
- Vấn đề: ctor `OutputAVStream` ghi đè `baseMap.OutputAVStream = this` không kiểm `IsMapped`. Map filter đã nối vào output A (hoặc đã là input của filter khác) vẫn gán được cho output B; cả hai output sinh `-map [label]` nên ffmpeg báo label đã dùng, còn `IsMapped` chỉ phản ánh output cuối. `BaseFilter` có kiểm "one to one" nhưng chiều ngược lại thì không.
- Vị trí: `FFmpegArgs.Cores/Streams/Outputs/OutputAVStream.cs:22`.
- Vì sao: lỗi chỉ lộ khi chạy ffmpeg. Sửa: ném `InvalidOperationException` khi `!baseMap.IsInput && baseMap.IsMapped`.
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

### [Thấp] Hevc_nvenc Profile range/summary 0..2 lệch với header 0..4

- Vấn đề: code và summary ghi 0..2, header ffmpeg ghi 0..4. Enum hiện chỉ có 3 giá trị nên chưa gây lỗi, nhưng nếu thêm profile mới (vd mv) vào enum thì bị chặn nhầm.
- Vị trí: `FFmpegArgs.Codec/Encoders/Images/Hevc_nvenc_CodecEncoder.cs:147`
- Vì sao: giữ range khớp header; đổi max thành 4, hoặc kiểm bằng `Enum.IsDefined`.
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

- Vấn đề: `GetDoc` dùng do/while nên `ReadLine()` có thể trả `null` vào danh sách (FormatsGen/CodecGen nhận null); không redirect/không đọc stderr, không `WaitForExit`, không kiểm exit code; `Skip(8)` header cố định; regex `[0-9A-z<>-]` (A-z gồm cả `[\]^_\``); `Min/Max` null (option số không có "from..to") làm `IdentifierName(null)` ném lỗi; file `.g.cs` cũ không bị xoá (đoạn xoá bị comment) nên filter đã bỏ khỏi ffmpeg vẫn còn; type lạ (`<dictionary>`, `<binary>`, `<uint>`, `<uint64>`) rơi về `string` chỉ với `Console.WriteLine`.
- Vị trí: `Autogens/Program.cs:420-434`, `Autogens/Program.cs:409`, `Autogens/Filter/FilterData.cs:512-536`, `Autogens/Filter/FiltersGen.cs:39-42`, `Autogens/Filter/FilterFunctionGen.cs:342-345`.
- Vì sao: tái sinh với bản ffmpeg khác có thể ra code thiếu/sai mà không báo lỗi. Sửa: đọc tới `null`, xoá `Gen/*.g.cs` trước khi sinh, ném lỗi khi thiếu range.
- Ngày ghi: 2026-11-30

### [Thấp] Thiếu test cho FFmpegArgs.Filters.Generated

- Vấn đề: Test và Test.Render có reference tới project Generated nhưng không test nào dùng class `*FilterGen`; các mẫu rủi ro (multi-input, flags, duration, range hằng) không được kiểm.
- Vị trí: `FFmpegArgs.Test/FFmpegArgs.Test.csproj:35`, `FFmpegArgs.Test.Render/FFmpegArgs.Test.Render.csproj:35`.
- Vì sao: lỗi generator lọt ra package mà không ai biết. Nên thêm vài test snapshot chuỗi filter cho amix, drawtext flags, trim duration.
- Ngày ghi: 2026-11-30
