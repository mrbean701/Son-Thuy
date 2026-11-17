# 01 — TẦM NHÌN VÀ ĐỊNH VỊ

> Phiên bản 1.0 · 2026-11-17 · Nhãn tổng: 🟨 ĐỀ XUẤT (trừ mục ghi 🟩)

---

## 1. Logline

> Một linh hồn không thể chết đứng giữa cuộc chiến Núi – Nước kéo dài hàng nghìn năm, mỗi lần gục ngã lại hoá thân vào một thân xác thuộc một thế hệ con người mới, và phải quyết định: tiếp tục giữ lời thề của thần linh, hay đứng về phía kẻ đã phá vỡ nó.

---

## 2. Bốn trụ cột thiết kế

Mỗi quyết định về sau phải phục vụ ít nhất một trụ cột. Nếu phục vụ **không** trụ cột nào → cắt.

### Trụ cột 1 — Sắc đá và sắc nước, hai cách chơi khác nhau thật sự

Không phải "đổi màu palette". Phe Sơn **chậm, nặng, cam kết**; phe Thủy **nhanh, trượt, đổi hình**. Cùng một hạt nhân chiến đấu (D-011, D-015) nhưng:
- Cửa sổ cam kết: đòn Sơn có startup dài, bù lại poise cao; đòn Thủy startup ngắn, bù lại recover dài và dễ bị ngắt.
- Tài nguyên: Sơn tích **Thạch Lực** (đánh càng lâu càng mạnh nhưng không thể huỷ đòn); Thủy tích **Triều Lực** (càng lâu càng nhanh nhưng thanh triều tụt nếu đứng yên).
- Hình dạng hitbox: Sơn dùng cung rộng; Thủy dùng cung hẹp dài hoặc nhiều cung nhỏ nối tiếp.

🟨 ĐỀ XUẤT. Hệ quả kỹ thuật: hai `ICombatModifier` khác nhau, cùng một `ArcHitbox`.

### Trụ cột 2 — Lời thề là hệ thống, không phải phông nền

Mọi thứ người chơi làm đều là **một khoản ghi vào sổ thề**. Chết, giết, nhận ban phước, từ chối nguyền rủa, nói chuyện với thần — đều ghi. Hệ quả:
- Không có "lựa chọn đạo đức" dạng hộp thoại đơn lẻ. Lựa chọn là **tích luỹ**.
- Thần linh không bao giờ nói "ngươi đã phản bội". Họ nói vòng vo, đổi giọng, ngừng trả lời. Đó là toàn bộ hệ thiên ân ẩn — chi tiết ở [07](07-HE-THONG-TANG-TIEN.md).
- Kết thúc không phải "giết boss". Kết thúc là **trạng thái của lời thề**.

### Trụ cột 3 — Đông Sơn là ngôn ngữ thị giác, không phải hoạ tiết dán ngoài

Trống đồng không xuất hiện như "decal trang trí". Nó là **cấu trúc**:
- Vành tròn đồng tâm → bố cục phòng (đấu trường tròn, boss arena đồng tâm).
- Sao 14 cánh → họng boss, cửa chuyển cảnh, ấn ký kỹ năng.
- Chim bay / hươu chạy / thuyền chiến → hình dạng kẻ địch và chuyển động.
- Quy tắc "răng cưa HOẶC răng lược, không bao giờ lẫn" → **luật thiết kế**: một vùng không bao giờ trộn hai motif. Xem [03 §6](03-THE-GIOI-VA-THUAN-THUYET.md).

🟩 Phần "Đông Sơn là nguồn" đã có trong `Son_Thuy_Tong_Hop.md`. 🟨 Phần "áp dụng thành luật cấu trúc" là đề xuất của tài liệu này.

### Trụ cột 4 — Chết là nội dung, không phải hình phạt

Mỗi lần chết:
- Đổi thân xác (thế hệ mới, archetype cơ thể mới).
- Giữ đồ, mất kỹ năng thần.
- Mở một **mẩu ký ức** mới của thế hệ trước.
- Thần bảo trợ **nhớ** lần chết đó và sẽ nhắc lại.

🟩 Chết–tái sinh là yêu cầu gốc. 🟨 Phần "mẩu ký ức" là đề xuất để biến chết thành phần thưởng tự sự.

---

## 3. Định vị thể loại

**Thể loại:** Action roguelite 2.5D, run-based, có meta-progression, camera 3/4.

🟩 Theo `Son_Thuy_Tong_Hop.md`: "action roguelike 2.5D kiểu Hades, góc nhìn top-down chéo 3/4".

### Ba so sánh — lấy gì, bỏ gì

| Tựa | Lấy | **Không** lấy |
|---|---|---|
| **Hades** | Nhịp run ngắn, phòng nối phòng, thần hộ mệnh can thiệp giữa run, hội thoại lặp lại có biến đổi | Cấu trúc "chạy trốn khỏi địa ngục"; không copy bố cục 4 tầng |
| **Dead Cells** | Cảm giác đánh nặng, weapon variety, tính "thử lại ngay" | Meta-progression dạng mở khoá vĩnh viễn theo điểm; Sơn Thủy dùng nguyên hồn có đánh đổi |
| **Warhammer 40K: Darktide / Space Marine 2** | Quy mô, không khí "chiến tranh vũ trụ", chapter III chuyển sang third-person | Bắn súng, grimdark thuần Âu, cấu trúc squad-based |

### Điều **không** làm — để giữ bản sắc

- ❌ Không làm souls-like (không stamina bar, không roll-iframe chính xác từng frame).
- ❌ Không làm bullet-hell (mật độ đạn thấp hơn Hades).
- ❌ Không làm open-world (map thủ công, tuyến tính có nhánh).
- ❌ Không làm game "giáo dục văn hoá" (không có màn hình thuyết minh di sản).
- ❌ Không làm multiplayer ở v1.0.

---

## 4. Đối tượng người chơi

### Chính: người chơi action-roguelite đã quen thể loại

- Đã chơi Hades / Dead Cells / Ravenswatch / Curse of the Dead Gods.
- Kỳ vọng: run 25–40 phút, chết có lý do rõ ràng, meta-progression đọc được.
- Họ **không** cần biết truyền thuyết Việt Nam để chơi. Đây là ràng buộc thiết kế cứng: **lore phải là phần thưởng, không phải rào cản**.

### Phụ: người chơi Việt Nam tò mò về văn hoá bản địa

- Nhận ra ngay Tản Viên, Thủy Tinh, Thánh Gióng.
- Kỳ vọng: chi tiết đúng, không "Tàu hoá", không nhại.
- Ràng buộc: **không được sai lệch chi tiết văn hoá có thể kiểm chứng** (xem [03](03-THE-GIOI-VA-THUAN-THUYET.md)).

### Không nhắm tới

- Trẻ em dưới 12 (bạo lực máu, chủ đề thề ước/phản bội).
- Người chơi competitive PvP.

---

## 5. USP — ba câu bán hàng

1. **"Hai phe, hai cảm giác chiến đấu hoàn toàn khác nhau, cùng một hạt nhân."** — Người chơi chơi lại game hai lần và thấy hai game.
2. **"Thần linh không nói cho bạn biết họ đang nghĩ gì."** — Hệ thiên ân ẩn: phần thưởng và hình phạt đến từ giọng điệu, không từ thanh tiến trình.
3. **"Chết không phải là thua — chết là đổi thế hệ."** — Mỗi lần chết là một con người mới, một cơ thể mới, một mẩu ký ức mới.

---

## 6. Quy mô mục tiêu (🟨 ĐỀ XUẤT cho v1.0)

| Hạng mục | Mục tiêu v1.0 | Ghi chú |
|---|---|---|
| Thời lượng một run | 28–40 phút | Cùng tầm Hades (20–40) |
| Số chương | 3 | Chương III là nội dung "endgame", xem cổng ở [14](14-LO-TRINH-PHAT-TRIEN.md) |
| Số phòng/chương | 9–12 phòng có tác giả | Không sinh ngẫu nhiên |
| Số kẻ địch | 12 thường + 6 elite + 3 boss | Hai phe × (5 thường + 3 elite) + 3 boss chung |
| Số vũ khí | 12 (6 Sơn + 6 Thủy) | 🟩 yêu cầu chủ dự án |
| Số ban phước | 36–48 | Đủ để mỗi run có bộ khác nhau |
| Số nguyền rủa | 12–16 | |
| Số thần | 9–12 | Trong đó 2 bảo trợ + 7–10 phụ |
| Số thế hệ avatar | 6 archetype cơ thể | 🟩 yêu cầu "randomized body archetypes" |
| Thời gian phát triển tới v1.0 | Không cam kết | Phụ thuộc nghệ sĩ — xem [14](14-LO-TRINH-PHAT-TRIEN.md) |
| Ngôn ngữ | Việt + Anh | |
| Nền tảng | Windows 10/11, macOS, Steam | 🟩 yêu cầu chủ dự án |

> ⚠️ **Cảnh báo quy mô:** 12 vũ khí × 8 hướng × ~40 frame animation = khối lượng animation rất lớn. Xem phân tích ở [09 §7](09-NGHE-THUAT-VA-NHAN-DIEN.md) và phương án cắt ở [14](14-LO-TRINH-PHAT-TRIEN.md).

---

## 7. Tông điệu

**Bi tráng, không u ám. Nặng, không gothic.**

- Màu: đá xám ấm, đồng xanh gỉ, nước lam thẳm, máu đỏ son (không đỏ tươi).
- Ánh sáng: nắng gắt trên đá (Sơn), sương mù dày đặc (Thủy), chớp tối (chương III).
- Âm thanh: trống đồng là nhạc cụ chủ đạo — không dùng dàn nhạc Âu làm nền chính.
- Giọng văn: cổ, ngắn, có nhịp. Không dùng từ hiện đại trong thoại thần linh.

### Ba từ khoá cho mọi quyết định nghệ thuật

> **NẶNG — ẨM — CỔ**

---

## 8. Điều gì khiến dự án này khó

Ghi ở đây để không ai ngạc nhiên về sau:

1. **8 hướng sprite** (D-004) nhân chi phí art lên gấp đôi so với 4 hướng + lật gương.
2. **Hai bộ vũ khí hoàn chỉnh** — 12 weapon moveset không phải "reskin".
3. **Chương III đổi góc nhìn** — third-person trên nền 2D sprite là bài toán kỹ thuật riêng, không phải "chỉnh camera".
4. **Không có nghệ sĩ** — nút cổ chai thật sự.
5. **Lời thề ẩn** — hệ thống không được phép hiển thị số, nhưng vẫn phải cho người chơi học được quy luật. Đây là bài toán UX khó nhất của dự án.

---

## 9. Câu hỏi mở (chuyển sang [15](15-RUI-RO-VA-NGUON-THAM-KHAO.md))

- Chương III có bắt buộc phải third-person không, hay có thể là "2.5D nhưng camera thấp và tối hơn"?
- Có chế độ "Người kể chuyện" (dễ) cho người chơi chỉ muốn xem truyện không?
- Có PvP/PvE co-op ở hậu v1.0 không? Nếu có, kiến trúc phải tính từ đầu.

---

## Lịch sử phiên bản

| 1.0 | 2026-11-17 | Tạo mới | DeepSeek Harness |
