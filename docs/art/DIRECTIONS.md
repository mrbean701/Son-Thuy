# DIRECTIONS — Phương án tạo sprite 8 hướng + chi phí

**Lập:** 2026-11-17 · **Người lập:** art-pipeline (team `son-thuy-dev`) · **Trạng thái:** đề xuất, chờ captain chốt.
**Phạm vi:** so sánh 3 phương án tạo sprite **8 hướng** (D-004) + checklist reference còn thiếu.
Tài liệu này **không** sinh ảnh, **không** chốt thay captain, **không** thay `docs/DECISIONS.md`.

Ràng buộc đang có hiệu lực: D-001 (camera 3/4 top-down) · D-002 (2D cho gameplay, 3D cho hero shot) ·
D-003 (pauldron vai TRÁI, giáo tay PHẢI) · D-004 (**8 hướng**, cấm lật ngang làm cơ chế tiết kiệm) ·
D-005 (**flat cel, 1 lớp shadow**, viền đậm) · `docs/art/CANON.md` §1 style block, §2 tỷ lệ, §5 palette.

---

## 0. TL;DR — đọc 10 dòng này là đủ

1. **Không có phương án nào một mình ra được sprite production.** Mỗi phương án giỏi đúng **một** trục:
   kiểm soát **pose** · kiểm soát **canon/identity** · kiểm soát **style**. Bảng §5 chấm 3 trục riêng.
2. **ControlNet openpose (A) CHẠY ĐƯỢC trên máy này — bằng đúng một cờ `--backend diffusion=cpu`** (unet sang CPU,
   control net + VAE + text encoder vẫn ở Vulkan; **196–233 s/ảnh** 512²). Nhưng user đã **DỪNG đường AI** sau khi xem
   8 ảnh nháp — **D-016**. 3 lần “chết” trước đây là `sd-cli.exe` **SIGSEGV `EXIT=139`**: chi tiết + đính chính log ở **§0.5.1**.
3. **Mesh 3D không có rig.** `Art/3D/blend/sontinh_ai3d.blend` kiểm tra headless: `SonTinh_Body` 7.646 vert /
   9.430 poly / dims 0,903×0,692×2,20 m / có `UVMap` / **0 vertex group** / **không có armature**.
   ⇒ Bản rẻ nhất của B là **không rig**: chỉ xoay mesh 8 góc (B1), đủ để làm **ref + skeleton**, không đủ để ra style cuối.
4. **Sheet vẽ tay sai góc máy cho D-001 — nhưng ref đúng tilt thì ĐÃ CÓ (cập nhật 2026-11-17).**
   `Art/Concepts/ref/ref-sontinh-turnaround.png` (1.920×1.280) là turnaround **eye-level**: 6 pose = front · back ·
   **2 profile** (trái + phải) · 2 combat front-ish ⇒ sheet này cho **0/8 hướng** đúng tilt 3/4 top-down.
   Bù lại, ref **hình học** đúng tilt đã render đủ 8 hướng bằng B1 — xem **§0.5**.
5. **Nghẽn thật của dự án là canon + người vẽ, không phải GPU.** Lật ngang bị D-004 cấm (pauldron lệch vai ⇒ lật là sai canon),
   nên 48 bộ hướng của 6 diễn viên v0.1 là khối lượng thật, không rút gọn được.
6. **Khuyến nghị cốt lõi:** lấy **B1 (8 góc mesh 3D + skeleton)** làm *xương sống khoá pose*, **C (vẽ đè)** làm *bước ra style*,
   **A** chỉ để *tăng tốc nháp* sau khi qua được cổng kiểm chứng §6. Biến thể **A2** (skeleton → model API có edit)
   rẻ hơn A về công và giữ style tốt hơn, nhưng chưa kiểm chứng — thử 3–4 ảnh ≈ 220đ là biết.
7. Chi phí API của cả 3 phương án đều **nhỏ** so với công người: A = 0đ (máy nhà), B = 0đ (Blender), C = 0đ.
   Chỉ A2 tốn credit: 55đ/ảnh (`vux2/gemini-nano-banana-2.1`).
8. **Khối lượng:** 6 diễn viên × 8 hướng = **48 bộ hướng** (D-004) × **17 frame/hướng** (**D-007**, 2026-11-17) = **816 frame** cho v0.1 — chưa tính combat/attack (mỗi đòn +3–5 frame/hướng)
   trong repo (xem §8 việc cần chốt).
9. Ước **48 hướng**: B1+A+C ≈ **18–24 h người** (nếu A chạy được); B1+C ≈ **30–60 h** — B1 **không** tiết kiệm giờ, nó mua *đúng góc máy + nhất quán 8 hướng*; C thuần ≈ **36–72 h**.
   Số này là *ước*, chỉ số 16,5–19 s/ảnh (SD1.5) và 33–65 s/ảnh (nano) là *đo*.
10. **Việc phải làm trước khi vẽ bất cứ sprite nào:** §7 checklist — **6 mục nhóm A là chặn** (nhóm A còn **3** mục ☐; cả checklist **16** mục, đếm 2026-11-17), quan trọng nhất là sheet 8 hướng đúng tilt 3/4 và camera spec.

---

## 0.5. Trạng thái thực tế — cập nhật 2026-11-17

Bảng này thay cho các câu "chưa có" ở §0; phần còn lại của tài liệu **giữ nguyên** làm phân tích phương án.

| Hạng mục | Trạng thái 2026-11-17 | Bằng chứng |
|---|---|---|
| Cổng **G1b** (duyệt tilt) | ✅ **CHỐT: pitch 30°** | user chốt 2026-11-17 — `docs/DECISIONS.md` **D-006** |
| Camera **chụp ref** (không phải camera game) | orthographic · pitch **30°** (góc nâng khi chụp ref) · `ortho_scale` **2,930766** · khung **1024²** · yaw 8 mốc 0–315° bước 45° | thông số render của 2 bộ ref dưới |
| **Hai mặt phẳng** | Camera **trong game**: orthographic **pitch 0**, mặt phẳng **XY**, ortho size **7** · **30°** chỉ là góc chụp bộ ref từ mesh 3D | `docs/DECISIONS.md` **D-008**; `SonThuy/Assets/Scripts/CameraRig/CameraRig3Quarter.cs:22` |
| Khung ra **px + PPU** | ✅ **CHỐT: H = 340 px · PPU 154,5** cho nhân vật 2,20 m — render ở 1080p hiển thị 170 px, 4K đúng 340 px | `docs/DECISIONS.md` **D-007** |
| Ngân sách **frame/hướng** v0.1 | ✅ **CHỐT: 17 frame/hướng** = idle 4 · đi 8 · trúng đòn 1 · chết 4 ⇒ **136 frame/diễn viên** ⇒ **816 frame**/6 diễn viên | `docs/DECISIONS.md` **D-007** |
| Đường đi **thực tế** đã dùng | **B1** (xoay mesh 8 góc, không rig) + **skeleton COCO-18 cùng camera** — **không** dùng A | `Art/Concepts/ref/8dir/` · `Art/Concepts/ref/8dir/v2_spear/` |
| **A** (ControlNet openpose) | ✅ **CHẠY ĐƯỢC** bằng một cờ `--backend diffusion=cpu` (196–233 s/ảnh 512²) — nhưng **DỪNG** theo **D-016**: không nằm trên đường sản xuất sprite v0.1 | **§0.5.1** dưới bảng; `Art/Concepts/ref/8dir/cn/` (8 ảnh nháp + `_contact.png`) |
| Bộ ref 8 hướng **bộ t7** (không giáo) | **19 PNG** = 8 `shaded_yaw*` + 8 `skel_yaw*` + 3 ảnh so tilt (25/30/35°) | `Art/Concepts/ref/8dir/` |
| Bộ ref 8 hướng **v2** (có giáo) | **19 file** gốc = 8 `shaded_yaw*` + 8 `skel_yaw*` + `_contact`/`_grip`/`_overlay`; thêm `aligned/` **16 file** đã canh khung | `Art/Concepts/ref/8dir/v2_spear/` |
| Bước **C** (vẽ tay ra sprite production) | ⏸ **HOÃN** — user "để duyệt sau", **chưa có người đảm nhận** | D-006 khối "Hoãn"; §8 **Q1** |
| Sprite production | ❌ **CHƯA bắt đầu** — 2 bộ trên là **ref hình học**, không phải sprite | `Art/Concepts/approved/` vẫn **không tồn tại** |

> Đọc kèm: mọi câu trong §1–§9 nói "8 hướng chưa có ref" **chỉ còn đúng với sheet vẽ tay**; ref hình học 8 hướng đã có.
> Phần còn thiếu để ra gameplay art là **NÉT VẼ**, không còn là **hướng**.

### 0.5.1 ControlNet openpose — **chạy được**, và vì sao vẫn **DỪNG** (2026-11-17)

**Chạy được bằng một cờ.** `--backend diffusion=cpu` đẩy **riêng unet** sang CPU; control net + VAE + text encoder vẫn trên Vulkan.
Kết quả: **8 ảnh 512²** (12 steps, Euler A, cfg 7, seed 12345, control strength 0.9), **196–233 s/ảnh**, ra `Art/Concepts/ref/8dir/cn/` (`cn_yaw000…315_v1.png` + `_contact.png`).

**3 lần “chết” trước đây không phải treo: `sd-cli.exe` SIGSEGV, `EXIT=139`**, ngay bước denoise **đầu tiên** sau khi nạp **686 tensor unet**.
Log cũ cụt đúng chỗ đó và **chưa từng ghi exit code** ⇒ trước đây bị đọc thành “treo”, nên không kết luận được nguyên nhân.

**Đã loại bằng thí nghiệm đối chứng:**
- *Thiếu preprocessor openpose* — đưa skeleton dựng sẵn vào vẫn chạy: log `preprocess control[0]: 1024x1024 … resize 512x512`.
- *Thiếu VRAM* — params **2.724 MB** / budget **6.855 MB**.
- *VAE fp16*; *control net trên Vulkan* (`--backend controlnet=cpu` vẫn `EXIT=139`); *flash-attn* (`--flash-attn off` vẫn `EXIT=139`).
- **Đối chứng dương:** text2img **không** controlnet trên Vulkan chạy **8,0 s/it** ⇒ binary + GPU bình thường.

**Đính chính nguồn log:** 3 log cũ `cn_test.log` / `cn_vram6.log` / `cn_cpu_cn.log` là của **stable-diffusion.cpp** (`diffusion_engine.cpp` / `image.cpp`), **không phải ComfyUI** — ComfyUI chưa từng được bật cho việc này.

**Chất lượng thật của 8 ảnh nháp:** hướng người đúng **4/8** (`000`, `045`, `090`, `270`) · phía giáo đúng **3/8** · **pauldron 0/8**.
Checkpoint `v1-5-pruned-emaonly` là **SD1.5 base** nên kéo phong cách sang *cổ trang Trung Hoa* (mũ miện, râu trắng, hoa đào, quầng sáng) và **bỏ cel-shading** (trái D-005);
skeleton khoá được **tư thế** nhưng **không ép được hướng mặt** ở nửa sau — mất marker mũi thì model tự vẽ mặt vào.

**Kết luận đường đi — D-016 (2026-11-17, quyết định của user):** ControlNet **KHÔNG** nằm trên đường sản xuất sprite v0.1.
Đường đi giữ nguyên **B1** (render mesh 8 góc + skeleton, đã có) → **C** (vẽ tay đè blockout — bước quyết định, đang chờ người duyệt).
Muốn dùng AI về sau cần **checkpoint cel/anime hoặc LoRA Sơn Tinh** + **control thứ 2 (depth/canny)** để khoá hướng lưng.
8 ảnh trên **giữ làm bằng chứng kỹ thuật**, **không** dùng làm ref canon.

> Hệ quả cho phần còn lại của tài liệu: mọi câu ở §1–§9 nói A “chưa chạy” / “chưa kiểm chứng” đã được thay bằng mục này; phần phân tích phương án giữ nguyên làm lịch sử.

---

## 1. Đo đạc hiện trạng (chỉ số thật, không suy đoán)

### 1.1 Máy — năng lực sinh ảnh local

Nguồn: `C:\Users\thang\Documents\ComfyUI\_gfx_probe\EVIDENCE.txt` + các `*.log` cùng thư mục (đo 2026-11-02).

| Mục | Giá trị đo |
|---|---|
| GPU | Radeon RX 580 Series — `fp16: 0`, `fp4: 0`, `matrix cores: none` (không có tensor core ⇒ mọi phép tính chạy fp32 shader) |
| CPU / RAM | AMD Ryzen 5 3600X 6-Core · 17.076 MB RAM (**free 2.517 MB** lúc đo) |
| VRAM khả dụng | 7.367 MiB free / budget 6.855 MiB (`pose_front_idle.log`) |
| ComfyUI | 0.6.0, base dir `C:\Users\thang\Documents\ComfyUI`, lần chạy gần nhất **`--cpu`** (`torch 2.15.0+cpu`) |
| sd.cpp (Vulkan) | có sẵn ở `_gfx_probe\sdcpp`, tự chọn `--backend "diffusion=Vulkan0,te=Vulkan0,vae=Vulkan0"` |
| Checkpoint | chỉ 1: `v1-5-pruned-emaonly-fp16.safetensors` (2,13 GB) — **base SD1.5, không phải model cel/anime** |
| ControlNet | `control_v11p_sd15_openpose_fp16.safetensors` (722,6 MB) — **có file**, đúng như D-004 ghi |
| `custom_nodes` | **rỗng** ⇒ không có `comfyui_controlnet_aux` ⇒ **không có preprocessor openpose** |

**Hệ quả kỹ thuật quan trọng:** không có preprocessor nghĩa là **không thể rút skeleton từ ảnh**.
Nhưng chính vì vậy A **không thể đứng một mình**: skeleton phải do ta tự dựng (từ B1 hoặc vẽ tay).
Đổi lại, tự dựng skeleton (render 3D) cho **độ chính xác cao hơn** preprocessor ảnh — preprocessor đoán từ pixel.

### 1.2 Thời gian chạy thật của SD1.5 (512×512, RX 580 Vulkan)

| Việc | Thời gian | Log |
|---|---:|---|
| text2img 20 steps | **16,59 s** / **16,48 s** | `base_12345.log`, `base_777.log` |
| text2img 20 steps (biến thể prompt) | 19,02 – 19,06 s | `bgv1.log`, `bgv2.log`, `bgv3.log` |
| img2img 512², `t_enc` 11 steps | 15,98 – 19,98 s | `pose_back_idle.log`, `pose_carry.log`, `pose_front_idle.log`, `pose_side_left.log`, `pose_side_right.log`, `pose_sit_back.log` |
| LCM 4 steps @384² | **7,06 s** | `lcm_s4_384.log` |
| LCM 4 steps @512² | **9,95 s** | `lcm_s4_512.log` |
| LCM 8 steps @512² | 15,50 s | `lcm_s8_512.log` |
| **ControlNet openpose** | **196–233 s** / ảnh (512², 12 steps, `--backend diffusion=cpu`; đo 2026-11-17) | 8 ảnh ở `Art/Concepts/ref/8dir/cn/` — xem **§0.5.1** |

Bằng chứng cũ (trước 2026-11-17, đọc từ log cụt): cả 3 log dừng ngay sau
`[I] loading tensors completed … unet`, **không có** dòng `generating 1 latent images completed` /
`generate_image completed`; và `output/` chỉ có `base_*`, `bgv*`, `gfx_*`, `lcm_*`, `t20.png` — **không có `cn_*.png`**.
Log cũng cho thấy ControlNet nạp đủ **689,48 MB** (VRAM ở `cn_test`/`cn_vram6`, RAM ở `cn_cpu_cn`) ⇒ không phải lỗi thiếu model.
**ĐÍNH CHÍNH 2026-11-17:** nguyên nhân đã xác định — `sd-cli.exe` **SIGSEGV `EXIT=139`** ở bước denoise đầu (log cụt, chưa ghi exit code); 3 log này là của **stable-diffusion.cpp**, không phải ComfyUI. Chạy lại bằng `--backend diffusion=cpu` ra **8 ảnh** — xem **§0.5.1**.

### 1.3 Thời gian & giá của model API (Vilao)

| Model | Giá | Latency đo | Nguồn |
|---|---|---:|---|
| `qsh/gemini-3.1-flash-lite-image` | **20đ/ảnh** | 12 – 18 s (17,5 s · 12,6 s) | `Art/Concepts/CONCEPT-TEST-01.md:11`, `:25` |
| `vux2/gemini-nano-banana-2.1` (có edit) | **55đ/ảnh** | 62,8 s · 65,6 s · 33,5 s · 49,7 s | `Art/Concepts/CONCEPT-TEST-05.md:11-14` |
| `skm/gpt-image-2.6-flare` | **148đ/ảnh** | — | `Art/Concepts/CONCEPT-TEST-06.md:3` |

Không phải "đ" = VND — đây là **credit nội bộ Vilao**; luỹ kế tới 2026-11-16 là 1.122đ (`CONCEPT-TEST-07.md:45`).
Đơn giá này **không** so được với tiền công người, nên mọi so sánh chi phí dưới đây tách 2 cột: **credit API** và **giờ người**.

### 1.4 Trạng thái asset liên quan

| Asset | Trạng thái đo được | Ý nghĩa cho 8 hướng |
|---|---|---|
| `Art/3D/blend/sontinh_ai3d.blend` | scene `SontinhAI3D`; mesh `SonTinh_Body` 7.646 vert / 9.430 poly; dims **0,903 × 0,692 × 2,20 m**; `UVMap` có; **0 vertex group**; **không có armature**; engine EEVEE; 1 camera `Cam` + 1 camera thừa `Camera`; đèn `FillLight`/`KeyLight`/`Light`; **có 1 mesh rác `Cube` 2×2×2** | nguồn pose tốt, nhưng **phải rig từ đầu** nếu muốn pose động |
| `SonThuy/Assets/Generated/AI3D/SonTinh_Body_AI3D.glb` | 1.589.112 B, có `.meta` | dùng được trong Unity cho hero shot |
| `Art/Concepts/ref/ref-sontinh-turnaround.png` | 1.920×1.280 RGBA | ref canon, **eye-level**, 6 pose |
| `Art/Concepts/ref/poses/` | front 510×610 · back 510×605 · side-left 520×610 · side-right 560×610 · battle-a 560×555 · battle-b 610×555 · `_sheet` 990×700 | crop tra cứu; TEST-05 chứng minh **crop làm pose tệ hơn** |
| `04_Chi_Tiet_Lam_Dong.webp` | turnaround Thủy Tinh 6 pose (theo `REFERENCE-MANIFEST.md` §1) | cùng vấn đề eye-level, chưa kiểm lại bằng mắt |
| `Art/Concepts/approved/` | **không tồn tại** | chưa có 1 sprite nào được duyệt ⇒ không có "chuẩn đích" để so |
| `Art/Concepts/ref/8dir/` | 19 PNG: 8 `shaded_yaw000…315` (**không giáo**) · 8 `skel_yaw…` (COCO-18) · 3 ảnh so tilt 25/30/35°; 1024², ortho 2,930766 | **ref hình học đúng tilt 30°** cho 8 hướng (bộ t7) — chưa phải sprite |
| `Art/Concepts/ref/8dir/v2_spear/` | 19 file: 8 shaded **có giáo** · 8 skeleton · `_contact`/`_grip`/`_overlay`; `aligned/` 16 file đã canh khung | **ref hình học đúng tilt** bản có giáo — chưa phải sprite |

---

## 2. Phương án **A** — ControlNet openpose (SD1.5 local)

### Cơ chế
Skeleton COCO-18 (18 điểm khớp, đúng bảng màu quy ước OpenPose) làm ảnh điều kiện cho
`control_v11p_sd15_openpose`, sinh ảnh ở 512² trên `v1-5-pruned-emaonly`. Skeleton **phải tự dựng**
(vì `custom_nodes` rỗng, không có preprocessor) — nguồn rẻ nhất là render từ mesh 3D (mục 3.B1) hoặc vẽ tay 18 điểm.

### Mức kiểm soát
| Trục | Điểm | Lý do |
|---|---|---|
| Pose | **4/5** | skeleton là toạ độ khớp, không phải mô tả bằng chữ ⇒ khoá được dáng/khung xương, đúng thứ TEST-05 chứng minh prompt không làm được |
| Canon/identity | **2/5** | SD1.5 base không biết Sơn Tinh; không có LoRA/IP-Adapter (`custom_nodes` rỗng) ⇒ dễ đổi pauldron sang vai phải, đổi tay cầm giáo — đúng lỗi TEST-05 đã ghi |
| Style (D-005) | **2/5** | checkpoint duy nhất là SD1.5 base (semi-real), không phải model cel line-art ⇒ phải tải checkpoint/LoRA mới |

### Chi phí
| Khoản | Số lượng | Ghi chú |
|---|---|---|
| Credit API | **0đ** | chạy máy nhà |
| Setup (một lần) | **0,5 ngày** để có 1 ảnh ControlNet ra file; **+0,5–1 ngày** tải checkpoint cel (~2–4 GB) + tune prompt | chạy được 2026-11-17 bằng `--backend diffusion=cpu` (**§0.5.1**); thời gian setup thực tế **chưa đo** ⇒ đây là *ước* |
| Mỗi ảnh | **196–233 s** (đo 2026-11-17: `--backend diffusion=cpu`, 12 steps 512²) | unet trên CPU ⇒ chậm hơn hẳn ước 25–40 s/ảnh; đây là số **đo**, không phải ước |
| 8 hướng × 3 biến thể | 24 ảnh ≈ 10–16 phút GPU | nếu chạy được |
| 48 hướng (6 diễn viên) vòng nháp | 144 ảnh ≈ 1–1,6 h GPU + ~8 h người chọn/lọc | lọc là phần đắt, không phải GPU |

### Rủi ro
| # | Rủi ro | Mức | Cách xử |
|---|---|---|---|
| A-R1 | **Chưa có bằng chứng chạy xong**: 3/3 lần thử không hoàn tất, không có output | **cao** | Cổng G1 (§6): chạy đúng 1 ảnh 512² với skeleton tự dựng, phải ra file + log `generate_image completed`. Không qua ⇒ loại A khỏi đường găng |
| A-R2 | Thiếu 18 khớp chính xác ⇒ tay/chân sai giải phẫu | trung bình | Skeleton dựng từ 3D (B1) có toạ độ thật; kiểm bằng cách chồng skeleton lên ảnh ra |
| A-R3 | Không có checkpoint cel ⇒ style lệch D-005 (lặp lại lỗi TEST-01) | **cao** | Cổng G2: 1 ảnh ra phải qua `CANON.md` §1 (1 lớp shadow, không gradient). Không qua ⇒ đổi checkpoint hoặc bỏ A |
| A-R4 | RX 580 không có fp16/matrix core ⇒ chậm, VRAM 8 GB chật khi thêm ControlNet + ref | trung bình | `sd.cpp` đã tự auto-fit; giữ 512², LCM 4–6 steps nếu chấp nhận chất lượng |
| A-R5 | **A phụ thuộc B1** (cần skeleton) ⇒ không phải phương án độc lập | — | Ghi nhận: A là *lớp khoá pose*, không phải pipeline |
| A-R6 | 512² là trần thực tế ⇒ sprite nét ở 1024 phải upscale/vẽ lại | trung bình | Chấp nhận: sprite gameplay đọc ở 128 px (CANON §1), 512² đủ |

### Biến thể **A2** — skeleton 3D → model API có `edit` (đáng thử, rẻ)
Cùng đầu vào skeleton như A, nhưng đưa **kèm** ảnh ref turnaround vào `vilao_edit_image` của
`vux2/gemini-nano-banana-2.1` (55đ/ảnh, có `supports_edit`) thay vì SD1.5.
Lý do: model này **đã chứng minh giữ được** palette/trang phục khi edit từ sheet (TEST-05 lượt A: "✅ đúng góc, đúng trang phục"),
chỉ hỏng ở chỗ **không nghe lệnh pose bằng chữ**. Skeleton là ảnh, không phải chữ.
**Chưa kiểm chứng** rằng nó đọc skeleton như ControlNet — nên chỉ đáng **thử 4 ảnh = 220đ** (§6 cổng G3), không đưa vào kế hoạch trước khi thử.

---

## 3. Phương án **B** — Dựng pose từ mesh 3D (`SonTinh_Body_AI3D.glb`)

Chia 2 bản rất khác nhau về công; gộp chúng lại là nguồn gốc của việc ước sai chi phí.

### B1 — Xoay mesh, **không rig** (rẻ, làm được ngay)
Render `SonTinh_Body` ở **8 góc yaw** (0/45/90/135/180/225/270/315°) bằng Blender Workbench
(**không dùng EEVEE** — `docs/art/ART-PIPELINE.md` ghi EEVEE làm Blender crash 2 lần trên RX 580),
xuất 2 loại ảnh cùng frame: (a) **shaded** làm ref tỷ lệ/khối, (b) **skeleton COCO-18** (18 khớp đặt bằng
empties/sphere + màu chuẩn OpenPose) làm ảnh điều kiện cho A/A2.
Mesh đứng nguyên ở A-pose ⇒ **khoá được hướng nhìn, không khoá được dáng động** (đi/đánh).

### B2 — Rig + pose (đắt, chưa nên làm ở v0.1)
Mixamo auto-rig (upload GLB) hoặc Blender armature + weight paint, rồi pose từng hướng/dáng rồi render.
Blend hiện tại **không có armature, 0 vertex group** ⇒ toàn bộ công rig còn nguyên.

### Mức kiểm soát
| Trục | B1 | B2 | Lý do |
|---|---|---|---|
| Pose | **3/5** (chỉ yaw, A-pose) | **5/5** | B1 đúng góc máy và tỷ lệ; dáng động phải vẽ/ chỉnh sau |
| Canon/identity | **4/5** | **5/5** | pauldron trái + giáo tay phải **đúng do mesh**, không do model đoán; nhưng mặt mesh còn mờ (ART-PIPELINE: "mặt còn mờ, mắt chưa sắc") |
| Style (D-005) | **1/5** | **1/5** | render 3D là shaded PBR — **ngược** D-005; bắt buộc qua bước san phẳng (C hoặc img2img) |

### Chi phí & thời gian
| Khoản | B1 | B2 |
|---|---|---|
| Credit API | **0đ** | **0đ** |
| Setup | 0,5–1 ngày (script Blender: camera 8 yaw + đặt 18 khớp + đóng gói skeleton; dọn `Cube`/camera thừa trong blend) | 2–4 ngày (rig + weight paint + 8 pose) |
| Mỗi hướng | 1–2 phút render (ước, Workbench) | 20–40 phút pose + render |
| Cả 8 hướng / 1 diễn viên | ~0,5 ngày | **3–5 ngày** |
| 48 hướng | ~2–3 ngày (6 mesh; hiện chỉ có mesh Sơn Tinh + Thủy Binh ⇒ 4 diễn viên còn lại phải sinh mesh trước, ~$0,02–0,03/asset) | **không khả thi ở v0.1** |

### Rủi ro
| # | Rủi ro | Mức | Cách xử |
|---|---|---|---|
| B-R1 | Render 3D **không phải** flat cel ⇒ nếu dùng thẳng làm sprite là vi phạm D-005 | **cao** | Chỉ dùng làm ref/skeleton/base cho bước C. Không đưa render thô vào Unity |
| B-R2 | Mesh AI: 9.430 tri, tay có thể dính, mặt mờ ⇒ 8 góc vẫn lộ lỗi khi nhìn chéo | trung bình | 8 góc chỉ dùng để **khoá pose**; chi tiết lấy từ sheet canon khi vẽ đè |
| B-R3 | EEVEE crash trên RX 580 | trung bình | Workbench; hoặc render bằng Unity (đã có pipeline `Preview3D_URP`) |
| B-R4 | BlenderMCP chạy trên **main thread** ⇒ script dài làm nghẽn socket | trung bình | Chạy `blender -b file.blend --python script.py` (headless, ngoài bridge) — cách đã dùng để kiểm tra blend cho tài liệu này |
| B-R5 | Muốn pose động (đi/đánh) mà không rig ⇒ phải vẽ tay từng frame | **cao** | Chấp nhận: v0.1 chỉ cần 8 hướng idle; combat để sau khi có rig |
| B-R6 | 4 diễn viên chưa có mesh 3D | trung bình | Trellis ~15–20 s/asset, $0,02–0,03 ⇒ B1 áp dụng được cho tất cả, chỉ tốn ~1 buổi |

---

## 4. Phương án **C** — Vẽ tay đè blockout

### Cơ chế
Dùng blockout (B1 render, hoặc `SonTinh_Blockout.fbx` 20 mesh / 2.091 vert đã có) làm **giá tỷ lệ + hướng**,
người vẽ **đè lên** bằng nét flat cel theo `CANON.md` §1. Blockout chỉ để giữ khung, không hiện trong ảnh cuối.

### Mức kiểm soát
| Trục | Điểm | Lý do |
|---|---|---|
| Pose | **5/5** | người quyết, không phụ thuộc model |
| Canon/identity | **5/5** | người đọc CANON §3–§5 khi vẽ; sửa được từng chi tiết (pauldron, bàn tay cầm giáo, khoá thắt lưng) |
| Style (D-005) | **5/5** | flat cel 1 lớp shadow là **thao tác tay**, không phải thuyết phục model |
| **Năng lực thực thi** | **?/5** | **đây là rủi ro chính** — repo chưa có artist; 100% asset tới nay là AI sinh |

### Chi phí & thời gian
| Khoản | Số lượng | Ghi chú |
|---|---|---|
| Credit API | **0đ** | |
| 1 hướng sprite (1024 canvas, đọc tốt ở 128 px) | **45–90 phút** (ước, **phải đo ở sprite đầu tiên**) | gồm: dựng khung từ blockout 10' + line 20–30' + fill 10–15' + shadow 1 lớp 5–10' + kiểm 64/128 px 5' |
| 8 hướng / 1 diễn viên | **6–12 h** | |
| 48 hướng (6 diễn viên) | **36–72 h người** | ước cho **1 sprite/hướng**; chưa tính frame animation — **D-007 chốt 17 frame/hướng ⇒ 816 frame**, nên chi phí thật phải nhân lên, con số này chỉ là sàn |
| Nếu có blockout + skeleton sẵn (B1) | giảm ~15–20% | vì bỏ được bước dựng khung |

### Rủi ro
| # | Rủi ro | Mức | Cách xử |
|---|---|---|---|
| C-R1 | **Không có người vẽ** ⇒ phương án chết dù kỹ thuật hoàn hảo | **cao** | Cần captain chốt: ai vẽ (§8 Q1). Nếu là chính người dùng thì đây là **đường găng về thời gian**, không phải về tiền |
| C-R2 | Drift giữa 8 hướng (tay cầm giáo đổi bên, khoá khăn lệch) | trung bình | B1 làm ref tỷ lệ + checklist §7 đối chiếu từng hướng |
| C-R3 | 45–90 phút/hướng là **ước**, chưa đo ⇒ có thể lệch 2× | trung bình | Đo ở sprite đầu tiên rồi cập nhật tài liệu này |
| C-R4 | Vẽ tay không tái lập được (không seed) ⇒ sửa 1 chi tiết phải vẽ lại | thấp | Xuất layer riêng (line/fill/shadow) + `.kra`/`.psd` để sửa cục bộ |

---

## 5. Bảng so sánh

### 5.1 Ba trục kiểm soát (thang 1–5)

| | Pose | Canon/identity | Style D-005 | Tổng |
|---|---:|---:|---:|---:|
| **A** ControlNet openpose (SD1.5) | 4 | 2 | 2 | **8** |
| **A2** skeleton → nano edit (55đ) | 2–3 *(chưa kiểm chứng)* | 4 | 4 | **10–11** |
| **B1** mesh 8 góc, không rig | 3 | 4 | 1 | **8** |
| **B2** mesh có rig | 5 | 5 | 1 | **11** |
| **C** vẽ tay đè blockout | 5 | 5 | 5 | **15** |

### 5.2 Chi phí / thời gian / độ chín

| | Credit API | Công người (8 hướng) | Công người (48 hướng) | Đã kiểm chứng? |
|---|---:|---:|---:|---|
| **A** | 0đ | 0,5–1 ngày setup + 2 h | ~8–10 h (+ setup) | ✅ chạy được 2026-11-17 (`--backend diffusion=cpu`, 196–233 s/ảnh) nhưng **D-016 DỪNG** |
| **A2** | 55đ × 8 = **440đ**/diễn viên (×3 biến thể = 1.320đ) | 0,5 ngày setup + 2 h | ~20 h | ❌ chưa thử |
| **B1** | 0đ | **0,5–1 ngày setup + 0,5 ngày** | 2–3 ngày | ⚠️ phần Blender đo được, phần "ra sprite" thì không |
| **B2** | 0đ | **3–5 ngày** | không khả thi | ❌ |
| **C** | 0đ | **6–12 h** | **36–72 h** | ⚠️ kỹ thuật an toàn, thiếu người |

> Ghi chú: số của **A / A2 là công cho *vòng nháp*** (sinh + chọn/lọc ảnh), **chưa gồm bước ra style** —
> mọi phương án đều phải qua C (hoặc tương đương) để đạt D-005. Số của **C** là vẽ tay từ đầu.
> Vì vậy đừng đọc hàng A là "rẻ hơn" — nó chỉ rẻ hơn *trước khi* cộng bước C.

### 5.3 Ghép (khuyến nghị) — B1 + (A hoặc A2) + C

| Bước | Việc | Thời gian/1 diễn viên | Ra cái gì |
|---|---|---|---|
| 1 | B1: 8 góc + skeleton từ mesh | ~0,5 ngày (dùng chung mọi diễn viên) | 8 ref shaded + 8 skeleton |
| 2 | A hoặc A2: nháp có khoá pose + **chọn ảnh** | 24 ảnh: 10–16 phút máy (A) hoặc 1.320đ (A2) · **+1–1,5 h người lọc** | 24 nháp/bộ 8 hướng |
| 3 | C: vẽ đè lên nháp/blockout | 8 × **10–15 phút** (nhanh hơn C thuần vì đã có khung + pose đúng) | 8 sprite final |
| **Tổng** | | **≈ 3–4 h/diễn viên** ⇒ **18–24 h cho 48 hướng** | vòng lặp có thể tái lập |

Không có A (chỉ B1+C): 8 × **25–35 phút** cho bước C + ~2 h dựng khung/duyệt ⇒ **≈ 5–7 h/diễn viên** ⇒ **30–60 h**.

---

## 6. Khuyến nghị + lộ trình có cổng kiểm chứng

### 6.1 Khuyến nghị
> **B1 làm xương sống (bắt buộc) · A2 hoặc A làm lớp nháp (chỉ sau khi qua cổng) · C làm bước ra style (không thể bỏ).**

Lý do, 3 dòng:
- **B1 mua độ đúng, không mua tốc độ:** ~0,5–1 ngày một lần, sửa đúng lỗ hổng lớn nhất của ref hiện tại (thiếu 4 hướng chéo **và** sai tilt 3/4), đồng thời sinh luôn skeleton mà **A không thể tự có** (ComfyUI thiếu preprocessor). B1 còn là đầu vào của C nên **không bao giờ là công bỏ đi**.
- **A/A2 không nằm trên đường găng của v0.1.** D-004 cho phép khoá pose bằng ControlNet openpose, nhưng **D-016 (2026-11-17)** đã dừng đường AI: ControlNet tuy **chạy được** (`--backend diffusion=cpu`, **§0.5.1**) lại **không giữ canon** (pauldron **0/8**, giáo **3/8**) và bỏ cel-shading. Mesh thì có thật ⇒ chọn cái đã kiểm chứng.
- **C là bước duy nhất tạo ra đúng D-005.** A/B đều ra shaded; D-005 yêu cầu flat cel 1 lớp shadow ⇒ nếu không có C (người hoặc ít nhất một lượt edit có kiểm soát), sprite sẽ lệch chuẩn dù pose đúng.

**Sẽ đảo ngược khuyến nghị nếu:**
- **G1+G2 qua nhanh** (A ra ảnh đúng style trong < 1 ngày setup) ⇒ nâng A lên làm chính, C chỉ còn sửa 5–10 phút/hướng.
- **A2 đọc được skeleton** (G3) ⇒ bỏ A hoàn toàn, dùng A2 cho mọi diễn viên (440–1.320đ/diễn viên là rẻ so với 6–12 h người).
- **Có artist** (Q1 trả lời "có") ⇒ C làm chính, B1 chỉ còn vai trò reference, A/A2 thành tùy chọn.
- **Không có artist và A không chạy được** ⇒ bắt buộc dùng A2 hoặc nâng B2 (rig) — lúc đó phải chấp nhận 3–5 ngày rig/diễn viên. **Đây là tình huống xấu nhất cần tránh bằng cách chạy thử sớm.**

### 6.2 Lộ trình đề xuất (theo thứ tự, mỗi cổng phải pass mới đi tiếp)

| Cổng | Việc | Thời gian | Pass khi | Không pass thì |
|---|---|---|---:|---|
| **G0** | Dọn blend: xoá `Cube` 2×2×2, camera/đèn thừa | 15' | mở lại blend không có object rác | — |
| **G1** | B1: script 8 góc + skeleton COCO-18, render Workbench | 0,5–1 ngày | 8 ảnh đúng 8 hướng, skeleton khớp khung xương khi chồng lên ảnh shaded | Dời sang A2/C |
| **G1b** | Duyệt tilt: 8 ảnh phải khớp camera D-001 (nhìn từ trên xuống, thấy mặt trên vai/bàn chân) | 1 h | ✅ **CHỐT 2026-11-17 — pitch 30°** (D-006), ortho 2,930766, khung 1024² | (đã chốt) lệch pitch ⇒ render lại 16 ảnh |
| **G2** | A: 1 ảnh 512² với ControlNet openpose, skeleton từ G1 | ≤ 1 ngày | có file ra + log `generate_image completed` + đạt style D-005 | **Loại A** — ✅ đo 2026-11-17: 8 ảnh ra file nhưng pauldron **0/8** + mất cel-shading ⇒ trượt gate style/canon; **D-016** dừng đường AI, đi tiếp A2 hoặc C |
| **G3** | A2: 4 ảnh nano edit với skeleton trong ref | ≤ 220đ | pose đúng hướng ±10°, pauldron trái + giáo tay phải giữ đúng | Loại A2 |
| **G4** | Pilot: **Sơn Tinh × 8 hướng** trọn vòng (B1 → (A2/A) → C) | 2–4 ngày | 8 sprite đọc được ở 64/128 px; pauldron/giáo nhất quán 8/8; style đúng D-005; **đo được giờ/hướng** | Sửa pipeline trước khi nhân lên 6 diễn viên |
| **G5** | Nhân lên: 5 diễn viên còn lại (sinh mesh Trellis nếu thiếu) | 15–20 h | như G4 | — |

**G4 là cổng quyết định:** 1 diễn viên × 8 hướng xong trước thì mới biết chi phí thật cho 48 hướng.
Không nên bắt đầu 6 diễn viên song song trước G4.

---

## 7. Checklist reference còn thiếu cho 8 hướng

### 7.1 Bảng 8 hướng — cái gì đang có, cái gì thiếu

Quy ước hướng theo D-004 (N, NE, E, SE, S, SW, W, NW), đọc với camera 3/4 top-down:
**S = nhân vật hướng về phía camera**, **N = quay lưng**, **E/W = profile**, **NE/NW/SE/SW = chéo**.

| Hướng | Yaw (so với camera) | Ref hiện có | Ref đúng tilt 3/4? | Thiếu gì để vẽ được |
|---|---:|---|---|---|
| **S** (về phía camera) | 0° | `03_Goc_Nghiem_Thu.webp` pose front (+`poses/front.png` 510×610) | ❌ eye-level | ảnh 3/4 top-down; ref bàn chân (thấy mặt trên); ref vai/đầu nhìn xuống |
| **SE** | 45° phải | **KHÔNG** | — | toàn bộ: dáng + silhouette + hướng giáo |
| **E** | 90° (profile phải) | 1 trong 2 profile của `03` | ❌ eye-level | ảnh 3/4; profile ở tilt 3/4 **khác hẳn** eye-level (thấy đỉnh vai) |
| **NE** | 135° | **KHÔNG** | — | toàn bộ |
| **N** (quay lưng) | 180° | `03` pose back (+`poses/back.png`) | ❌ eye-level | ảnh 3/4 từ sau; ref tóc/búi + ruy băng khi nhìn xuống |
| **NW** | 225° | **KHÔNG** | — | toàn bộ |
| **W** | 270° (profile trái) | profile còn lại của `03` | ❌ eye-level | như E |
| **SW** | 315° | **KHÔNG** | — | toàn bộ |

> **Cập nhật 2026-11-17:** cột "Ref hiện có" ở bảng trên nói về **sheet vẽ tay / crop pose**. Ref **hình học** đúng tilt
> đã có cho **8/8 hướng** trong `Art/Concepts/ref/8dir/` và `Art/Concepts/ref/8dir/v2_spear/` (render mesh, pitch 30°) — xem §0.5.
> Cái còn thiếu để vẽ được sprite là **nét vẽ (bước C)**, không phải hướng.

**Đọc bảng này ra 3 việc:**
1. **4/8 hướng không có ref nào** (SE, NE, NW, SW) — đúng như D-004 đã cảnh báo.
2. **8/8 hướng sai tilt**: sheet là turnaround eye-level, D-001 cần 3/4 top-down. Cái này D-004 **chưa** nói, và nó quan trọng hơn cái #1 — vì vẽ đúng hướng nhưng sai góc máy thì vẫn phải vẽ lại.
3. Hai profile trong sheet **là cùng một thông tin** (đối xứng gương). D-004 cấm lật ngang làm cơ chế tiết kiệm hướng — và ở đây lật còn **sai canon** vì pauldron lệch vai. Vậy thực chất chỉ có **1 hướng profile** được document (hai ảnh là gương của nhau).

### 7.2 Checklist đầy đủ (☐ = chưa có)

**A. Bắt buộc trước khi vẽ sprite đầu tiên (chặn)**
- ✅ **Camera spec 8 hướng** — **CHỐT 2026-11-17 (D-006)**: yaw 8 mốc 0/45/…/315° · pitch **30°** xuống · `ortho_scale` **2,930766** · khung **1024²** · orthographic. Khung quy ra px đã chốt ở **D-007** (**H = 340 px**, PPU 154,5). Đây là **góc chụp ref** — camera **trong game** phẳng, **pitch 0** (**D-008**).
- ✅ **Sheet 8 hướng đúng tilt 3/4 cho Sơn Tinh** — **ĐÃ CÓ** (B1 render 8 góc, pitch 30°): `Art/Concepts/ref/8dir/`
  (8 shaded không giáo + 8 skeleton + 3 ảnh so tilt) và `Art/Concepts/ref/8dir/v2_spear/` (8 shaded **có giáo** + 8 skeleton
  + `aligned/` 16 file). Đây là **ref hình học**, **không phải** sprite production.
- ✅ **Tỷ lệ khung + PPU** — **CHỐT 2026-11-17 (D-007)**: **H = 340 px** cho 2,20 m ⇒ **PPU 154,5**; vẽ 340 px =
  gấp đôi độ phân giải hiển thị 1080p (170 px), 4K đúng 340 px. Pivot **đáy-giữa** (chân ở `y = 0`).
- ✅ **Ngân sách frame/hướng v0.1** — **CHỐT 2026-11-17 (D-007)**: **17 frame/hướng** = idle 4 · đi 8 · trúng đòn 1 ·
  chết 4 ⇒ 136 frame/diễn viên ⇒ **816 frame**/6 diễn viên; combat/attack để đợt sau (+3–5 frame/đòn/hướng).
- ☐ **Bảng quy ước phụ kiện theo hướng**: pauldron trái hiện/che ở từng hướng, giáo tay phải vắt chéo sang đâu, ruy băng teal buông về phía nào. Hiện CANON §3 chỉ có 1 dòng toàn cục.
- ☐ **Ảnh shade chuẩn (1 ảnh duy nhất)** để so "đúng 1 lớp shadow" — `Art/Concepts/approved/` **chưa tồn tại**.
- ☐ **Cặp prompt positive/negative đã duyệt** (dùng lại nguyên văn `CANON.md` §1, nhưng phải có bản *đã ra ảnh đúng* để đối chiếu).

**B. Cho 8 hướng của từng diễn viên (đủ 6 diễn viên = 48 bộ)**
- ◐ Sơn Tinh: có **8 hướng ref hình học** đúng tilt (B1, pitch 30°) nhưng **chưa có nét vẽ** — bước C đang hoãn ⇒ sprite production còn thiếu
- ☐ Thủy Tinh: sheet `04_Chi_Tiet_Lam_Dong.webp` 6 pose eye-level → cần 8 đúng tilt (chưa kiểm bằng mắt lần này)
- ☐ Thủy Binh / Thủy Xà / Giao Long: chỉ có **1 ảnh front** mỗi con + mesh 3D (Thủy Binh) ⇒ thiếu **8/8 hướng**
- ☐ Elite + boss: **chưa có asset nào**
- ☐ 4 diễn viên chưa có mesh 3D (chỉ Sơn Tinh + Thủy Binh có) ⇒ phải sinh Trellis trước khi áp B1

**C. Chi tiết hay hỏng khi đổi góc (kiểm riêng từng hướng)**
- ☐ Bàn tay cầm giáo ở hướng chéo (SE/NE/SW/NW) — TEST-05 đã ghi "đổi tay cầm giáo" khi đổi góc
- ☐ Pauldron ở hướng E/W (TEST-05: "mất pauldron ở góc side")
- ☐ Tóc búi + trâm + ruy băng ở hướng N/NE/NW (nhìn từ trên/sau)
- ☐ Bàn chân trần ở hướng S/SE/SW (thấy mặt trên bàn chân khi camera chúc xuống)
- ☐ Váy vảy + khoá thắt lưng teal ở hướng nhìn từ trên (mặt phẳng ngang dễ vẽ sai)
- ☐ Đuôi mắt/cằm — mặt mesh 3D còn mờ ⇒ hướng nào cũng phải vẽ mặt tay, không lấy từ 3D

**D. Loại trừ khỏi ref khi vẽ (nếu không sẽ vẽ vào sprite)**
- ☐ **Rồng teal bay quanh nhân vật** trong `03` — đây là **aura/VFX**, `CANON.md` §1 negative ghi rõ `no aura`. Phải crop/che trước khi đưa làm ref.
- ☐ 2 pose combat trong sheet là **dáng hành động**, không phải hướng nào trong 8 hướng — đừng dùng làm ref hướng.
- ☐ Nền trắng + khung/chữ (nếu lấy từ poster `01`/`02`) — không dùng poster làm ref pose (`REFERENCE-MANIFEST.md` §1 đã loại).

---

## 8. Việc cần chốt (chặn tiến độ)

| ID | Câu hỏi | Vì sao chặn | Đề xuất |
|---|---|---|---|
| **Q1** | **Ai vẽ bước C?** (người dùng / artist thuê / không ai — chỉ chấp nhận AI) | Quyết định C có nằm trên đường găng không; nếu "không ai" thì phải nâng B2 (rig) hoặc chấp nhận style lệch D-005 | Trả lời sớm nhất có thể; đây là biến số lớn hơn cả 3 phương án. **2026-11-17: user đáp "để duyệt sau" ⇒ HOÃN, chưa có người đảm nhận — sprite production CHƯA bắt đầu** (D-006) |
| **Q2** | Camera spec (pitch + ortho size + px height + PPU) | Không chốt thì ref 8 hướng không duyệt được (G1b) | ✅ **2026-11-17: CHỐT TOÀN BỘ** — pitch 30° **góc chụp ref** (camera game phẳng, **D-008**) + ortho 2,930766 + 1024² (**D-006**), **H = 340 px / PPU 154,5** (**D-007**) |
| **Q3** | Số frame/hướng cho animation (idle/walk/attack) | Nhân chi phí lên N lần; chưa có ở đâu trong repo | ✅ **2026-11-17: CHỐT (D-007)** — **17 frame/hướng** = idle 4 · đi 8 · trúng đòn 1 · chết 4; combat/attack để đợt sau (+3–5 frame/đòn/hướng) |
| **Q4** | Có đầu tư checkpoint cel cho SD1.5 (tải ~2–4 GB) hay không | Là điều kiện để A khả thi về style (A-R3) | ✅ **2026-11-17: KHÔNG cần trả lời cho v0.1** — **D-016** đã dừng đường AI; chỉ mở lại nếu có checkpoint cel/anime + LoRA Sơn Tinh + control thứ 2 (depth/canny) |

---

## 9. Giả định đã dùng (nói rõ để dễ bác)

1. Mọi con số **thời gian người** trong tài liệu này là **ước**, không phải đo — trừ 2 chỗ đã ghi rõ nguồn (SD1.5 16,5–19 s/ảnh; nano 33–66 s/ảnh).
2. ~~Giả định camera 3/4 top-down của D-001 tương đương pitch 25–35°~~ — **đã tách (D-006 + D-008)**: camera **trong game**
   **phẳng, pitch 0**; **30°** là **góc nâng khi render ref**; cảm giác 3/4 do **nét vẽ**, không do camera nghiêng.
3. ~~Giả định 1 sprite gameplay đọc tốt ở **128 px** là đủ~~ — **đã thay bằng D-007: sprite vẽ ở H = 340 px / PPU 154,5**; bài kiểm tra đọc silhouette thu nhỏ (`CANON.md` §1) vẫn giữ.
4. Không có artist trong team **tại thời điểm lập tài liệu** (mọi asset tới nay do AI sinh) — nếu Q1 đổi thì §6 phải viết lại.
5. Đơn giá Vilao là **credit nội bộ**, không quy ra tiền; mọi so sánh "rẻ/đắt" trong tài liệu này chỉ đúng trong hệ credit đó.
6. Giả định Blender Workbench render 8 góc không crash trên RX 580 (EEVEE **đã** crash 2 lần theo `ART-PIPELINE.md`) — **to verify ở G1**.

---

## 10. Nguồn

- Quyết định: `docs/DECISIONS.md` (D-001…D-007, mục "Còn mở")
- Canon/style: `docs/art/CANON.md` §1–§8 · `Art/Concepts/STYLE-LOCK.md`
- Bản đồ asset: `docs/art/REFERENCE-MANIFEST.md` §1, §4
- Pipeline 3D: `docs/art/ART-PIPELINE.md`
- Đo máy: `C:\Users\thang\Documents\ComfyUI\_gfx_probe\EVIDENCE.txt`, `base_*.log`, `bgv*.log`, `lcm_*.log`, `pose_*.log`, `cn_test.log`, `cn_vram6.log`, `cn_cpu_cn.log`, `output/`
- Nhật ký thử model: `Art/Concepts/CONCEPT-TEST-01.md` … `CONCEPT-TEST-08.md`
- Mesh: `Art/3D/blend/sontinh_ai3d.blend` (kiểm tra headless `blender -b … --python`, 2026-11-17)
- Ref sheet: `Art/Concepts/ref/ref-sontinh-turnaround.png` (1.920×1.280; 6 pose + kích thước crop đo bằng PIL, xem bằng mắt 2026-11-17)
- Blockout đã có: `docs/unity/BLENDER-PIPELINE.md`, `docs/HANDOFF.md:71` (`Assets/Generated/Imported/SonTinh_Blockout.fbx`, 20 mesh / 2.091 vert)
