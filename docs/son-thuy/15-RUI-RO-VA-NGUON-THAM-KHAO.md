# 15 — RỦI RO VÀ NGUỒN THAM KHẢO

> Phiên bản 1.0 · 2026-11-17 · Nhãn: 🟩 CHỐT (rủi ro đã biết) / 🟨 ĐỀ XUẤT (cách giảm thiểu)
> Đây là file **quan trọng nhất để ra quyết định**. Đọc hết trước khi cam kết nguồn lực.

---

## 1. Cách đọc sổ rủi ro

Mỗi rủi ro có:

| Trường | Ý nghĩa |
|---|---|
| **P** | Xác suất xảy ra (1 = rất thấp, 5 = gần như chắc chắn) |
| **I** | Tác động nếu xảy ra (1 = nhỏ, 5 = chặn dự án) |
| **Điểm** | P × I |
| **Dấu hiệu sớm** | Cái gì cho biết nó đang xảy ra |
| **Giảm thiểu** | Làm gì để nó không xảy ra / nhẹ đi |

**Ngưỡng hành động:**

| Điểm | Hành động |
|---|---|
| ≥ 16 | **Chặn** — phải giải quyết trước khi qua giai đoạn tiếp |
| 10–15 | **Cao** — có kế hoạch cụ thể, theo dõi hàng tuần |
| 5–9 | **Trung bình** — theo dõi hàng tháng |
| ≤ 4 | **Thấp** — ghi nhận |

---

## 2. Năm câu hỏi mở **bắt buộc** trả lời trước P1

Đây là điều kiện của cổng P0 ([14 §4.1](14-LO-TRINH-PHAT-TRIEN.md)). Không trả lời được → không qua P1.

### Q1. Ai vẽ art?

| Phương án | Hệ quả |
|---|---|
| Thuê hoạ sĩ | Cần ngân sách $2.000–8.000 cho vertical slice |
| Tự vẽ | Cần 300–800 giờ; phải chấp nhận chất lượng thấp hơn |
| Bỏ dự án | — |

> **Không có phương án thứ tư.** AI không thay được (D-016).

### Q2. Puppet hay frame-by-frame?

| Phương án | Số ảnh | Giờ | Ảnh hưởng |
|---|---|---|---|
| Frame-by-frame đầy đủ | 10.744 | 1.790–3.580 | **Không khả thi** |
| Puppet | ~424 | 140–280 | Đổi D-004/D-007 |
| Kết hợp | ~600–900 | 250–400 | Khuyến nghị |

Xem [09 §7](09-NGHE-THUAT-VA-NHAN-DIEN.md).

### Q3. Chương III có tồn tại không?

- Có → cần prototype 3 tuần trước P6, rủi ro cao.
- Không → cắt, dồn nguồn lực cho chương I–II. **Đây là lựa chọn hợp lý.**

### Q4. Mục tiêu phát hành là gì?

| Mục tiêu | Thời gian | Doanh thu |
|---|---|---|
| Vertical slice để gọi vốn | 3 tháng | $0 |
| Early Access 1 phe | 9 tháng | Sớm |
| 1.0 đầy đủ | 15 tháng | Muộn |

### Q5. Ai làm phần còn lại ngoài art và code?

Nhạc, SFX, UI, marketing, cộng đồng, QA. Một người làm hết là **burnout**.

---

## 3. Sổ rủi ro

### 3.1 Rủi ro chặn (điểm ≥ 16)

#### R-01 — Không có nghệ sĩ

| | |
|---|---|
| **P** | 4 |
| **I** | 5 |
| **Điểm** | **20** |
| **Mô tả** | Không tuyển được hoạ sĩ; hoặc tuyển được nhưng bỏ giữa đường. Art là đường găng ([14 §5](14-LO-TRINH-PHAT-TRIEN.md)), nên dự án dừng hoàn toàn. |
| **Dấu hiệu sớm** | Sau 3 tuần chưa có ai nhận; hoạ sĩ giao trễ 2 lần liên tiếp; hoạ sĩ không phản hồi 1 tuần |
| **Giảm thiểu** | ① Tìm 3 ứng viên song song, không độc quyền. ② Trả trước 30%, giao theo tuần. ③ Có phương án tự vẽ (chấp nhận chậm). ④ **Thu nhỏ phạm vi** nếu cần: bỏ phe Thủy trước, không bỏ art. |
| **Chủ** | Chủ dự án |

#### R-02 — Khối lượng art không khả thi

| | |
|---|---|
| **P** | 5 |
| **I** | 5 |
| **Điểm** | **25** |
| **Mô tả** | Frame-by-frame 8 hướng cho 25+ actor = 10.744 frame = 1–2 người-năm. Không thể làm với 1 người. |
| **Dấu hiệu sớm** | Tuần 2 của P1 mà chưa xong 1 nhân vật 8 hướng; hoạ sĩ nói "cần 6 tuần cho 1 nhân vật" |
| **Giảm thiểu** | ① **Quyết định puppet ngay ở P0** (Q2). ② Giảm số actor: 12 địch thay 25. ③ Dùng modifier thay biến thể sprite ([06 §2](06-DOI-THUONG-VA-BOSS.md)). ④ Boss dùng frame-by-frame, địch thường dùng puppet. |
| **Chủ** | Chủ dự án + hoạ sĩ |

---

### 3.2 Rủi ro cao (điểm 10–15)

#### R-03 — Chương III phá kiến trúc 2D

| | |
|---|---|
| **P** | 4 |
| **I** | 4 |
| **Điểm** | 16 |
| **Mô tả** | Third-person với sprite billboard trông sai, hoặc buộc phải viết lại toàn bộ camera/input/animation. |
| **Dấu hiệu sớm** | Prototype 3 tuần không đạt 3/5 người "không thấy lạ"; phải `if (chapter == 3)` ở nhiều nơi |
| **Giảm thiểu** | ① Prototype 3 tuần **trước** khi cam kết. ② Cắt được (Q3). ③ Thiết kế `IMotor` tách `PlanarMotor`/`FreeMotor` từ P1 ([10 §7](10-KIEN-TRUC-UNITY.md)). |
| **Chủ** | Lập trình viên |

#### R-04 — Thiên ân ẩn không hiểu được

| | |
|---|---|
| **P** | 4 |
| **I** | 4 |
| **Điểm** | 16 |
| **Mô tả** | Người chơi không nhận ra thần đang giận; hệ thống thành "trang trí" hoặc gây ức chế ngẫu nhiên. |
| **Dấu hiệu sớm** | Sau 5 run, người thử không nói được thần nào đang giận; hoặc nói "game random vô lý" |
| **Giảm thiểu** | ① Test ở P4 tuần 9–10 với người thật. ② 4 biện pháp dạy ([07 §5](07-HE-THONG-TANG-TIEN.md)). ③ Ngưỡng cổng P4: 5/10 nhận ra. ④ Nếu trượt → **tăng độ rõ**, không tăng số. |
| **Chủ** | Thiết kế |

#### R-05 — 12 vũ khí không đủ khác nhau

| | |
|---|---|
| **P** | 3 |
| **I** | 4 |
| **Điểm** | 12 |
| **Mô tả** | Người chơi thấy 12 vũ khí là "cùng một thứ với số khác nhau". |
| **Dấu hiệu sớm** | Người thử đổi vũ khí mà không nhận ra; eDPS các vũ khí chênh < 5% |
| **Giảm thiểu** | ① Mỗi vũ khí có **cơ chế riêng** ([05](05-CHIEN-DAU-VA-VU-KHI.md)). ② Cổng P3: 5 người phân biệt ≥ 8/12. ③ Cắt xuống 6 nếu không đủ thời gian. |
| **Chủ** | Thiết kế |

#### R-06 — Scope creep

| | |
|---|---|
| **P** | 5 |
| **I** | 3 |
| **Điểm** | 15 |
| **Mô tả** | Thêm phe thứ ba, thêm thần, thêm chế độ chơi, thêm vũ khí giữa đường. |
| **Dấu hiệu sớm** | Có task không nằm trong [14 §3](14-LO-TRINH-PHAT-TRIEN.md); "chỉ thêm 1 cái nhỏ" xuất hiện > 2 lần/tuần |
| **Giảm thiểu** | ① Bảng "cấm làm gì" từng giai đoạn. ② Mọi thêm mới phải **bỏ một cái tương đương**. ③ Ghi vào `DECISIONS.md` trước khi làm. |
| **Chủ** | Chủ dự án |

#### R-07 — Repo không clone được

| | |
|---|---|
| **P** | 5 |
| **I** | 3 |
| **Điểm** | 15 |
| **Mô tả** | `SonThuy/Packages/manifest.json:3` trỏ `file:C:/Users/thang/.dsh/runtimes/unity-mcp/MCPForUnity`. Người khác clone sẽ lỗi. |
| **Dấu hiệu sớm** | Clone thử trên máy khác / thư mục khác → lỗi resolve package |
| **Giảm thiểu** | ① Chuyển sang git URL hoặc vendor trong `Packages/`. ② Hoặc tách MCP ra khỏi manifest chính (dùng `manifest.dev.json`). ③ Kiểm tra bằng clone sạch trước khi mời người khác. |
| **Chủ** | Lập trình viên |

#### R-08 — Unity 6000.6 không phải LTS

| | |
|---|---|
| **P** | 4 |
| **I** | 3 |
| **Điểm** | 12 |
| **Mô tả** | Dự án dùng 6000.6.9f1 (bản Current). API có thể đổi; không có hỗ trợ dài hạn. |
| **Dấu hiệu sớm** | Nâng cấp Editor gây lỗi compile; package không tương thích |
| **Giảm thiểu** | ① **Đóng băng phiên bản** trong `ProjectVersion.txt`, ghi vào `DECISIONS.md`. ② Cân nhắc hạ về 6000.3 LTS trước P1. ③ Chỉ nâng cấp ở đầu giai đoạn, không giữa. |
| **Chủ** | Lập trình viên |

#### R-09 — Cảm giác đánh không đã

| | |
|---|---|
| **P** | 3 |
| **I** | 5 |
| **Điểm** | 15 |
| **Mô tả** | Đòn đánh "nhẹ", không có trọng lượng; game roguelike chết vì điều này. |
| **Dấu hiệu sớm** | P1 không đạt 3/3 "đã tay"; hitstop/knockback không cảm nhận được |
| **Giảm thiểu** | ① Prototype P2 **trước** khi làm nội dung. ② 6 thành phần juice ([05 §8](05-CHIEN-DAU-VA-VU-KHI.md)). ③ Test bằng tay cầm, không chỉ bàn phím. |
| **Chủ** | Lập trình viên + thiết kế |

#### R-10 — Hai phe không thật sự khác

| | |
|---|---|
| **P** | 3 |
| **I** | 4 |
| **Điểm** | 12 |
| **Mô tả** | Phe Thủy chỉ là "reskin" của Sơn; lời hứa cốt lõi ([01 §2](01-TAM-NHIN-VA-DINH-VI.md)) thất bại. |
| **Dấu hiệu sớm** | Người thử chơi cả hai nói "giống nhau"; eDPS lệch < 3% |
| **Giảm thiểu** | ① Cơ chế tài nguyên **ngược nhau** (Thạch Lực vs Triều Lực). ② Bộ địch khác. ③ Cổng P5: nói được 3 khác biệt. |
| **Chủ** | Thiết kế |

---

### 3.3 Rủi ro trung bình (điểm 5–9)

#### R-11 — Hiểu sai văn hoá

| | |
|---|---|
| **P** | 3 | **I** | 3 | **Điểm** | 9 |
| **Mô tả** | Gán sai thuộc tính cho thần; trộn thần thoại Trung Quốc; dùng sai niên đại. |
| **Dấu hiệu sớm** | Người Việt đọc thấy "sai"; comment chỉ ra lỗi |
| **Giảm thiểu** | ① Mọi khẳng định văn hoá phải có URL trong [§5](#5-nguồn-văn-hoá). ② Không bịa → ghi 🟥. ③ Nhờ 1 người am hiểu đọc lại trước P5. |
| **Chủ** | Biên kịch |

#### R-12 — Dùng tín ngưỡng đang sống thiếu tôn trọng

| | |
|---|---|
| **P** | 3 | **I** | 4 | **Điểm** | 12 |
| **Mô tả** | Thờ Mẫu Tam phủ (UNESCO 01064) là tín ngưỡng **đang thực hành**. Hư cấu hoá có thể bị phản ứng. |
| **Dấu hiệu sớm** | Phản hồi từ cộng đồng; báo chí |
| **Giảm thiểu** | ① Không dùng nghi lễ thật làm cơ chế. ② Không để thần linh bị đánh bại. ③ Ghi credit rõ. ④ Hỏi ý kiến trước khi phát hành. |
| **Chủ** | Chủ dự án |

#### R-13 — Save hỏng

| | |
|---|---|
| **P** | 3 | **I** | 4 | **Điểm** | 12 |
| **Mô tả** | Người chơi mất 20 giờ tiến trình → review xấu, refund. |
| **Dấu hiệu sớm** | 1 lần mất save trong test; file save không đọc được |
| **Giảm thiểu** | ① Ghi nguyên tử + 2 backup ([11 §6](11-DU-LIEU-LUU-TRU-VA-TIET-KIEM.md)). ② `SaveMigrator` có test cho mọi version. ③ Fuzz test: 1.000 lần ghi/đọc liên tục. |
| **Chủ** | Lập trình viên |

#### R-14 — Hiệu năng

| | |
|---|---|
| **P** | 3 | **I** | 3 | **Điểm** | 9 |
| **Mô tả** | Không đạt 60 FPS trên GTX 1050 / M1 (máy mục tiêu tối thiểu). |
| **Dấu hiệu sớm** | FPS < 60 ở P3 với 7 địch; draw call > 120 |
| **Giảm thiểu** | ① Ngân sách ở [10 §10](10-KIEN-TRUC-UNITY.md). ② Atlas sprite. ③ Gộp VFX. ④ Profile ở mỗi cổng, không đợi P7. |
| **Chủ** | Lập trình viên |

#### R-15 — Burnout

| | |
|---|---|
| **P** | 4 | **I** | 3 | **Điểm** | 12 |
| **Mô tả** | Một người làm 15 tháng liên tục → bỏ dự án ở tháng 9. |
| **Dấu hiệu sớm** | 2 tuần không commit; không muốn mở project |
| **Giảm thiểu** | ① Có mốc chơi được mỗi 8 tuần. ② Đặt lịch nghỉ. ③ Có người thứ hai (ít nhất để test). ④ Chọn phương án EA để có phản hồi sớm. |
| **Chủ** | Chủ dự án |

#### R-16 — Thị trường không quan tâm

| | |
|---|---|
| **P** | 3 | **I** | 4 | **Điểm** | 12 |
| **Mô tả** | Roguelike Việt Nam không có khán giả; bán < 1.000 bản. |
| **Dấu hiệu sớm** | Wishlist không tăng sau khi có store page; trailer không có view |
| **Giảm thiểu** | ① Dựng store page sớm (P2) để đo wishlist. ② Tham gia festival/Steam Next Fest. ③ Kênh Việt + quốc tế. ④ Chấp nhận đây có thể là dự án **portfolio**, không phải kinh doanh. |
| **Chủ** | Chủ dự án |

#### R-17 — Nâng cấp harness thành sản phẩm

| | |
|---|---|
| **P** | 3 | **I** | 3 | **Điểm** | 9 |
| **Mô tả** | `Arena_03.unity` (capsule, hộp màu) bị coi là "game" và phát triển tiếp. |
| **Dấu hiệu sớm** | Code mới tham chiếu `Arena_03`; build gửi cho người khác từ harness |
| **Giảm thiểu** | ① Giữ harness ở thư mục riêng, **không** trong `Assets/Scenes/`. ② Ghi rõ trong README. ③ P1 tạo scene mới hoàn toàn. |
| **Chủ** | Lập trình viên |

---

## 4. Tiêu chí dừng (kill criteria)

Dừng hoặc đổi hướng nếu **bất kỳ** điều nào đúng:

| # | Điều kiện | Hành động |
|---|---|---|
| 1 | Sau 6 tuần P0 không có nghệ sĩ và không ai tự vẽ được | Dừng dự án hoặc chuyển sang prototype không cần art |
| 2 | Cổng P2 trượt **2 lần liên tiếp** (7/10 không muốn chơi tiếp) | Xem lại thiết kế cốt lõi, không thêm nội dung |
| 3 | Cổng P4 trượt 2 lần (thiên ân ẩn không hiểu được) | Bỏ hệ thiên ân ẩn, thay bằng hệ rõ ràng |
| 4 | Art trễ > 8 tuần so với kế hoạch | Cắt phạm vi 30% (bỏ phe Thủy) |
| 5 | Tháng thứ 12 vẫn chưa có vertical slice chơi được | Dừng hoặc phát hành slice như demo |
| 6 | Chi phí vượt $5.000 mà chưa có bản chơi được | Dừng, đánh giá lại |

> **Không có tiêu chí dừng = không có dự án.** Đây là điều kiện của một kế hoạch trung thực.

---

## 5. Nguồn văn hoá

### 5.1 Nguồn đã đọc nội dung (✅)

| # | Nguồn | Xác nhận điều gì | Dùng ở |
|---|---|---|---|
| 1 | [UNESCO — Gióng festival (00443)](https://ich.unesco.org/en/RL/giong-festival-of-phu-djong-and-soc-temples-00443) | Di sản phi vật thể 2010; hội Phù Đổng tháng 4 âm lịch, đền Sóc tháng 1; nghi lễ rước, múa cờ, tái hiện ra trận | [03 §3](03-THE-GIOI-VA-THUAN-THUYET.md), BLS-GIONG-* |
| 2 | [UNESCO — Thờ Mẫu Tam phủ (01064)](https://ich.unesco.org/en/RL/practices-related-to-the-viet-beliefs-in-the-mother-goddesses-of-three-realms-01064) | Di sản 2016; thờ Mẫu ba cõi Thiên–Thuỷ–Nhạc; lên đồng; **tín ngưỡng đang sống** | [03 §2](03-THE-GIOI-VA-THUAN-THUYET.md), DEI-* |
| 3 | [Cục Di sản — Trống đồng Ngọc Lũ](https://dsvh.gov.vn/trong-dong-ngoc-lu-3014) | Đồng; mặt 79,3 cm; chân 80 cm; cao 63 cm; 2500–2000 năm; Heger H1; sao 14 cánh; 16 vành; tang có thuyền/người/chim | [03 §4](03-THE-GIOI-VA-THUAN-THUYET.md) ngữ pháp Đông Sơn |
| 4 | [Cục Di sản — Trống đồng Hoàng Hạ](https://dsvh.gov.vn/trong-dong-hoang-ha-3015) | Mặt 78,5 cm; chân 79,9 cm; cao 61,5 cm; sao 16 cánh; 15 vành; 6 chiến thuyền, cảnh giết tù binh | [03 §4](03-THE-GIOI-VA-THUAN-THUYET.md) |
| 5 | [BTLSQG — Trống Đông Sơn phần II](https://baotanglichsu.vn/vi/Articles/3101/16689/trong-djong-djong-son-hien-vat-tieu-bieu-cua-nen-van-minh-viet-nam-thuo-dung-nuoc-phan-ii-va-het.html) | Trống sớm mặt < tang, muộn mặt tràn; cóc xuất hiện ở trống muộn; **quy tắc XOR răng cưa/răng lược**; motif chim–hươu–bò u–cá sấu; cảnh giã gạo/đánh trống/nhảy múa/đua thuyền | [03 §4](03-THE-GIOI-VA-THUAN-THUYET.md) |
| 6 | [BTLSQG — Gốc tích Tản Viên Sơn Thánh](https://baotanglichsu.vn/vi/Articles/2001/65726/goc-tich-cua-tan-vien-son-thanh-van-la-an-so.html) | **Bốn giả thuyết** (ba anh em thần núi / con LLQ–Âu Cơ / nhiên thần nhân hoá / Nguyễn Tuấn theo ngọc phả 1011) | [03 §3](03-THE-GIOI-VA-THUAN-THUYET.md) "bốn lời khai" |
| 7 | [SCoV — Tín ngưỡng Tản Viên ở Ba Vì](https://scov.gov.vn/ban-sac-van-hoa/tin-nguong-tho-tan-vien-son-thanh-o-ba-vi.html) | Đứng đầu Tứ bất tử; mồ côi, ở với Ma Thị Cao Sơn; dẹp giặc Thục; "Thượng đẳng tối linh thần", "Đệ nhất phúc thần"; dấu tích Bãi Đá Chông, U Bò, Gò Choi, Đá Chèm, tre Ngòi Lạt; dạy tạo lửa/đánh bắt/trồng trọt/ca múa | [03 §3](03-THE-GIOI-VA-THUAN-THUYET.md), hub Bến Đá |

### 5.2 Nguồn đã xác nhận tồn tại, chưa đọc kỹ (☑️)

Dùng được làm **đường dẫn tra cứu**, nhưng trước khi trích dẫn vào sản phẩm phải đọc lại:

| # | Nguồn | Chủ đề |
|---|---|---|
| 8 | [BTLSQG — Sơn Tinh là nhân vật có thật?](https://baotanglichsu.vn/vi/Articles/3098/13308/son-tinh-la-nhan-vat-co-that-trong-lich-su.html) | Giả thuyết Nguyễn Tuấn |
| 9 | [BTLSQG — Ngọc Lũ, bảo vật quốc gia](https://baotanglichsu.vn/vi/Articles/1001/13602/gioi-thieu-bao-vat-quoc-gia-1-trong-djong-ngoc-lu-hien-vat-tieu-bieu-nhat-cua-nen-van-hoa-djong-son.html) | Chi tiết trống Ngọc Lũ |
| 10 | [BTLSQG — Cha Rồng Mẹ Tiên](https://baotanglichsu.vn/vi/Articles/3096/7983/cha-rong-me-tien-dja-gap-go-va-chia-tay-o-djau.html) | Lạc Long Quân – Âu Cơ |
| 11 | [BTLSQG — Huyền thoại bọc trăm trứng](https://baotanglichsu.vn/VI/Articles/3096/6200/huyen-thoai-boc-tram-trung-trong-cac-sach-su.html) | Bọc trăm trứng qua sử liệu |
| 12 | [BTLSQG — Xuất xứ Thánh Gióng](https://baotanglichsu.vn/vi/Articles/3096/11561/xuat-xu-cua-thanh-giong.html) | Nguồn gốc Gióng |
| 13 | [BTLSQG — Mẫu Thượng Ngàn](https://baotanglichsu.vn/vi/Articles/3096/12129/truyen-thuyet-ki-bi-ve-mau-thuong-ngan.html) | Mẫu Thượng Ngàn |
| 14 | [Cục Di sản — Đền Hùng](http://dsvh.gov.vn/di-tich-lich-su-den-hung-2939) | Hùng Vương |
| 15 | [Cục Di sản — Đền Sóc](http://dsvh.gov.vn/di-tich-kien-truc-nghe-thuat-den-soc-1264) | Gióng hoá trời |
| 16 | [Cục Di sản — Hội Gióng](https://dsvh.gov.vn/hoi-giong-o-den-phu-dong-va-den-soc-486) | Chi tiết hội |
| 17 | [Cục Di sản — Mẫu Tam phủ UNESCO](https://dsvh.gov.vn/thuc-hanh-tin-nguong-tho-mau-tam-phu-cua-nguoi-viet-tro-thanh-di-san-van-hoa-phi-vat-the-dai-dien-cua-nhan-loai-1268) | Bối cảnh di sản |
| 18 | [Báo mới — Ngọc phả Lang Liêu](https://baomoi.com/ngoc-pha-lien-quan-den-hoang-tu-lang-lieu-c38574638.epi) | Lang Liêu |
| 19 | [Báo Phú Thọ — Lễ dâng hương Lang Liêu](https://baophutho.vn/le-dang-huong-tuong-nho-hoang-tu-lang-lieu-hung-chieu-vuong-232282.htm) | Lang Liêu |
| 20 | [Cục Di sản — PDF Núi Tản Viên và Tản Viên Sơn Thánh](https://dsvh.gov.vn/Upload/files/Tap%20chi%20DSVH/So%2038/3811_Nui%20Tan%20Vien%20va%20Tan%20Vien%20son%20thanh%20qua%20thu%20tich%20co.pdf) | Nghiên cứu học thuật |

### 5.3 Nguồn kỹ thuật

| # | Nguồn | Xác nhận |
|---|---|---|
| 21 | [Unity — Platform-specific](https://docs.unity.com/en-us/engine/6000.0/manual/platform-specific) | Yêu cầu nền tảng Windows/macOS |
| 22 | [Unity — Building and publishing](https://docs.unity.com/en-us/engine/6000.0/manual/building-and-publishing) | Quy trình build |
| 23 | [Steam — Steam Cloud](https://partner.steamgames.com/doc/features/cloud?language=english) | Root path Auto-Cloud; ví dụ Unity `persistentDataPath` |
| 24 | [Steam — Features](https://partner.steamgames.com/doc/features?language=english) | Achievements, Steam Input (300+), Leaderboards (10.000/title) |

---

## 6. Nợ nghiên cứu

Những chủ đề **chưa** đủ nguồn để viết chắc. Phải tra trước khi dùng.

| Ưu tiên | Chủ đề | Ảnh hưởng | Ghi chú |
|---|---|---|---|
| **Cao** | Thần Trụ Trời | Chương III, DEI-TROI | Chỉ có truyền thuyết dân gian, ít nguồn học thuật |
| **Cao** | Chử Đồng Tử – Tiên Dung | Blessing, hội thoại | |
| **Cao** | Thạch Sanh | Blessing, boss phụ | |
| **Cao** | Tấm Cám | Blessing, nguyền rủa | |
| **Cao** | Trang phục Đông Sơn | Toàn bộ art nhân vật | Cần ảnh hiện vật thật |
| Trung bình | Nhạc cụ Đông Sơn (trống, chiêng, đàn đá) | Âm thanh | |
| Trung bình | Kiến trúc nhà sàn / thành cổ | Môi trường | |
| Trung bình | Ẩm thực (bánh chưng, bánh giầy) | Prop, blessing | |
| Trung bình | Vũ khí Đông Sơn thật (giáo, rìu, dao găm) | Hình dáng vũ khí | |
| Thấp | Tục ngữ / ca dao | Thoại | |
| Thấp | Màu nhuộm truyền thống | Palette | |

---

## 7. Những khẳng định **không có nguồn**

Đây là những thứ bộ tài liệu này **tự nghĩ ra**, không phải sự thật lịch sử/văn hoá. Ghi rõ để không ai nhầm.

| Nội dung | Vị trí | Trạng thái |
|---|---|---|
| Hồn Tinh là mảnh của lời thề | [02 §2](02-COT-TRUYEN-VA-BA-CHUONG.md) | 🟥 Hư cấu |
| Kỷ Hồng Hoang — thời gian đứt gãy | [02 §3](02-COT-TRUYEN-VA-BA-CHUONG.md) | 🟥 Hư cấu (không phải khái niệm có thật) |
| Ba chương Khắc Bia / Triều Đỏ / Trụ Trời | [02 §5–7](02-COT-TRUYEN-VA-BA-CHUONG.md) | 🟥 Hư cấu |
| 6 thế hệ GEN-01..06 | [02 §8](02-COT-TRUYEN-VA-BA-CHUONG.md) | 🟥 Hư cấu |
| Bến Đá (hub) | [02 §9](02-COT-TRUYEN-VA-BA-CHUONG.md) | 🟥 Hư cấu |
| Toàn bộ 36 ban phước | [07 §4](07-HE-THONG-TANG-TIEN.md) | 🟨 Đề xuất (tên lấy từ truyền thuyết, hiệu ứng tự nghĩ) |
| Toàn bộ 12 nguyền rủa | [07 §6](07-HE-THONG-TANG-TIEN.md) | 🟥 Hư cấu |
| Nghi Lễ Dâng (giá ẩn) | [07 §3](07-HE-THONG-TANG-TIEN.md) | 🟥 Hư cấu |
| Độ Nứt | [04 §7](04-GAMEPLAY-LOOP-VA-CAU-TRUC-RUN.md) | 🟥 Hư cấu |
| Thạch Lực / Triều Lực | [05 §4](05-CHIEN-DAU-VA-VU-KHI.md) | 🟥 Hư cấu |
| 25 kẻ địch | [06](06-DOI-THUONG-VA-BOSS.md) | 🟥 Hư cấu |
| Giao Long, Người Giữ Trống, Bóng Của Ngươi, Lời Thề | [06 §5](06-DOI-THUONG-VA-BOSS.md) | 🟥 Hư cấu (Giao Long là sinh vật trong truyền thuyết, thiết kế boss là tự nghĩ) |
| Toàn bộ số cân bằng | [08](08-CAN-BANG-SO-LIEU.md) | 🟨 Đề xuất, cần playtest |

> **Luật:** nếu người đọc (hoặc người chơi) hỏi "cái này có thật không", câu trả lời phải có trong bảng này.

---

## 8. Cách ghi công trong sản phẩm

Khi phát hành, màn hình credit **phải** có:

1. **Nguồn cảm hứng văn hoá** — liệt kê tên thần/truyền thuyết đã dùng.
2. **Nguồn học thuật** — URL đã dùng (nếu có).
3. **Tuyên bố** — "Đây là tác phẩm hư cấu. Các nhân vật thần linh được thể hiện theo góc nhìn nghệ thuật, không nhằm mô tả tín ngưỡng thực hành."
4. **Cảm ơn** — cộng đồng, người thử, nghệ sĩ.

> Điều này **không** chỉ là phép lịch sự — nó là cách tránh phản ứng tiêu cực ở [R-12](#r-12--dùng-tín-ngưỡng-đang-sống-thiếu-tôn-trọng).

---

## 9. Bảng theo dõi

Ghi lại mỗi lần rà soát:

| Ngày | Rủi ro thay đổi | Ghi chú |
|---|---|---|
| 2026-11-17 | Tạo mới 17 rủi ro | Chưa có Q1–Q5 trả lời |

---

## Lịch sử phiên bản

| 1.0 | 2026-11-17 | Tạo mới: 17 rủi ro, 5 câu hỏi bắt buộc, 6 tiêu chí dừng, 24 nguồn | DeepSeek Harness |
