# 17 — PHỤ LỤC B: BẢNG TÊN

> Phiên bản 1.0 · 2026-11-17 · Nhãn: 🟩 CHỐT (ID) / 🟨 ĐỀ XUẤT (tên)
> Bảng tra cứu **duy nhất** về ID và tên. Mọi file khác phải khớp với bảng này.
> Quy ước ID: `<PREFIX>-<PHẦN>[-<CHI TIẾT>]` — chi tiết ở [00 §2](00-README.md).

---

## 1. Tiền tệ và tài nguyên

| ID kỹ thuật | Tiếng Việt | English | Ghi chú |
|---|---|---|---|
| `gold` | Vàng | Gold | Tiền tệ trao đổi duy nhất |
| `soulEssence` | Nguyên Hồn | Soul Essence | Chỉ rơi từ địch |
| `crackLevel` | Độ Nứt | Fracture | 0–10, fail state mềm |
| `breath` | Hơi | Breath | Chỉ chương II (cơ chế Ngạt) |
| `stoneForce` | Thạch Lực | Stone Force | Tài nguyên phe Sơn |
| `tideForce` | Triều Lực | Tide Force | Tài nguyên phe Thủy |
| `poise` | Thế Vững | Poise | Chống choáng |
| `affinity` | Thiên Ân | Affinity | **Ẩn hoàn toàn** |

---

## 2. Bảy chỉ số

| ID | Tiếng Việt | English | Ảnh hưởng |
|---|---|---|---|
| `stat.hp` | Sinh Lực | Vitality | +8 máu/bậc |
| `stat.might` | Cường Lực | Might | +1 sát thương/bậc |
| `stat.poise` | Thế Vững | Poise | +2 poise/bậc |
| `stat.guard` | Hộ Thân | Guard | +4 giáp/bậc |
| `stat.swift` | Thân Pháp | Swiftness | +1,5% tốc/bậc |
| `stat.focus` | Tĩnh Tâm | Focus | −2% CD/bậc |
| `stat.fortune` | Cơ Duyên | Fortune | +2% vàng, +1% may/bậc |

---

## 3. Sáu thế hệ thân xác

| ID | Tiếng Việt | English | Xuất thân | Passive |
|---|---|---|---|---|
| `GEN-01` | Người Đá | Stoneborn | Thợ đục núi | +10 poise |
| `GEN-02` | Người Sông | Riverborn | Dân chài | +10% tốc dưới nước |
| `GEN-03` | Người Rừng | Woodborn | Thợ săn | +10% sát thương địch bị thương |
| `GEN-04` | Người Đồng | Bronzeborn | Thợ đúc | +10% hiệu quả ban phước |
| `GEN-05` | Người Biển | Seaborne | Ngư dân | +10% tầm nhìn, kháng mù |
| `GEN-06` | Người Núi Cao | Highborn | Dân du mục | +10% tầm đánh, −5% máu |

---

## 4. Mười lăm thần

| ID | Tiếng Việt | English | Cõi | Avatar |
|---|---|---|---|---|
| `DEI-SON` | Sơn Tinh | Mountain Lord | Núi | Tượng đá ở Bến Đá |
| `DEI-THUY` | Thủy Tinh | Water Lord | Nước | Vũng nước phản chiếu |
| `DEI-GIONG` | Thánh Gióng | The Iron Boy | Trời | Áo giáp rỗng |
| `DEI-LIEU` | Lang Liêu | The Rice Prince | Đất | Bếp lửa |
| `DEI-NGAN` | Mẫu Thượng Ngàn | Mother of Forests | Rừng | Cây cổ thụ |
| `DEI-THOAI` | Thoải | Dragon of the Deep | Nước | Hang san hô |
| `DEI-LLQ` | Lạc Long Quân | Dragon Father | Nước | Vảy rồng |
| `DEI-AUCO` | Âu Cơ | Mountain Mother | Núi | Trăm quả trứng |
| `DEI-LIEU2` | Liễu Hạnh | Lady of the Crossroads | Trời | Gương đồng |
| `DEI-TROI` | Thần Trụ Trời | The Pillar | Trục | Cột khói |
| `DEI-CHU` | Chử Đồng Tử | The Beggar King | Nước | Chiếc gậy |
| `DEI-THANH` | Thạch Sanh | The Woodcutter | Đất | Rìu gỗ |
| `DEI-TAM` | Tấm | The Buried Girl | Đất | Chim vàng |
| `DEI-HUNG` | Hùng Vương | The First King | Núi | Trống đồng |
| `DEI-BA` | Bà Trời | The Sky Mother | Trục | Chỉ chương III |

---

## 5. Mười hai vũ khí

### Phe Sơn

| ID | Tiếng Việt | English | Tầm | eDPS | Đặc trưng |
|---|---|---|---|---|---|
| `WPN-S-01` | Giáo Rồng | Dragon Spear | 2,4 m | 37,3 | Đâm xuyên, đòn thứ 3 đẩy |
| `WPN-S-02` | Rìu Dung Nham | Lava Axe | 2,0 m | 36,4 | Chém ngang rộng |
| `WPN-S-03` | Búa Sấm | Thunder Hammer | 1,8 m | 39,1 | Choáng mạnh, chậm |
| `WPN-S-04` | Khiên Núi | Mountain Shield | 1,2 m | 30,3 | Chặn + phản đòn |
| `WPN-S-05` | Kiếm Ngọc | Jade Sword | 1,9 m | 44,9 | Nhanh, 4 nhịp |
| `WPN-S-06` | Dao Lửa | Fire Knife | 1,3 m | 45,5 | Ngắn, sát thương cao |

### Phe Thủy

| ID | Tiếng Việt | English | Tầm | eDPS | Đặc trưng |
|---|---|---|---|---|---|
| `WPN-W-01` | Đinh Ba San Hô | Coral Trident | 2,5 m | 37,3 | Hút địch |
| `WPN-W-02` | Song Đao Thủy Ngân | Mercury Twin | 1,4 m | 44,2 | 5 nhịp |
| `WPN-W-03` | Chuỳ Áp Lực | Pressure Mace | 1,8 m | 42,5 | Gây choáng diện rộng |
| `WPN-W-04` | Khiên Vỏ Điệp | Shell Shield | 1,2 m | 29,8 | Phản đạn |
| `WPN-W-05` | Liềm Sóng | Wave Scythe | 2,2 m | 34,4 | Cung 160° |
| `WPN-W-06` | Nanh Thủy Quái | Leviathan Fang | 0,9 m | 55,3 | Rất ngắn, rất mạnh |

---

## 6. Hai mươi hai kỹ năng

### Kỹ năng vũ khí (12)

| ID | Tên | Thuộc vũ khí | CD |
|---|---|---|---|
| `SKL-S-01` | Xuyên Phá | Giáo Rồng | 8 s |
| `SKL-S-02` | Đất Cháy | Rìu Dung Nham | 10 s |
| `SKL-S-03` | Sét Đánh | Búa Sấm | 12 s |
| `SKL-S-04` | Thành Đá | Khiên Núi | 14 s |
| `SKL-S-05` | Ngọc Toả | Kiếm Ngọc | 9 s |
| `SKL-S-06` | Lửa Liếm | Dao Lửa | 6 s |
| `SKL-W-01` | Triều Xiết | Đinh Ba San Hô | 9 s |
| `SKL-W-02` | Thuỷ Ngân | Song Đao | 7 s |
| `SKL-W-03` | Áp Lực | Chuỳ Áp Lực | 11 s |
| `SKL-W-04` | Vỏ Cứng | Khiên Vỏ Điệp | 13 s |
| `SKL-W-05` | Sóng Dâng | Liềm Sóng | 10 s |
| `SKL-W-06` | Cắn Xé | Nanh Thủy Quái | 5 s |

### Kỹ năng thần (10) — **mất khi chết**

| ID | Tên | Thần | Hiệu ứng |
|---|---|---|---|
| `SKL-D-01` | Dời Núi | Sơn Tinh | Đẩy lùi + sát thương diện rộng |
| `SKL-D-02` | Triều Dâng | Thủy Tinh | Sóng cuốn theo hướng |
| `SKL-D-03` | Ngựa Sắt | Thánh Gióng | Lao tới, miễn sát thương 1 s |
| `SKL-D-04` | Đổi Trắng Thay Đen | Liễu Hạnh | Đổi vị trí với địch |
| `SKL-D-05` | Vảy Rồng | Lạc Long Quân | Giáp tạm 5 s |
| `SKL-D-06` | Trăm Trứng | Âu Cơ | Triệu hồi 3 trứng nổ |
| `SKL-D-07` | Bánh Chưng | Lang Liêu | Hồi máu theo vàng đang có |
| `SKL-D-08` | Đàn Thần | Thạch Sanh | Địch buông vũ khí 3 s |
| `SKL-D-09` | Chim Vàng | Tấm | Đánh dấu địch, +20% sát thương |
| `SKL-D-10` | Chống Trời | Thần Trụ Trời | Đóng băng thời gian 1,5 s |

---

## 7. Kẻ địch

### Phe Thủy (6)

| ID | Tên | English | Máu | Giá |
|---|---|---|---|---|
| `ENM-W-01` | Thủy Binh | Water Soldier | 40 | 3 |
| `ENM-W-02` | Thủy Xạ | Water Archer | 26 | 4 |
| `ENM-W-03` | Thủy Xà | Water Serpent | 30 | 4 |
| `ENM-W-04` | Bọt Nước | Bubble | 8 | 1 |
| `ENM-W-05` | Người Chết Đuối | Drowned | 60 | 4 |
| `ENM-W-06` | Cá Sấu Đá | Stone Crocodile | 90 | 6 |

### Phe Sơn (6)

| ID | Tên | English | Máu | Giá |
|---|---|---|---|---|
| `ENM-S-01` | Sơn Binh | Mountain Soldier | 50 | 3 |
| `ENM-S-02` | Thạch Vệ | Stone Guard | 110 | 6 |
| `ENM-S-03` | Mộc Yêu | Wood Wraith | 70 | 5 |
| `ENM-S-04` | Chim Đá | Stone Bird | 24 | 2 |
| `ENM-S-05` | Hổ Đá | Stone Tiger | 80 | 5 |
| `ENM-S-06` | Thợ Đục | The Carver | 34 | 3 |

### Trung lập (3)

| ID | Tên | English | Máu | Đặc điểm |
|---|---|---|---|---|
| `ENM-N-01` | Kẻ Không Tên | The Nameless | 100 | Bắt chước đòn cuối của người chơi |
| `ENM-N-02` | Mảnh Vỡ | Shard | 20 | Vỡ thành 3 mảnh nhỏ |
| `ENM-N-03` | Bóng Thế Hệ | Generation Shade | 120 | Bản sao thân xác đã chết trước đó |

### Elite (4)

| ID | Tên | English | Máu | Giá |
|---|---|---|---|---|
| `ENM-W-E1` | Thủy Tướng | Water General | 220 | 14 |
| `ENM-W-E2` | Sứ Giả Vỏ | Shell Herald | 160 | 12 |
| `ENM-S-E1` | Sơn Tướng | Mountain General | 240 | 14 |
| `ENM-S-E2` | Tượng Đá | Stone Idol | 190 | 12 |

### Leader (2)

| ID | Tên | English | Máu | Giá |
|---|---|---|---|---|
| `ENM-W-L1` | Thủy Vương | Water King | 520 | 30 |
| `ENM-S-L1` | Sơn Vương | Mountain King | 600 | 30 |

---

## 8. Năm modifier

| ID | Tên | Hiệu ứng |
|---|---|---|
| `MOD-ARMOR` | Giáp Dày | +50% máu, −20% tốc |
| `MOD-SWIFT` | Nhanh Nhẹn | +40% tốc, −25% máu |
| `MOD-BURST` | Bùng Nổ | Chết gây nổ 15 sát thương |
| `MOD-SUMMON` | Triệu Hồi | Gọi 2 địch nhỏ khi vào phòng |
| `MOD-SHIELD` | Khiên | Miễn sát thương 30% thời gian |

---

## 9. Bốn boss

| ID | Tên | English | Máu | Chương | Cơ chế chính |
|---|---|---|---|---|---|
| `BOS-W-01` | Giao Long | The Deluge Serpent | 1.400 | I | 3 pha, phá sàn |
| `BOS-W-02` | Người Giữ Trống | The Drumkeeper | 1.800 | II | Boss nhịp 4/4 → 3/4 → vỡ |
| `BOS-N-M1` | Bóng Của Ngươi | Your Shadow | — | III | Thắng bằng cách dụ sai 3 lần |
| `BOS-N-01` | Lời Thề | The Oath | — | III | 3 pha không có thanh máu |

---

## 10. Ba mươi sáu ban phước

### Nhà Sơn Tinh (SON)

| ID | Bậc | Tên | Hiệu ứng |
|---|---|---|---|
| `BLS-SON-C1` | C | Nền Đá | +6 giáp |
| `BLS-SON-C2` | C | Móng Núi | +12 poise |
| `BLS-SON-R1` | R | Dời Núi Nhỏ | Đòn 3 đẩy lùi 1,5 m |
| `BLS-SON-L1` | L | Đá Không Cúi | Đứng yên 0,5 s → +25% sát thương |

### Nhà Thủy Tinh (W)

| ID | Bậc | Tên | Hiệu ứng |
|---|---|---|---|
| `BLS-W-C1` | C | Thấm Nước | +8% tốc |
| `BLS-W-C2` | C | Bọt Bao | Hồi 1 máu/giây khi đứng yên |
| `BLS-W-R1` | R | Triều Lên | Dash thứ 3 |
| `BLS-W-L1` | L | Nước Không Thù | Đòn trúng địch bị choáng → hồi 2% máu |

### Nhà Thánh Gióng (GIONG)

| ID | Bậc | Tên | Hiệu ứng |
|---|---|---|---|
| `BLS-GIONG-C1` | C | Tre Lửa | +6% sát thương |
| `BLS-GIONG-C2` | C | Ngựa Sắt Nhỏ | +8% tốc chạy |
| `BLS-GIONG-R1` | R | Áo Giáp Rỗng | Miễn sát thương 0,5 s sau dash |
| `BLS-GIONG-L1` | L | Vươn Vai | Mỗi 10 đòn trúng → 1 đòn gấp ba |

### Nhà Lang Liêu (LIEU)

| ID | Bậc | Tên | Hiệu ứng |
|---|---|---|---|
| `BLS-LIEU-C1` | C | Gạo Trắng | +1 máu/địch chết |
| `BLS-LIEU-C2` | C | Bếp Ấm | −10% CD |
| `BLS-LIEU-R1` | R | Bánh Chưng Nhỏ | Hồi 5 máu khi dâng lễ |
| `BLS-LIEU-L1` | L | Bánh Giầy | +3 máu/giây ngoài chiến đấu |

### Nhà Mẫu Thượng Ngàn (NGAN)

| ID | Bậc | Tên | Hiệu ứng |
|---|---|---|---|
| `BLS-NGAN-C1` | C | Mắt Rừng | +10% tầm nhìn |
| `BLS-NGAN-C2` | C | Rễ Bám | Không bị đẩy lùi |
| `BLS-NGAN-R1` | R | Thú Giữ | Triệu hồi 1 chim phụ |
| `BLS-NGAN-L1` | L | Rừng Nuốt | Địch chết → +1 nguyên hồn |

### Nhà Thoải (THOAI)

| ID | Bậc | Tên | Hiệu ứng |
|---|---|---|---|
| `BLS-THOAI-C1` | C | Vảy Cá | +2 giáp mỗi 5 giây |
| `BLS-THOAI-C2` | C | Bơi Giỏi | +12% tốc dưới nước |
| `BLS-THOAI-R1` | R | Hang Sâu | Hồi 8 máu khi xuống dốc |
| `BLS-THOAI-L1` | L | Long Cung | Địch bị choáng → +20% sát thương |

### Nhà Lạc Long Quân (LLQ)

| ID | Bậc | Tên | Hiệu ứng |
|---|---|---|---|
| `BLS-LLQ-C1` | C | Vảy Mỏng | +3 giáp |
| `BLS-LLQ-C2` | C | Hơi Rồng | +5% sát thương |
| `BLS-LLQ-R1` | R | Long Mạch | Dash để lại vệt sát thương |
| `BLS-LLQ-L1` | L | Một Trăm Con | Mỗi GEN khác đã chết → +2% sát thương |

### Nhà Âu Cơ (AUCO)

| ID | Bậc | Tên | Hiệu ứng |
|---|---|---|---|
| `BLS-AUCO-C1` | C | Trứng Nhỏ | +5 máu |
| `BLS-AUCO-C2` | C | Ổ Ấm | Hồi 2 máu khi vào phòng nghỉ |
| `BLS-AUCO-R1` | R | Trăm Trứng | Chết → hồi 15% máu một lần |
| `BLS-AUCO-L1` | L | Mẹ Núi | Mọi ban phước khác +10% hiệu ứng |

### Nhà Liễu Hạnh (LIEU2)

| ID | Bậc | Tên | Hiệu ứng |
|---|---|---|---|
| `BLS-LIEU2-C1` | C | Gương Mờ | +4% may |
| `BLS-LIEU2-C2` | C | Quạt Gió | Đẩy lùi địch 0,5 m mỗi 5 s |
| `BLS-LIEU2-R1` | R | Đổi Trắng Thay Đen | 5% đòn địch trượt |
| `BLS-LIEU2-L1` | L | Ba Lần Hoá Kiếp | Chết lần đầu trong run → hồi sinh tại chỗ |

---

## 11. Mười hai nguyền rủa

| ID | Tên | Hiệu ứng |
|---|---|---|
| `CUR-01` | Nặng Như Đá | −15% tốc |
| `CUR-02` | Khô Cạn | −30% hồi máu |
| `CUR-03` | Mù Sương | −20% tầm nhìn |
| `CUR-04` | Chậm Chạp | Dash +0,1 s |
| `CUR-05` | Yếu Ớt | −10% sát thương |
| `CUR-06` | Giòn | +25% sát thương nhận |
| `CUR-07` | Câm Lặng | Không dùng Q |
| `CUR-08` | Đói | Mất 1 vàng/giây ngoài chiến đấu |
| `CUR-09` | Ám Ảnh | Địch biết vị trí người chơi |
| `CUR-10` | Rò Rỉ | Mất 1 nguyên hồn mỗi phòng |
| `CUR-11` | Đóng Băng | Đứng yên 1 s mỗi 20 s |
| `CUR-12` | Lời Nguyền Cuối | Chết → mất thêm 1 Độ Nứt |

---

## 12. Vật phẩm

### Sáu vật phẩm cấm

| ID | Tên | English | Bị cấm vì |
|---|---|---|---|
| `ITM-BAN-01` | Mảnh Bia | Tablet Shard | Ghi tên một người đã chết |
| `ITM-BAN-02` | Tro Kẻ Phản Thề | Oathbreaker's Ash | Tro của kẻ phá thề |
| `ITM-BAN-03` | Trống Đồng Vỡ | Broken Drum | Nhạc cụ nghi lễ bị vỡ |
| `ITM-BAN-04` | Nanh Giao Long | Serpent Fang | Lấy từ boss |
| `ITM-BAN-05` | Tóc Mẫu | Mother's Hair | Di vật của Âu Cơ |
| `ITM-BAN-06` | Xương Của Ngươi | Your Own Bone | Xương của thân xác trước |

### Vật phẩm thường

| ID | Tên | Giá | Hiệu ứng |
|---|---|---|---|
| `ITM-01` | Đá Mài | 80 | Nguyên liệu nâng cấp |
| `ITM-02` | Bùa Bình An | 120 | Miễn 1 nguyền rủa trong run |
| `ITM-03` | Túi Đựng | 200 | +4 ô kho |
| `ITM-04` | Đèn Dầu | 60 | +10% tầm nhìn |
| `ITM-05` | Dây Thừng | 40 | Không bị kéo |
| `ITM-06` | Muối | 30 | Giải 1 hiệu ứng xấu |
| `ITM-07` | Lá Trầu | 25 | +5% hồi máu |
| `ITM-08` | Gương Nhỏ | 150 | Thấy 1 điểm yếu địch |

---

## 13. Phòng

| ID | Tên | Loại | Chương |
|---|---|---|---|
| `ROOM-CH1-01` | Cửa Đá | IN | I |
| `ROOM-CH1-02` | Sân Chùa | CBT | I |
| `ROOM-CH1-03` | Hành Lang Khắc | CBT | I |
| `ROOM-CH1-04` | Giếng Cạn | BRN | I |
| `ROOM-CH1-05` | Bãi Đá Chông | ELT | I |
| `ROOM-CH1-06` | Miếu Hoang | TRS | I |
| `ROOM-CH1-07` | Ruộng Bậc Thang | CBT | I |
| `ROOM-CH1-08` | Hang Dơi | CBT | I |
| `ROOM-CH1-09` | Đỉnh Gió | RST | I |
| `ROOM-CH1-10` | Cổng Trống | EVT | I |
| `ROOM-CH1-11` | Lòng Núi | BOS | I |
| `ROOM-CH2-01` | Bờ Sông Đà | IN | II |
| `ROOM-CH2-02` | Thành Chìm | CBT | II |
| `ROOM-CH2-03` | Chợ Nổi | EVT | II |
| `ROOM-CH2-04` | Ống Khói | CBT | II |
| `ROOM-CH2-05` | Xác Thuyền | CBT | II |
| `ROOM-CH2-06` | Rừng Ngập | ELT | II |
| `ROOM-CH2-07` | Đền Ngầm | TRS | II |
| `ROOM-CH2-08` | Vực San Hô | CBT | II |
| `ROOM-CH2-09` | Mắt Bão | RST | II |
| `ROOM-CH2-10` | Cửa Nước | QST | II |
| `ROOM-CH2-11` | Sân Trống | BOS | II |
| `ROOM-CH3-01..06` | — | — | III (chưa đặt tên) |

---

## 14. Nhiệm vụ

### Chính

| ID | Tên | Chương |
|---|---|---|
| `QST-M-1.1` | Mảnh Bia Đầu Tiên | I |
| `QST-M-1.2` | Người Đục Đá | I |
| `QST-M-1.3` | Lòng Núi | I |
| `QST-M-2.1` | Xuống Nước | II |
| `QST-M-2.2` | Năm Người, Năm Ký Ức | II |
| `QST-M-2.3` | Trống Vỡ | II |
| `QST-M-3.1` | Lên Trục | III |

### Phụ

| ID | Tên | Ghi chú |
|---|---|---|
| `QST-S-01` | Con Chim Của Tấm | Ch1, +8 thiên ân DEI-TAM |
| `QST-S-02` | Bữa Cơm Cuối | Ch1, +8 DEI-LIEU |
| `QST-S-03` | Đứa Trẻ Bên Bờ | Ch1, −10 nếu bỏ |
| `QST-S-04` | Đá Biết Nói | Ch1, +8 DEI-SON |
| `QST-S-05` | Người Đàn Bà Không Tên | Ch1, mở ký ức |
| `QST-S-06` | Chiếc Nón Rách | Ch2, +8 DEI-THOAI |
| `QST-S-07` | Thuyền Không Chèo | Ch2, +8 DEI-LLQ |

### Ẩn (hub)

| ID | Tên | Điều kiện |
|---|---|---|
| `QST-H-01` | Lời Thề Thứ Hai | Chết 10 lần |
| `QST-H-02` | Cái Tên | Thiên ân DEI-HUNG ≥ 85 |
| `QST-H-03` | Người Thứ Bảy | Hoàn thành cả hai chiến dịch |

---

## 15. Chuỗi UI

| Key | Tiếng Việt | English |
|---|---|---|
| `ui.play` | Vào Ngục | Descend |
| `ui.continue` | Tiếp | Continue |
| `ui.settings` | Cài Đặt | Settings |
| `ui.quit` | Thoát | Quit |
| `ui.hub` | Bến Đá | Stone Quay |
| `ui.shop` | Chợ Đá | Stone Market |
| `ui.forge` | Lò Rèn | Forge |
| `ui.soulpit` | Hầm Nguyên Hồn | Soul Pit |
| `ui.offer` | Dâng Lễ | Offer |
| `ui.death` | Ngươi Đã Chết | You Have Fallen |
| `ui.revive` | Trở Lại | Return |
| `ui.crack` | Độ Nứt | Fracture |
| `ui.gold` | Vàng | Gold |
| `ui.soul` | Nguyên Hồn | Soul Essence |
| `ui.affinity` | (không hiển thị) | (hidden) |

---

## 16. Bảng tra nhanh ID → chương

Dùng khi cần biết cái gì xuất hiện ở đâu.

| Chương | Địch | Boss | Ban phước mở | Gen mở |
|---|---|---|---|---|
| I | W-01..04, S-01, S-04, N-02 | BOS-W-01 | 18 | 01–03 |
| II | W-01..06, S-01..05, N-01, N-02 | BOS-W-02 | 18 (còn lại) | 04–06 |
| III | W-03..06, S-03..06, N-01, N-03 | BOS-N-M1, BOS-N-01 | tất cả | tất cả |

---

## Lịch sử phiên bản

| 1.0 | 2026-11-17 | Tạo mới: 16 bảng tra cứu | DeepSeek Harness |
