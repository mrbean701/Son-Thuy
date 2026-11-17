# 07 — HỆ THỐNG TIẾN TRIỂN

> Phiên bản 1.0 · 2026-11-17 · Nhãn: 🟨 ĐỀ XUẤT (yêu cầu gốc 🟩 được ghi rõ)
> File này chứa hệ thống **khó nhất** của dự án: thiên ân ẩn. Đọc kỹ §4.

---

## 1. Hai loại tiền tệ — và lý do phải là hai

🟩 Yêu cầu gốc: *"vàng là tiền tệ trao đổi duy nhất"*, *"nguyên hồn chỉ rơi từ địch"*.

| | **VÀNG** | **NGUYÊN HỒN** |
|---|---|---|
| Nguồn | Địch, rương, bán đồ, nhiệm vụ | **Chỉ** từ địch (thường/elite/boss) |
| Vai trò | Trao đổi: mua, bán, nâng cấp trang bị | Tu luyện: tăng base stat, nghi lễ |
| Mất khi chết | Không | Không |
| Có thể mua bằng tiền thật? | **Không** | **Không** |
| Có thể bán? | — | **Không** (không thể chuyển hoá) |

**Luật cứng:** nguyên hồn **không bao giờ** đổi được thành vàng, và vàng **không bao giờ** mua được nguyên hồn. Hai đường cong tiến trình hoàn toàn tách biệt.

> Lý do thiết kế: nếu đổi được, người chơi sẽ tối ưu hoá một loại tiền và bỏ qua loại kia. Tách biệt buộc họ phải **chơi cả hai hệ**.

### 1.1 Tốc độ thu nhập mục tiêu

| Nguồn | Vàng/run | Nguyên hồn/run |
|---|---|---|
| Địch thường (~40 địch) | 200–320 | 0 |
| Elite (1–2) | 50–80 | 2–4 |
| Boss (1) | 100–150 | 5 |
| Rương (2) | 40–60 | 0–2 |
| Nhiệm vụ phụ | 20–60 | 0–1 |
| **Tổng/run** | **410–670** | **7–12** |

> Con số này dùng để cân giá ở §7. Nếu playtest cho thấy run ngắn hơn, giảm giá tương ứng.

---

## 2. Nguyên hồn — tu luyện

### 2.1 Ba cách dùng

| Cách | Nơi | Hiệu quả | Nhãn |
|---|---|---|---|
| **Tăng base stat** | Hầm Nguyên Hồn (hub) | Vĩnh viễn, áp dụng mọi run | 🟩 |
| **Nghi Lễ Dâng** | Bàn Thờ (hub) | Tăng mạnh 1 stat, có **giá ẩn** | 🟩 |
| **Đánh thức vũ khí** | Lò Rèn (hub) | Mở khoá vũ khí mới | 🟨 |

### 2.2 Bảng tăng base stat

Mỗi stat có **10 bậc**. Giá tăng dần.

| Bậc | Giá (nguyên hồn) | Hiệu quả mỗi bậc | Tổng luỹ kế |
|---|---|---|---|
| 1 | 2 | +4 máu tối đa | +4 |
| 2 | 3 | +4 máu | +8 |
| 3 | 5 | +4 máu | +12 |
| 4 | 8 | +4 máu | +16 |
| 5 | 12 | +4 máu | +20 |
| 6 | 18 | +4 máu | +24 |
| 7 | 26 | +4 máu | +28 |
| 8 | 36 | +4 máu | +32 |
| 9 | 50 | +4 máu | +36 |
| 10 | 70 | +4 máu | **+40** |
| **Tổng** | **230** | | **+40 máu** |

> 230 nguyên hồn để max 1 stat. Với 7–12 nguyên hồn/run → **20–33 run** cho một stat. Đây là **đường cong dài hạn** có chủ ý.

**Bảy stat có thể tăng:**

| Stat | Mỗi bậc | Tổng ở bậc 10 | Ghi chú |
|---|---|---|---|
| Máu tối đa | +4 | +40 | |
| Sát thương | +1,5% | +15% | Nhân với mọi nguồn |
| Tốc chạy | +0,8% | +8% | |
| Hồi chiêu | −1,2% | −12% | |
| Poise | +2 | +20 | |
| May mắn | +1 | +10 | Ảnh hưởng rơi đồ, nâng cấp |
| Hút nguyên hồn | +2% | +20% | Tăng nguyên hồn nhận được |

> **"Hút nguyên hồn"** là stat đặc biệt: nó tăng tốc chính đường cong nguyên hồn. Đây là **đầu tư có lãi** — nhưng chỉ có lãi sau ~15 run. Người chơi mới không nên mua.

### 2.3 Nghi Lễ Dâng — cơ chế "giá ẩn"

🟩 Yêu cầu gốc: *"dùng nguyên hồn để nâng base stat HOẶC hiến tế với cái giá ẩn/ngẫu nhiên"*.

**Cách hoạt động:**

1. Người chơi chọn 1 stat muốn tăng **mạnh** (gấp 3 lần bình thường).
2. Trả giá **hiển thị**: 3 × giá bậc kế tiếp.
3. Có một **giá ẩn** — không hiển thị, không giải thích.

**Bảng giá ẩn** (xác suất phụ thuộc thiên ân — xem §4.5):

| Kết quả | Xác suất cơ bản | Hiệu ứng |
|---|---|---|
| Không có gì thêm | 55% | Chỉ mất nguyên hồn |
| Một stat khác −1 bậc | 20% | Stat ngẫu nhiên trong 6 stat còn lại |
| Mất 1 ô ban phước ở run kế | 12% | Vũ khí chỉ còn 2 ô |
| Mất 1 mẩu ký ức | 8% | Mẩu cũ nhất biến mất |
| Gắn 1 nguyền rủa 3 run | 5% | Nguyền rủa không xoá được |

**Tại sao người chơi vẫn dùng?** Vì nó **nhanh gấp 3**. Đây là đánh cược có lý trí: nếu bạn tự tin vào may mắn hoặc thiên ân cao, nó rất lời.

> **Đây là cơ chế "hidden cost" đúng nghĩa**: người chơi không bao giờ được cho xem bảng xác suất trong game. Họ học bằng cách chơi và bằng cách nói chuyện với thần.

### 2.4 Đánh thức vũ khí

| Vũ khí | Giá mở khoá | Điều kiện |
|---|---|---|
| 2 vũ khí đầu (mỗi phe) | 0 | Có sẵn |
| 2 vũ khí giữa | 8 | Hạ elite đầu tiên |
| 2 vũ khí cuối | 20 | Hạ boss chương I |

> Tổng **28 nguyên hồn** để mở hết 1 phe. Cộng với 230/stat, người chơi phải chọn: mở vũ khí hay tăng stat.

---

## 3. Ban phước

🟩 Yêu cầu gốc: *"ban phước và nguyền rủa"*, *"cảm hứng từ truyện cổ tích Việt Nam và hoa văn trống đồng"*.

### 3.1 Cấu trúc

| Yếu tố | Giá trị |
|---|---|
| Tổng số ban phước | **36** (9 thần × 4) |
| Số nhận mỗi run | 5–8 |
| Cách nhận | Chọn 1 trong 3 (elite), 1 trong 2 (boss), hoặc bàn thờ |
| Mất khi chết | ✅ **Tất cả** |
| Gắn vào vũ khí | ✅ Tối đa 3 ô |
| Cộng dồn | Cùng thần: có synergy. Khác thần: trung tính |

### 3.2 Bốn bậc

| Bậc | Ký hiệu | Số lượng | Đặc điểm |
|---|---|---|---|
| **Thường** | `C` | 18 | +số, đổi nhỏ |
| **Hiếm** | `R` | 9 | Đổi hành vi |
| **Huyền thoại** | `L` | 6 | Đổi cách chơi cả run |
| **Tàn** | `B` | 3 | Mạnh nhưng có giá |

### 3.3 Ba mươi sáu ban phước

#### Nhà `DEI-SON` — Núi, đá, thề

| ID | Tên | Bậc | Hiệu ứng |
|---|---|---|---|
| `BLS-SON-C1` | **Dời Núi** | C | Finisher tạo tường đá 2 m, tồn tại 3 s |
| `BLS-SON-C2` | **Thạch Thân** | C | +25 poise, −5% tốc |
| `BLS-SON-R1` | **Sơn Băng** | R | Khi Thạch Lực đầy, đòn kế tiếp gây AoE 4 m |
| `BLS-SON-L1` | **Bia Sống** | L | Mỗi 30 s, miễn nhiễm 1 đòn hoàn toàn |

#### Nhà `DEI-W` — Nước, triều, ký ức

| ID | Tên | Bậc | Hiệu ứng |
|---|---|---|---|
| `BLS-W-C1` | **Triều Lên** | C | +15% tốc khi Triều Lực > 60 |
| `BLS-W-C2` | **Nước Nhớ** | C | Địch trúng đòn bị đánh dấu 4 s, +10% sát thương nhận |
| `BLS-W-R1` | **Tan Vào Nước** | R | Dash để lại một bản sao mờ 1 s, hút đòn |
| `BLS-W-L1` | **Thuỷ Triều Đen** | L | Mỗi 20 s, toàn bộ địch trong 8 m bị làm chậm 60% trong 3 s |

#### Nhà `DEI-GIONG` — Chiến tranh, sức mạnh đột biến

| ID | Tên | Bậc | Hiệu ứng |
|---|---|---|---|
| `BLS-GIONG-C1` | **Ngựa Sắt** | C | +10% sát thương khi máu < 50% |
| `BLS-GIONG-C2` | **Tre Làng** | C | Mỗi địch hạ: hồi 2 máu |
| `BLS-GIONG-R1` | **Vươn Vai** | R | Mỗi 8 địch hạ: +5% sát thương vĩnh viễn trong run (tối đa +40%) |
| `BLS-GIONG-L1` | **Bay Lên Trời** | L | Khi chết, hồi sinh 1 lần với 25% máu và 3 s bất tử |

#### Nhà `DEI-LIEU` — Số phận, may rủi, sân khấu

| ID | Tên | Bậc | Hiệu ứng |
|---|---|---|---|
| `BLS-LIEU-C1` | **Đồng Xu** | C | +15 may mắn |
| `BLS-LIEU-C2` | **Vai Diễn** | C | Đổi ngẫu nhiên 1 ban phước khác thành ban phước hiếm |
| `BLS-LIEU-R1` | **Đổi Trắng Thay Đen** | R | Mỗi phòng, 1 địch ngẫu nhiên đổi phe (tấn công địch khác) |
| `BLS-LIEU-L1` | **Bốn Mặt** | L | Chọn 1 trong 4 hiệu ứng ngẫu nhiên mỗi khi vào phòng |

#### Nhà `DEI-MAU-THUONG-NGAN` — Rừng, săn bắt

| ID | Tên | Bậc | Hiệu ứng |
|---|---|---|---|
| `BLS-NGAN-C1` | **Mắt Thú** | C | Thấy máu địch chính xác hơn; +10% sát thương lên địch < 30% máu |
| `BLS-NGAN-C2` | **Bẫy Tre** | C | Địch lao vào bị trúng bẫy 20 sát thương (1 lần/phòng) |
| `BLS-NGAN-R1` | **Đi Rừng** | R | +20% tốc ngoài chiến đấu, hồi máu 1%/giây ngoài chiến đấu |
| `BLS-NGAN-L1` | **Chúa Sơn Lâm** | L | Triệu hồi 1 Hổ Đá đồng minh (máu 80, sát thương 15) |

#### Nhà `DEI-MAU-THOAI` — Nước, hơi thở

| ID | Tên | Bậc | Hiệu ứng |
|---|---|---|---|
| `BLS-THOAI-C1` | **Mang** | C | Hơi +60% |
| `BLS-THOAI-C2` | **Lặn** | C | Không bị làm chậm bởi nước |
| `BLS-THOAI-R1` | **Thở Nước** | R | Không bao giờ ngạt; mỗi 10 s hồi 5 máu khi đứng trong nước |
| `BLS-THOAI-L1` | **Mẫu Gọi** | L | Triệu hồi 2 Bọt Nước đồng minh mỗi phòng |

#### Nhà `DEI-LLQ` — Rồng, nguồn gốc

| ID | Tên | Bậc | Hiệu ứng |
|---|---|---|---|
| `BLS-LLQ-C1` | **Vảy Rồng** | C | +8% giáp |
| `BLS-LLQ-C2` | **Hơi Biển** | C | +10% sát thương nguyên tố |
| `BLS-LLQ-R1` | **Phun Lửa** | R | Kỹ năng vũ khí để lại vệt lửa 3 m |
| `BLS-LLQ-L1` | **Trăm Trứng** | L | Mỗi run, 1 lần hồi sinh tại chỗ với 40% máu |

#### Nhà `DEI-AUCO` — Mẹ, sinh sản

| ID | Tên | Bậc | Hiệu ứng |
|---|---|---|---|
| `BLS-AUCO-C1` | **Trăm Con** | C | +20 máu tối đa |
| `BLS-AUCO-C2` | **Sữa Mẹ** | C | Hồi máu +50% |
| `BLS-AUCO-R1` | **Bọc Trứng** | R | Khi máu < 25%: tạo khiên 40 máu, 1 lần/run |
| `BLS-AUCO-L1` | **Mẹ Của Tất Cả** | L | Chia sát thương nhận cho mọi địch đồng minh trong 10 m |

#### Nhà `DEI-LANG-LIEU` — Lúa gạo, nghề, khiêm

| ID | Tên | Bậc | Hiệu ứng |
|---|---|---|---|
| `BLS-LIEU2-C1` | **Bánh Chưng** | C | Mỗi phòng nghỉ: hồi thêm 20% máu |
| `BLS-LIEU2-C2` | **Bánh Giầy** | C | +15% hiệu quả mọi hồi máu |
| `BLS-LIEU2-R1` | **Vườn Nhà** | R | Mỗi phòng: nhận 1 nguyên liệu ngẫu nhiên |
| `BLS-LIEU2-L1` | **Mùa Vàng** | L | Mỗi phòng: +1 nguyên hồn |

> `BLS-LIEU2-*` dùng hậu tố `2` để tránh trùng với `DEI-LIEU` (Liễu Hạnh). Quy ước này phải ghi vào `17-PHU-LUC-B-BANG-TEN.md`.

### 3.4 Synergy

Khi có **3 ban phước cùng một nhà**, kích hoạt **Ấn Nhà**:

| Nhà | Ấn | Hiệu ứng |
|---|---|---|
| Sơn | **Ấn Núi** | Poise +50%, không bị đẩy lùi |
| Nước | **Ấn Triều** | Hồi dash −40% |
| Gióng | **Ấn Trận** | +20% sát thương khi có ≥3 địch trong 4 m |
| Liễu | **Ấn Số** | 10% cơ hội đòn đánh gây ×3 sát thương |
| Ngàn | **Ấn Rừng** | Địch không thể phục kích |
| Thoải | **Ấn Hơi** | Miễn nhiễm làm chậm |
| LLQ | **Ấn Rồng** | +15% sát thương nguyên tố, miễn nhiễm lửa |
| Âu Cơ | **Ấn Mẹ** | Hồi sinh miễn phí 1 lần/run |
| Lang Liêu | **Ấn Mùa** | +2 vàng mỗi địch |

> **Luật:** chỉ **một** Ấn Nhà hoạt động tại một thời điểm. Nếu có nhiều, Ấn của nhà có nhiều ban phước nhất thắng. Đây là **quyết định build quan trọng**.

---

## 4. Thiên ân ẩn — hệ thống khó nhất

🟩 Yêu cầu gốc:
- *"thiên ân là ẩn, thể hiện qua hội thoại/giọng điệu"*
- *"thiên ân cao → phần thưởng; thiên ân thấp → thử thách thù địch/nguyền rủa"*

### 4.1 Nguyên tắc

**Không bao giờ hiển thị số.** Không thanh, không phần trăm, không biểu tượng mức độ.

Người chơi chỉ có **ba kênh** để suy ra:

| Kênh | Độ tin cậy | Ví dụ |
|---|---|---|
| **Giọng điệu** trong chat | Cao | Câu ngắn dần, hoặc dài dần |
| **Tần suất** xuất hiện | Trung bình | Thần im lặng nhiều hơn |
| **Quà tặng** | Cao | Thần cho đồ khi vào run |

**Luật thiết kế:** nếu người chơi có thể **đo** thiên ân bằng cách đếm, hệ thống đã hỏng. Họ phải **cảm**.

### 4.2 Thang 6 bậc (nội bộ, không hiển thị)

| Bậc | Khoảng | Tên nội bộ | Biểu hiện |
|---|---|---|---|
| 0 | 0–9 | **Bỏ** | Thần không trả lời. Kỹ năng thần không hoạt động. |
| 1 | 10–24 | **Lạnh** | Trả lời 1 từ. Không cho quà. Nghi lễ có giá ẩn cao. |
| 2 | 25–44 | **Xa** | Trả lời ngắn, không hỏi lại. |
| 3 | 45–64 | **Vừa** | Trả lời bình thường. |
| 4 | 65–84 | **Gần** | Trả lời dài, có khi hỏi lại. Thỉnh thoảng cho quà. |
| 5 | 85–94 | **Tin** | Cho 1 lựa chọn ban phước thêm mỗi run. Gọi người chơi bằng tên riêng. |
| 6 | 95–100 | **Thề Chung** | Mở kỹ năng thần độc quyền. Mở điều kiện kết thúc 3. |

### 4.3 Sáu tầng giọng — ví dụ với `DEI-SON`

Cùng một câu hỏi: *"Ngươi có định khắc lại bia không?"*

| Bậc | Lời thoại |
|---|---|
| 0 | *(không trả lời)* |
| 1 | "Khắc." |
| 2 | "Ngươi hỏi làm gì? Ngươi biết phải khắc." |
| 3 | "Bia không tự lành. Ngươi cũng không." |
| 4 | "Ta đã thấy ngươi chết ba lần. Lần này ngươi khắc được không?" |
| 5 | "Con. Đá này nặng hơn ngươi tưởng. Nhưng ta đứng sau ngươi." |
| 6 | "Chúng ta cùng khắc. Cả hai." |

> **Quy tắc viết:** không bậc nào được **nói ra** mức thiên ân. Không ai nói "ta hài lòng". Chỉ có **cách nói** đổi.

### 4.4 Cách thiên ân thay đổi

| Hành động | Δ |
|---|---|
| Hoàn thành nhiệm vụ phụ của thần | **+8** |
| Từ chối nhiệm vụ phụ của thần | **−10** |
| Dâng lễ ở bàn thờ (nguyên hồn) | +5 |
| Chọn ban phước của thần | +2 |
| Chọn ban phước của thần khác | −1 (với thần kia) |
| Tin lời thần trong lựa chọn cốt truyện | +6 / −6 |
| Chết | −2 (thần bảo trợ thấy bạn yếu) |
| Hạ boss | +5 |
| Dùng Nghi Lễ Dâng | −3 (thần không thích bị ép) |
| Bỏ qua phòng của thần | −4 |

**Luật:** Δ **không bao giờ** hiển thị. Nhưng người chơi có thể suy ra từ phản ứng.

### 4.5 Ảnh hưởng cơ chế (phải học được, không được nói)

| Bậc | Kỹ năng thần | Nghi lễ (giá ẩn) | Quà | Nhiệm vụ |
|---|---|---|---|---|
| 0 | **Không hoạt động** | +40% xác suất giá ẩn | Không | Không cho |
| 1 | Hoạt động, +50% hồi chiêu | +25% | Không | Chỉ nhiệm vụ bắt buộc |
| 2 | Bình thường | +10% | Không | |
| 3 | Bình thường | Cơ bản | Không | |
| 4 | Bình thường | −15% | 1 lần/run: 1 món đồ | Nhiệm vụ ẩn |
| 5 | −20% hồi chiêu | −30% | 1 lần/run: chọn 1/4 ban phước | Nhiệm vụ ẩn + thưởng |
| 6 | Kỹ năng độc quyền | −50% | Mỗi run: 1 món hiếm | Mở `QST-H-*` |

### 4.6 Án phạt khi thiên ân thấp

🟩 *"thiên ân thấp → thử thách thù địch/nguyền rủa"*

Khi thiên ân ≤ 24 (bậc 0–1), thần gửi **Thử Thách**:

| Bậc | Thử thách | Tần suất |
|---|---|---|
| 1 | Một phòng bị gắn modifier bất lợi (địch +20% máu) | 1 lần/run |
| 0 | Toàn bộ run bị gắn **1 nguyền rủa ngẫu nhiên**; kỹ năng thần không dùng được | Mọi run |

**Cách thoát:** hoàn thành 2 nhiệm vụ phụ của thần đó, hoặc dâng 20 nguyên hồn.

> **Đây là "hình phạt có lối thoát"**. Không bao giờ khoá người chơi vĩnh viễn.

### 4.7 Cách người chơi học được hệ thống

Đây là **bài toán UX** khó nhất. Bốn biện pháp:

1. **Nhất quán tuyệt đối.** Cùng một hành động luôn cho cùng một hướng Δ. Không ngẫu nhiên.
2. **Phản hồi tức thì.** Sau mỗi lựa chọn, thần nói ngay — dù chỉ một từ.
3. **Ba lần lặp lại.** Mỗi quy luật phải được thể hiện ít nhất 3 lần trước khi quan trọng.
4. **Một nhân vật "thông dịch".** Sứ Giả (diệc đá) có thể nói: *"Ngài không thích khi ngươi hỏi nhiều."* — nhưng **không** nói con số.

> **Không bao giờ** thêm tooltip "Thiên ân: 62/100" dù chỉ trong chế độ dev. Nếu cần debug, dùng log file.

---

## 5. Nguyền rủa

| ID | Tên | Nguồn | Hiệu ứng |
|---|---|---|---|
| `CUR-CAM-01` | **Ghen** | Tấm Cám | Mỗi lần hồi máu, mất 1 vàng |
| `CUR-CAM-02` | **Giả Hình** | Tấm Cám | Địch trông giống địch khác (sai silhouette) |
| `CUR-CAM-03` | **Tro Tàn** | Tấm Cám | Chết cháy gây thêm 10 sát thương |
| `CUR-THE-01` | **Nứt** | Lời thề | Mỗi phòng, mất 2 máu tối đa (hồi khi hết run) |
| `CUR-THE-02` | **Quên** | Lời thề | Không thấy bản đồ nhỏ |
| `CUR-THE-03` | **Nặng** | Lời thề | +30% thời gian recover |
| `CUR-THE-04` | **Khô** | Lời thề | Không hồi máu ở phòng nghỉ |
| `CUR-WATER-01` | **Ngạt Sớm** | Thủy | Hơi giảm 2× tốc |
| `CUR-WATER-02` | **Ướt** | Thủy | Sát thương lửa +50% lên người chơi |
| `CUR-STONE-01` | **Cứng** | Sơn | −20% tốc |
| `CUR-STONE-02` | **Nặng Chân** | Sơn | Dash chỉ còn 1 lượt |
| `CUR-BLOOD-01` | **Chảy** | Chung | Mất 1 máu/giây khi máu > 80% |

**Luật:**
- Tối đa **3** nguyền rủa cùng lúc.
- Mỗi nguyền rủa có **lối thoát**: xoá bằng Đá Dâng (80 vàng), hoặc hoàn thành nhiệm vụ, hoặc hết run.
- Nguyền rủa **không bao giờ** gây chết trực tiếp (không sát thương tức thời > 5).

---

## 6. Trang bị

### 6.1 Sáu ô

| Ô | Loại | Hiệu ứng chính |
|---|---|---|
| `EQ-HEAD` | Mũ/giáp đầu | Poise, giáp |
| `EQ-CHEST` | Giáp thân | Giáp, máu |
| `EQ-HANDS` | Găng | Sát thương, tốc đánh |
| `EQ-FEET` | Giày | Tốc, dash |
| `EQ-RING1` | Nhẫn | Stat phụ |
| `EQ-RING2` | Nhẫn | Stat phụ |

### 6.2 Ba bậc trang bị

| Bậc | Tên | Số dòng stat | Nguồn |
|---|---|---|---|
| 1 | **Đồ Sống** | 1 | Rương, shop |
| 2 | **Đồ Đồng** | 2 | Elite, shop |
| 3 | **Đồ Thề** | 3 + 1 hiệu ứng | Boss, nhiệm vụ |

### 6.3 Nâng cấp — công thức "giảm dần"

🟩 Yêu cầu gốc: *"nâng cấp trang bị bằng vàng + nguyên hồn + vật phẩm nâng cấp, xác suất giảm dần"*.

Mỗi món có 10 cấp (`+0` → `+10`).

| Bước | Vàng | Nguyên hồn | Đá Mài | Xác suất | Nếu thất bại |
|---|---|---|---|---|---|
| +0→+1 | 30 | 1 | 1 | **100%** | — |
| +1→+2 | 50 | 1 | 1 | **95%** | Mất nguyên liệu |
| +2→+3 | 80 | 2 | 1 | **88%** | Mất nguyên liệu |
| +3→+4 | 120 | 2 | 2 | **78%** | Mất nguyên liệu |
| +4→+5 | 180 | 3 | 2 | **66%** | Mất nguyên liệu |
| +5→+6 | 260 | 4 | 3 | **52%** | Mất nguyên liệu |
| +6→+7 | 360 | 5 | 3 | **38%** | **−1 cấp** (15%) |
| +7→+8 | 500 | 7 | 4 | **26%** | −1 cấp (20%) |
| +8→+9 | 700 | 10 | 5 | **16%** | −1 cấp (25%) |
| +9→+10 | 950 | 14 | 6 | **8%** | −1 cấp (30%) |

**Tổng để +10 một món:** 3.230 vàng, 49 nguyên hồn, 28 Đá Mài.

> Với 7–12 nguyên hồn/run, một món +10 tốn **4–7 run**. Đây là mục tiêu dài hạn hợp lý.

### 6.4 Ảnh hưởng của May mắn

```
xác suất thực = xác suất gốc × (1 + may_mắn / 100)
```

Với may mắn 10: bước +9→+10 thành 8,8%. Không nhiều — đúng ý đồ. May mắn là **trang trí**, không phải bắt buộc.

### 6.5 Vật liệu nâng cấp

| Vật liệu | Nguồn | Ghi chú |
|---|---|---|
| **Đá Mài** | Rương, địch đá, shop (60 vàng) | Vật liệu chính |
| **Tro Đồng** | Elite phe Sơn | Cho trang bị Đồng |
| **Vỏ Điệp** | Elite phe Thủy | Cho trang bị Đồng |
| **Mảnh Bia** | Boss | Cho trang bị Thề |

### 6.6 Bán

| Bậc | Giá bán |
|---|---|
| Đồ Sống | 30% giá mua |
| Đồ Đồng | 35% |
| Đồ Thề | **Không bán được** |

---

## 7. Kinh tế — bảng giá

### 7.1 Chợ Đá (hub)

| Món | Giá | Ghi chú |
|---|---|---|
| Thuốc hồi 50 máu (mang vào run) | 40 | Tối đa 3 |
| Đá Mài ×1 | 60 | |
| Trang bị Đồ Sống ngẫu nhiên | 120 | |
| Trang bị Đồ Đồng ngẫu nhiên | 400 | Mở sau boss I |
| Xoá 1 nguyền rủa | 150 | |
| Giảm 1 Độ Nứt | 200 | +2 nguyên hồn |
| Mở ô trang bị | 300 | |
| Đổi tên một mẩu ký ức | 100 | Thuần tuý vai diễn |

### 7.2 Đá Dâng (trong run)

| Lễ vật | Giá | Hiệu quả |
|---|---|---|
| Hồi 30% máu | 40 | |
| Đổi 1 ban phước | 60 | |
| Xoá 1 nguyền rủa | 80 | |
| Mở khoá rương | 25 | |
| +1 nguyên hồn | 100 | |
| Chọn lại thân xác kế tiếp | 150 | Chỉ dùng được 1 lần/run, ở phòng nghỉ |

### 7.3 Cân bằng thu/chi

| | Vàng | Nguyên hồn |
|---|---|---|
| Thu/run | 410–670 | 7–12 |
| Chi bắt buộc/run | 40–100 (thuốc) | 0 |
| Chi dài hạn/run | 300–500 (nâng cấp) | 5–10 |
| **Dư/run** | **0–200** | **0–4** |

> Người chơi **không bao giờ** dư dả. Đây là chủ ý — mọi quyết định mua đều là đánh đổi.

---

## 8. Vật phẩm bị cấm

🟩 Yêu cầu gốc: *"vật phẩm bị cấm tự động cất vào kho, không bán được, không nâng cấp được"*.

### 8.1 Sáu vật phẩm cấm

| ID | Tên | Nguồn | Hiệu ứng | Lý do bị cấm (trong truyện) |
|---|---|---|---|---|
| `ITM-BAN-01` | **Mảnh Bia** | Boss | +5% sát thương cho mỗi mảnh (tối đa 3) | Nó là một phần của lời thề |
| `ITM-BAN-02` | **Tro Kẻ Phản Thề** | Sự kiện | +15% sát thương, −15% máu tối đa | Tro của người đã phá thề |
| `ITM-BAN-03` | **Trống Đồng Vỡ** | Boss II | Mỗi 10 s, gây 10 sát thương lên địch gần nhất | Không còn nhịp, chỉ còn tiếng |
| `ITM-BAN-04` | **Nanh Giao Long** | Boss I | +20% sát thương lên địch Thủy | Chiến lợi phẩm chiến tranh |
| `ITM-BAN-05` | **Tóc Mẫu** | Nhiệm vụ Liễu | +20 may mắn, mỗi phòng −1 vàng | Của người không nên giữ |
| `ITM-BAN-06` | **Xương Của Ngươi** | Chết 10 lần | +10% mọi stat, mỗi run −5 máu tối đa | Chính là bạn |

### 8.2 Luật cấm

1. **Tự động cất**: nhặt được → vào kho, **không** vào túi mang theo.
2. **Không bán được**: nút "Bán" bị mờ, tooltip: *"Vật này không thuộc về ngươi để bán."*
3. **Không nâng cấp được**: nút "Nâng cấp" bị mờ.
4. **Không rơi khi chết**: vẫn ở kho.
5. **Hiệu ứng vẫn hoạt động** khi ở trong kho (đây là điểm mấu chốt).

> **Mục đích thiết kế:** vật phẩm cấm là **lời nguyền có sức hút**. Bạn muốn nó. Bạn không thể tiêu nó. Nó chiếm chỗ trong kho (kho có 20 ô). Đây là **căng thẳng không gian**, không phải căng thẳng số liệu.

### 8.3 Kho

| Trường | Giá trị |
|---|---|
| Số ô | 20 |
| Mở rộng | +5 ô / 300 vàng (tối đa 40) |
| Vật phẩm cấm chiếm | **2 ô** mỗi món |

---

## 9. Mở khoá theo tiến trình

| Mở khoá | Điều kiện |
|---|---|
| Bàn Thờ | Hạ boss chương I |
| Lò Rèn | Hạ boss chương I |
| Chợ Đá | Hạ boss chương I |
| Hầm Nguyên Hồn | Hạ boss chương I |
| Thư Phòng | Mở mẩu ký ức đầu tiên |
| Vũ khí thứ 3–4 | Hạ elite đầu tiên + 8 nguyên hồn |
| Vũ khí thứ 5–6 | Hạ boss I + 20 nguyên hồn |
| Chương II | Hạ boss I |
| Chương III | Hạ boss II |
| Kết thúc 3 | Hoàn thành cả hai phe + thiên ân ≥ 95 cả hai |

---

## 10. Những sai lầm phải tránh

| ❌ | Vì sao |
|---|---|
| Hiện số thiên ân | Phá toàn bộ thiết kế |
| Cho đổi nguyên hồn ↔ vàng | Làm hỏng hai đường cong |
| Nguyền rủa không có lối thoát | Ức chế |
| Nâng cấp 100% thành công | Mất căng thẳng |
| Nâng cấp thất bại phá huỷ vật phẩm | Quá tàn nhẫn; chỉ −1 cấp |
| Ban phước chỉ +số | Không tạo build |
| Vật phẩm cấm bán được | Mất ý nghĩa "cấm" |
| Thần nói thẳng mức thiên ân | Phá trụ cột 2 |

---

## Lịch sử phiên bản

| 1.0 | 2026-11-17 | Tạo mới: 36 ban phước, 12 nguyền rủa, thiên ân 6 bậc, kinh tế | DeepSeek Harness |
