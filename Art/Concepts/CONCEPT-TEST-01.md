# CONCEPT TEST 01 — Vilao API (end-to-end)

Ngày: 2026-11-16 20:38 · Người chạy: captain (DSH) · Mục đích: xác minh pipeline sinh ảnh qua Vilao trước khi dùng cho production.

## Cấu hình

| Mục | Giá trị |
|---|---|
| API base | `https://api.vilao.ai/v1` (OpenAI-compatible) |
| Model | `qsh/gemini-3.1-flash-lite-image` (seller Tuyết Nghi) |
| Giá | 20đ/ảnh · success 97,2% · latency đo được 12–18s |
| Edit | có (`supports_edit: true`), 9 size, max_n 4 |
| Key | đọc từ `C:\Users\thang\.dsh\secrets\vilao-api-key.txt` (không commit) |
| Tầng gọi | MCP server nội bộ `Tools/images/vilao_mcp_server.py` (stdio) → đã đăng ký vào DSH |

Key hiện **chỉ subscribe 1 model** (`GET /v1/models` trả đúng 1 entry). Muốn dùng model khác phải subscribe thêm trên Console.

## Kết quả

| # | Asset | Prompt intent | Size | Thời gian | File |
|---|---|---|---|---:|---|
| 1 | Sơn Tinh — full body | jade/teal armor, dragon spear, Hades-style cel shade | 1024×1024 | 17,5s | `Art/Concepts/raw/20261116-203822-son-tinh.jpg` |
| 2 | Thủy Tinh — full body | navy scaled armor, water cape, lightning trident | 1024×1024 | 12,6s | `Art/Concepts/raw/20261116-203835-thuy-tinh.jpg` |

Chi phí test: **40đ**. Định dạng trả về là **JPEG** dù không yêu cầu (server đã tự nhận diện magic bytes khi lưu file).

## Đánh giá

Đạt:
- Đúng nhận diện nhân vật, palette tách bạch (teal/núi vs navy/nước), silhouette đọc được ở 128px.
- Chi tiết vũ khí tốt (giáo rồng, đinh ba sét), không chữ/watermark, nền trung tính → dễ tách nền.
- Thời gian 12–18s/ảnh, ổn định, không lỗi 402/403.

Chưa đạt so với chuẩn dự án:
- **Chưa khớp style**: ảnh ra semi-realistic cel-shade, trong khi 01–06 trong `Son_Thuy_Final` là **comic line-art** phẳng. Cần khoá style mạnh hơn (line weight, flat fill, ít gradient) hoặc dùng `vilao_edit_image` với ảnh turnaround 03/04 làm reference.
- Tay/chân còn hơi mềm, chưa phải pose sprite chuẩn 8 hướng.

## Việc tiếp theo

1. Subscribe thêm `vux2/gemini-nano-banana-2.1` (55đ, edit) để test giữ nhất quán nhân vật bằng ảnh tham chiếu.
2. Chạy style test: edit từ `03_Goc_Nghiem_Thu.webp` (Sơn Tinh turnaround) → so sánh line-art.
3. Khi style đã chốt → đổ vào `ASSET-BACKLOG.csv` và sinh theo lô.
