# 08 — CÂN BẰNG SỐ LIỆU

> Phiên bản 1.0 · 2026-11-17 · Nhãn: 🟥 GIẢ THUYẾT — toàn bộ số trong file này **phải được đo lại bằng playtest**.
> Đây là **bảng tra cứu**, không phải lý thuyết. Nếu số ở file khác mâu thuẫn với file này, **file này thắng** cho tới khi có playtest.

---

## 1. Mục tiêu cân bằng

| Chỉ số | Mục tiêu | Sai số cho phép |
|---|---|---|
| Thời gian giết 1 địch thường | 0,8–1,5 s | ±20% |
| Số combo để giết địch thường | 1–2 | |
| Thời gian giết elite | 8–15 s | ±30% |
| Thời gian giết leader | 40–70 s | ±30% |
| Thời gian giết boss | 90–150 s | ±25% |
| Số đòn địch để giết người chơi (đầu game) | 8–12 | |
| Số đòn địch để giết người chơi (cuối game) | 5–8 | |
| eDPS giữa các vũ khí | ±25% quanh trung vị | |
| Số lần chết để thắng chương I | 4–6 | ±2 |
| Số lần chết để thắng chương II | 3–5 | ±2 |
| Thời gian 1 run | 25–35 phút | ±5 |

---

## 2. Công thức sát thương

### 2.1 Công thức gốc

```
damage = base
       × (1 + dmg_bonus)          // từ nguyên hồn, trang bị, ban phước
       × (1 + affinity_bonus)     // ban phước cùng nhà thần
       × crit_mult                // 1.0 hoặc 1.5
       × armor_reduction           // 100 / (100 + armor)
       × element_mult             // 1.0, 1.5 (khắc), 0.5 (kháng)
       × chapter_mult             // 1.0 / 1.05 / 1.10
```

### 2.2 Các hằng số

| Hằng số | Giá trị |
|---|---|
| `crit_chance` cơ bản | 5% |
| `crit_mult` | 1,5 |
| `armor_reduction` | `100 / (100 + armor)` |
| Giáp tối đa người chơi | 60 → giảm 37,5% sát thương |
| Giáp tối đa elite | 40 → giảm 28,6% |
| `element_mult` khắc | 1,5 |
| `element_mult` kháng | 0,5 |
| Sát thương tối thiểu | 1 |

### 2.3 Bảng giáp → giảm sát thương

| Giáp | Giảm | Ai có |
|---|---|---|
| 0 | 0% | Người chơi đầu game |
| 10 | 9,1% | Trang bị Đồ Sống |
| 20 | 16,7% | Trang bị Đồ Đồng |
| 30 | 23,1% | Trang bị Đồ Thề |
| 40 | 28,6% | Elite có giáp |
| 60 | 37,5% | Người chơi full giáp |

> **Luật:** không có giáp nào > 100. Trên ngưỡng đó, giảm sát thương vượt 50% → trận đánh kéo dài vô nghĩa.

---

## 3. Chỉ số người chơi

### 3.1 Base stat theo thân xác

| `GEN` | Máu | Tốc | Poise | Passive |
|---|---|---|---|---|
| `GEN-01` Người Đá | **112** | 4,28 | **34** | Đứng yên 0,5 s → −15% sát thương nhận |
| `GEN-02` Người Sông | 92 | **4,77** | 28 | Hơi +40% |
| `GEN-03` Người Rừng | 100 | 4,73 | 30 | Dash +0,4 m |
| `GEN-04` Người Đồng | 106 | 4,50 | 32 | Nhịp 3 +10% sát thương |
| `GEN-05` Người Biển | 90 | **4,86** | 26 | Hồi dash −15% |
| `GEN-06` Người Núi Cao | 104 | 4,50 | 36 | Knockback nhận −30% |

> Tốc cơ bản = **4,50 m/s**. Mọi GEN xoay quanh giá trị này ±8%.
> Máu cơ bản = **100**. `GEN-01` +12, `GEN-05` −10.

### 3.2 Chỉ số phụ thuộc thiết bị

| Nguồn | Máu | Sát thương | Tốc | Giáp | Poise |
|---|---|---|---|---|---|
| Không có gì | 0 | 0 | 0 | 0 | 0 |
| Trang bị Đồ Sống (6 món) | +20 | +6% | +2% | +10 | +4 |
| Trang bị Đồ Đồng (6 món) | +40 | +14% | +5% | +20 | +10 |
| Trang bị Đồ Thề (6 món) | +65 | +24% | +8% | +32 | +18 |
| Nguyên hồn bậc 10 (máu) | +40 | — | — | — | — |
| Nguyên hồn bậc 10 (sát thương) | — | +15% | — | — | — |

### 3.3 Người chơi ở ba mốc

| Mốc | Máu | Sát thương | Tốc | Giáp | Poise | eDPS ước |
|---|---|---|---|---|---|---|
| Run 1 | 100–112 | ×1,00 | 4,5 | 0 | 30 | 41 |
| Run 10 (1 phe) | 130 | ×1,10 | 4,6 | 12 | 38 | 48 |
| Run 25 (endgame) | 165 | ×1,25 | 4,7 | 28 | 50 | 58 |
| Run 25 + build tối ưu | 165 | ×1,55 | 4,7 | 28 | 50 | 72 |

> **Kiểm tra:** eDPS tăng từ 41 → 72 = **+76%** trong 25 run. Đây là mức tăng hợp lý cho roguelite (Hades tăng khoảng 80–120% qua meta).

### 3.4 Máu theo cấp độ

| Cấp | Máu | Ghi chú |
|---|---|---|
| Người chơi run 1 | 100 | |
| Người chơi run 10 | 130 | |
| Người chơi run 25 | 165 | |
| Địch thường ch1 | 26–90 | |
| Địch thường ch2 | 33–113 | ×1,25 |
| Địch thường ch3 | 39–135 | ×1,50 |
| Elite ch1 | 160–220 | |
| Elite ch2 | 200–275 | |
| Elite ch3 | 240–330 | |
| Boss ch1 | 1.400 | |
| Boss ch2 | 1.800 | |
| Boss ch3 | — (không máu) | |

---

## 4. TTK — bảng kiểm tra

Tính với `eDPS = 41` (người chơi run 1), giáp địch = 0.

| Địch | Máu | TTK (s) | Số combo | Đạt? |
|---|---|---|---|---|
| Bọt Nước | 8 | 0,2 | 0,1 | ✅ |
| Chim Đá | 24 | 0,6 | 0,4 | ✅ |
| Thủy Xạ | 26 | 0,6 | 0,5 | ✅ |
| Thủy Xà | 30 | 0,7 | 0,5 | ✅ |
| Thợ Đục | 34 | 0,8 | 0,6 | ✅ |
| Thủy Binh | 40 | 1,0 | 0,7 | ✅ |
| Sơn Binh | 50 | 1,2 | 0,9 | ✅ |
| Người Chết Đuối | 60 | 1,5 | 1,1 | ⚠️ biên |
| Mộc Yêu | 70 | 1,7 | 1,3 | ⚠️ biên |
| Hổ Đá | 80 | 2,0 | 1,5 | ⚠️ |
| Cá Sấu Đá | 90 | 2,2 | 1,6 | ⚠️ |
| Thạch Vệ | 110 | 2,7 | 2,0 | ✅ (tank có chủ ý) |
| Sứ Giả Vỏ | 160 | 3,9 | 2,9 | ✅ |
| Thủy Tướng | 220 | 5,4 | 4,0 | ✅ |
| Sơn Tướng | 260 | 6,3 | 4,7 | ✅ |
| Tượng Đá | 340 | 8,3 | 6,2 | ✅ |
| Thủy Vương | 520 | 12,7 | 9,5 | ✅ |
| Sơn Vương | 600 | 14,6 | 10,9 | ✅ |
| Giao Long | 1.400 | 34,1 | 25,5 | ✅ |
| Người Giữ Trống | 1.800 | 43,9 | 32,8 | ✅ |

### 4.1 Cảnh báo đỏ

| Vấn đề | Ngưỡng | Hiện tại | Hành động |
|---|---|---|---|
| Địch thường sống > 2,5 s | > 2,5 | Cá Sấu 2,2 | Theo dõi |
| Boss > 45 s thuần DPS | > 45 | Người Giữ Trống 43,9 | Theo dõi |
| eDPS outlier | > 1,25 × trung vị | `WPN-W-06` 55,3 | **Nerf xuống 50** |
| Máu người chơi > 1,7 × địch mạnh nhất | — | 165 vs 135 | OK |

---

## 5. Ngân sách địch — kiểm tra

Công thức: `ngân sách = 12 + 3 × chỉ_số_phòng`

| Phòng | Ngân sách | Bố cục mẫu | Tổng | Đạt? |
|---|---|---|---|---|
| 1 | 15 | 3 Thủy Binh + 2 Bọt | 11 | ✅ |
| 2 | 18 | 4 Thủy Binh + 1 Thủy Xà | 16 | ✅ |
| 3 | 21 | 4 Thủy Binh + 2 Thủy Xạ | 20 | ✅ |
| 4 | 24 | 3 Thủy Binh + 2 Thủy Xà + 1 Cá Sấu | 23 | ✅ |
| 5 | 27 | 4 Thủy Binh + 3 Thủy Xạ + 1 Hổ | 30 | ❌ vượt 11% |
| 6 | 30 | 5 Thủy Binh + 2 Thủy Xà + 1 Cá Sấu | 29 | ✅ |
| 7 | 33 | 5 Thủy Binh + 2 Thủy Xạ + 1 Người Chết Đuối + 1 Cá Sấu | 38 | ❌ vượt 15% |
| 8 (elite) | 36 | 4 Thủy Binh + Thủy Tướng | 26 | ⚠️ elite chỉ 54% |
| 9 (elite) | 39 | 3 Thủy Binh + Thủy Tướng + Sứ Giả Vỏ | 32 | ✅ |
| 10 (boss) | 42 | Giao Long + 2 Thủy Binh | 48 | ❌ boss room đặc biệt |

**Sửa:**
- Phòng 5: bỏ 1 Hổ → 24 ✅
- Phòng 7: bỏ 1 Thủy Binh → 35 ⚠️ hoặc bỏ 1 Cá Sấu → 32 ✅
- Phòng 8: thêm 2 Thủy Binh → 32, elite = 44% ⚠️ vẫn dưới 40%? Elite 14/32 = 43,75% ✅
- Phòng 10 (boss): ngân sách riêng, không áp dụng công thức. Boss + adds tối đa 2.

> **Luật phòng boss:** boss + tối đa 2 add. Không bao giờ có 2 elite cùng boss.

---

## 6. Đường cong độ khó

### 6.1 Theo chương

```
hp_mult   = 1 + 0,25 × (chương − 1)     // 1,00 / 1,25 / 1,50
dmg_mult  = 1 + 0,15 × (chương − 1)     // 1,00 / 1,15 / 1,30
count_mult= 1 + 0,10 × (chương − 1)     // 1,00 / 1,10 / 1,20
```

### 6.2 Theo Độ Nứt

```
hp_mult_crack  = 1 + 0,03 × độ_nứt      // tối đa +30%
dmg_mult_crack = 1 + 0,02 × độ_nứt      // tối đa +20%
```

### 6.3 Theo số phòng đã qua

```
room_mult = 1 + 0,02 × số_phòng_đã_qua   // tối đa +20% ở phòng 10
```

### 6.4 Tổng hợp — ví dụ

| Tình huống | hp_mult | dmg_mult |
|---|---|---|
| Ch1, nứt 0, phòng 3 | 1,06 | 1,00 |
| Ch1, nứt 5, phòng 8 | 1,16 × 1,15 = 1,33 | 1,10 × 1,00 = 1,10 |
| Ch2, nứt 8, phòng 9 | 1,25 × 1,18 × 1,24 = 1,83 | 1,15 × 1,16 = 1,33 |
| Ch3, nứt 10, phòng 6 | 1,50 × 1,30 × 1,12 = 2,18 | 1,30 × 1,20 = 1,56 |

> **Kiểm tra:** ở trường hợp xấu nhất, địch mạnh **2,18×**. Người chơi ở run 25 mạnh **1,55×**. Vậy địch mạnh hơn tương đối **1,4×**. Đây là **quá khó**.

**Sửa:** giới hạn tổng `hp_mult` ≤ **1,8**. Nếu vượt, cắt `room_mult` trước.

### 6.5 Đường cong trong một run

| Phòng | Hệ số địch | Ghi chú |
|---|---|---|
| 1–2 | 1,00 | Dạy |
| 3–4 | 1,05 | |
| 5–6 | 1,12 | |
| 7 | 1,20 | Trước elite |
| 8–9 | 1,28 | Elite |
| 10 | 1,00 | Boss (boss có stat riêng) |

---

## 7. Kinh tế — kiểm tra

### 7.1 Thu nhập theo run

| Loại địch | Số lượng | Vàng/địch | Tổng |
|---|---|---|---|
| Thường | 38 | 5 | 190 |
| Elite | 2 | 32 | 64 |
| Boss | 1 | 125 | 125 |
| Rương | 2 | 25 | 50 |
| Nhiệm vụ | 1 | 40 | 40 |
| Bán đồ thừa | — | — | 30 |
| **Tổng** | | | **499** |

### 7.2 Chi tiêu qua 10 run

| Món | Giá | Số lần/10 run | Tổng |
|---|---|---|---|
| Thuốc | 40 | 8 | 320 |
| Đá Mài | 60 | 15 | 900 |
| Nâng cấp trang bị | 30–700 | ~12 bước | 2.100 |
| Xoá nguyền rủa | 150 | 3 | 450 |
| Mở ô kho | 300 | 1 | 300 |
| **Tổng chi** | | | **4.070** |

**Thu 10 run:** 4.990 vàng. **Dư:** 920 vàng.

> Kết luận: kinh tế **hơi dư** (18%). Đây là mức tốt — người chơi cảm thấy đủ nhưng không giàu. Nếu playtest thấy dư nhiều, tăng giá Đá Mài.

### 7.3 Nguyên hồn qua 25 run

| Nguồn | Số/run | 25 run |
|---|---|---|
| Elite | 3 | 75 |
| Boss | 5 | 125 |
| Rương | 1 | 25 |
| **Tổng** | **9** | **225** |

**Chi tiêu khả dụng:**
- Mở 4 vũ khí: 56
- Max 1 stat: 230
- → **Không đủ cả hai.** Người chơi phải chọn.

> Đây là **quyết định thiết kế quan trọng**: nguyên hồn là tài nguyên **khan hiếm có chủ ý**. Nó buộc người chơi chuyên môn hoá.

### 7.4 Cân bằng hai phe

| | Sơn | Thủy | Chênh |
|---|---|---|---|
| Máu trung bình GEN | 104,7 | 104,7 | 0% |
| Tốc trung bình GEN | 4,49 | 4,49 | 0% |
| eDPS trung bình vũ khí | 38,9 | 40,6 | **+4,4%** |
| An toàn trung bình | 3,2 | 3,0 | −6% |

> Lệch 4,4% eDPS nghiêng về Thủy. Bù lại Sơn an toàn hơn 6%. **Chấp nhận được** (±10% là ngưỡng).

---

## 8. Ban phước — kiểm tra sức mạnh

Mỗi ban phước được chấm **điểm sức mạnh** (0–10). Mục tiêu: mọi ban phước cùng bậc có điểm **±20%**.

### 8.1 Bậc Thường (mục tiêu ~3,0)

| Ban phước | Điểm | Ghi chú |
|---|---|---|
| `BLS-SON-C1` Dời Núi | 3,0 | Tường chắn tốt |
| `BLS-SON-C2` Thạch Thân | 2,8 | |
| `BLS-W-C1` Triều Lên | 2,9 | |
| `BLS-W-C2` Nước Nhớ | 3,1 | |
| `BLS-GIONG-C1` Ngựa Sắt | 3,2 | |
| `BLS-GIONG-C2` Tre Làng | 2,7 | |
| `BLS-LIEU-C1` Đồng Xu | 2,5 | May mắn yếu |
| `BLS-LIEU-C2` Vai Diễn | 3,4 | Mạnh hơn mức C |
| `BLS-NGAN-C1` Mắt Thú | 2,9 | |
| `BLS-NGAN-C2` Bẫy Tre | 3,0 | |
| `BLS-THOAI-C1` Mang | 2,6 | Chỉ hữu ích ch2 |
| `BLS-THOAI-C2` Lặn | 2,4 | Chỉ hữu ích ch2 |
| `BLS-LLQ-C1` Vảy Rồng | 3,0 | |
| `BLS-LLQ-C2` Hơi Biển | 2,8 | |
| `BLS-AUCO-C1` Trăm Con | 3,3 | |
| `BLS-AUCO-C2` Sữa Mẹ | 2,7 | |
| `BLS-LIEU2-C1` Bánh Chưng | 2,8 | |
| `BLS-LIEU2-C2` Bánh Giầy | 2,6 | |

**Vấn đề:** `BLS-LIEU-C2` (3,4) và `BLS-THOAI-C2` (2,4) lệch 42%.

**Sửa:**
- `BLS-LIEU-C2`: đổi thành "đổi 1 ban phước thành **cùng bậc**" (không nâng bậc) → 3,0.
- `BLS-THOAI-C2`: thêm "+10% tốc khi ướt" → 2,9.

### 8.2 Bậc Hiếm (mục tiêu ~5,5)

| Ban phước | Điểm | Ghi chú |
|---|---|---|
| `BLS-SON-R1` Sơn Băng | 5,4 | |
| `BLS-W-R1` Tan Vào Nước | 5,8 | Mạnh |
| `BLS-GIONG-R1` Vươn Vai | 5,2 | Cần 8 mạng mới có giá trị |
| `BLS-LIEU-R1` Đổi Trắng Thay Đen | 5,6 | Vui nhưng khó đo |
| `BLS-NGAN-R1` Đi Rừng | 5,0 | |
| `BLS-THOAI-R1` Thở Nước | 4,2 | Quá hẹp |
| `BLS-LLQ-R1` Phun Lửa | 6,1 | Mạnh nhất bậc |
| `BLS-AUCO-R1` Bọc Trứng | 5,5 | |
| `BLS-LIEU2-R1` Vườn Nhà | 4,8 | |

**Sửa:**
- `BLS-THOAI-R1`: thêm "hồi 5 máu/giây khi đứng trong nước" đã có — nhưng ch2 mới dùng. Đổi thành "hồi 3 máu/giây khi **ướt**" (ướt áp dụng cả trên cạn sau khi bị đòn Thủy) → 5,3.
- `BLS-LLQ-R1`: giảm vệt lửa 3 m → 2 m → 5,6.

### 8.3 Bậc Huyền thoại (mục tiêu ~8,0)

| Ban phước | Điểm | Ghi chú |
|---|---|---|
| `BLS-SON-L1` Bia Sống | 7,8 | |
| `BLS-W-L1` Thuỷ Triều Đen | 8,2 | |
| `BLS-GIONG-L1` Bay Lên Trời | 8,8 | Hồi sinh = mạnh nhất |
| `BLS-LIEU-L1` Bốn Mặt | 7,2 | Ngẫu nhiên, khó tính |
| `BLS-NGAN-L1` Chúa Sơn Lâm | 7,5 | |
| `BLS-THOAI-L1` Mẫu Gọi | 6,8 | Yếu nhất bậc |
| `BLS-LLQ-L1` Trăm Trứng | 8,5 | Hồi sinh có điều kiện |
| `BLS-AUCO-L1` Mẹ Của Tất Cả | 8,0 | |
| `BLS-LIEU2-L1` Mùa Vàng | 8,3 | +1 nguyên hồn/phòng = 10/run |

**Sửa:**
- `BLS-THOAI-L1`: 2 Bọt Nước đồng minh → **4** Bọt, và Bọt đồng minh gây 15 sát thương (không phải 25) → 7,6.
- `BLS-GIONG-L1`: hồi sinh 25% máu + 3 s bất tử → giảm còn **2 s** bất tử → 8,3.
- `BLS-LIEU2-L1`: +1 nguyên hồn/phòng quá mạnh (10/run = tăng 100%). Đổi thành **30% cơ hội** +1 nguyên hồn/phòng → 7,9.

> Sau khi sửa: bậc L từ 6,8–8,8 → 7,2–8,5. Vẫn lệch 18%. Chấp nhận.

---

## 9. Pacing tiến trình

### 9.1 Số run để mở khoá

| Mốc | Số run | Tổng giờ | Cảm giác |
|---|---|---|---|
| Thắng chương I | 6–9 | 3–5 h | "Mình hiểu game" |
| Mở hết 6 vũ khí | 10–14 | 5–7 h | "Mình có lựa chọn" |
| Max 1 stat | 20–28 | 10–14 h | "Mình mạnh thật" |
| Thắng chương II | 14–20 | 8–11 h | |
| Chương III | 20–26 | 12–16 h | |
| Hoàn thành 1 phe | 24–30 | 14–18 h | |
| Hoàn thành 2 phe | 45–55 | 25–32 h | |
| 100% | 80–100 | 45–60 h | |

### 9.2 Điểm rơi của người chơi

| Giờ | Tỷ lệ còn chơi | Lý do rời |
|---|---|---|
| 1 h | 85% | Cảm giác đánh chưa tốt |
| 3 h | 60% | Khó quá, không hiểu thiên ân |
| 8 h | 35% | Chương II lặp lại |
| 15 h | 20% | Hết nội dung phe mình |
| 25 h | 10% | Không muốn chơi phe kia |

> **Mục tiêu:** nâng tỷ lệ ở mốc 3 h từ 60% → 75% bằng cách cải thiện onboarding thiên ân.

---

## 10. Bảng kiểm tra nhanh cho playtest

Copy bảng này vào mỗi buổi test. Đánh dấu ✅/❌.

| # | Kiểm tra | Ngưỡng | Kết quả |
|---|---|---|---|
| 1 | Giết Thủy Binh trong 1 combo | ≤ 1,4 s | |
| 2 | Giết Cá Sấu Đá trong 2 combo | ≤ 2,8 s | |
| 3 | Elite sống sót ≥ 8 s | ≥ 8 s | |
| 4 | Boss sống sót ≥ 90 s | ≥ 90 s | |
| 5 | Người chơi đầu game chịu được 8 đòn | ≥ 8 | |
| 6 | Không vũ khí nào > 1,25 × trung vị eDPS | ≤ 51 | |
| 7 | Không phòng nào vượt ngân sách 15% | ≤ 15% | |
| 8 | Số địch cùng lúc ≤ 7 | ≤ 7 | |
| 9 | Thời gian 1 run | 25–35 phút | |
| 10 | Số lần chết để thắng ch1 | 4–6 | |
| 11 | Người chơi dùng ≥ 3 vũ khí trong 10 run | ≥ 3 | |
| 12 | Người chơi nhận ra thần đang giận mà không cần nói | Có/Không | |
| 13 | Người chơi không bị kẹt ở bất kỳ phòng nào > 3 phút | ≤ 3 phút | |
| 14 | FPS trung bình trên máy mục tiêu | ≥ 60 | |

---

## 11. Số liệu cần đo (chưa có)

Các số sau **chưa thể xác định** cho tới khi có build chơi được:

| Số liệu | Cách đo | Ưu tiên |
|---|---|---|
| Thời gian phản ứng trung bình của người chơi | Test 10 người, đo thời gian né đòn | Cao |
| Ngưỡng cảm nhận hitstop | Test A/B 60/100/120 ms | Cao |
| Khả năng đọc 64 px silhouette | Test 20 người, 25 sprite | Cao |
| Tỷ lệ hiểu hệ thiên ân sau 5 run | Phỏng vấn | **Rất cao** |
| Thời gian tải màn hình | Profiler | Trung bình |
| Dung lượng RAM đỉnh | Profiler | Trung bình |
| Tỷ lệ rơi đồ thực tế | Log 100 run | Trung bình |

---

## 12. Những con số **không** được đổi mà không có lý do

Đây là các số đã được chốt trong `docs/DECISIONS.md` — không được sửa trong file này:

| Số | Nguồn | Lý do |
|---|---|---|
| Dash 3,5 m / 0,18 s | D-012 | Ngân sách quãng đường trong motor |
| Knockback cap 2,0 m | D-013 | Cảm giác đánh |
| Sprite H=340 px, PPU 154,5 | D-007 | Toàn bộ art pipeline |
| Ortho size 7 | D-008 | Bố cục phòng |
| Collider bán kính 0,35 / cao 0,70 | D-010 | Footprint |
| Death lock 1,5 s | CONSISTENCY-REVIEW | |

---

## Lịch sử phiên bản

| 1.0 | 2026-11-17 | Tạo mới: công thức, TTK, ngân sách, kinh tế, 14 điểm kiểm tra | DeepSeek Harness |
