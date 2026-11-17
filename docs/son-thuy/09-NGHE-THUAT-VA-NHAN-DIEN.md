# 09 — NGHỆ THUẬT VÀ NHẬN DIỆN

> Phiên bản 1.0 · 2026-11-17
> 🟩 = đã chốt trong `docs/art/CANON.md` + `docs/DECISIONS.md` · 🟨 = đề xuất · 🟥 = giả thuyết cần đo

---

## 1. Ba từ khoá

> **NẶNG — ẨM — CỔ**

Mọi quyết định nghệ thuật phải trả lời được: *"Cái này nặng hơn, ẩm hơn, hay cổ hơn cái trước không?"*

Nếu không → cắt.

---

## 2. Style lock 🟩

Trích `docs/art/CANON.md`:

| Quy tắc | Nội dung |
|---|---|
| **Ink** | Nét mực đậm, sạch, **một** độ dày chính |
| **Fill** | Tô phẳng, **không** gradient |
| **Shadow** | **Đúng một** lớp bóng mềm, đổ về một hướng sáng cố định |
| **Outline** | Viền tối, đậm, liền mạch |
| **Cấm** | Gradient, airbrush, noise, blur, ảnh thật, render 3D, semi-realistic |
| **Tỷ lệ người** | 7 đầu |
| **Concept** | 1024², nhân vật chiếm ~85% khung |

### 2.1 Hướng sáng cố định

| Trường | Giá trị |
|---|---|
| Hướng sáng | Trên–trái, 35° so với phương ngang |
| Bóng đổ | Xuống–phải |
| Nguồn sáng phụ | Không có |
| Highlight | Chỉ trên kim loại và nước |

> **Luật:** nếu một sprite có bóng đổ sai hướng, nó **bị loại** — kể cả khi đẹp. Nhất quán quan trọng hơn đẹp.

---

## 3. Bảng màu 🟩

### 3.1 Phe Sơn

| Vai | Hex | Dùng cho |
|---|---|---|
| Da sáng | `#E0A87C` | Vùng sáng |
| Da cơ bản | `#C98B62` | Thân |
| Da tối | `#8E5A3A` | Bóng, hốc |
| Tóc | `#1B1A22` | |
| Đồng gỉ | `#2F8F86` | Kim loại, năng lượng rồng |
| Đồng sáng | `#46B3A4` | Highlight kim loại |
| Đồng thau | `#B98A4B` | Trang sức, giáp |
| Đồng vàng | `#D9AE6A` | Highlight |
| Nâu đất | `#6B5A48` | Vải, da thú |

### 3.2 Phe Thủy

| Vai | Hex | Dùng cho |
|---|---|---|
| Lam thẳm | `#0E3B4A` | Nền, giáp |
| Lam lục | `#1A5A5E` | Trung gian |
| Cyan | `#3FE0E0` | Phát sáng, mắt, năng lượng |
| Tím đen | `#2A1F3D` | Tóc ướt, vực |
| Vực | `#081B24` | Bóng sâu nhất |
| San hô | `#C2544A` | Điểm nhấn |
| Vỏ | `#E8DCC8` | Xương, vỏ |

### 3.3 Màu trung tính

| Vai | Hex |
|---|---|
| Đá sáng | `#A8A29A` |
| Đá cơ bản | `#8E8A82` |
| Đá tối | `#5C5852` |
| Tre | `#7A8B4A` |
| Máu (không dùng đỏ tươi) | `#C0392B` |

### 3.4 Luật màu

1. **Mỗi sprite tối đa 8 màu** (không tính outline).
2. **Không** dùng `#FF0000` hay `#00FF00` thuần.
3. Độ bão hoà tối đa **70%** — trừ cyan phát sáng (95%).
4. Màu nền phòng **không bao giờ** trùng màu nhân vật chính.

> **Kiểm tra:** chuyển sprite sang grayscale. Nếu nhân vật vẫn tách khỏi nền → đạt. Nếu không → sửa **giá trị sáng**, không sửa màu.

---

## 4. Ngôn ngữ silhouette 🟩

| Phe | Hình khối | Nét | Đặc trưng |
|---|---|---|---|
| **Sơn** | Góc cạnh, nặng, thấp, vai rộng | **Dày** | Đồng, đá, gỗ, lông thú |
| **Thủy** | Cong, mềm, ướt, dài | **Mảnh** | San hô, vỏ, vây, xúc tu + **một** quầng cyan |
| **Trung lập** | Không rõ hình | **Mờ** | Như cờ lau (xem [03 §5.7](03-THE-GIOI-VA-THUAN-THUYET.md)) |

### 4.1 Kiểm tra 64 px 🟩

Từ `docs/art/CANON.md`: *"mọi silhouette địch phải đọc được ở 64 px"*.

**Quy trình:**
1. Xuất sprite ở 64×64.
2. Chuyển về 1-bit (đen/trắng).
3. Đưa cho người **chưa biết** thiết kế xem trong 2 giây.
4. Hỏi: "Đây là loại gì?" Nếu sai → làm lại.

> Đây là **cổng bắt buộc**. Không sprite nào được duyệt mà không qua.

### 4.2 Quy tắc nhận diện tức thì

| Đặc điểm | Phải nhận ra trong |
|---|---|
| Có giáp hay không | 0,3 s |
| Cầm vũ khí gì (loại) | 0,5 s |
| Địch thường hay elite | 1,0 s |
| Đang tấn công hay không | 0,2 s (telegraph) |

---

## 5. Sprite spec 🟩

| Trường | Giá trị | Nguồn |
|---|---|---|
| Số hướng | **8** | D-004 |
| Chiều cao | **340 px** cho 2,20 m | D-007 |
| PPU | **154,5** | D-007 |
| Pivot | **Đáy–giữa** | D-007 |
| Frame cơ bản | **17/hướng** | D-007 |
| — idle | 4 | |
| — walk | 8 | |
| — hit | 1 | |
| — death | 4 | |
| Tổng/actor | **136 frame** | |
| Frame chiến đấu | +3–5/đòn/hướng | |

### 5.1 Vấn đề: spec này giả định **frame-by-frame**

D-007 được viết cho pipeline vẽ từng frame. Nhưng với quy mô hiện tại, frame-by-frame **không khả thi**. Xem §7.

---

## 6. Animation — 8 hướng

### 6.1 Ba hướng "khó"

| Hướng | Vấn đề | Cách xử lý |
|---|---|---|
| Đông / Tây | Tay che thân, khó đọc vũ khí | Đẩy vũ khí ra trước |
| Đông-Bắc / Tây-Bắc | Bóng đổ chéo, dễ sai | Dùng cùng hướng sáng 35° |
| Nam (xuống) | Mặt che nhiều, dễ mất biểu cảm | Mắt là điểm nhấn |

### 6.2 Nguyên tắc animation

| Nguyên tắc | Áp dụng |
|---|---|
| **Anticipation** | Mọi đòn có 1 frame chuẩn bị rõ |
| **Squash & stretch** | Chỉ ở hiệu ứng (nước, bụi), **không** ở cơ thể người |
| **Follow-through** | Vũ khí và tóc đi tiếp 1–2 frame sau khi dừng |
| **Weight** | Đòn nặng: ít frame, khoảng cách lớn, dừng đột ngột |
| **Silhouette** | Ở **mọi** frame, silhouette phải đọc được |

### 6.3 Số frame theo loại đòn

| Loại | Frame | Ghi chú |
|---|---|---|
| Đòn nhẹ | 4 | 1 chuẩn bị + 2 chém + 1 recover |
| Đòn vừa | 5 | |
| Đòn nặng | 7 | 2 chuẩn bị + 3 chém + 2 recover |
| Kỹ năng | 6–10 | |
| Dash | 3 | |

---

## 7. 🚨 Nút cổ chai: chi phí art

Đây là phần **quan trọng nhất** của file. Mọi người liên quan phải đọc.

### 7.1 Bài toán với frame-by-frame truyền thống

| Hạng mục | Số actor | Frame/actor | Tổng frame |
|---|---|---|---|
| 6 thân xác (`GEN-01`…`06`) | 6 | 136 | **816** |
| 21 loại địch | 21 | 136 | **2.856** |
| 4 boss (4 hướng) | 4 | 68 | **272** |
| **Tạm tính chuyển động** | | | **3.944** |
| Animation đánh — 6 GEN × 6 vũ khí × 3 đòn × 8 hướng × 5 frame | 6 | 720 | **4.320** |
| Animation đánh — 21 địch × 2 đòn × 8 hướng × 5 frame | 21 | 80 | **1.680** |
| Animation boss | 4 | 200 | **800** |
| **TỔNG** | | | **≈ 10.744 frame** |

**Chi phí:** 10–20 phút/frame (theo `docs/HANDOFF.md`) → **1.790–3.580 giờ** → **1,0–2,0 người-năm**.

> **Kết luận: KHÔNG KHẢ THI.** Đây là lý do dự án chưa có sprite nào sau nhiều tháng.

### 7.2 Phương án A — Hoạt hình khung xương 2D (puppet)

**Đề xuất chính.** Dùng `com.unity.2d.animation` 16.0.0 (**đã cài sẵn** trong `SonThuy/Packages/manifest.json`).

| Thành phần | Số lượng | Ghi chú |
|---|---|---|
| Bộ phận cơ thể / GEN | 14 | đầu, thân, 2 tay × 2 khúc, 2 chân × 2 khúc, tóc, áo |
| **Tổng bộ phận GEN** | **84** | 6 × 14 |
| Bộ phận vũ khí | 6/vũ khí | 12 vũ khí × 6 = **72** |
| Bộ phận địch | 8/con | 21 × 8 = **168** |
| Bộ phận boss | 25/con | 4 × 25 = **100** |
| **TỔNG ẢNH** | | **≈ 424** |

**Chi phí:** 20–40 phút/bộ phận (vẽ chi tiết hơn) → **140–280 giờ** → **0,1 người-năm**.

**Tiết kiệm: 90–95%.**

| Ưu | Nhược |
|---|---|
| Giảm 10× chi phí | Cần học rig + weight paint |
| Đổi vũ khí = đổi attachment, không vẽ lại | Chuyển động kém "tay" hơn frame-by-frame |
| Animation là **dữ liệu**, sửa dễ | Xoay hướng = pose lại, không tự động |
| Tái sử dụng cho mọi GEN | Bóng đổ phải bake lại mỗi pose |
| Có thể blend giữa các animation | Cần thêm thời gian setup ban đầu (~40 h) |

### 7.3 Vấn đề với D-004 và D-007

Hai quyết định này **giả định** pipeline frame-by-frame:

| Quyết định | Nội dung | Xung đột |
|---|---|---|
| D-004 | 8 hướng, không lật gương | Với puppet, "hướng" là **pose**, không phải bộ ảnh riêng |
| D-007 | 17 frame/hướng, 136 frame/actor | Không áp dụng cho puppet |

**Đề xuất:** giữ **nguyên tắc** (8 hướng thật, không lật) nhưng thay **cách thực hiện**:
- Vẫn có 8 pose riêng cho mỗi hướng.
- Vẫn không lật gương (vì pose đông và tây khác nhau thật).
- Nhưng **không** cần 136 ảnh/actor.

> Đây là **đề xuất sửa D-007**, không phải tự ý đổi. Phải đưa vào `15-RUI-RO-VA-NGUON-THAM-KHAO.md` để chủ dự án duyệt.

### 7.4 Phương án B — Giảm quy mô

Nếu không dùng puppet:

| Cắt gì | Tiết kiệm | Mất gì |
|---|---|---|
| 6 GEN → 3 | 408 frame | Mất đa dạng thân xác |
| 21 địch → 12 | 1.224 frame | Mất đa dạng chiến đấu |
| 8 hướng → 5 | ~40% | **Vi phạm D-004** |
| Bỏ animation đánh riêng, dùng chung | 2.400 frame | Vũ khí mất cá tính |

> Ngay cả khi cắt hết, vẫn còn ~4.000 frame = 0,5 người-năm. **Chưa đủ.**

### 7.5 Phương án C — Kết hợp (khuyến nghị)

| Thành phần | Cách làm |
|---|---|
| Thân xác (6 GEN) | **Puppet** |
| Địch thường (21) | **Puppet** |
| Elite (6) | Puppet + 1 lớp frame-by-frame cho đòn đặc biệt |
| Boss (4) | **Frame-by-frame** (chất lượng cao, ít hơn) |
| Intro / cutscene | **Vẽ tay** hoặc **3D render** (D-002 cho phép) |
| VFX | Hạt + sprite sheet |

**Chi phí ước:** 424 ảnh puppet + ~2.000 frame boss/cutscene = **~250–400 giờ**.

### 7.6 Ba kịch bản nhân sự

| Kịch bản | Người | Thời gian tới vertical slice | Rủi ro |
|---|---|---|---|
| **A** — Thuê nghệ sĩ 2D | 1 người full-time | 3–4 tháng | Chi phí; cần tuyển |
| **B** — Chủ dự án tự vẽ + puppet | Chủ dự án | 8–14 tháng | Rất chậm; burnout |
| **C** — Mua asset pack + chỉnh | 1 người part-time | 4–6 tháng | Không khớp phong cách |

> **Khuyến nghị:** kịch bản **A** cho puppet rig + **B** cho boss. Nếu không có A, dự án **không nên** tiếp tục ở quy mô này.

---

## 8. Môi trường

### 8.1 Dùng chung map — hai biến thể

| Yếu tố | Dùng chung | Đổi theo phe |
|---|---|---|
| Hình học, va chạm | ✅ | — |
| Nền tảng, bậc | ✅ | — |
| Ánh sáng | — | Đổi hoàn toàn |
| Sương, hạt | — | Đổi |
| Decal, tượng | — | Đổi bộ |
| Prop tương tác | ✅ | Nội dung khác |

### 8.2 Ngân sách art môi trường

| Hạng mục | Số lượng | Ảnh |
|---|---|---|
| Bộ kit modular (tường, sàn, cột, bậc) | 1 bộ | 40 |
| Prop Sơn | — | 30 |
| Prop Thủy | — | 30 |
| Decal | — | 25 |
| Nền xa (parallax) | 6 | 6 |
| **Tổng** | | **131 ảnh** |

### 8.3 Bố cục phòng theo Đông Sơn

Áp dụng [03 §5](03-THE-GIOI-VA-THUAN-THUYET.md):

| Chương | Hình dạng hành lang | Motif |
|---|---|---|
| I | **Thắt vào** (mặt < tang) | Răng cưa |
| II | **Tràn ra** (mặt > tang) | Răng lược |
| III | Trụ đứng (thân trống) | Không motif — trống trơn |

> **Luật XOR:** không phòng nào có cả răng cưa và răng lược.

---

## 9. VFX

### 9.1 Ngôn ngữ

| Phe | Hình | Màu | Chuyển động |
|---|---|---|---|
| Sơn | Mảnh, góc, vỡ | Đồng, đá, cam | Bắn thẳng, rơi |
| Thủy | Giọt, sóng, sợi | Cyan, lam | Cong, chảy |
| Trung lập | Mờ, nhiễu | Trắng xám | Nhoè, không rõ |

### 9.2 Ngân sách hạt

| Tình huống | Hạt tối đa |
|---|---|
| Đòn thường | 6 |
| Finisher | 14 |
| Kỹ năng | 12 |
| Kỹ năng thần | 40 |
| Boss chết | 60 |
| Môi trường (liên tục) | 30 |

> **Tổng đồng thời ≤ 150.** Trên ngưỡng này, FPS tụt trên máy yếu.

### 9.3 Quy tắc đọc được

- VFX **không bao giờ** che hitbox.
- VFX sát thương địch: **đỏ son**, mờ dần.
- VFX sát thương người chơi: **viền màn hình**, không che giữa.
- VFX lành tính (hồi máu): **lục nhạt**, từ dưới lên.

---

## 10. UI

### 10.1 Ngữ pháp Đông Sơn

| Thành phần UI | Mẫu |
|---|---|
| Khung chính | Vành tròn đồng tâm |
| Nút | Sao 14 cánh (Sơn) / 16 cánh (Thủy) |
| Thanh máu | Vành cung, khắc răng cưa (Sơn) / răng lược (Thủy) |
| Icon | Hình khắc nổi, 1 màu + outline |
| Chữ | Font serif có chân, giống chữ khắc |

### 10.2 Ba luật UI

1. **Không số khi không cần.** Máu hiện bằng vành cung, không hiện "87/100".
2. **Không thanh thiên ân.** (xem [07 §4](07-HE-THONG-TANG-TIEN.md))
3. **Không tooltip dài.** Tối đa 2 dòng.

### 10.3 Màn hình chat thần

Đây là UI **đặc trưng nhất** của game. Thiết kế như **bảng khắc**:

```
┌─────────────────────────────────┐
│  [hình diệc đá]                  │
│                                  │
│  "Ngươi lại xuống đó."           │
│                                  │
│  ─────                           │
│  [ 3 lựa chọn ]                  │
└─────────────────────────────────┘
```

- Không avatar tròn, không bubble chat.
- Chữ chạy ra như **khắc**, không như gõ.
- Khoảng lặng giữa các câu là **công cụ biểu cảm** — dùng có chủ ý.

---

## 11. Quy trình duyệt asset 🟩

Từ `SON_THUY_Project_Proposal_and_Roadmap_v1.0.md`:

```
REQUESTED
   ↓
PROMPT / REFERENCE APPROVED
   ↓
GENERATED (hoặc DRAWN)
   ↓
POST-PROCESSING
   ↓
IMPORTED TO STAGING
   ↓
TECHNICAL REVIEW  ← silhouette 64px, PPU, pivot, palette
   ↓
ART REVIEW        ← phong cách, canon, biểu cảm
   ↓
APPROVED
   ↓
PRODUCTION
```

**Luật:**
- Asset bị từ chối → `REWORK` hoặc `REJECTED`, **không bao giờ** ghi đè asset đã APPROVED.
- Mọi asset phải có **provenance**: nguồn, ngày, người làm, license.

---

## 12. Bảng kiểm tra trước khi duyệt sprite

| # | Kiểm tra | Đạt/Không |
|---|---|---|
| 1 | Cao 340 px, PPU 154,5 | |
| 2 | Pivot đáy–giữa | |
| 3 | Tối đa 8 màu | |
| 4 | Bóng đổ đúng hướng 35° | |
| 5 | Outline liền mạch, không đứt | |
| 6 | Silhouette đọc được ở 64 px | |
| 7 | Không gradient/airbrush/noise | |
| 8 | Màu nền không trùng màu nhân vật | |
| 9 | Đúng 8 hướng, không lật gương | |
| 10 | File `.png`, không phải `.webp` | |

> **Kiểm tra 10 là bắt buộc:** mọi file `.webp` phải convert sang `.png` trước khi import (theo `AGENTS.md`).

---

## 13. Những gì **không** làm

| ❌ | Lý do |
|---|---|
| Gradient trong sprite | Vi phạm D-005 |
| Nhiều lớp bóng | Vi phạm D-005 |
| Lật gương sprite đông→tây | Vi phạm D-004 (pauldron sai bên — D-003) |
| Render 3D làm sprite cuối | Vi phạm D-005 |
| Semi-realistic | Vi phạm CANON |
| Palette tối hơn 20% giá trị | Mất đọc được trên màn hình tối |
| Hiệu ứng hạt quá 150 | Tụt FPS |
| Font hiện đại (sans-serif) | Sai tông |

---

## Lịch sử phiên bản

| 1.0 | 2026-11-17 | Tạo mới: style lock, palette, bài toán 10.744 frame, đề xuất puppet | DeepSeek Harness |
