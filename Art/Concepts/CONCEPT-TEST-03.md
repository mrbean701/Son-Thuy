# CONCEPT TEST 03 — đối chứng grok vs gpt-image-2.6-flare (quái Thủy Xà)

Ngày: 2026-11-16 21:00–21:01 · Cùng 1 prompt style-locked, cùng negative prompt, n=1.
Prompt đầy đủ nằm trong sidecar `.json` cạnh ảnh.

| Model | Giá | Kết quả | Thời gian | Định dạng | File |
|---|---:|---|---:|---|---|
| `skm/gpt-image-2.6-flare` | 148đ | ✅ PASS | 27,9s | PNG 1254×1254 | `Art/Concepts/raw/20261116-210002-thuy-xa-flare.png` |
| `dw/xai/grok-imagine-image` | 29đ | ❌ 502 × 5 lần | ~8–9s/lần | — | — |

Chi phí test: **148đ** (5 lần gọi grok thất bại không bị tính phí — chỉ ảnh thành công mới tính).

## Grok — lỗi phía provider, không phải phía mình

```
HTTP 502 {"error":{"code":"SERVICE_UNAVAILABLE",
 "message":"The upstream provider is overloaded or had an internal error.
 This is usually transient; please retry."}}
```

- Đã thử 5 lần: `size=1:1&quality=1k`, `size=auto`, và **không truyền size** → 502 cả 5.
- Model **có** trong `GET /v1/models` ⇒ key đã subscribe đúng, không phải 403.
- Kết luận: seller `dw` (DsWork) đang không phục vụ model này. Retry sau (giờ/ngày khác), không sửa gì phía client.

## Flare — đạt, và đạt ở tiêu chí khó nhất

- **Đường nét sắc**: viền đen đều, không bị "nhoè" như gemini khi vẽ vảy/claws.
- **128px đọc tốt**: mào đầu hình quạt, 2 tay có vuốt, thân cuộn — nhận ra ngay (`thuy-xa-flare-128-preview.png`).
- **PNG thật** (không phải JPEG như nhóm gemini) → import Unity sạch, không lo mất alpha khi cắt nền.
- Nhược: 148đ, 28s — chỉ dùng cho asset cần nét, không dùng nháp hàng loạt.
- **Lưu ý kỹ thuật**: model này **không khai báo `sizes`** → phải **bỏ hẳn field `size`** khi gọi, gửi size vào dễ bị 400. Server đã sửa: chỉ gửi `size` khi có truyền.

## Chốt phân vai model

| Việc | Model |
|---|---|
| Nhân vật canon (có turnaround ref) | `vux2/gemini-nano-banana-2.1` (55đ, edit) |
| Quái / prop / icon cần nét | `skm/gpt-image-2.6-flare` (148đ) |
| Nháp số lượng lớn, rẻ | `qsh/gemini-3.1-flash-lite-image` (20đ) |
| Nháp nhanh (đang hỏng) | `dw/xai/grok-imagine-image` (29đ) — chờ provider hồi |

## Đề xuất thay grok cho bước nháp

| Lựa chọn | Giá | Success | Latency | Ghi chú |
|---|---:|---:|---:|---|
| `rk/pln/flux` | 50đ | 98,5% | 11s | không edit; nhanh nhất trong list |
| `dw/xai/grok-imagine-image-2.0` | 89đ | 68,5% | 22s | cùng seller đang lỗi → rủi ro |
| Giữ lite 20đ | 20đ | 97,2% | 16s | đã có sẵn, chậm hơn 5s nhưng edit được |
