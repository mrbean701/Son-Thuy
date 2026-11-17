# CONCEPT TEST 02 — style lock + sprite readability (nano-banana 2.1)

Ngày: 2026-11-16 20:46–20:47 · Model: `vux2/gemini-nano-banana-2.1` (55đ/ảnh, `supports_edit: true`)

## Mục tiêu

1. Kiểm tra đường **edit từ ảnh tham chiếu** — có giữ đúng nhân vật + ra style phẳng không.
2. Kiểm tra **text2img style-locked** — có tự ra cùng style không (để sinh quái/prop hàng loạt không cần ref).
3. Kiểm tra **đọc được ở 128px** — tiêu chí sprite thật.

## Kết quả

| # | Cách làm | Input | Thời gian | File |
|---|---|---|---:|---|
| A | `vilao_edit_image` | `Art/Concepts/ref/ref-sontinh-turnaround.png` (từ `03_Goc_Nghiem_Thu.webp`) | 61,4s | `Art/Concepts/raw/20261116-204611-sontinh-sprite-edit.jpg` |
| B | `vilao_generate_image` | prompt style-locked | 32,5s | `Art/Concepts/raw/20261116-204657-sontinh-sprite-text.jpg` |
| — | So sánh 128px | resize LANCZOS | — | `Art/Concepts/raw/sprite-128-compare.png` |

Chi phí: **110đ**. Tổng từ đầu pipeline: 150đ.

## Nhận xét

**A (edit từ ref)** — đúng nhân vật gốc: tóc búi, 1 pauldron đồng bên vai trái, bracer vàng, sash teal, váy vảy đồng, quần nâu, chân đất, giáo đồng. Ra flat line-art, nền trắng sạch, không aura (đã loại được rồng teal của ảnh gốc). Nhược: chi tiết nhiều nên ở 128px hơi rối.

**B (text2img)** — cùng style, cùng bộ chi tiết nhận diện dù chỉ mô tả bằng chữ. Silhouette ở 128px **rõ hơn A** (sash teal to hơn, giáo chéo tạo khối tam giác rõ). Nhược: pose và tỷ lệ chi tiết hơi khác ref (giáo cầm ngang bụng thay vì vắt vai).

**Kết luận dùng được**:
- Style lock bằng prompt hoạt động → sinh quái/prop hàng loạt không cần ref.
- Nhân vật chính nên đi đường **edit từ turnaround** để giữ canon, rồi đơn giản hoá chi tiết khi làm sprite (bỏ vảy nhỏ, gộp mảng).
- Ảnh trả về là **JPEG**, không phải PNG — server đã tự nhận đuôi.

## Đề xuất bước sau

1. Chốt `STYLE-LOCK.md` (đã tạo) làm prompt chuẩn.
2. Sinh bộ 8 hướng cho Sơn Tinh: dùng edit từ ref + prompt "front / back / side / three-quarter" — 4–8 ảnh (220–440đ), rồi cắt silhouette 128px.
3. Song song sinh 5 quái P0 bằng text2img (275đ) để kiểm tra độ đồng nhất giữa các asset khác nhau.
4. Chỉ sau khi bộ 8 hướng đọc tốt ở 128px mới bắt đầu vẽ tay/refine — không refine trước khi chốt silhouette.
