# CONCEPT TEST 08 — Bước 3: prop & icon

Ngày: 2026-11-16 · Model: `skm/gpt-image-2.6-flare` 148đ/ảnh · Tổng bước 3: **296đ**

## 1. Prop — Spear of the Teal Dragon

`raw/20261116-220714-prop-spear-teal-dragon.png` · 27,8s · PNG 1024×1536 · 928 KB

- Đúng prompt: lưỡi hình lá khắc vân vảy rồng, ngọc teal ở cổ giáo, ruy băng teal, chuôi quấn da chéo, vòng đồng ở đuôi.
- Line-art đồng nhất với nhân vật; nền trắng sạch, không bóng đổ → cắt được ngay.
- Vấn đề nhỏ: lưỡi giáo hơi ngắn so với thân (tỉ lệ ~1:6 thay vì 1:5); ruy băng che mất một phần thân giáo — chấp nhận được ở mức concept.
- **Kết luận: ĐẠT** — dùng làm chuẩn cho vũ khí Sơn Tinh (khi làm sprite thật thì vẽ lại theo tỉ lệ đã chỉnh).

## 2. Icon — 3 blessing icons

`raw/20261116-220805-icons-blessings-3.png` · 25,5s · PNG 2078×757 · 1,7 MB
Kiểm tra 64px/32px: `raw/icons-64-32-check.png`

| Icon | Nội dung | 64px | 32px |
|---|---|---|---|
| 1 | Mountain's Endurance — núi jade trong khiên đá | đọc tốt | **mờ** (mất khối, chỉ còn mảng xanh) |
| 2 | River's Wrath — sóng teal quấn đinh ba | đọc tốt | tạm (sóng + đinh ba còn nhận ra) |
| 3 | Ancestral Flame — lửa hổ phách trong bồn đồng | đọc tốt | tốt (khối lửa tương phản mạnh) |

- Khung đồng + viền men teal đồng nhất cả 3 → nhận ra "cùng bộ" ngay.
- Lỗi: icon 3 bị cắt sát mép phải (mất 1 phần khung); có bóng đổ mềm dưới khung (prompt yêu cầu phẳng) — dễ xử lý khi tách file.
- Bài học 32px: icon 1 cần **giảm chi tiết, tăng tương phản** (1 khối núi sáng trên nền tối, bỏ các mảng facet).
- **Kết luận: ĐẠT về hướng** — giữ ngôn ngữ khung; khi production thì render riêng từng icon, nền trong suốt.

## Chi phí

| Hạng mục | Tiền |
|---|---|
| Prop giáo | 148đ |
| Icon sheet | 148đ |
| **Bước 3** | **296đ** |
| Luỹ kế toàn bộ test | **1.418đ** |
