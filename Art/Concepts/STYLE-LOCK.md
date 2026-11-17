# STYLE LOCK — Sơn Thủy (chốt từ test 2026-11-16)

Khối prompt **bắt buộc dán đầu mọi prompt sinh ảnh concept/sprite**. Đã kiểm chứng trên `vux2/gemini-nano-banana-2.1`.

## Style block (copy nguyên)

```
Flat 2D game sprite illustration, comic ink line art: bold clean dark outlines, flat cel color fills,
single soft shadow tone, no gradients, no texture noise, no blur. Pure white background.
Full body, front view, centered, feet visible, empty margin around silhouette.
Game-ready readable silhouette at 128px. No text, no border, no aura, no watermark.
```

## Negative prompt

```
text, watermark, signature, logo, border, frame, background scenery, gradient, airbrush,
photorealistic, 3d render, blurry, noise, extra limbs, deformed hands, six fingers, cropped feet,
multiple characters, turnaround sheet
```

## Quy tắc kỹ thuật

| Mục | Chốt |
|---|---|
| Model | `vux2/gemini-nano-banana-2.1` — 55đ, edit 61s, text2img 32s |
| Model rẻ để nháp | `qsh/gemini-3.1-flash-lite-image` — 20đ, 13–18s (style kém phẳng hơn) |
| Size | `1024x1024` cho nhân vật/prop; `1024x1536` cho nhân vật cao; `1536x1024` cho bối cảnh ngang |
| Nền | trắng tuyệt đối → tách nền bằng rembg ở bước sau, không xin model làm alpha |
| Kiểm định | luôn resize 128px, nếu silhouette không đọc được thì bỏ, không cứu bằng post-process |
| Số biến thể | 3–4/asset rồi lọc, không refine từng ảnh |

## Template theo loại asset

**Nhân vật (có reference):** dùng `vilao_edit_image` + ảnh turnaround, prompt = style block + `Use the attached character turnaround as the exact character reference. Redraw the FRONT-FACING pose as a game sprite. <mô tả ngắn>` + "no aura, no dragon".

**Nhân vật (không reference):** style block + `CHARACTER: <tên>, <5–8 chi tiết nhận diện>, <vũ khí>, <pose>.`

**Quái:** style block + `ENEMY: <tên>, <hình khối chính>, <1 điểm nhấn>, <silhouette dễ đọc, đầu to/thân gọn cho 2.5D>.`

**Prop/icon:** style block + `GAME ICON, 64px readable, <vật thể>, centered, bold outline, flat fill.`

**Bối cảnh room 2.5D:** bỏ "full body/front view"; thêm `top-down 3/4 view, isometric-friendly floor plan, clear walkable floor area, no characters, no text`.
