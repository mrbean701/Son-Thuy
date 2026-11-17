# 14 — LỘ TRÌNH PHÁT TRIỂN

> Phiên bản 1.0 · 2026-11-17 · Nhãn: 🟨 ĐỀ XUẤT
> Mọi thời lượng là **ước lượng tương đối**, không phải cam kết. Chúng giả định **một** lập trình viên + **một** hoạ sĩ bán thời gian.

---

## 1. Nguyên tắc lộ trình

### ① Nút cổ chai là **art**, không phải code

Code có thể làm song song. Art thì không: **một** nghệ sĩ, **một** sprite một lần.

→ **Art phải bắt đầu từ P1, không đợi đến P5.**

### ② Không giai đoạn nào được làm quá 8 tuần mà không có bản chơi được

Nếu 8 tuần không có gì chơi được → dừng, kiểm tra lại.

### ③ Vertical slice trước nội dung

Không làm chương II trước khi chương I **hay**.

### ④ Mỗi giai đoạn có cổng go/no-go

Không có cổng → không được qua giai đoạn tiếp. Xem §4.

---

## 2. Bảy giai đoạn

```
P0  Discovery          ← ĐANG Ở ĐÂY
 │
P1  Foundation         (4 tuần)
 │
P2  Vertical Slice     (6 tuần)
 │
P3  Combat Complete    (10 tuần)
 │
P4  Run Loop & Meta    (10 tuần)
 │
P5  Content Ch1–Ch2    (16 tuần)
 │
P6  Chapter III        (10 tuần)   ← có thể cắt
 │
P7  Polish & Release   (10 tuần)
```

**Tổng tuần tự:** 66 tuần (~15 tháng)  
**Có song song hóa:** 48–56 tuần (~11–13 tháng)

---

## 3. Chi tiết từng giai đoạn

### P0 — Discovery (đang ở đây)

| Hạng mục | Nội dung |
|---|---|
| **Mục tiêu** | Chốt thiết kế, chọn nghệ sĩ, dẹp câu hỏi mở |
| **Đầu ra** | Bộ tài liệu này + quyết định nghệ sĩ + D-019… |
| **Thời lượng** | 1–3 tuần |
| **Cổng** | §4.1 |
| **Không làm** | Viết code sản phẩm, làm art chính thức |

**Việc phải xong:**
1. Duyệt bộ tài liệu `docs/son-thuy/`.
2. Trả lời **5 câu hỏi mở bắt buộc** (xem [15 §2](15-RUI-RO-VA-NGUON-THAM-KHAO.md)).
3. Chọn kịch bản nhân sự cho art ([09 §7.6](09-NGHE-THUAT-VA-NHAN-DIEN.md)).
4. Quyết định phương án animation (puppet hay frame-by-frame) → cập nhật D-007.

---

### P1 — Foundation (4 tuần)

| Hạng mục | Nội dung |
|---|---|
| **Mục tiêu** | Có bộ khung code sản phẩm + pipeline art chạy được |
| **Đầu ra** | Motor, combat primitives, 1 sprite thử, 1 phòng thử |
| **Cổng** | §4.2 |

**Lập trình:**

| Tuần | Việc |
|---|---|
| 1 | 10 assembly definitions; `Core` (IClock, IMotor, IDamageable, EntityId); `TuningConfig` |
| 2 | `PlanarMotor` (3 kênh, ngân sách quãng đường) + test dash 3,5 m |
| 3 | `ArcHitbox.Query` + `DamageInfo` + poise + hitstop |
| 4 | `EnemyBrain` 9 trạng thái + steering không NavMesh + test |

**Art (song song):**

| Tuần | Việc |
|---|---|
| 1 | Chốt công cụ (Aseprite), palette file, cấu hình |
| 2 | Vẽ **1** nhân vật đủ 8 hướng (idle) — kiểm tra 64 px |
| 3 | Vẽ walk 8 hướng |
| 4 | Nếu chọn puppet: rig 1 nhân vật, test pose 8 hướng |

**Phải có bằng chứng:**
- Build chơi được: di chuyển, dash, 1 đòn đánh, 1 địch chết.
- Test: dash = 3,5 m; knockback ≤ 2,0 m; `ArcHitbox` loại trừ người tấn công.

> ⚠️ **Không** được nâng cấp harness `Arena_03`. Viết scene mới. Harness chỉ dùng để so sánh cảm giác.

---

### P2 — Vertical Slice (6 tuần)

| Hạng mục | Nội dung |
|---|---|
| **Mục tiêu** | **Một** run 8–10 phút, chơi được từ đầu đến cuối |
| **Đầu ra** | 3 phòng + 1 elite + boss rút gọn; 2 vũ khí; 5 ban phước; 3 địch |
| **Cổng** | §4.3 |

**Phạm vi chính xác (không hơn):**

| Thành phần | Số lượng |
|---|---|
| Phòng | 3 (+1 boss) |
| Vũ khí | 2 (1 Sơn, 1 Thủy) |
| Địch | 3 (Thủy Binh, Thủy Xạ, Thủy Xà) |
| Elite | 1 (Thủy Tướng) |
| Boss | 1 phiên bản rút gọn của Giao Long |
| Ban phước | 5 |
| Nguyền rủa | 2 |
| Thân xác | 2 GEN |
| Thần | 1 |
| Hub | 1 phòng, 3 chức năng |

**Câu hỏi phải trả lời:** *"Người lạ có muốn chơi tiếp không?"*

> Đây là **cổng quan trọng nhất** của dự án. Nếu P2 không thuyết phục, mọi thứ sau là lãng phí.

---

### P3 — Combat Complete (10 tuần)

| Hạng mục | Nội dung |
|---|---|
| **Mục tiêu** | 12 vũ khí, 6 địch/ phe, 2 elite, 1 boss đầy đủ |
| **Cổng** | §4.4 |

| Tuần | Việc |
|---|---|
| 1–2 | 12 vũ khí (moveset + kỹ năng) |
| 3–4 | 25 địch + 5 modifier (chưa cần art cuối) |
| 5–6 | 6 elite + leader |
| 7–8 | Giao Long đầy đủ 3 pha |
| 9 | Cân bằng vòng 1 (theo [08](08-CAN-BANG-SO-LIEU.md)) |
| 10 | Sửa lỗi + test |

**Song song — Art:**

| Tuần | Việc |
|---|---|
| 1–10 | 6 GEN × 8 hướng (puppet hoặc frame) |
| — | 12 vũ khí sprite |
| — | 6 địch phe Thủy |

---

### P4 — Run Loop & Meta (10 tuần)

| Hạng mục | Nội dung |
|---|---|
| **Mục tiêu** | Run hoàn chỉnh + hub + save + thiên ân |
| **Cổng** | §4.5 |

| Tuần | Việc |
|---|---|
| 1–2 | `RunController`, `RunState`, chuỗi phòng, seed |
| 3–4 | Phần thưởng, Đá Dâng, chết/tái sinh, 6 GEN |
| 5–6 | Hub 7 khu, Chợ Đá, Lò Rèn, Hầm Nguyên Hồn |
| 7–8 | Save/load/migrate + backup |
| 9–10 | Thiên ân ẩn + 6 tầng giọng + Nghi Lễ Dâng |

> **Tuần 9–10 là rủi ro cao nhất về UX.** Phải test với người thật: họ có hiểu thần đang giận không?

---

### P5 — Content Chương I–II (16 tuần)

| Hạng mục | Nội dung |
|---|---|
| **Mục tiêu** | Hai chương hoàn chỉnh, hai phe chơi được |
| **Cổng** | §4.6 |

| Tuần | Việc |
|---|---|
| 1–4 | 11 phòng chương I + biến thể phe |
| 5–6 | Boss Người Giữ Trống |
| 7–10 | 11 phòng chương II + biến thể |
| 11–12 | 36 ban phước + 12 nguyền rủa đầy đủ |
| 13–14 | Nhiệm vụ chính + phụ |
| 15–16 | Hội thoại 15 thần (7 tone) |

> Đây là giai đoạn **nặng nội dung nhất**. Nếu art chưa xong, đây là lúc trễ.

---

### P6 — Chapter III (10 tuần) — **có thể cắt**

| Hạng mục | Nội dung |
|---|---|
| **Mục tiêu** | Third-person hoạt động, không phá vỡ chương I–II |
| **Cổng** | §4.7 |
| **Điều kiện tiên quyết** | P5 xong **và** đã bán được (Early Access) |

| Tuần | Việc |
|---|---|
| 1–3 | Prototype P3: billboard sprite trong third-person |
| 4–6 | `FreeMotor`, camera over-shoulder |
| 7–8 | 8 phòng chương III |
| 9 | Boss Lời Thề |
| 10 | Sửa lỗi tích hợp |

> **Đây là giai đoạn rủi ro cao nhất.** Nếu prototype tuần 1–3 không đạt, **cắt chương III** hoặc đổi thành "2.5D camera thấp".

---

### P7 — Polish & Release (10 tuần)

| Hạng mục | Nội dung |
|---|---|
| **Mục tiêu** | Bán được |
| **Cổng** | §4.8 |

| Tuần | Việc |
|---|---|
| 1–2 | Cân bằng vòng cuối |
| 3–4 | Hiệu năng: 60 FPS trên máy mục tiêu |
| 5 | Localization (Việt + Anh) |
| 6 | Steam: achievements, cloud, store page |
| 7 | Build Windows + macOS |
| 8 | QA: 30 giờ chơi liên tục |
| 9 | Sửa lỗi chặn |
| 10 | Phát hành |

---

## 4. Cổng kiểm soát

Mỗi cổng là **danh sách kiểm tra có/không**. Không đạt → dừng, sửa, thử lại.

### 4.1 Cổng P0 — Discovery

| # | Điều kiện |
|---|---|
| 1 | Bộ tài liệu `docs/son-thuy/` được duyệt (hoặc ghi rõ phần bị bác) |
| 2 | Đã chọn nghệ sĩ hoặc kịch bản tự vẽ |
| 3 | Đã quyết định puppet hay frame-by-frame |
| 4 | Đã trả lời 5 câu hỏi bắt buộc ở [15 §2](15-RUI-RO-VA-NGUON-THAM-KHAO.md) |
| 5 | Git LFS đã bật và commit |

### 4.2 Cổng P1 — Foundation

| # | Điều kiện | Cách kiểm |
|---|---|---|
| 1 | Dash luôn 3,5 m | Test tự động |
| 2 | Knockback ≤ 2,0 m | Test tự động |
| 3 | `ArcHitbox` loại trừ attacker | Test tự động |
| 4 | Chơi 3 phút thấy thích | 3/3 người thử nói "đã tay" |
| 5 | 1 sprite thử đạt 10/10 kiểm tra | [09 §12](09-NGHE-THUAT-VA-NHAN-DIEN.md) |
| 6 | Build < 5 phút | Đo |

### 4.3 Cổng P2 — Vertical Slice (quan trọng nhất)

| # | Điều kiện | Cách kiểm |
|---|---|---|
| 1 | Chơi hết 1 run 8–10 phút | Quan sát |
| 2 | Run không có lỗi chặn | 5 lần chơi liên tiếp |
| 3 | **7/10 người lạ muốn chơi tiếp** | Test với người ngoài |
| 4 | **5/10 người nói được 1 điểm khác biệt giữa 2 vũ khí** | Phỏng vấn |
| 5 | Boss gây cảm xúc (sợ/thích) | Quan sát |
| 6 | Không ai bị kẹt > 2 phút | Quan sát |

> Nếu cổng 3 hoặc 4 trượt → **quay lại P2**, không sang P3.

### 4.4 Cổng P3 — Combat Complete

| # | Điều kiện |
|---|---|
| 1 | 12 vũ khí chơi được, không vũ khí nào "vô dụng" |
| 2 | 5 người thử phân biệt được ≥ 8/12 vũ khí |
| 3 | Không vũ khí nào vượt 1,25× trung vị eDPS |
| 4 | Elite sống 8–15 s |
| 5 | Boss sống 90–150 s |
| 6 | Không có đòn địch nào không thể né |

### 4.5 Cổng P4 — Run Loop & Meta

| # | Điều kiện |
|---|---|
| 1 | Run hoàn chỉnh 25–35 phút |
| 2 | Chết → tái sinh → run mới không lỗi |
| 3 | Save/load đúng sau 20 lần chết |
| 4 | **5/10 người thử nhận ra thần đang giận mà không được nói** |
| 5 | Nghi Lễ Dâng hoạt động, giá ẩn không lộ |

> Cổng 4 là **khó nhất**. Nếu trượt, phải làm lại hệ thoại.

### 4.6 Cổng P5 — Content

| # | Điều kiện |
|---|---|
| 1 | Hai chương chơi hết được |
| 2 | Hai phe khác nhau thật (test: người chơi nói được 3 khác biệt) |
| 3 | 36 ban phước có ít nhất 5 build khác nhau |
| 4 | Không phòng nào kẹt |
| 5 | Thời gian 2 chương: 8–12 giờ |

### 4.7 Cổng P6 — Chapter III

| # | Điều kiện |
|---|---|
| 1 | Prototype third-person trông **chấp nhận được** (3/5 người không thấy lạ) |
| 2 | Không phá vỡ chương I–II (chạy lại test P5) |
| 3 | Điều khiển học được trong 60 giây |
| 4 | FPS ≥ 60 |

> Nếu cổng 1 trượt → **cắt chương III**, chuyển sang phương án "2.5D camera thấp".

### 4.8 Cổng P7 — Release

| # | Điều kiện |
|---|---|
| 1 | 60 FPS trên máy mục tiêu |
| 2 | 30 giờ chơi không lỗi chặn |
| 3 | Save không hỏng qua 50 lần |
| 4 | Store page có ≥ 5 ảnh + trailer |
| 5 | Build macOS chạy được trên Apple Silicon |
| 6 | EULA, credit, rating |

---

## 5. Đường găng (critical path)

```
Art ──────────────────────────────────────────────┐
  │                                                │
  └─ P1 (1 char) → P2 (3 chars) → P3 (6 chars) → P5 (all) ──→ P7
       │
Code ──┴─ P1 → P2 → P3 → P4 ──────────────────────┘
                        │
                        └─ P6 (nếu đủ nguồn lực)
```

**Art là đường găng.** Mọi thứ khác chờ art. Nếu art trễ 4 tuần, dự án trễ 4 tuần — **không thể bù bằng code**.

> **Kết luận chiến lược:** ưu tiên tuyển/giữ nghệ sĩ **trước** mọi thứ khác.

---

## 6. Phương án rút gọn — Early Access

Nếu 15 tháng là quá dài, có thể chia:

### EA 1.0 (mục tiêu ~9 tháng)

| Có | Không có |
|---|---|
| 1 phe (Sơn) | Phe Thủy |
| 2 chương | Chương III |
| 6 vũ khí | 12 vũ khí |
| 12 địch | 25 địch |
| 18 ban phước | 36 |
| 3 GEN | 6 |
| 8 phòng | 22 phòng |

**Cổng:** phải qua P2 + P3 + P4 với phạm vi rút gọn.

### EA 1.1 (+4 tháng)
- Thêm phe Thủy, 6 vũ khí còn lại, 18 ban phước.

### 1.0 (+4 tháng)
- Chương III, kết thúc 3, 6 GEN.

> Ưu: có doanh thu sớm, có phản hồi thật. Nhược: phải làm nội dung **đúng** ngay từ đầu vì không thể sửa cấu trúc.

---

## 7. Rủi ro theo giai đoạn

| Giai đoạn | Rủi ro chính | Xác suất | Tác động |
|---|---|---|---|
| P0 | Không chọn được nghệ sĩ | **Cao** | **Chặn toàn bộ** |
| P1 | Cảm giác đánh không đã | Trung bình | Cao |
| P2 | Người lạ không muốn chơi tiếp | Trung bình | **Chặn** |
| P3 | 12 vũ khí không đủ khác nhau | Trung bình | Cao |
| P4 | Thiên ân ẩn không hiểu được | **Cao** | Cao |
| P5 | Art trễ | **Cao** | Cao |
| P6 | Third-person trông sai | **Rất cao** | Trung bình (có thể cắt) |
| P7 | Lỗi save / hiệu năng | Trung bình | Cao |

---

## 8. Những gì **không** làm ở từng giai đoạn

| Giai đoạn | Cấm |
|---|---|
| P0 | Viết code sản phẩm; làm art chính thức; nâng cấp harness |
| P1 | Làm nội dung; làm UI đẹp; làm chương II |
| P2 | Thêm vũ khí/địch ngoài phạm vi §3; làm hub đầy đủ |
| P3 | Làm chương II; làm thiên ân |
| P4 | Làm chương III; làm thêm vũ khí |
| P5 | Làm chương III; làm multiplayer |
| P6 | Thêm cơ chế mới; đổi combat |
| P7 | Thêm nội dung mới |

---

## 9. Cách đo tiến độ

| Chỉ số | Đo thế nào | Tần suất |
|---|---|---|
| % art xong | file APPROVED / tổng cần | Hàng tuần |
| Số phút chơi được | Đo run hoàn chỉnh | Hàng tuần |
| Số lỗi chặn | Đếm | Hàng ngày |
| Thời gian build | Đo | Hàng tuần |
| FPS trung bình | Profiler | Hàng tuần |
| Số người thử nói "muốn chơi tiếp" | % qua test | Mỗi cổng |

> **Không** đo bằng "số dòng code" hay "số task xong". Đo bằng **thứ chơi được**.

---

## Lịch sử phiên bản

| 1.0 | 2026-11-17 | Tạo mới: 7 giai đoạn, 8 cổng, phương án EA | DeepSeek Harness |
