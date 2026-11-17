# t42 — ControlNet openpose: KẾT LUẬN THỰC NGHIỆM (2026-11-17)

## TL;DR
**ControlNet openpose CHẠY ĐƯỢC trên máy này.** Nguyên nhân 3 lần "chết" cũ không phải thiếu
preprocessor hay thiếu VRAM: **sd.cpp bị SIGSEGV trong nhánh UNET trên Vulkan khi có control net**
(exit code 139, chưa từng được ghi lại nên log chỉ "cụt" ở dòng cuối).
Cách sửa: chuyển **riêng diffusion (unet) sang CPU**, giữ control net + VAE + text encoder trên Vulkan:

```
--backend diffusion=cpu
```

## Sai lệch nhận thức cần ghi lại
3 log cũ `_gfx_probe/cn_test.log`, `cn_vram6.log`, `cn_cpu_cn.log` **KHÔNG phải ComfyUI** — chúng là
**stable-diffusion.cpp** (`sd-cli.exe`, commit 290148d, log tag `diffusion_engine.cpp`, `image.cpp`).
ComfyUI (http://127.0.0.1:8188) là đường khác và **không được dùng lần nào trong task này** (0/3 lần bật):
venv ComfyUI là `torch 2.15.0+cpu` chạy `--cpu` ⇒ chậm hơn nhiều lần so với sd.cpp Vulkan, trong khi
sd.cpp đã có sẵn checkpoint + control net và chỉ cần 1 cờ là chạy.

## Bảng giả thuyết đã thử (theo đúng thứ tự brief)
| # | Giả thuyết | Cách thử | Kết quả |
|---|---|---|---|
| 0 | Nền: 20 steps, 512², control strength 0.9, control net Vulkan | `sd-cli ... ` (không cờ thêm) | **EXIT=139 SIGSEGV** ngay sau khi nạp 686 tensor unet, bước denoise đầu tiên |
| 0b | Thiếu preprocessor (custom_nodes rỗng) | đưa thẳng ảnh skeleton dựng sẵn vào `--control-image` | **Loại** — log ghi `preprocess control[0]: 1024x1024 ... resize 512x512` OK, không cần preprocessor |
| 1 | Control net chạy Vulkan gây crash | `--backend controlnet=cpu` | **EXIT=139** — vẫn segfault ⇒ không phải phía control net |
| 2 | Flash-attention Vulkan hỏng nhánh controlnet | `--flash-attn off` | **EXIT=139** — vẫn segfault |
| 3 | Nhánh unet Vulkan + control net bị lỗi build | `--backend diffusion=cpu` | **EXIT=0, ra ảnh** ✅ ⇒ đây là fix |
| — | (đối chứng) sd.cpp còn sống không | text2img 512² 20 steps KHÔNG control net, Vulkan | **EXIT=0** — 8.0 s/it, ảnh ra bình thường ⇒ binary + GPU ổn |

## Cấu hình đã dùng cho 8 ảnh
```
sd-cli.exe -m models/checkpoints/v1-5-pruned-emaonly-fp16.safetensors \
  --control-net models/controlnet/control_v11p_sd15_openpose_fp16.safetensors \
  --control-image ctrl_yaw<YYY>.png --control-strength 0.9 --backend diffusion=cpu \
  -p "<prompt Sơn Tinh>" -n "<negative>" \
  -W 512 -H 512 --steps 12 --seed 12345 --cfg-scale 7 -o cn_yaw<YYY>_v1.png
```
- Control image = skeleton gốc `Art/Concepts/ref/8dir/v2_spear/skel_yaw*.png` **ghép nền ĐEN**
  (bản gốc có alpha trong suốt) — script `t42_flatten.py`.
- Thời gian: 196–233 s/ảnh (sampling 12 steps ≈ 15.1 s/it trên CPU), tổng 8 ảnh ≈ 26 phút.
- Prompt: `full body 2d cel shaded game character, vietnamese mountain god, male warrior, dark hair
  top knot bun, teal and deep blue robe, single gold armor pauldron on left shoulder, holding a long
  wooden spear in right hand, clean bold outline, flat colors, plain light background`
- Negative: `blurry, extra limbs, extra arms, spear in left hand, pauldron on right shoulder,
  symbiote, realistic photo, 3d render, text, watermark, multiple characters`

## Nhận xét 8 ảnh (nhìn bằng mắt, ảnh 512²)
| yaw | Hướng người (đúng?) | Giáo | Pauldron vai TRÁI |
|---|---|---|---|
| 000 | ✅ chính diện | ⚠️ nửa TRÁI nhưng là cây gậy mảnh, không cầm, không mũi | ❌ không có |
| 045 | ✅ 3/4 | ❌ nửa PHẢI (phải ở nửa TRÁI) | ❌ |
| 090 | ✅ profile phải | ✅ nửa PHẢI, cầm dọc | ❌ |
| 135 | ❌ mặt quay về người xem (phải quay lưng) | ✅ nửa PHẢI | ❌ |
| 180 | ❌ chính diện có mặt+ râu (phải là LƯNG) | ❌ hai cây gậy rời hai bên | ❌ |
| 225 | ❌ (phải là lưng chếch trái) | ❌ nửa TRÁI | ❌ |
| 270 | ✅ profile trái | ❌ nửa PHẢI (phải ở nửa TRÁI) | ❌ |
| 315 | ⚠️ 3/4 hơi lệch phải | ✅ nửa TRÁI (đúng phía) nhưng là gậy/chuỳ vàng to, không phải giáo | ❌ |

**Tổng: 4/8 đúng hướng người** (000 ✅, 045 ✅, 090 ✅, 270 ✅ — 135/180/225 sai rõ, 315 lệch),
**3/8 đúng phía giáo** (000 ⚠️ để rời không cầm, 090 ✅ cầm dọc, 315 ✅ nhưng là gậy vàng),
**0/8 có pauldron**.
Nguyên nhân: checkpoint `v1-5-pruned-emaonly` là **SD1.5 base**, không phải model cel/anime — nó thiên về
"cổ trang Trung Hoa" (mũ miện, râu trắng, hoa, quầng sáng) và **bỏ qua** yêu cầu cel-shading, pauldron,
hướng lưng. Skeleton vẫn điều khiển được TƯ THẾ (tay buông, chân tách, hướng thân) nhưng **không ép được
hướng MẶT** ở nửa sau (khi marker mũi mất, model tự vẽ mặt).

## Muốn nháp đúng canon hơn cần (đề xuất, chưa làm)
1. Checkpoint cel/anime SD1.5 (VD AnythingV5 / Counterfeit) hoặc LoRA Sơn Tinh — hiện chưa có trên máy.
2. Thêm control thứ 2 (depth/canny từ chính mesh) để khoá hướng lưng và pauldron.
3. Skeleton nửa sau: vẽ thêm marker vai/đầu rõ hơn hoặc dùng ảnh control có "back view" hint.
