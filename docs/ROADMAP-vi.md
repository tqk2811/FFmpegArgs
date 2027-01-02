# FFmpegArgs — Roadmap phát triển

> Chỉ ghi việc **chưa làm**; làm xong thì xoá mục trong cùng commit. Việc đã làm xem [CODEBASE_SUMMARY-vi.md](CODEBASE_SUMMARY-vi.md) và [CHANGELOG.md](../CHANGELOG.md).
> Lỗi và API còn thiếu (option, demuxer/muxer, encoder/decoder, map data/attachment…) nằm ở [Backlog-vi.md](Backlog-vi.md).
> Đây là *đề xuất*, thứ tự ưu tiên có thể điều chỉnh theo nhu cầu thực tế.

---

## Hạ tầng & tài liệu

- [ ] **CI**: matrix đa target; job tùy chọn chạy `FFmpegArgs.Test.Render` (cần ffmpeg). Hiện [ci.yml](../.github/workflows/ci.yml) chỉ chạy `FFmpegArgs.Test` trên `ubuntu-latest` (.NET 8).
- [ ] **Trang tài liệu API** bằng DocFX.

---

## Tính năng nâng cao (3.x)

- [ ] **Chuỗi tăng tốc phần cứng**: `hwdownload`/`hwmap`, format trung gian GPU cho [OpenCLVideoFilters](../src/FFmpegArgs.Filters.OpenCLVideoFilters/) / [VAAPIVideoFilters](../src/FFmpegArgs.Filters.VAAPIVideoFilters/).
- [ ] **Autogen bằng Roslyn Source Generator**: chuyển [Autogens](../src/Autogens/) (console app sinh file `.g.cs`) sang incremental source generator để filter generated luôn đồng bộ khi build (giảm rủi ro lệch nguồn).
- [ ] **AOT / trimming friendly**: kiểm tra tương thích NativeAOT/trimming (tránh reflection runtime), gắn annotation phù hợp.
- [ ] **API streaming nâng cao**: helper cho realtime/streaming output (RTMP/SRT/HLS), và pipe đồng thời nhiều stream.

---

## Đã quyết định không làm

- **ffprobe wrapper**: dùng [FFMpegCore](https://github.com/rosenbjerg/FFMpegCore) (`FFProbe.Analyse`).
- **Tự sinh `streamselect`/`astreamselect`**: viết tay, vì `-filters` in `N->N` không phân biệt video/audio và `-h full` dùng chung header `(a)streamselect AVOptions:`.

---

## Nguyên tắc khi mở rộng

1. **Giữ tính nhất quán API**: filter mới theo đúng mẫu `BaseXToYFilter` + extension `this Map` + `AddMapOut()` (xem [ScaleFilter.cs](../src/FFmpegArgs.Filters.VideoFilters/Filters/ScaleFilter.cs)).
2. **Ưu tiên auto-generate** cho filter đơn giản; chỉ viết tay khi cần expression/validate/nhiều overload.
3. **Mỗi tính năng kèm test build-args** (không cần ffmpeg) để chạy được trên CI.
4. **Tôn trọng multi-target** netstandard2.0 (tránh API chỉ có ở net mới mà không guard `#if`).
5. **Cập nhật [CODEBASE_SUMMARY-vi.md](CODEBASE_SUMMARY-vi.md)** khi thêm project/đổi kiến trúc.
