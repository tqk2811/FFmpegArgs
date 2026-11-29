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
