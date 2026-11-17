# CONCEPT TEST 06 — Hướng A+B: chốt canon rồi sinh 2 quái P0

Ngày 2026-11-16 21:26–21:28 · model `skm/gpt-image-2.6-flare` (148đ/ảnh)

## A. Canon đã chốt
`docs/art/CANON.md` — style block, palette hex, tỷ lệ, canon pauldron/tay cầm giáo, ngôn ngữ thiết kế 2 phe,
quy trình sinh ảnh. Điểm quan trọng: **pauldron vai TRÁI, giáo tay PHẢI** (theo 3/4 pose), Thủy Tinh gương lại.

## B. Kết quả sinh quái

| Quái | Thời gian | Kích thước | Đánh giá |
|---|---:|---|---|
| `Thủy Binh` (lính Thủy Tinh) | 33,1s | PNG 1199×1312, 1,6 MB | ✅ **đạt** |
| `Giao Long` | 24,0s (19s render) | PNG 1024×1024, 1,6 MB | ⚠️ đẹp nhưng **sai thiết kế** |

Ảnh: `20261116-212716-thuy-binh.png`, `20261116-212735-giao-long.png`
Kiểm 128/64px: `enemies-128-64.png` (cùng Thủy Xà flare cũ).

### Thủy Binh — dùng được
Đúng canon: giáp san hô/vỏ xanh thẫm, mũ đầu cá với 2 mắt kính, khe sáng cyan, choàng rêu rách, tay chân có màng,
đinh ba gai, nước nhỏ giọt. Silhouette nặng, khác hẳn chiến binh phe núi. Ở 128px vẫn đọc được.

### Giao Long — lỗi do prompt của tôi
Prompt viết `large 5-heads tall` (ý là "cao 5 đầu người") → model đọc thành **"5 cái đầu"** và vẽ hydra 5 đầu.
Ảnh ra đẹp, đúng style, nhưng không phải thiết kế đã định.

Bài học: trong prompt tiếng Anh phải viết `five times human height` / `about 3 m tall`, **không** dùng "N-heads tall".

## Chi phí
568đ (trước) + 148 + 148 = **864đ**.

## Quyết định đề xuất
1. **Giữ Thủy Binh** làm quái thường P0.
2. **Giữ luôn ảnh hydra** — đặt tên `Thủy Xà Vương` làm **boss** phe Thủy Tinh (5 đầu rất hợp làm boss), không cần sinh lại.
3. Nếu vẫn cần Giao Long 1 đầu: sinh lại 148đ với prompt đã sửa.
4. Thủy Xà (flare, test 03) giữ làm quái thường thứ hai.

→ Bộ quái P0 hiện có: Thủy Xà (thường) · Thủy Binh (thường) · Thủy Xà Vương (boss) — đủ để dựng encounter đầu tiên.
