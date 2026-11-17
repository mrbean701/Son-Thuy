# 18 — PHỤ LỤC C: KỊCH BẢN MỞ ĐẦU

> Phiên bản 1.0 · 2026-11-17 · Nhãn: 🟨 ĐỀ XUẤT
> Kịch bản 15 phút đầu — **dùng cho vertical slice P2** ([14 §3](14-LO-TRINH-PHAT-TRIEN.md)).
> Mục đích: chứng minh game **dạy được** mà không cần giải thích, và **chết là nội dung**.

---

## 1. Năm điều người chơi phải hiểu sau 15 phút

| # | Điều phải hiểu | Dạy bằng |
|---|---|---|
| 1 | Đánh có trọng lượng | Âm thanh + rung + địch phản ứng |
| 2 | Dash là sống còn | Một đòn không né được nếu không dash |
| 3 | Chết là chuyện bình thường | Chết lần đầu **trong 8 phút**, không trừng phạt |
| 4 | Có ai đó đang theo dõi | Lần đầu gặp thần sau khi chết |
| 5 | Thế giới này hỏng | Cái chết đến từ **đá**, không từ địch |

> **Điều 5 là quan trọng nhất.** Nếu người chơi nghĩ "tôi chết vì đánh kém", game đã thất bại. Họ phải nghĩ: *"Cái chỗ này bị hỏng."*

---

## 2. Bảng nhịp

| Thời gian | Cảnh | Mục đích |
|---|---|---|
| 0:00–0:50 | Đen + âm thanh | Đặt không khí |
| 0:50–2:20 | Tỉnh dậy | Dạy di chuyển |
| 2:20–4:30 | Phòng 1 | Dạy đánh |
| 4:30–6:30 | Phòng 2 | Dạy dash |
| 6:30–8:00 | Hành lang | **Chết lần đầu** |
| 8:00–10:30 | Bến Đá | Gặp thần lần đầu |
| 10:30–13:30 | Hub | Dạy vòng lặp meta |
| 13:30–15:00 | Quay lại | Vào run thật |

---

## 3. Cảnh 1 — Đen (0:00–0:50)

### Hình
Đen hoàn toàn. Không logo. Không "nhấn để bắt đầu".

### Âm thanh
| Thời điểm | Âm |
|---|---|
| 0:00 | Nước nhỏ giọt, rất xa |
| 0:08 | Đá nứt, một tiếng |
| 0:16 | Gió qua hang |
| 0:24 | Tiếng thở — **của người chơi** |
| 0:32 | Tiếng trống đồng, một nhịp, rất nhỏ |
| 0:40 | Im lặng hoàn toàn |

### Chữ
| Thời điểm | Nội dung |
|---|---|
| 0:20 | *Sơn Thủy* (chữ nhỏ, giữa màn hình) |
| 0:28 | *một lời thề đã gãy* |
| 0:36 | (mờ dần) |

> **Không** hiện "Nhấn phím bất kỳ". Người chơi chờ. Ở 0:45, tự động chuyển cảnh.

### Ghi chú thiết kế
50 giây là **rất dài** cho một màn hình đen. Đây là chủ ý: nó lọc người chơi thiếu kiên nhẫn và đặt kỳ vọng "game này chậm".

Nếu test thấy quá dài → giảm xuống 30 giây, **không** bỏ âm thanh.

---

## 4. Cảnh 2 — Tỉnh dậy (0:50–2:20)

### Hình
Mở mắt. Camera ngang tầm mắt người nằm.

Nhìn thấy:
- Trần hang đá, có vết nứt hình **nan quạt**.
- Một tia sáng từ trên rơi xuống.
- Bụi bay trong tia sáng.

**HUD: không có gì.** Không thanh máu, không vàng, không la bàn.

### Điều khiển
Người chơi **chỉ có thể** đứng dậy và đi bộ. Không đánh, không dash.

### Chuỗi hành động

| Bước | Điều kiện | Xảy ra |
|---|---|---|
| 1 | Người chơi bấm phím di chuyển | Nhân vật đứng dậy, chậm |
| 2 | Đi được 2 m | Camera nâng lên ngang hông |
| 3 | Đi được 5 m | Camera nâng lên 3/4 (D-008: ortho 7, pitch 0) |
| 4 | Đến cửa hang | Hiện chữ duy nhất: *"Đi xuống."* |

### Ghi chú thiết kế
Camera **tự nâng** theo độ cao nhân vật là cách dạy "đây là game 3/4" mà không cần nói.

Không có tutorial popup. Không có "WASD để di chuyển".

---

## 5. Cảnh 3 — Phòng 1: dạy đánh (2:20–4:30)

### Bố cục
Hành lang hẹp mở ra một sân nhỏ. Sàn đá, có 3 cột đá. Ánh sáng từ trên.

### Địch
**Một** `ENM-W-04` Bọt Nước (8 máu). Nó trôi về phía người chơi, chậm.

### HUD xuất hiện
Khi địch đầu tiên vào tầm, hiện **hai** thứ:
- Thanh máu người chơi (góc trái dưới)
- Thanh máu địch (trên đầu địch)

Không hiện gì khác.

### Đòn đánh đầu tiên

| Lần bấm | Xảy ra |
|---|---|
| 1 | Đánh trúng → Bọt Nước vỡ, **hitstop 90 ms**, rung nhẹ |
| — | Chữ nhỏ hiện 0,5 s: *"Đòn thứ ba mạnh hơn."* |

> Đây là **gợi ý duy nhất** trong 15 phút. Nó dạy combo mà không cần bảng điều khiển.

### Sau khi giết
Cửa mở. Không phần thưởng. Không "Room Clear!".

### Ghi chú thiết kế
Giết một con địch 8 máu trong 1 đòn là **cố ý**: người chơi phải thấy mình mạnh **trước khi** thấy mình yếu.

---

## 6. Cảnh 4 — Phòng 2: dạy dash (4:30–6:30)

### Bố cục
Sân rộng hơn, có **một vực** ở giữa (rộng 3 m). Không có cầu.

### Địch
Hai `ENM-W-01` Thủy Binh (40 máu), đứng hai bên.

### Dạy dash

| Bước | Xảy ra |
|---|---|
| 1 | Người chơi đến mép vực | Không có gì xảy ra. Họ phải tự nghĩ. |
| 2 | Đứng 3 giây | Chữ nhỏ: *"Nhấn Shift để lướt."* |
| 3 | Dash qua vực lần đầu | Âm thanh "vút", camera theo, bụi |
| 4 | Đáp xuống | Rung nhẹ |

### Địch tấn công
- Thủy Binh có **telegraph 400 ms** (giơ giáo, viền đỏ).
- Đòn trúng: 8 sát thương, đẩy lùi 1 m.
- **Không** thể né bằng đi bộ — chỉ dash.

> Đây là bài học cốt lõi: *"Đi bộ không đủ."*

### Nếu người chơi chết ở đây
Không sao. Họ hồi sinh ở đầu phòng (checkpoint ngầm), không mất gì. **Chỉ lần chết ở cảnh 5 là bắt buộc.**

---

## 7. Cảnh 5 — Hành lang: chết lần đầu (6:30–8:00)

### Đây là cảnh quan trọng nhất của 15 phút.

### Bố cục
Hành lang hẹp, dài 8 m. Trần thấp. Hai bên là tường đá có **vết nứt hình nan quạt** (giống trần lúc tỉnh dậy).

### Diễn biến

| Thời điểm | Xảy ra |
|---|---|
| 0:00 | Người chơi bước vào. Cửa sau **sập** (âm thanh đá nặng) |
| 0:02 | Bụi rơi từ trần. Rung nhẹ, liên tục |
| 0:03 | Tiếng đá rạn, **rất to** |
| 0:04 | Trần sập. **Màn hình trắng xoá trong 0,2 s** |
| 0:05 | Đen |

### Không có lối thoát
- Cửa sau đã sập.
- Cửa trước cách 6 m — **không kịp**, kể cả dash.
- Không có địch.

### Vì sao làm thế

| Lý do | Giải thích |
|---|---|
| **Không phải lỗi người chơi** | Họ không thể thắng. Đây là thế giới hỏng. |
| **Có báo trước** | Bụi rơi 3 giây + tiếng rạn. Không phải bẫy mù. |
| **Nhanh** | Từ lúc vào đến lúc chết: 5 giây. Không kéo dài. |
| **Không có địch** | Tách "chết vì đánh kém" khỏi "chết vì thế giới" |

### Sau khi chết

| Thời điểm | Xảy ra |
|---|---|
| 8:00 | Đen |
| 8:02 | Chữ: *"Ngươi đã chết."* (font nhỏ, không phải "GAME OVER") |
| 8:05 | Chữ: *"Đá không cần ngươi sống."* |
| 8:08 | Mờ dần sang Bến Đá |

> **Không** có nút "Thử lại". Chuyển cảnh tự động. Người chơi không được chọn.

---

## 8. Cảnh 6 — Bến Đá: gặp thần lần đầu (8:00–10:30)

### Bối cảnh
Một bến đá bên sông. Sương. Ba tượng đá lớn, một cái đã vỡ.

### Người chơi ở đây là ai
Một thân xác **khác** — thấp hơn, tóc ngắn hơn, tay trái có vết chai. Người chơi **nhận ra** mình đã đổi.

> Không có popup giải thích. Chỉ có sự khác biệt thị giác.

### HUD
Chỉ hiện **một** dòng ở góc: *"Thân xác: Người Sông"* (GEN-02). Không hiện chỉ số.

### Tượng đá

Người chơi đến gần tượng giữa. Hiện nút tương tác.

**Đối thoại — tone 3 (Vừa, vì thiên ân khởi đầu = 50):**

> **SƠN TINH:** Ngươi chết vì đá.
>
> **SƠN TINH:** Không phải vì ta.
>
> *(im lặng)*
>
> **SƠN TINH:** Ngươi muốn hỏi gì?

### Ba lựa chọn

| Lựa chọn | Thần trả lời | Δ thiên ân |
|---|---|---|
| "Tôi là ai?" | "Ngươi là thứ còn lại sau khi thân xác chết. Ta không biết tên nó." | 0 |
| "Vì sao tôi chết?" | "Vì trần đá đã hỏng từ lâu. Ta không sửa được. Ngươi không sửa được." | +1 |
| "Ông là ai?" | "Ta là người đứng đây. Đủ lâu để ngươi gọi là thần." | +2 |

> **Ghi chú:** cả ba lựa chọn đều **không** cho thông tin cơ chế. Đây là chủ ý — người chơi phải chơi để hiểu.

### Câu kết
Sau khi chọn xong, **một** câu cuối:

> **SƠN TINH:** Đi đi. Ta xem.

Đây là **lần duy nhất** trong 15 phút thần nói "Ta xem". Câu này quay lại ở cuối game.

---

## 9. Cảnh 7 — Hub: dạy vòng lặp meta (10:30–13:30)

### Ba điểm tương tác — và chỉ ba

| Điểm | Tên | Dạy gì |
|---|---|---|
| 1 | **Bia Đá** (tượng) | Nói chuyện thần |
| 2 | **Hầm Nguyên Hồn** | Tiêu nguyên hồn vào chỉ số |
| 3 | **Cổng Xuống** | Vào run |

> Không mở Chợ Đá, Lò Rèn, Kho. Chúng **xuất hiện sau** run đầu tiên.

### Hầm Nguyên Hồn

Người chơi có **3 nguyên hồn** (từ 3 địch đã giết + 1 từ chết).

Hiện **một** dòng:
> *"Nguyên Hồn: 3. Dùng để làm thân xác sau mạnh hơn."*

Ba nút: `+8 máu (2)`, `+1 sát thương (3)`, `Để dành`.

> Người chơi **không thể** chọn cả hai. Bài học đầu tiên của meta: **phải chọn**.

### Cổng Xuống

Bước vào. Không xác nhận. Không "Bạn có chắc?".

---

## 10. Cảnh 8 — Vào run thật (13:30–15:00)

### Khác biệt so với lần đầu

| Lần 1 | Lần 2 |
|---|---|
| Không HUD | HUD đầy đủ (máu, vàng, nguyên hồn) |
| Không q | q hiện (nếu đã mở) |
| Không ban phước | Có 1 ban phước đầu tiên ở phòng 2 |
| Hành lang sập | **Cùng** hành lang, **đã sập**, phải vòng đường khác |

> Chi tiết cuối là quan trọng: người chơi thấy **hậu quả** của cái chết đầu tiên. Con đường cũ không còn. Đây là bằng chứng rằng thế giới **nhớ**.

### Kết thúc 15 phút

Người chơi bước vào phòng 3. Màn hình không cắt. Không có "Chương I bắt đầu".

Họ đang chơi.

---

## 11. Những gì **không** làm trong 15 phút đầu

| ❌ | Vì sao |
|---|---|
| Popup hướng dẫn | Phá không khí |
| "Nhấn để bắt đầu" | Không cần |
| Thanh máu boss | Chưa có boss |
| Bản đồ nhỏ | Người chơi chưa cần |
| Điểm kinh nghiệm / cấp | Không có trong game |
| Chỉ số thiên ân | Luật tuyệt đối ([07 §5](07-HE-THONG-TANG-TIEN.md)) |
| Lời khen ("Tốt lắm!") | Không phải giọng game |
| Nhạc nền hoành tráng | Chỉ ambience |
| Cắt cảnh dài | Tối đa 8 giây |
| Logo nhà phát triển | Để sau, hoặc bỏ |

---

## 12. Âm thanh — bảng chi tiết

| Sự kiện | Âm | Ghi chú |
|---|---|---|
| Bước chân trên đá | Cộp, khô | 4 biến thể |
| Đòn đánh trúng | Bụp + tiếng xé | 3 biến thể theo vũ khí |
| Đòn trượt | Vút | |
| Dash | Gió cắt | |
| Địch chết | Vỡ + rơi | |
| Trần sập | Đá lớn, **rất to** | Duy nhất 1 lần |
| Tượng đá nói | Trầm, có tiếng vang nhẹ | Không nhạc |
| Vào hub | Ambience sông | |
| Vào cổng | Trống đồng 1 nhịp | |

### Nhạc

**Không có nhạc** trong 15 phút đầu. Chỉ ambience + tiếng động.

Nhạc vào lần đầu ở **phòng 3 của run 2**.

> Lý do: nhạc là phần thưởng. Đừng cho ngay.

---

## 13. Camera và hình ảnh

| Cảnh | Camera |
|---|---|
| Tỉnh dậy | Ngang tầm mắt → nâng dần |
| Phòng đánh | Ortho 7, pitch 0 (D-008) |
| Hành lang sập | **Khoá**, không cho nhìn lên — người chơi chỉ thấy bụi rơi |
| Hub | Ortho 7, chậm, không theo nhân vật |
| Gặp thần | Đẩy nhẹ vào tượng (zoom 6,5) |

### Ánh sáng

| Khu | Sáng |
|---|---|
| Hang | Một tia từ trên, tối xung quanh |
| Sân | Sáng đều, hơi lạnh |
| Hành lang | Tối dần về cuối |
| Bến Đá | Sương, sáng mờ, **không có bóng đổ mạnh** |

---

## 14. Quy trình test

### Test A — Người chơi mới, không giải thích

Quan sát và ghi:

| # | Câu hỏi | Đạt |
|---|---|---|
| 1 | Có tự đi được trong 20 giây? | Có |
| 2 | Có tự đánh được trong 60 giây? | Có |
| 3 | Có dùng dash **trước khi** được nhắc? | ≥ 2/5 người |
| 4 | Phản ứng khi trần sập? | Ngạc nhiên, không tức |
| 5 | Có hiểu "tôi đã đổi thân xác"? | ≥ 3/5 người |
| 6 | Có muốn nói chuyện với tượng đá? | ≥ 4/5 người |
| 7 | Có hiểu nguyên hồn để làm gì? | ≥ 4/5 người |
| 8 | Có chơi tiếp sau 15 phút? | ≥ 4/5 người |

### Test B — Câu hỏi mở sau 15 phút

> *"Bạn nghĩ ai đã làm cái trần đó sập?"*

| Trả lời | Đánh giá |
|---|---|
| "Do tôi đánh kém" | ❌ Thất bại — game chưa truyền đạt |
| "Do bẫy" | 🟨 Được nhưng nông |
| "Do chỗ đó hỏng" / "Do thế giới này" | ✅ Đúng ý |

### Test C — Ghi lại

- Thời gian đến từng mốc (giết địch đầu, dash đầu, chết, gặp thần).
- Số lần chết trước cảnh 5.
- Câu hỏi người chơi nói ra (nguyên văn).

---

## 15. Ước lượng công việc

| Hạng mục | Giờ |
|---|---|
| Viết thoại (chỉ cảnh này) | 12 |
| Dựng cảnh (blockout) | 16 |
| Sprite cần | 6 bộ (2 GEN, 3 địch, 1 tượng) |
| Animation cần | 4 (idle, walk, hit, death) × 5 actor |
| VFX | 8 hiệu ứng |
| Âm thanh | 20 file |
| Code | 40 |
| Test + sửa | 20 |
| **Tổng** | **~110 giờ + art** |

> Đây là phạm vi **thực tế** của P2 vertical slice. Không nhỏ.

---

## Lịch sử phiên bản

| 1.0 | 2026-11-17 | Tạo mới: 8 cảnh, 15 phút, 3 bài test | DeepSeek Harness |
