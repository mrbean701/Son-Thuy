# 05 — CHIẾN ĐẤU VÀ VŨ KHÍ

> Phiên bản 1.0 · 2026-11-17 · Nhãn: 🟨 ĐỀ XUẤT (trừ D-011/D-013 là 🟩)
> Mọi con số dưới đây là **điểm khởi đầu để playtest**, không phải chân lý.

---

## 1. Ba nguyên tắc chiến đấu

### ① NẶNG

Mỗi đòn phải **cảm thấy** có khối lượng: hitstop, rung camera, âm thanh trầm, hạt bụi đá.

> **Định nghĩa "nặng" trong game này:** người chơi **phải trả giá** cho mỗi đòn. Không có đòn nào miễn phí. Đòn nhẹ trả giá bằng sát thương thấp; đòn nặng trả giá bằng thời gian cam kết.

### ② ĐỌC ĐƯỢC

Trước khi địch ra đòn, người chơi **phải** thấy trước. Telegraph ≥ 250 ms (thường), ≥ 300 ms (elite), ≥ 400 ms (boss).

> D-011 (dùng `ArcHitbox.Query`) và D-013 (knockback cap 2,0 m) là **nền tảng kỹ thuật** cho nguyên tắc này. Cung hitbox phải khớp với hình ảnh telegraph — nếu không, người chơi sẽ thấy "đánh trượt mà vẫn trúng".

### ③ CAM KẾT

Không có huỷ đòn (cancel) sau khi đã ra đòn. **Trừ** hai ngoại lệ:
- Dash huỷ được **mọi** đòn (kể cả đòn đang ra) — nhưng tiêu 1 lượt dash.
- Kỹ năng thần huỷ được **đòn thứ 3** (finisher) — nhưng mất nửa thời gian hồi.

Đây là điều tạo ra "trọng lượng quyết định": người chơi phải **chọn** trước khi bấm.

---

## 2. Máy trạng thái người chơi

```
        ┌──────────┐
        │   IDLE   │◄────────────────────┐
        └────┬─────┘                     │
             │ input move                │
        ┌────▼─────┐    input attack     │
        │   MOVE   │───────────────┐     │
        └────┬─────┘               │     │
             │                     │     │
             │ input dash     ┌────▼─────┴┐
             │                │  ATTACK   │
        ┌────▼─────┐          │ (3 nhịp)  │
        │   DASH   │          └────┬──────┘
        │ (iframe) │               │ hết combo
        └────┬─────┘               ▼
             │                ┌─────────┐
             │                │ RECOVER │
             │                └────┬────┘
             │                     │
        ┌────▼─────┐               │
        │  HURT    │◄──────────────┘ (bị đánh)
        └────┬─────┘
             │ máu = 0
        ┌────▼─────┐
        │  DEATH   │
        └──────────┘
```

### 2.1 Thông số trạng thái

| Trạng thái | Thời gian | Bị đánh được? | Ra đòn được? |
|---|---|---|---|
| `IDLE` | ∞ | ✅ | ✅ |
| `MOVE` | ∞ | ✅ | ✅ |
| `ATTACK` | 0,20–0,78 s/đòn | ✅ (trừ i-frame) | ❌ |
| `RECOVER` | 0,10–0,30 s | ✅ | ❌ |
| `DASH` | 0,18 s | ❌ (i-frame 0,02–0,16 s) | ❌ |
| `HURT` | 0,22 s | ❌ | ❌ |
| `DEATH` | 1,5 s | — | — |

🟩 `DEATH` 1,5 s khớp `docs/CONSISTENCY-REVIEW.md`. Nếu dùng chuỗi 6 s ở [04 §4.1](04-GAMEPLAY-LOOP-VA-CAU-TRUC-RUN.md) thì đây là phần "khoá điều khiển", phần còn lại là UI.

### 2.2 Dash — thông số

| Thông số | Giá trị | Ghi chú |
|---|---|---|
| Quãng đường | **3,5 m** | 🟩 D-012: motor dùng "ngân sách quãng đường" |
| Thời gian | 0,18 s | |
| Số lượt | 2 | |
| Hồi | 1,2 s/lượt | |
| i-frame | 0,02 – 0,16 s | Cửa sổ 140 ms |
| Huỷ đòn | Có | |
| Hướng | Theo input, không có input → hướng mặt | |

> 🟩 D-009: di chuyển bằng `CharacterController.Move`, không ghi transform. Dash là **impulse** trong kênh `scripted`, tiêu ngân sách quãng đường → dash **luôn** đúng 3,5 m bất kể va chạm nhẹ.

---

## 3. Combo

### 3.1 Cấu trúc chung

Mọi vũ khí dùng **3 nhịp** (trừ 2 vũ khí đặc biệt dùng 4–5 nhịp — xem §6).

| Nhịp | Vai trò | Hệ số sát thương | Cửa sổ nối |
|---|---|---|---|
| 1 | Mở đầu, nhanh | ×1,0 | 0,18–0,42 s sau khi ra đòn |
| 2 | Tiếp nối | ×1,0 | 0,18–0,42 s |
| 3 | **Finisher** | ×1,6 | — (kết thúc combo) |

**Luật:**
- Không bấm trong cửa sổ → combo reset về nhịp 1.
- Nhịp 3 luôn có **thêm hiệu ứng** (knockback lớn, vùng nổ, hút).
- Nhịp 3 **không thể** nối tiếp — luôn có `RECOVER` ≥ 0,24 s. Đây là lúc người chơi dễ chết nhất.

### 3.2 Combo và di chuyển

Trong `ATTACK`, người chơi **vẫn di chuyển được** nhưng chỉ **30% tốc độ** (Sơn) hoặc **50%** (Thủy). Điều này cho phép "đánh và lùi" nhưng không cho phép kite hoàn hảo.

---

## 4. Tài nguyên phe

Hai phe dùng hai tài nguyên **ngược nhau**. Đây là điều làm hai phe chơi khác nhau thật sự.

### 4.1 `FAC-S` — Thạch Lực

```
Giá trị: 0 → 100
Tăng:   +6 mỗi đòn trúng, +15 mỗi finisher trúng
Giảm:   −12/giây khi không đánh
Ngưỡng: 60 → "Thạch Thân" (poise +50%, sát thương +8%)
        100 → "Sơn Băng" (đòn kế tiếp gây AoE, tiêu hết thanh)
```

**Cảm giác:** càng đánh càng khoẻ, nhưng đứng yên là mất. Khuyến khích **áp sát**, không cho phép chơi an toàn.

### 4.2 `FAC-W` — Triều Lực

```
Giá trị: 0 → 100
Tăng:   +4/giây khi DI CHUYỂN, +10 mỗi dash
Giảm:   −8/giây khi ĐỨNG YÊN, −20 khi bị đánh
Ngưỡng: 60 → "Thuỷ Ảnh" (tốc đánh +20%, hồi dash −20%)
        100 → "Triều Dâng" (miễn nhiễm 1 đòn, tiêu hết thanh)
```

**Cảm giác:** càng di chuyển càng mạnh, đứng yên là chết. Khuyến khích **chạy và né**, không cho phép tank.

> **Đối xứng thiết kế:** Sơn = phần thưởng cho việc **đánh**; Thủy = phần thưởng cho việc **di chuyển**. Hai phe dạy người chơi hai thói quen khác nhau.

---

## 5. Poise và choáng

### 5.1 Poise

| Thực thể | Poise | Hồi poise |
|---|---|---|
| Người chơi | 30 | 25/giây sau 0,5 s không bị đánh |
| Địch thường | 8–15 | 15/giây |
| Elite | 40–60 | 20/giây |
| Boss | 100+ (không choáng, chỉ "gãy") | — |

### 5.2 Quy tắc choáng

- Poise về 0 → **choáng** 1,2 s (địch thường), 0,8 s (elite).
- Trong choáng, địch nhận **+25%** sát thương.
- Boss không choáng; thay vào đó có **"gãy"** — một cửa sổ 2 s sau khi nhận đủ sát thương vào một bộ phận yếu.

> 🟩 D-013: địch thường nhận knockback, cap 2,0 m. Poise không được vượt qua cap này — knockback vẫn bị giới hạn.

### 5.3 Ảnh hưởng của poise lên cảm giác

| Sát thương poise | Nguồn |
|---|---|
| 6 | Đòn thường nhịp 1–2 |
| 12 | Finisher |
| 25 | Kỹ năng vũ khí |
| 40 | Kỹ năng thần |

Hầu hết địch thường chết trong 2 combo → ít khi thấy choáng. Địch elite sống đủ lâu để choáng trở thành **chiến thuật**.

---

## 6. Mười hai vũ khí

### 6.0 Quy ước cột

- **Tầm với** (m): khoảng cách từ tâm người chơi tới mép ngoài hitbox.
- **Nhịp**: thời gian 3 đòn + recover (giây).
- **DPS thô** = tổng sát thương combo / nhịp.
- **eDPS** = DPS thô × hệ số an toàn (0,75 chậm / 1,0 vừa / 1,15 nhanh). Đây là chỉ số cân bằng chính.
- **An toàn**: khả năng sống sót khi dùng vũ khí này (1–5).

### 6.1 PHE SƠN (`FAC-S`) — chậm, nặng, cam kết

#### `WPN-S-01` — Giáo Rồng 🟩

| Trường | Giá trị |
|---|---|
| Loại | Giáo một mũi, lá đồng, khắc zigzag + vòng đồng tâm, năng lượng rồng xanh ngọc |
| Tầm với | **2,4 m** (xa nhất phe Sơn) |
| Nhịp | 0,34 / 0,34 / 0,46 + 0,20 = **1,34 s** |
| Sát thương | 14 / 14 / 22 = **50** |
| DPS thô | 37,3 |
| eDPS | **37,3** |
| An toàn | 4 |
| Niche | **Tầm xa an toàn**. Vũ khí "học bài" mặc định. |
| Điểm yếu | Hitbox hẹp — dễ trượt địch nhỏ, địch đông. |
| Kỹ năng | `SKL-S-01` **Long Trảo** — lao tới 4 m, kéo địch trúng về phía mình. CD 6 s. |

> 🟩 Hình dáng và vật liệu theo `Son_Thuy_Tong_Hop.md`.

#### `WPN-S-02` — Rìu Dung Nham 🟩

| Trường | Giá trị |
|---|---|
| Loại | Rìu hai tay, lưỡi đá nứt có dung nham chảy |
| Tầm với | 2,0 m |
| Nhịp | 0,52 / 0,52 / 0,64 + 0,26 = **1,94 s** |
| Sát thương | 26 / 26 / 42 = **94** |
| DPS thô | 48,5 |
| eDPS | **36,4** |
| An toàn | 3 |
| Niche | **Vùng**. Finisher để lại **vũng dung nham** 2 m, 8 sát thương/giây, 4 s. |
| Điểm yếu | Nhịp rất chậm — trượt là ăn đòn. |
| Kỹ năng | `SKL-S-02` **Nham Vỡ** — đập đất, tạo 3 vũng nham theo hình tam giác. CD 9 s. |

#### `WPN-S-03` — Búa Sấm 🟩

| Trường | Giá trị |
|---|---|
| Loại | Búa chiến đầu vuông, cán gỗ quấn da |
| Tầm với | 1,8 m |
| Nhịp | 0,62 / 0,62 / 0,78 + 0,32 = **2,34 s** |
| Sát thương | 34 / 34 / 54 = **122** |
| DPS thô | 52,1 |
| eDPS | **39,1** |
| An toàn | 2 |
| Niche | **Choáng AoE**. Mọi đòn gây sát thương poise ×1,8. Finisher tạo sóng xung kích bán kính 3 m. |
| Điểm yếu | Chậm nhất phe Sơn. Không thể đánh địch nhanh. |
| Kỹ năng | `SKL-S-03` **Sấm Rền** — sóng xung kích 5 m, choáng 1,0 s mọi địch trúng. CD 12 s. |

#### `WPN-S-04` — Khiên Núi 🟩

| Trường | Giá trị |
|---|---|
| Loại | Khiên tròn gỗ bọc đồng, mặt khắc vành đồng tâm |
| Tầm với | 1,2 m |
| Nhịp | 0,30 / 0,30 / 0,44 + 0,18 = **1,22 s** |
| Sát thương | 10 / 10 / 17 = **37** |
| DPS thô | 30,3 |
| eDPS | **30,3** (nhưng an toàn cao nhất) |
| An toàn | **5** |
| Niche | **Chặn và phản**. Giữ chuột phải: chặn 100% sát thương từ trước mặt, tiêu Thạch Lực. Chặn đúng lúc (0,2 s trước đòn) → **phản đòn** 30 sát thương. |
| Điểm yếu | DPS thấp nhất. Phải dùng phản đòn để bù. |
| Kỹ năng | `SKL-S-04` **Núi Chắn** — dựng tường đá 3 m, chặn đạn, tồn tại 6 s. CD 10 s. |

> Đây là vũ khí duy nhất có **cơ chế chặn** — cần thiết kế riêng trong `IMotor`.

#### `WPN-S-05` — Kiếm Ngọc 🟩

| Trường | Giá trị |
|---|---|
| Loại | Kiếm thẳng, chuôi ngọc, lưỡi mỏng |
| Tầm với | 1,9 m |
| Nhịp | 0,28 / 0,28 / 0,38 + 0,16 = **1,10 s** |
| Sát thương | 12 / 12 / 19 = **43** |
| DPS thô | 39,1 |
| eDPS | **44,9** |
| An toàn | 3 |
| Niche | **Chính xác**. Finisher gây **+50%** nếu trúng đúng 1 địch (không AoE). |
| Điểm yếu | AoE kém. Địch đông → phải di chuyển nhiều. |
| Kỹ năng | `SKL-S-05` **Ngọc Trảm** — dash 3 m xuyên địch, 3 nhát liên tiếp 18/18/26. CD 7 s. |

#### `WPN-S-06` — Dao Lửa 🟩

| Trường | Giá trị |
|---|---|
| Loại | Dao găm, lưỡi nung đỏ, chuôi quấn vải |
| Tầm với | 1,3 m |
| Nhịp | 0,20 × 4 + 0,16 = **0,96 s** |
| Sát thương | 8 / 8 / 8 / 14 = **38** |
| DPS thô | 39,6 |
| eDPS | **45,5** |
| An toàn | 2 |
| Niche | **Nhanh nhất phe Sơn**. Mỗi nhịp gây **cháy** 2 sát thương/giây trong 3 s. |
| Điểm yếu | Tầm ngắn, poise thấp — không choáng được elite. |
| Kỹ năng | `SKL-S-06` **Lửa Liếm** — ném sóng lửa 7 m, xuyên địch, 24 sát thương. CD 5 s. |

### 6.2 PHE THỦY (`FAC-W`) — nhanh, trượt, đổi hình

#### `WPN-W-01` — Đinh Ba San Hô

| Trường | Giá trị |
|---|---|
| Loại | Đinh ba 3 mũi, san hô đỏ, cán gỗ đen |
| Tầm với | **2,5 m** (xa nhất phe Thủy) |
| Nhịp | 0,32 / 0,32 / 0,44 + 0,18 = **1,26 s** |
| Sát thương | 13 / 13 / 21 = **47** |
| DPS thô | 37,3 |
| eDPS | **37,3** |
| An toàn | 4 |
| Niche | **Hút**. Finisher tạo xoáy nước kéo địch trong 1,5 m về tâm. |
| Điểm yếu | Sát thương đơn mục tiêu thấp. |
| Kỹ năng | `SKL-W-01` **Xoáy Nước** — tạo cột nước 2 m, kéo + giữ địch 1,0 s. CD 8 s. |

#### `WPN-W-02` — Song Đao Thuỷ Ngân

| Trường | Giá trị |
|---|---|
| Loại | Hai đao cong ngắn, lưỡi như thuỷ ngân |
| Tầm với | 1,4 m |
| Nhịp | 0,18 × 5 + 0,14 = **1,04 s** |
| Sát thương | 7 / 7 / 7 / 7 / 12 = **40** |
| DPS thô | 38,5 |
| eDPS | **44,2** |
| An toàn | 3 |
| Niche | **Năm nhịp**. Không có recover dài giữa các nhịp — combo gần như liên tục. |
| Điểm yếu | Mỗi đòn yếu, dễ bị poise-break ngược. |
| Kỹ năng | `SKL-W-02` **Trăm Sóng** — 8 nhát trong 1,2 s, có thể di chuyển khi dùng. CD 10 s. |

#### `WPN-W-03` — Chuỳ Áp Lực

| Trường | Giá trị |
|---|---|
| Loại | Chuỳ đầu tròn rỗng, bên trong có nước |
| Tầm với | 1,8 m |
| Nhịp | 0,60 / 0,60 / 0,76 + 0,30 = **2,26 s** |
| Sát thương | 36 / 36 / 56 = **128** |
| DPS thô | 56,6 |
| eDPS | **42,5** |
| An toàn | 2 |
| Niche | **Vùng áp lực**. Finisher tạo vùng 3 m làm chậm 40% trong 4 s. |
| Điểm yếu | Chậm nhất phe Thủy; khó chơi với Triều Lực (đứng yên là mất). |
| Kỹ năng | `SKL-W-03` **Áp Lực** — vùng 4 m, địch trong vùng chịu +30% sát thương, 5 s. CD 12 s. |

#### `WPN-W-04` — Khiên Vỏ Điệp

| Trường | Giá trị |
|---|---|
| Loại | Khiên bằng vỏ hai mảnh, mở ra khép vào |
| Tầm với | 1,2 m |
| Nhịp | 0,28 / 0,28 / 0,42 + 0,16 = **1,14 s** |
| Sát thương | 9 / 9 / 16 = **34** |
| DPS thô | 29,8 |
| eDPS | **29,8** |
| An toàn | **5** |
| Niche | **Phản đạn**. Giữ chuột phải: hút đạn vào vỏ, thả ra bắn trả 150% sát thương gốc. |
| Điểm yếu | Chỉ phản đạn — không phản đòn cận. |
| Kỹ năng | `SKL-W-04` **Vỏ Khép** — miễn nhiễm 1,5 s, hút mọi đạn trong 6 m. CD 14 s. |

#### `WPN-W-05` — Liềm Sóng

| Trường | Giá trị |
|---|---|
| Loại | Liềm cán dài, lưỡi cong như sóng |
| Tầm với | 2,2 m, **cung 160°** |
| Nhịp | 0,44 / 0,44 / 0,58 + 0,24 = **1,70 s** |
| Sát thương | 22 / 22 / 34 = **78** |
| DPS thô | 45,9 |
| eDPS | **34,4** |
| An toàn | 3 |
| Niche | **Quét rộng**. Cung 160° — đánh trúng nhiều địch cùng lúc tốt nhất. |
| Điểm yếu | Sát thương đơn mục tiêu thấp; recover dài. |
| Kỹ năng | `SKL-W-05` **Gặt Triều** — quét 360° 40 sát thương + đẩy lùi 3 m. CD 9 s. |

#### `WPN-W-06` — Nanh Thuỷ Quái

| Trường | Giá trị |
|---|---|
| Loại | Găng tay có 3 nanh, da cá |
| Tầm với | 0,9 m (ngắn nhất game) |
| Nhịp | 0,16 × 4 + 0,12 = **0,76 s** |
| Sát thương | 9 / 9 / 9 / 15 = **42** |
| DPS thô | 55,3 |
| eDPS | **55,3** (cao nhất) |
| An toàn | 1 |
| Niche | **Sát thương cao nhất, tầm ngắn nhất**. Mỗi đòn gây **chảy máu** 3 sát thương/giây trong 4 s, cộng dồn 3 lần. |
| Điểm yếu | Phải áp sát hoàn toàn. Không có cách nào đánh an toàn. |
| Kỹ năng | `SKL-W-06` **Cắn Xé** — lao 2 m, 4 nhát, mỗi nhát +1 stack chảy máu. CD 7 s. |

### 6.3 Bảng tổng hợp cân bằng

| Vũ khí | Tầm | eDPS | An toàn | AoE | Cơ động | Niche |
|---|---|---|---|---|---|---|
| `WPN-S-01` Giáo Rồng | 2,4 | 37,3 | 4 | 2 | 3 | Tầm xa an toàn |
| `WPN-S-02` Rìu Dung Nham | 2,0 | 36,4 | 3 | 4 | 2 | Vùng cháy |
| `WPN-S-03` Búa Sấm | 1,8 | 39,1 | 2 | 5 | 1 | Choáng AoE |
| `WPN-S-04` Khiên Núi | 1,2 | 30,3 | 5 | 1 | 2 | Chặn/phản |
| `WPN-S-05` Kiếm Ngọc | 1,9 | 44,9 | 3 | 2 | 3 | Đơn mục tiêu |
| `WPN-S-06` Dao Lửa | 1,3 | 45,5 | 2 | 3 | 4 | Nhanh/cháy |
| `WPN-W-01` Đinh Ba San Hô | 2,5 | 37,3 | 4 | 3 | 3 | Hút |
| `WPN-W-02` Song Đao Thuỷ Ngân | 1,4 | 44,2 | 3 | 2 | 4 | Năm nhịp |
| `WPN-W-03` Chuỳ Áp Lực | 1,8 | 42,5 | 2 | 4 | 1 | Vùng làm chậm |
| `WPN-W-04` Khiên Vỏ Điệp | 1,2 | 29,8 | 5 | 1 | 3 | Phản đạn |
| `WPN-W-05` Liềm Sóng | 2,2 | 34,4 | 3 | 5 | 3 | Quét 160° |
| `WPN-W-06` Nanh Thuỷ Quái | 0,9 | 55,3 | 1 | 1 | 5 | Sát thương cao |

**Kiểm tra cân bằng:** eDPS từ **29,8 → 55,3**. Chênh 85%. Nghe nhiều, nhưng vũ khí eDPS thấp có an toàn/AoE bù. Cặp đối xứng:

- `WPN-S-04` (30,3) ↔ `WPN-W-04` (29,8) — hai khiên, tương đương.
- `WPN-S-01` (37,3) ↔ `WPN-W-01` (37,3) — hai vũ khí tầm xa, bằng nhau chính xác.
- `WPN-S-06` (45,5) ↔ `WPN-W-02` (44,2) — hai vũ khí nhanh, gần bằng.
- `WPN-W-06` (55,3) là outlier **có chủ ý** — an toàn 1, phải trả giá.

> **Mục tiêu cân bằng:** không vũ khí nào có eDPS > 1,25 × trung vị (41,6). `WPN-W-06` = 55,3 = 1,33 × → **cần nerf xuống ~50** trong playtest đầu tiên. Ghi vào [08](08-CAN-BANG-SO-LIEU.md).

### 6.4 Ma trận khắc chế (nhẹ, không tuyệt đối)

| Vũ khí | Mạnh với | Yếu với |
|---|---|---|
| Giáo / Đinh ba | Elite to, 1 mục tiêu | Địch đông, địch nhỏ |
| Rìu / Chuỳ | Địch đứng yên, địch nặng | Địch nhanh, địch bay |
| Búa / Liềm | Địch đông | Boss 1 mục tiêu |
| Khiên | Địch bắn xa | Địch áp sát |
| Kiếm / Song đao | Địch vừa, 1 mục tiêu | Địch đông |
| Dao / Nanh | Địch yếu, dồn sát thương | Elite có poise cao |

---

## 7. Kỹ năng vũ khí — quy tắc chung

| Thuộc tính | Giá trị |
|---|---|
| Kích hoạt | Chuột phải / `Y` |
| Hồi chiêu | 5–14 s (theo bảng) |
| Huỷ đòn | Có (huỷ `ATTACK` và `RECOVER`) |
| Tiêu tài nguyên | Không (chỉ hồi chiêu) |
| Số lượng | 1/khoá, cố định theo vũ khí |

**Luật:** kỹ năng vũ khí **không** phụ thuộc thần. Nó là kỹ năng của **vũ khí**, không phải của đấng bảo trợ.

Điều này quan trọng: người chơi đổi thần vẫn giữ được kỹ năng vũ khí. Chỉ **kỹ năng thần** (`Q`) mất khi chết.

---

## 8. Kỹ năng thần (`Q`)

🟩 Yêu cầu gốc: *"kỹ năng thần mất khi tái sinh"*.

| Trường | Giá trị |
|---|---|
| Kích hoạt | `Q` |
| Nguồn | Thần bảo trợ hiện tại |
| Hồi chiêu | 20–40 s |
| Sát thương | 40–80 (theo thần) |
| Mất khi | Chết, đổi thần, hết run |
| Nhận lại | Khi vào run mới, hoặc khi thiên ân đạt ngưỡng |

**Danh sách kỹ năng thần mẫu:**

| Thần | Kỹ năng | Hiệu ứng |
|---|---|---|
| `DEI-SON` | **Dời Núi** | Dựng tường đá 5 m, đẩy địch ra, 40 sát thương |
| `DEI-W` | **Triều Dâng** | Sóng nước 6 m cuốn địch, 45 sát thương, làm ướt |
| `DEI-GIONG` | **Ngựa Sắt** | Lao 8 m, miễn nhiễm, 70 sát thương |
| `DEI-LIEU` | **Đổi Trắng Thay Đen** | Đổi ngẫu nhiên 1 ban phước thành ban phước khác |
| `DEI-LLQ` | **Vảy Rồng** | 6 s giảm 50% sát thương, phản 20% |
| `DEI-AUCO` | **Trăm Trứng** | Hồi sinh 1 lần với 30% máu (mỗi run) |
| `DEI-LANG-LIEU` | **Bánh Chưng** | Hồi 40% máu, +20 máu tối đa |
| `DEI-THACH-SANH` | **Đàn Thần** | Mọi địch trong 8 m bị mê hoặc 2 s |
| `DEI-TAM` | **Chim Vàng** | Bay 3 s, không bị đánh, thả bom lửa |
| `DEI-TRU-TROI` | **Chống Trời** | Đóng băng thời gian 1,5 s |

> Thiết kế kỹ năng thần phải **khác biệt về loại**, không chỉ khác sát thương: có cái là di chuyển, có cái là phòng thủ, có cái là điều khiển, có cái là hồi phục.

---

## 9. Nâng cấp vũ khí bằng ban phước

🟩 Yêu cầu gốc: *"vũ khí được nâng cấp thông qua ban phước"*.

### 9.1 Ba ô ban phước trên mỗi vũ khí

Mỗi vũ khí có **3 ô** (`SLOT-1`, `SLOT-2`, `SLOT-3`). Mỗi ô nhận **một** ban phước.

| Ô | Mở khi | Loại ban phước nhận |
|---|---|---|
| `SLOT-1` | Ngay từ đầu | Ban phước phổ thông |
| `SLOT-2` | Sau khi hạ elite đầu tiên | Ban phước phổ thông hoặc hiếm |
| `SLOT-3` | Sau khi hạ boss | Ban phước hiếm hoặc huyền thoại |

### 9.2 Ban phước thay đổi **hành vi**, không chỉ số

Đây là điều quan trọng. Một ban phước gắn vào vũ khí phải **đổi cách chơi**, không chỉ +10% sát thương.

| Ban phước | Gắn vào | Hiệu ứng |
|---|---|---|
| **Dời Núi** | Giáo / Búa | Finisher tạo tường đá chặn địch 3 s |
| **Nham Vỡ** | Rìu / Chuỳ | Mọi đòn để lại vũng nham |
| **Sấm Rền** | Búa / Liềm | Nhịp 2 gây choáng thay vì sát thương |
| **Ngọc Trảm** | Kiếm / Song đao | Đòn thứ 3 xuyên địch, không dừng lại |
| **Lửa Liếm** | Dao / Nanh | Đòn đánh để lại vệt lửa 2 m |
| **Xoáy Nước** | Đinh ba | Finisher kéo địch |
| **Vỏ Khép** | Khiên | Chặn thành công → hồi 5 máu |
| **Gặt Triều** | Liềm | Cung đánh +40° |

### 9.3 Giới hạn

- **Không** gắn 2 ban phước cùng loại vào 1 vũ khí.
- Ban phước gắn vào vũ khí **mất khi chết** (vì ban phước mất khi chết — 🟩).
- Vũ khí **giữ** cấp nâng cấp **vĩnh viễn** nếu nâng bằng **nguyên hồn** ở hub (khác với ban phước).

> Phân biệt hai hệ: **ban phước = tạm thời, đổi hành vi**; **nguyên hồn = vĩnh viễn, đổi số**. Đây là trục thiết kế chính của [07](07-HE-THONG-TANG-TIEN.md).

---

## 10. Thông số "juice" — cảm giác đánh

Bảng này là **hợp đồng giữa design và code**. Nếu lập trình viên dùng số khác, cảm giác sẽ khác.

| Sự kiện | Hitstop | Rung camera | Âm thanh | Hạt |
|---|---|---|---|---|
| Đòn thường trúng | 60 ms | 0,05 (0,1 s) | "tách" trầm | 6 mảnh đá |
| Finisher trúng | 120 ms | 0,12 (0,15 s) | "bụp" nặng | 14 mảnh |
| Kỹ năng vũ khí trúng | 100 ms | 0,10 | "ùm" | 12 |
| Kỹ năng thần | 180 ms | 0,25 | "gầm" | 40 |
| Địch chết | 80 ms | 0,08 | "vỡ" | 20 + vệt |
| Boss gãy | 250 ms | 0,40 | "rạn" | 60 |
| Người chơi bị đánh | 100 ms | 0,15 | "thịch" | 8 máu |
| Người chơi chết | 200 ms | 0,30 | "lặng" | 30 |

**Luật:** không có hitstop nào > 250 ms. Trên ngưỡng đó, người chơi mất cảm giác kiểm soát.

### 10.1 Màu sát thương

| Loại | Màu | Ghi chú |
|---|---|---|
| Sát thương thường | `#F2E8D5` (trắng ngà) | |
| Sát thương chí mạng | `#E8B04B` (đồng) | +50% |
| Sát thương nguyên tố | `#3FE0E0` (cyan) hoặc `#E06A3F` (lửa) | |
| Sát thương nhận | `#C0392B` (đỏ son) | Chỉ ở mép màn hình |
| Hồi máu | `#7FB069` (lục nhạt) | |

> **Không** dùng màu đỏ tươi `#FF0000`. Vi phạm CANON.

---

## 11. Những sai lầm phải tránh

| ❌ Sai lầm | Vì sao chết người | Cách tránh |
|---|---|---|
| Cho huỷ đòn tự do | Mất "trọng lượng", thành game spam | Chỉ dash huỷ được |
| i-frame dài | Người chơi dash xuyên mọi thứ | Giữ 140 ms |
| Đòn địch không telegraph | Người chơi thấy bất công | ≥ 250 ms, có âm thanh |
| Sát thương số quá lớn | Khó đọc, khó cân bằng | Giữ 2–3 chữ số |
| Quá nhiều hiệu ứng hạt | Rối mắt, tụt FPS | Tối đa 40 hạt/đòn |
| Boss có invulnerability phase dài | Người chơi chán | Tối đa 2 s, có lý do hình ảnh |
| Vũ khí chỉ khác số | Người chơi không muốn thử | Mỗi vũ khí có 1 cơ chế riêng |
| Hai phe chỉ khác màu | Phá USP số 1 | Tài nguyên ngược nhau (§4) |

---

## Lịch sử phiên bản

| 1.0 | 2026-11-17 | Tạo mới: 12 vũ khí, 12 kỹ năng, bảng juice | DeepSeek Harness |
