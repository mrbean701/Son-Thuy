# 06 — KẺ ĐỊCH VÀ BOSS

> Phiên bản 1.0 · 2026-11-17 · Nhãn: 🟨 ĐỀ XUẤT
> Địch Thủy Binh / Thủy Xạ / Thủy Xà / Thủy Tướng / Giao Long là 🟩 có trong `docs/GDD-v0.1.md` (bản nháp).

---

## 1. Nguyên tắc thiết kế địch

### ① Đọc được ở 64 px

🟩 Từ `docs/art/CANON.md`: *"mọi silhouette địch phải đọc được ở 64 px"*.

**Kiểm tra bắt buộc:** thu nhỏ sprite về 64×64, xoá màu, chỉ giữ đen/trắng. Nếu không nhận ra loại địch → thiết kế lại.

### ② Mỗi địch có **một** câu mô tả

Nếu không mô tả được trong một câu, nó là hai địch gộp lại.

> Ví dụ: *"Thủy Binh: lính giáo chậm, đi theo nhóm, chết thì đổ nước."*

### ③ Ba nấc kỹ năng

🟩 Yêu cầu gốc: *"địch có kỹ năng normal/elite/leader"*.

| Nấc | Số kỹ năng | Vai trò | Cách chết |
|---|---|---|---|
| **Thường** (`normal`) | 1–2 | Dạy cơ chế | Chết trong 1 combo |
| **Elite** (`elite`) | 3 (+1 biến thể) | Bài kiểm tra | 8–15 s |
| **Leader** (`leader`) | 4–5 | Miniboss | 40–70 s |
| **Boss** | 6–8 (3 pha) | Cao trào | 80–150 s |

**Luật:** elite **luôn** có ít nhất 1 kỹ năng mà địch thường cùng loại không có. Leader **luôn** có 1 kỹ năng thay đổi không gian (vùng, tường, sàn).

### ④ Không có địch "chỉ để chắn đường"

Mỗi địch phải đòi hỏi **một** hành động khác nhau từ người chơi. Nếu hai địch có cùng counterplay, cắt một.

### ⑤ Chết phải có hậu quả

Địch chết để lại: xác (va chạm nhẹ 1 s), nước/vụn đá, đôi khi một **vùng** (độc, lửa, trơn). Không địch nào "biến mất sạch".

---

## 2. Bộ biến thể — cách nhân nội dung mà không nhân art

Đây là **quyết định tiết kiệm chi phí quan trọng nhất** của hệ địch.

Mỗi **loại địch gốc** (`base`) có **5 biến thể** (`modifier`) dùng chung sprite, chỉ đổi màu + hiệu ứng + 1 kỹ năng.

| Modifier | Tên | Thay đổi | Dấu hiệu thị giác |
|---|---|---|---|
| `MOD-ARMOR` | Bọc Giáp | +80% máu, −30% tốc | Viền đồng quanh thân |
| `MOD-SWIFT` | Nhanh | +40% tốc, −25% máu | Vệt mờ sau lưng |
| `MOD-BURST` | Nổ | Chết gây 25 sát thương 2,5 m | Thân phồng, phát sáng |
| `MOD-SUMMON` | Triệu Hồi | Định kỳ gọi 1 địch yếu (tối đa 2) | Vòng tròn dưới chân |
| `MOD-SHIELD` | Khiên | Miễn nhiễm 3 đòn đầu, hồi 6 s | Màng chắn mờ phía trước |

**Kết quả:** 6 loại gốc × 5 biến thể = **30 biến thể** với **6 bộ sprite**.

> ⚠️ **Giới hạn:** biến thể `MOD-ARMOR` và `MOD-SHIELD` **không** áp dụng cho địch đã có giáp. Không cộng dồn hai lần.

### 2.1 Bảng áp dụng

| Địch gốc | ARMOR | SWIFT | BURST | SUMMON | SHIELD |
|---|---|---|---|---|---|
| Thủy Binh | ✅ | ✅ | ✅ | ❌ | ✅ |
| Thủy Xạ | ❌ | ✅ | ✅ | ✅ | ✅ |
| Thủy Xà | ✅ | ✅ | ❌ | ❌ | ❌ |
| Bọt Nước | ❌ | ✅ | — (đã nổ) | ❌ | ❌ |
| Người Chết Đuối | ✅ | ❌ | ❌ | ✅ | ❌ |
| Cá Sấu Đá | ✅ | ❌ | ❌ | ❌ | ✅ |

---

## 3. Địch PHE THỦY (`ENM-W-*`)

Đây là địch người chơi phe **Sơn** đánh ở chương I.

### `ENM-W-01` — Thủy Binh 🟩

| Trường | Giá trị |
|---|---|
| **Một câu** | Lính giáo nước chậm, đi theo nhóm ba, chết thì đổ nước. |
| Máu | 40 |
| Tốc | 3,2 m/s |
| Sát thương | 8 |
| Poise | 10 |
| Tầm | 1,6 m |
| Giá ngân sách | 3 |
| **Kỹ năng 1** — Đâm | Telegraph 300 ms (giơ giáo). Đâm 1,8 m, 8 sát thương. Hồi 1,6 s. |
| **Kỹ năng 2** — Tụ Hàng (elite) | Khi có ≥2 Thủy Binh trong 6 m, +20% tốc và +15% sát thương. |
| **Counterplay** | Né sang ngang, đánh từ phía sau. Chúng không quay nhanh (0,5 s). |
| **Chết** | Đổ vũng nước 1,5 m, 3 s, làm chậm 20%. |

### `ENM-W-02` — Thủy Xạ 🟩

| Trường | Giá trị |
|---|---|
| **Một câu** | Cung thủ nước, giữ khoảng cách, chết nếu bị áp sát. |
| Máu | 26 |
| Tốc | 3,8 m/s |
| Sát thương | 12 |
| Poise | 6 |
| Tầm | 9 m (bắn), 2 m (bỏ chạy) |
| Giá ngân sách | 4 |
| **Kỹ năng 1** — Bắn Nước | Telegraph 400 ms (kéo dây). Đạn 12 m/s, 12 sát thương. Hồi 1,4 s. |
| **Kỹ năng 2** — Lùi | Khi người chơi < 4 m, lùi 3 m trong 0,4 s. Hồi 3 s. |
| **Điểm yếu chí tử** | **Vùng chết 4–5 m** — vừa ngoài tầm bắn ngắn nhất, vừa ngoài tầm lùi. Đứng ở đó thì nó không làm gì. 🟩 Đã ghi nhận trong `docs/CONSISTENCY-REVIEW.md`. |
| **Counterplay** | Áp sát hoặc đứng vùng chết. |
| **Chết** | Vỡ thành 3 giọt nước, không để lại gì. |

### `ENM-W-03` — Thủy Xà 🟩

| Trường | Giá trị |
|---|---|
| **Một câu** | Rắn nước phục kích, lao một lần rất xa, chậm hồi. |
| Máu | 30 |
| Tốc | 4,5 m/s |
| Sát thương | 14 |
| Poise | 8 |
| Tầm | 5 m (lao) |
| Giá ngân sách | 4 |
| **Kỹ năng 1** — Phục Kích | Ẩn dưới nước, không hiện. Khi người chơi vào 5 m: telegraph 350 ms (gợn nước), lao 6 m, 14 sát thương + độc 3/giây trong 4 s. |
| **Kỹ năng 2** — Trườn | Sau khi lao, chậm 1,2 s (recover). Đây là cửa sổ để đánh. |
| **Counterplay** | Nhìn gợn nước. Sau khi lao, đánh ngay. |
| **Chết** | Rụng vảy, để lại 1 vũng độc 1 m. |

### `ENM-W-04` — Bọt Nước

| Trường | Giá trị |
|---|---|
| **Một câu** | Quả bong bóng biết đi, nổ khi chạm, không đuổi kịp. |
| Máu | 8 |
| Tốc | 2,6 m/s |
| Sát thương | 25 (nổ) |
| Poise | 2 |
| Tầm | chạm |
| Giá ngân sách | 1 |
| **Kỹ năng 1** — Nổ | Khi chạm người chơi hoặc sau 6 s: telegraph 250 ms (phồng), nổ 2,5 m, 25 sát thương. |
| **Counterplay** | Đánh từ xa. Không đáng dùng combo. |
| **Chết** | Nổ. Không để lại gì. |

### `ENM-W-05` — Người Chết Đuối

| Trường | Giá trị |
|---|---|
| **Một câu** | Xác người bò bằng tay, chậm, túm lấy người chơi, không buông. |
| Máu | 60 |
| Tốc | 2,2 m/s |
| Sát thương | 6/giây (khi túm) |
| Poise | 14 |
| Tầm | 1,2 m |
| Giá ngân sách | 4 |
| **Kỹ năng 1** — Túm | Telegraph 500 ms (vươn tay). Trúng thì giữ người chơi 1,0 s, 6 sát thương/giây. |
| **Kỹ năng 2** — Không Buông | Khi máu < 30%, tốc +50%, không bị knockback. |
| **Counterplay** | Đừng để bị túm. Poise cao nên cần 3 đòn thường mới choáng. |
| **Chết** | Tan thành nước đen, để lại **vết** 2 m làm chậm 30% trong 5 s. |

### `ENM-W-06` — Cá Sấu Đá

| Trường | Giá trị |
|---|---|
| **Một câu** | Khối đá có cá sấu bên trong, húc một lần rất đau, rất chậm. |
| Máu | 90 |
| Tốc | 2,0 m/s |
| Sát thương | 22 |
| Poise | 30 |
| Tầm | 4 m (húc) |
| Giá ngân sách | 6 |
| **Kỹ năng 1** — Húc | Telegraph 600 ms (lùi lại), lao 5 m, 22 sát thương, knockback 3 m. Hồi 3 s. |
| **Counterplay** | Né ngang, đánh hông. Không đánh trực diện (poise cao). |
| **Chết** | Vỡ đá, lộ xương cá sấu — có thể nhặt (1 nguyên hồn, 30%). |

### 3.1 Elite phe Thủy

#### `ENM-W-E1` — Thủy Tướng 🟩

| Trường | Giá trị |
|---|---|
| **Một câu** | Sĩ quan nước, có hào quang buff lính, có hai lớp giáp. |
| Máu | 220 |
| Tốc | 3,4 m/s |
| Sát thương | 14 |
| Poise | 45 |
| Tầm | 2,0 m |
| Giá ngân sách | 14 |
| **Kỹ năng 1** — Chém Ba Nhịp | Telegraph 350 ms. 3 nhát, 14/14/22. |
| **Kỹ năng 2** — Hào Quang | Mọi địch Thủy trong 8 m: +15% sát thương, +10% tốc. |
| **Kỹ năng 3** — Lớp Nước | Khi máu < 50%: tạo màng chắn hấp thụ 60 sát thương, 5 s. |
| **Kỹ năng 4** (biến thể) | Theo `MOD-*`. |
| **Counterplay** | Giết lính trước (hào quang yếu đi). Phá màng bằng finisher. |

#### `ENM-W-E2` — Sứ Giả Vỏ

| Trường | Giá trị |
|---|---|
| **Một câu** | Kẻ mang vỏ ốc khổng lồ, triệu hồi Bọt Nước, không tự đánh. |
| Máu | 160 |
| Tốc | 2,4 m/s |
| Sát thương | 0 |
| Poise | 40 |
| Giá ngân sách | 12 |
| **Kỹ năng 1** — Triệu Hồi | Mỗi 4 s gọi 2 Bọt Nước (tối đa 6). |
| **Kỹ năng 2** — Rút Vỏ | Khi bị đánh 3 lần trong 2 s, rút vào vỏ, miễn nhiễm 2 s, hồi 5% máu. |
| **Counterplay** | Burst nhanh hoặc bỏ qua (giết Bọt trước). |

### 3.2 Leader phe Thủy

#### `ENM-W-L1` — Thủy Vương

| Trường | Giá trị |
|---|---|
| **Một câu** | Vua của vùng ngập, đổi hình dạng giữa nước và người, không bao giờ đứng yên. |
| Máu | 520 |
| Tốc | 4,0 m/s |
| Sát thương | 18 |
| Poise | 60 |
| Giá ngân sách | 30 |
| **Kỹ năng 1** — Sóng Cuốn | Telegraph 500 ms. Sóng 8 m rộng, 18 sát thương, đẩy lùi 2 m. |
| **Kỹ năng 2** — Tan Vào Nước | Biến mất 1,5 s, xuất hiện sau lưng người chơi. |
| **Kỹ năng 3** — Mưa Đá | 6 giọt nước rơi theo cột, mỗi 10 sát thương. |
| **Kỹ năng 4** — Gọi Triều | Nước dâng 1,5 m trong 6 s — người chơi bị Ngạt nếu không lên bệ. **Đây là kỹ năng thay đổi không gian.** |
| **Counterplay** | Giữ bệ cao. Đánh khi hắn ở dạng người (sau Tan Vào Nước). |

---

## 4. Địch PHE SƠN (`ENM-S-*`)

Đây là địch người chơi phe **Thủy** đánh ở chương II.

### `ENM-S-01` — Sơn Binh

| Trường | Giá trị |
|---|---|
| **Một câu** | Lính khiên–giáo, chậm, phải đánh vòng qua khiên. |
| Máu | 50 |
| Tốc | 2,8 m/s |
| Sát thương | 9 |
| Poise | 16 |
| Tầm | 1,8 m |
| Giá ngân sách | 3 |
| **Kỹ năng 1** — Đâm Sau Khiên | Telegraph 350 ms. Đâm 2 m, 9 sát thương. |
| **Kỹ năng 2** — Chắn | Giơ khiên khi người chơi ở trước mặt, giảm 70% sát thương trực diện. |
| **Counterplay** | Đánh hông/sau. Kỹ năng vũ khí có AoE. |

### `ENM-S-02` — Thạch Vệ

| Trường | Giá trị |
|---|---|
| **Một câu** | Tượng đá biết đi, poise cực cao, chỉ choáng khi trúng đầu. |
| Máu | 110 |
| Tốc | 1,8 m/s |
| Sát thương | 20 |
| Poise | 50 |
| Giá ngân sách | 7 |
| **Kỹ năng 1** — Đấm Đất | Telegraph 700 ms. Sóng đất 3 m, 20 sát thương. |
| **Kỹ năng 2** — Đầu Yếu | Đánh trúng đầu (trên 1,8 m) gây poise ×3. |
| **Counterplay** | Vũ khí tầm cao (giáo, liềm). Nhảy? — **không**, game không có nhảy. Dùng kỹ năng đánh cao. |

> ⚠️ Không có nhảy → "đánh đầu" phải hiểu là vùng hitbox cao. Cần hitbox phân tầng.

### `ENM-S-03` — Mộc Yêu

| Trường | Giá trị |
|---|---|
| **Một câu** | Cây tre biết đi, bắn rễ từ xa, không di chuyển nhiều. |
| Máu | 70 |
| Tốc | 1,5 m/s |
| Sát thương | 11 |
| Poise | 20 |
| Giá ngân sách | 5 |
| **Kỹ năng 1** — Rễ Trồi | Telegraph 450 ms (đất gợn). 3 rễ trồi ở vị trí người chơi, 11 sát thương mỗi rễ. |
| **Kỹ năng 2** — Bám Rễ | Khi máu < 40%: bất động, hồi 5 máu/giây. Phải burst. |
| **Counterplay** | Di chuyển liên tục. Burst khi nó bám rễ. |

### `ENM-S-04` — Chim Đá

| Trường | Giá trị |
|---|---|
| **Một câu** | Chim làm bằng đá, lượn trên đầu, bổ nhào một lần. |
| Máu | 24 |
| Tốc | 6,0 m/s (bay) |
| Sát thương | 13 |
| Poise | 4 |
| Giá ngân sách | 3 |
| **Kỹ năng 1** — Bổ Nhào | Telegraph 400 ms (kêu + nghiêng cánh). Bổ 3 m, 13 sát thương. |
| **Kỹ năng 2** — Lượn | Bay vòng 4 m, không thể đánh trúng trừ khi dùng AoE/đánh cao. |
| **Counterplay** | Đợi nó bổ nhào rồi đánh. Vũ khí AoE tốt hơn. |

### `ENM-S-05` — Hổ Đá

| Trường | Giá trị |
|---|---|
| **Một câu** | Hổ đá phục kích, vồ một lần rất nhanh, rồi chậm. |
| Máu | 80 |
| Tốc | 3,0 m/s (chậm), 9 m/s (vồ) |
| Sát thương | 24 |
| Poise | 25 |
| Giá ngân sách | 6 |
| **Kỹ năng 1** — Vồ | Telegraph 300 ms (hạ thấp người). Vồ 6 m trong 0,3 s, 24 sát thương. |
| **Kỹ năng 2** — Gầm | Sau khi vồ trượt: gầm 0,8 s (recover). Cửa sổ đánh. |
| **Counterplay** | Dash sang ngang đúng lúc. |

### `ENM-S-06` — Thợ Đục

| Trường | Giá trị |
|---|---|
| **Một câu** | Thợ đá đặt bẫy, không đánh trực diện, chạy trốn. |
| Máu | 34 |
| Tốc | 4,2 m/s |
| Sát thương | 0 (bẫy 18) |
| Poise | 6 |
| Giá ngân sách | 4 |
| **Kỹ năng 1** — Đặt Bẫy | Đặt 1 bẫy đá (telegraph 800 ms, thấy được). Chạm: 18 sát thương. |
| **Kỹ năng 2** — Chạy | Khi người chơi < 3 m, chạy 5 m. Hồi 2,5 s. |
| **Counterplay** | Đuổi theo, hoặc bỏ qua (bẫy vô hại nếu biết). |

### 4.1 Elite phe Sơn

#### `ENM-S-E1` — Sơn Tướng

| Trường | Giá trị |
|---|---|
| Máu | 260 |
| Tốc | 3,0 m/s |
| Sát thương | 18 |
| Poise | 55 |
| **Kỹ năng 1** — Ba Nhát Rìu | 3 nhát, 18/18/28. |
| **Kỹ năng 2** — Đất Dựng | Dựng cột đá 3 m chặn đường, tồn tại 8 s. **Thay đổi không gian.** |
| **Kỹ năng 3** — Hiệu Lệnh | Mọi Sơn Binh trong 10 m +20% giáp. |

#### `ENM-S-E2` — Tượng Đá Biết Đi

| Trường | Giá trị |
|---|---|
| Máu | 340 |
| Tốc | 1,6 m/s |
| Poise | 80 (không choáng) |
| **Kỹ năng 1** — Nghiền | Đè bẹp 2,5 m, 30 sát thương, telegraph 900 ms. |
| **Kỹ năng 2** — Vỡ | Khi máu < 25%: tự vỡ thành 4 mảnh, mỗi mảnh 12 sát thương khi chạm. |
| **Counterplay** | Đánh từ xa. Không đứng gần khi máu thấp. |

### 4.2 Leader phe Sơn

#### `ENM-S-L1` — Sơn Vương

| Trường | Giá trị |
|---|---|
| Máu | 600 |
| Tốc | 2,6 m/s |
| Sát thương | 24 |
| Poise | 90 |
| **Kỹ năng 1** — Rìu Đá | Quét 3 m, 24 sát thương. |
| **Kỹ năng 2** — Nâng Đất | Nâng một vùng 4 m lên 1,5 m — người chơi trượt, địch Thủy không vào được. |
| **Kỹ năng 3** — Mưa Đá | 8 tảng đá rơi, mỗi 14 sát thương. |
| **Kỹ năng 4** — Bia Con | Triệu hồi 1 bia nhỏ, hồi 20 máu/giây cho hắn. Phải phá bia trước. |

---

## 5. Địch trung lập (`ENM-N-*`) — Chương III

Đây là địch **không thuộc phe nào**, sinh ra từ lời thề gãy.

### `ENM-N-01` — Kẻ Không Tên

| Trường | Giá trị |
|---|---|
| **Một câu** | Hình người mờ, bắt chước đòn cuối người chơi vừa dùng. |
| Máu | 60 |
| Tốc | 4,2 m/s |
| Poise | 12 |
| **Kỹ năng 1** — Bắt Chước | Sao chép đòn cuối của người chơi, gây 70% sát thương. |
| **Kỹ năng 2** — Nhoè | Chuyển động mờ như cờ lau (🟩 theo §5.7 file 03) — khó đọc telegraph. |
| **Counterplay** | Đổi vũ khí/đòn liên tục. Đừng dùng finisher liên tục. |

> Kẻ Không Tên là **bài kiểm tra sự đa dạng đòn đánh** của người chơi. Nếu họ chỉ spam một đòn, nó sẽ phản lại.

### `ENM-N-02` — Mảnh Vỡ

| Trường | Giá trị |
|---|---|
| Máu | 18 |
| Tốc | 5,0 m/s (bay) |
| Sát thương | 9 |
| **Kỹ năng 1** — Cắt | Bay theo đường thẳng, cắt 9 sát thương. |
| **Counterplay** | Di chuyển. Rất yếu. |

### `ENM-N-03` — Bóng Thế Hệ

| Trường | Giá trị |
|---|---|
| **Một câu** | Bản sao thân xác **bạn đã chết** trong ván này. |
| Máu | 50% máu tối đa của thân xác đó |
| Sát thương | 60% |
| **Kỹ năng** | Đúng bộ kỹ năng của thân xác đó (vũ khí + kỹ năng thần nếu có). |
| **Counterplay** | Người chơi đã biết moveset này — vì là của chính họ. |

> Đây là địch **kể chuyện bằng cơ chế**: mỗi lần chết, bạn tạo ra một kẻ thù mới cho chương III.

---

## 6. Boss

### 6.1 `BOS-W-01` — Giao Long 🟩

**Chương I** · 3 pha · Máu 1.400 · Poise 120 (không choáng)

| Pha | Máu | Hành vi | Kỹ năng |
|---|---|---|---|
| **1** — Dưới nước | 100–67% | Bơi vòng, chỉ lộ đầu | **Đớp** (telegraph 500 ms, 30 sát thương), **Sóng Đuôi** (quét 180°, 24) |
| **2** — Lên bờ | 67–33% | Đi bộ, chậm, tấn công gần | **Húc** (lao 6 m, 36), **Phun Nước** (nón 90°, 6 m, 20) |
| **3** — Cuồng | 33–0% | Nhanh, mất kiểm soát | **Xoáy** (quay 2 s, 15/0,3 s), **Gầm** (choáng nếu người chơi gần) |

**Cơ chế đặc trưng — "Đổi Tầng":**
Khi chuyển pha, Giao Long **phá sàn** — một phần sàn đấu bị ngập. Người chơi phải di chuyển lên phần khô. Mỗi pha có một vùng ngập khác nhau, tạo ra **đấu trường thay đổi**.

**Điểm yếu:** mắt (chỉ ở pha 1 và 2), vết thương ở cổ (pha 3).

**Thời lượng mục tiêu:** 90–120 s.

**Nhạc:** trống đồng tăng dần; pha 3 có thêm chiêng.

---

### 6.2 `BOS-W-02` — Người Giữ Trống

**Chương II** · 3 pha · Máu 1.800 · Poise 100

Đây là **boss nhịp** — toàn bộ trận đánh chạy trên một nhịp trống.

| Pha | Hành vi | Cơ chế nhịp |
|---|---|---|
| **1** — Nhịp 4/4 | Đánh trống mỗi 1,0 s. Mỗi nhịp, một vùng sàn phát sáng. | Người chơi phải **đứng vào vùng sáng** trước nhịp tiếp theo, hoặc nhận 15 sát thương. |
| **2** — Nhịp 3/4 | Nhịp nhanh 0,75 s, vùng sáng **di chuyển**. | Phải chạy theo. |
| **3** — Nhịp vỡ | Không còn nhịp đều. Trống đánh **ngẫu nhiên** nhưng có 2 nhịp "an toàn" mỗi 8 nhịp. | Phải đọc bằng mắt (vùng sáng nhấp nháy). |

**Kỹ năng:**
- **Sóng Âm** — nón 120°, 8 m, 22 sát thương.
- **Trống Gọi** — triệu hồi 2 Người Chết Đuối.
- **Vỡ Trống** (pha 3, một lần) — toàn sàn 30 sát thương, phải đứng trên bệ.

**Điều đặc biệt:** Người Giữ Trống **không tấn công trực tiếp nhiều**. Hắn điều khiển **không gian**. Người chơi chết vì đứng sai chỗ, không vì bị đánh.

**Thời lượng mục tiêu:** 100–140 s.

> ⚠️ Rủi ro: cơ chế nhịp dễ gây ức chế nếu không rõ ràng. Cần **hai** tín hiệu (sáng + âm thanh) cho mỗi nhịp.

---

### 6.3 `BOS-N-M1` — Bóng Của Ngươi (miniboss chương III)

**Máu:** 100% máu tối đa người chơi hiện tại.

Bản sao **hoàn hảo** của người chơi: cùng vũ khí, cùng ban phước, cùng thân xác. AI dùng đúng moveset.

**Cơ chế:** nó **học** trong trận. Mỗi lần người chơi dùng một đòn 3 lần, nó bắt đầu dùng đòn đó.

**Cách thắng:** không phải giết. Là **làm nó bắt chước sai** — dụ nó dùng đòn vào tường/bẫy 3 lần.

**Phần thưởng:** một ban phước **của chính nó** (người chơi chọn 1 trong 3).

> Đây là trận đấu **tự soi gương**. Chủ đề: "bạn là kẻ thù của chính mình".

---

### 6.4 `BOS-N-01` — Lời Thề (boss cuối)

**Máu:** không có thanh máu. Có **3 dòng khắc**.

| Pha | Hành động của boss | Người chơi phải làm gì |
|---|---|---|
| **1 — Thừa Nhận** | Tấn công liên tục, không ngừng | **Đứng yên 10 s** trong khi bị đánh, không né, không đánh. Nếu né → pha reset. |
| **2 — Từ Chối** | Hiện thân xác cũ của người chơi, tấn công bằng đúng moveset | **Không dùng kỹ năng thần** (`Q`) suốt pha. Nếu dùng → pha reset. |
| **3 — Chọn** | Không tấn công. Ba lối mở ra. | Đi vào một trong ba lối = chọn kết thúc. |

**Chi tiết pha 1:** đây là bài kiểm tra **chịu đựng**. Boss đánh 12 sát thương mỗi 0,6 s. Người chơi có 100 máu → sống được ~5 s nếu đứng yên. **Không đủ 10 s.**

→ Phải dùng **ban phước hồi máu** hoặc **khiên**. Đây là lý do hệ ban phước tồn tại.

**Chi tiết pha 2:** thân xác cũ dùng đúng vũ khí người chơi đã dùng. Nếu người chơi chưa bao giờ dùng kỹ năng thần, pha này dễ. Nếu đã dùng, pha này khó. **Trừng phạt thói quen.**

**Chi tiết pha 3:** ba lối = ba kết thúc ([02 §8](02-COT-TRUYEN-VA-BA-CHUONG.md)).

> **Không có "máu boss".** Đây là quyết định thiết kế lớn: trận cuối **không thể thắng bằng sát thương**. Rủi ro cao — cần test kỹ. Phương án dự phòng: thêm thanh "Độ Bền Của Lời Thề" giảm khi người chơi sống sót, để có phản hồi thị giác.

---

## 7. Ngân sách địch

Mỗi phòng có ngân sách:

```
ngân sách = 12 + (3 × chỉ_số_phòng)
```

| Phòng | Ngân sách | Ví dụ bố cục |
|---|---|---|
| 1 | 15 | 3 Thủy Binh (9) + 2 Bọt (2) = 11 |
| 3 | 21 | 4 Thủy Binh (12) + 2 Thủy Xạ (8) = 20 |
| 6 | 30 | 5 Thủy Binh (15) + 2 Thủy Xà (8) + 1 Cá Sấu (6) = 29 |
| 8 | 36 | 4 Thủy Binh (12) + 2 Thủy Xạ (8) + 1 Thủy Tướng (14) = 34 |

**Luật:**
- Không bao giờ vượt ngân sách quá **15%**.
- Không bao giờ có **quá 7** thực thể cùng lúc trên màn hình (kể cả triệu hồi).
- Elite chiếm **≥ 40%** ngân sách của phòng elite.

---

## 8. Bảng tra nhanh toàn bộ địch

| ID | Tên | Phe | Máu | Giá | Vai |
|---|---|---|---|---|---|
| `ENM-W-01` | Thủy Binh | Thủy | 40 | 3 | Lính đông |
| `ENM-W-02` | Thủy Xạ | Thủy | 26 | 4 | Bắn xa |
| `ENM-W-03` | Thủy Xà | Thủy | 30 | 4 | Phục kích |
| `ENM-W-04` | Bọt Nước | Thủy | 8 | 1 | Nổ |
| `ENM-W-05` | Người Chết Đuối | Thủy | 60 | 4 | Túm |
| `ENM-W-06` | Cá Sấu Đá | Thủy | 90 | 6 | Húc |
| `ENM-W-E1` | Thủy Tướng | Thủy | 220 | 14 | Elite buff |
| `ENM-W-E2` | Sứ Giả Vỏ | Thủy | 160 | 12 | Elite triệu hồi |
| `ENM-W-L1` | Thủy Vương | Thủy | 520 | 30 | Leader |
| `ENM-S-01` | Sơn Binh | Sơn | 50 | 3 | Lính khiên |
| `ENM-S-02` | Thạch Vệ | Sơn | 110 | 7 | Tank |
| `ENM-S-03` | Mộc Yêu | Sơn | 70 | 5 | Bắn rễ |
| `ENM-S-04` | Chim Đá | Sơn | 24 | 3 | Bay |
| `ENM-S-05` | Hổ Đá | Sơn | 80 | 6 | Vồ |
| `ENM-S-06` | Thợ Đục | Sơn | 34 | 4 | Bẫy |
| `ENM-S-E1` | Sơn Tướng | Sơn | 260 | 14 | Elite |
| `ENM-S-E2` | Tượng Đá | Sơn | 340 | 16 | Elite tank |
| `ENM-S-L1` | Sơn Vương | Sơn | 600 | 30 | Leader |
| `ENM-N-01` | Kẻ Không Tên | Trung lập | 60 | 5 | Bắt chước |
| `ENM-N-02` | Mảnh Vỡ | Trung lập | 18 | 1 | Bay |
| `ENM-N-03` | Bóng Thế Hệ | Trung lập | 50% | 10 | Bản sao |
| `BOS-W-01` | Giao Long | Thủy | 1.400 | — | Boss I |
| `BOS-W-02` | Người Giữ Trống | Thủy | 1.800 | — | Boss II |
| `BOS-N-M1` | Bóng Của Ngươi | Trung lập | 100% | — | Miniboss III |
| `BOS-N-01` | Lời Thề | Trung lập | — | — | Boss cuối |

**Tổng art cần:** 21 loại địch + 4 boss = 25 bộ sprite × 8 hướng. Đây là **khối lượng lớn nhất của dự án** — xem [09 §7](09-NGHE-THUAT-VA-NHAN-DIEN.md).

---

## 9. Những sai lầm phải tránh

| ❌ | Vì sao |
|---|---|
| Địch bắn không telegraph | Người chơi thấy bất công |
| Elite chỉ là "địch thường ×3 máu" | Không tạo bài kiểm tra |
| Leader không đổi không gian | Không khác elite |
| Boss có giai đoạn bất tử dài | Chán |
| Địch đông quá 7 | Rối mắt, tụt FPS |
| Địch tự hồi máu không giới hạn | Kéo dài trận vô nghĩa |
| Địch chết không để lại gì | Không có phản hồi |
| Mọi địch cùng tốc độ | Không có nhịp |

---

## Lịch sử phiên bản

| 1.0 | 2026-11-17 | Tạo mới: 21 địch + 4 boss, hệ biến thể, ngân sách | DeepSeek Harness |
