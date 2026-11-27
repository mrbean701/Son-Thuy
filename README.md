# SƠN THỦY

Game hành động **roguelite 2.5D** kiểu Hades, bối cảnh thần thoại **Sơn Tinh – Thủy Tinh**.
Engine **Unity 6 (URP 2D) + C#**.

> **Trạng thái: Phase 0 / Discovery — chưa có sản phẩm.**
> `SonThuy/Assets/Scenes/Arena_03.unity` và các cảnh còn lại là **harness kỹ thuật**
> (capsule, hộp màu) để kiểm chứng combat, không phải game. Đừng suy ra thiết kế từ chúng.

## Đọc trước khi làm bất cứ gì

Thứ tự này có lý do: mỗi file sau sửa lại hiểu biết sai của file trước.

| # | File | Nội dung |
|---|---|---|
| 1 | [`AGENTS.md`](AGENTS.md) | Quy ước làm việc cho agent (skill bắt buộc, quy ước asset) |
| 2 | [`docs/NEXT-SESSION-BRIEF.md`](docs/NEXT-SESSION-BRIEF.md) | Bàn giao phiên Discovery 2026-11-17 — **đọc trước khi tin bất kỳ con số nào về repo** |
| 3 | [`docs/HANDOFF.md`](docs/HANDOFF.md) | Trạng thái dự án + việc tiếp theo |
| 4 | [`docs/DECISIONS.md`](docs/DECISIONS.md) | **Nguồn sự thật về quyết định** — D-001…D-019, đã chốt thì không mở lại |
| 5 | [`docs/GDD-v0.1.md`](docs/GDD-v0.1.md) | Thiết kế gameplay (chưa được duyệt — R-10) |
| 6 | [`docs/PROJECT-BRIEF.md`](docs/PROJECT-BRIEF.md) | Hiện trạng, risk register R-01…R-13, backlog |
| 7 | [`docs/art/REFERENCE-MANIFEST.md`](docs/art/REFERENCE-MANIFEST.md) + [`docs/art/CANON.md`](docs/art/CANON.md) | Ảnh nào là canon, ảnh nào chỉ moodboard; quy chuẩn nhân vật |
| 8 | [`docs/MASTER-v1.1.md`](docs/MASTER-v1.1.md) | Master document v1.1 (chiến lược/roadmap/ngân sách) — **đọc khối ERRATA ở đầu file trước** |

Nội dung game gốc: [`Son_Thuy_Final/Son_Thuy_Tong_Hop.md`](Son_Thuy_Final/Son_Thuy_Tong_Hop.md)
(30 dòng; **đã mất §5–§6** — xem ERRATA E-3/E-4).

## Mở project

1. Cài **Unity 6000.6.9f1** (đúng version trong `SonThuy/ProjectSettings/ProjectVersion.txt` — đổi version giữa dự án sẽ phá scene).
2. Mở thư mục `SonThuy/` bằng Unity Hub.
3. MCP for Unity **đã vendor** trong `SonThuy/Packages/com.coplaydev.unity-mcp` ⇒ clone về máy khác vẫn resolve được, không cần đường dẫn tuyệt đối nào. Mở Editor là bridge lên `127.0.0.1:6400`.

## Test

Chạy headless (không mở Editor):

```bash
# EditMode
"D:/App/Unity/6000.6.9f1/Editor/Unity.exe" -projectPath "SonThuy" -batchmode -quit \
  -runTests -testPlatform EditMode -testResults logs/test-editmode.xml -logFile logs/test-editmode.log

# PlayMode
"D:/App/Unity/6000.6.9f1/Editor/Unity.exe" -projectPath "SonThuy" -batchmode -quit \
  -runTests -testPlatform PlayMode -testResults logs/test-playmode.xml -logFile logs/test-playmode.log
```

Kết quả ở `logs/test-*.xml` (đã gitignore). Chưa có script build trong repo — build qua **File > Build Settings** của Unity.

## Nhánh

| Nhánh | Vai trò |
|---|---|
| `main` | **Nhánh mặc định.** Toàn bộ repo: docs + Unity project + art |
| `unity` | Nhánh làm việc Unity; tại 2026-11-27 giống hệt `main` |

Tài liệu lớn (`.webp/.png/.jpg/.fbx/.blend/.wav`…) đi qua **Git LFS** — cài `git lfs install` trước khi clone nếu muốn lấy asset thật.

## Cảnh báo về asset

- Ảnh trong `Art/` và `Son_Thuy_Final/` là **concept / reference**, không phải sprite production.
- Tên file trong `Son_Thuy_Final/` là **tên kiến trúc cũ** (mặt tiền, sảnh đón tiếp…) — nội dung bên trong là nhân vật. Đừng đoán theo tên, mở ảnh ra xem.
- `09_Ban_Ve_Mat_Bang.webp` còn **watermark "Meta AI"** ⇒ không dùng cho bản thương mại.
- Bật LFS cho `Assets/**` trước khi thêm art mới.

## Giấy phép

Xem [`LICENSE`](LICENSE) — **proprietary, all rights reserved** (placeholder, chưa chọn giấy phép mở).
