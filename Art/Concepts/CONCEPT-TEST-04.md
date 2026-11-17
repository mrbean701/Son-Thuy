# CONCEPT TEST 04 — flux làm model nháp thay grok?

Ngày: 2026-11-16 21:10 · `rk/pln/flux` (50đ, 98,5%, 11s, `edit: false`, chỉ size `auto`)

Cùng prompt Thủy Xà, cùng negative prompt, n=1 — so trực tiếp với ảnh flare ở TEST 03.

| Model | Giá | Thời gian | Định dạng | Kết quả |
|---|---:|---:|---|---|
| `rk/pln/flux` | 50đ | **10,8s** | JPEG 1024×1024 (77 KB) | ❌ loại |
| `skm/gpt-image-2.6-flare` | 148đ | 27,9s | PNG 1254×1254 (1,5 MB) | ✅ giữ |

Ảnh: `Art/Concepts/raw/20261116-211012-thuy-xa-flux.jpg` · so 128px: `thuy-xa-flare-vs-flux-128.png`.

## Vì sao loại

1. **Sai thiết kế**: prompt tả "cobra-like hooded head with fin frills" → flux vẽ đầu rồng có sừng, không có mào quạt. Body ngồi cuộn chứ không phải thân dài uốn.
2. **Sai palette**: gần như đen tuyền, mất tương phản teal/navy — trong game nền tối sẽ chìm hoàn toàn.
3. **Sai style**: vector phẳng, viền mảnh, không phải comic ink line-art dày như flare/nano.
4. **Có artifact**: mảng đen rời bên trái ảnh, vệt rác quanh tay.
5. **Nén mạnh**: JPEG 77 KB (flare 1,5 MB PNG) → mất chi tiết khi phóng to.
6. Ở 128px: đọc được "có một con rắn" nhưng không nhận ra thiết kế, tối om.

## Kết luận

Flux nhanh thật (10,8s) nhưng **không dùng được cho asset**. Chỉ có thể dùng để phác cực thô (mood, bố cục) nếu cần, không đáng 50đ.

**Nháp rẻ vẫn là `qsh/gemini-3.1-flash-lite-image` (20đ, 16s, edit được)** — chậm hơn 5s nhưng đúng style và rẻ hơn 2,5×.

## Bộ model chốt

| Vai trò | Model | Giá | Tình trạng |
|---|---|---:|---|
| Canon nhân vật (có ref) | `vux2/gemini-nano-banana-2.1` | 55đ | ✅ tốt |
| Quái / prop / icon cần nét | `skm/gpt-image-2.6-flare` | 148đ | ✅ tốt |
| Nháp rẻ, biến thể nhanh | `qsh/gemini-3.1-flash-lite-image` | 20đ | ✅ ổn |
| Nháp 11s | `dw/xai/grok-imagine-image` | 29đ | ⏳ provider 502, thử lại sau |
| ~~`rk/pln/flux`~~ | — | 50đ | ❌ loại |

Tổng chi phí test tới giờ: **348đ**.
