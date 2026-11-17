# 04 — GAMEPLAY LOOP VÀ CẤU TRÚC RUN

> Phiên bản 1.0 · 2026-11-17 · Nhãn: 🟨 ĐỀ XUẤT (trừ mục ghi 🟩)

---

## 1. Vòng lặp bốn tầng

### 1.1 Sơ đồ

```
TẦNG 4 — META (nhiều run, nhiều thế hệ)
    └─ hub → chọn chương → run → chết/thắng → hub

TẦNG 3 — RUN (~25–35 phút)
    └─ 9–11 phòng → elite → boss → kết chương

TẦNG 2 — PHÒNG (~20–60 giây)
    └─ vào phòng → giết hết / mở khoá → nhận thưởng → rời

TẦNG 1 — HÀNH ĐỘNG (~0,3–2 giây)
    └─ đánh → né → dash → dùng kỹ năng
```

**Luật thiết kế:** mỗi tầng phải **trao đổi** với tầng dưới. Nếu tầng 1 không ảnh hưởng tầng 2, có gì đó sai. Nếu tầng 3 không ảnh hưởng tầng 4, meta vô nghĩa.

### 1.2 Vòng lặp cảm xúc

| Thời điểm | Cảm xúc mục tiêu | Cơ chế chịu trách nhiệm |
|---|---|---|
| 0–2 phút | "Mình kiểm soát được" | Tutorial nhẹ, địch yếu |
| 3–8 phút | "Mình đang mạnh lên" | Ban phước đầu tiên, combo mở |
| 9–15 phút | "Mình sắp chết" | Elite đầu tiên, phòng hẹp |
| 16–20 phút | "Mình vừa lật lại" | Thưởng lớn, ban phước hiếm |
| 21–28 phút | "Đây là trận cuối" | Boss, nhạc đổi, không gian đổi |
| 28–32 phút | "Mình phải làm lại" hoặc "Mình thắng" | Kết chương, hub |

---

## 2. Kiểm soát

### 2.1 Bàn phím + chuột (mặc định PC)

| Hành động | Phím | Ghi chú |
|---|---|---|
| Di chuyển | `WASD` | 8 hướng, chuẩn hoá vector |
| Đánh thường | Chuột trái | Combo 3 nhịp |
| Kỹ năng 1 (vũ khí) | Chuột phải | Hồi theo vũ khí |
| Kỹ năng 2 (thần) | `Q` | **Mất khi chết** |
| Dash | `Space` | 2 lượt, hồi 1,2 s/lượt |
| Tương tác | `E` | Nhặt, mở, nói |
| Mở túi | `Tab` | Dừng thời gian |
| Bản đồ nhỏ | `M` | |
| Tạm dừng | `Esc` | |

### 2.2 Tay cầm (Xbox layout)

| Hành động | Nút |
|---|---|
| Di chuyển | Cần trái |
| Đánh | `X` |
| Kỹ năng 1 | `Y` |
| Kỹ năng 2 | `RB` |
| Dash | `B` |
| Tương tác | `A` |
| Túi | `D-pad Up` |
| Bản đồ | `D-pad Down` |

### 2.3 Luật công bằng

- **Không** có input đòi hỏi chính xác dưới 2 frame. Mọi cửa sổ i-frame ≥ 150 ms.
- Dash **không** cần hướng chính xác — dùng hướng di chuyển gần nhất.
- Mọi đòn địch **phải** có telegraph ≥ 250 ms (300 ms với elite, 400 ms với boss).
- **Không** có đòn "không thể né" (unavoidable) trừ khi có dấu hiệu rõ ràng (vùng đỏ, âm thanh).

> D-011 yêu cầu mọi đòn đánh dùng `ArcHitbox.Query(...)`. Điều này **hỗ trợ** luật telegraph: cung hitbox phải khớp với hình ảnh telegraph.

---

## 3. Cấu trúc một run

### 3.1 Dòng chảy

```
HUB
 │  chọn chương, chọn vũ khí, chọn thần hộ mệnh
 ▼
[PHÒNG VÀO]  ← Bia Thề, lời thoại mở
 │
 ├─▶ [CHIẾN ĐẤU] ──▶ thưởng ──▶ [NGÃ BA] ──┐
 │                                          │
 ├─▶ [SỰ KIỆN]  ──▶ chọn ──▶ hậu quả ───────┤
 │                                          │
 ├─▶ [THƯỞNG]   ──▶ rương / bàn thờ ────────┤
 │                                          │
 ├─▶ [NGHỈ]     ──▶ hồi máu / nâng cấp ─────┤
 │                                          │
 └─▶ [NHIỆM VỤ] ──▶ phụ ────────────────────┘
                                              │
                              [ELITE] ────────┤
                                              │
                              [BOSS] ─────────┤
                                              │
                                        [HẬU BOSS]
                                              │
                                            HUB
```

### 3.2 Bảng phòng

| Loại | Ký hiệu | Số lượng/run | Mục đích |
|---|---|---|---|
| Vào | `IN` | 1 | Dạy cơ chế, đặt không khí |
| Chiến đấu | `CBT` | 4–6 | Nhịp chính |
| Elite | `ELT` | 1 | Bài kiểm tra kỹ năng |
| Ngã ba | `BRN` | 1 | Lựa chọn rủi ro/phần thưởng |
| Thưởng | `TRS` | 1–2 | Ban phước, vàng |
| Nghỉ | `RST` | 0–1 | Hồi máu, nâng cấp |
| Nhiệm vụ | `QST` | 0–1 | Nội dung phụ |
| Sự kiện | `EVT` | 0–1 | Đánh đổi |
| Boss | `BOS` | 1 | Cao trào |
| Hậu boss | `OUT` | 1 | Kết chương, mở hub |

**Tổng:** 9–11 phòng. Trung bình **11,5 phòng** ở chap I, **10** ở chap II, **7** ở chap III.

### 3.3 Đường cong độ khó trong run

```
Độ khó
  ▲
  │                                        ╱ BOSS
  │                              ╱ ELITE  ╱
  │                    ╱───────╱
  │          ╱────────╱
  │  ╱──────╱
  └──────────────────────────────────────────▶ Thời gian
    0    5    10   15   20   25   30  (phút)
```

**Nguyên tắc:**
- Độ khó tăng **bậc thang**, không tuyến tính.
- Có **một điểm thở** (phòng nghỉ) ở khoảng 60–70% run.
- Sau điểm thở, độ khó **nhảy** — đây là lúc người chơi cảm thấy "mình đã vào sâu".

### 3.4 Số địch mỗi phòng

| Loại phòng | Địch thường | Elite | Ghi chú |
|---|---|---|---|
| `CBT` sớm (phòng 1–2) | 2–3 | 0 | Không bao giờ 4+ ở phòng đầu |
| `CBT` giữa (3–5) | 4–5 | 0–1 | |
| `CBT` muộn (6+) | 5–7 | 0–1 | |
| `ELT` | 2–3 | **1** | Elite + lính |
| `BOS` | 0–2 | 0 | Boss + add (nếu có) |

**Luật:** tổng "ngân sách địch" mỗi phòng ≤ `12 + 3 × số_phòng`. Mỗi địch có giá riêng (xem [08](08-CAN-BANG-SO-LIEU.md)).

---

## 4. Chết và tái sinh

### 4.1 Chuỗi sự kiện khi chết

```
Máu = 0
  │
  ├─ 0,0 s   : hitstop 120 ms, camera zoom nhẹ, màu bạc
  ├─ 0,2 s   : thân xác quỳ, Hồn Tinh bay ra (hiệu ứng)
  ├─ 1,0 s   : màn hình tối dần (fade 1,0 s)
  ├─ 2,0 s   : hiện "mẩu ký ức" của thân xác vừa mất (3–6 câu)
  ├─ 4,0 s   : chọn: "Về Bến Đá" (mặc định) hoặc "Xem lại trận" (replay 10 s cuối)
  └─ 6,0 s   : về hub
```

Tổng: **~6 giây**. Không có màn hình "GAME OVER". Không có nút "thử lại" trực tiếp — về hub là bắt buộc, vì hub là nơi kể chuyện.

> 🟩 D-… trong `docs/CONSISTENCY-REVIEW.md` ghi death lock 1,5 s với fade 1,0 s. Con số ở đây là **đề xuất mở rộng** để có chỗ cho mẩu ký ức; nếu giữ 1,5 s thì mẩu ký ức phải chuyển sang hub.

### 4.2 Cái gì giữ, cái gì mất

| Giữ ✅ | Mất ❌ |
|---|---|
| Vàng | Máu hiện tại |
| Nguyên hồn | Kỹ năng thần (`Q`) |
| Trang bị (giáp, nhẫn, giày…) | Toàn bộ ban phước trong run |
| Vũ khí đã mở khoá | Toàn bộ nguyền rủa |
| Cấp nâng cấp vũ khí (bằng ban phước) | Hiệu ứng tạm (độc, lửa, buff địch) |
| Thiên ân ẩn với thần | Tiến trình phòng |
| Mẩu ký ức đã mở | "Độ Nứt" hiện tại (xem §4.4) |
| Vật phẩm bị cấm (trong kho) | — |

🟩 Đúng yêu cầu gốc: *"vật phẩm giữ lại khi tái sinh, hiệu ứng tạm của kỹ năng/địch reset"*.

### 4.3 Bốn nguyên nhân chết và hệ quả

| Nguyên nhân | Nhãn | Thân xác kế tiếp | Ký ức mở |
|---|---|---|---|
| Chết đuối (`DROWN`) | Ngạt hết hơi | `GEN-02` / `GEN-05` | "Nước trong phổi" |
| Chết do đá (`CRUSH`) | Bị đè, bị húc | `GEN-01` / `GEN-06` | "Đá nặng hơn tưởng" |
| Chết cháy (`BURN`) | Lửa, dung nham | `GEN-03` / `GEN-04` | "Lửa không có mùi" |
| Chết do vũ khí (`BLADE`) | Bị chém | `GEN-04` / `GEN-01` | "Mình đã thấy nó tới" |

Đây là dữ liệu mà hệ thống dùng để chọn thân xác kế tiếp ([02 §9](02-COT-TRUYEN-VA-BA-CHUONG.md)).

### 4.4 Độ Nứt (Crack Level)

Một biến ẩn, 0–10. Mỗi lần chết **+1**. Mỗi boss hạ **−2**. Có thể mua giảm bằng nguyên hồn ở hub.

| Độ Nứt | Hiệu ứng thế giới | Hiệu ứng gameplay |
|---|---|---|
| 0–2 | Bia nguyên | Bình thường |
| 3–4 | Vết nứt mờ trên bia | Elite xuất hiện sớm hơn 1 phòng |
| 5–6 | Nứt rõ, cóc xuất hiện ở 1 vùng | Địch +10% máu |
| 7–8 | Nứt sâu, nước dâng | Mùa chuyển sang **Dâng**; địch +20% máu |
| 9 | Bia gần vỡ | Boss +1 pha |
| 10 | **Mùa Ngập** khoá cứng | Địch +30%, không giảm được cho tới khi thắng 1 chương |

**Đây là fail state mềm.** Người chơi không bao giờ "thua game", nhưng thế giới **xấu đi** nếu họ chết nhiều. Và nó **có thể sửa** — bằng cách thắng hoặc trả giá.

---

## 5. Thế hệ thân xác

### 5.1 Chọn thân xác kế tiếp

Thuật toán (🟨 ĐỀ XUẤT):

```
1. Nếu đây là lần chết đầu tiên của save → GEN-01 (cố định, để tutorial ổn định)
2. Nếu run trước chết vì X → pool = 2 dòng dõi khắc X
3. Loại các dòng đã xuất hiện 2 lần liên tiếp
4. Nếu pool rỗng → pool = mọi dòng chưa xuất hiện trong run này
5. Chọn theo trọng số:
     40% — từ pool khắc nguyên nhân chết
     30% — dòng chưa xuất hiện trong ván
     20% — dòng có thiên ân cao nhất
     10% — ngẫu nhiên
```

### 5.2 Ảnh hưởng của thân xác

Mỗi thân xác cho:
- **Base stat** khác nhau (xem [02 §9](02-COT-TRUYEN-VA-BA-CHUONG.md)).
- **Một passive** cố định.
- **Một bộ sprite** riêng (tốn art — xem cảnh báo ở [09 §7](09-NGHE-THUAT-VA-NHAN-DIEN.md)).
- **Một câu thoại mở đầu** khác nhau.

### 5.3 Base stat vs Bonus stat

🟩 Yêu cầu gốc: *"randomized body archetypes; base vs bonus stats"*.

| Loại | Nguồn | Có thể thay đổi? | Ví dụ |
|---|---|---|---|
| **Base** | Thân xác (`GEN-*`) | Không, trong suốt run | `GEN-01` có 112 HP |
| **Bonus** | Nguyên hồn, trang bị, ban phước | Có | +20 HP từ nhẫn |

**Luật hiển thị:** bảng chỉ số **luôn** tách hai cột. Người chơi phải thấy rõ: "112 là của cái xác này, +20 là của mình".

Đây là quyết định UX quan trọng: nó dạy người chơi rằng **thân xác là phương tiện, Hồn Tinh là bản thể**.

---

## 6. Phần thưởng và tiêu hao trong run

### 6.1 Nguồn thu

| Nguồn | Vàng | Nguyên hồn | Ban phước |
|---|---|---|---|
| Địch thường | 3–8 | 0 | — |
| Elite | 25–40 | 1–2 | 1 (chọn 1/3) |
| Boss | 100–150 | 5 | 1 (chọn 1/2) |
| Rương | 10–30 | 0–1 | — |
| Sự kiện | 0–50 | 0–3 | 0–1 |
| Nhiệm vụ phụ | 20–60 | 0–1 | — |

### 6.2 Nguồn tiêu trong run — **Đá Dâng**

Đây là điểm khác biệt so với "shop trong run" của Hades.

Trong một số phòng có **Đá Dâng** — một phiến đá phẳng, đặt lễ vật lên để đổi:

| Lễ vật | Giá (vàng) | Hiệu quả |
|---|---|---|
| Hồi 30% máu | 40 | Ngay lập tức |
| Đổi 1 ban phước | 60 | Chọn lại 1 trong 3 |
| Xoá 1 nguyền rủa | 80 | |
| Mở khoá rương | 25 | |
| Tăng 1 bậc nguyên hồn | 100 | +1 nguyên hồn |
| Giảm 1 Độ Nứt | 120 | Chỉ ở hub, không ở Đá Dâng |

**Luật:** Đá Dâng **không** bán trang bị. Trang bị chỉ mua ở **Chợ Đá** trong hub. Lý do: giữ cho "vàng" có hai vai trò rõ ràng — sinh tồn trong run, đầu tư dài hạn ở hub.

### 6.3 Điều kiện kết thúc run

| Kết cục | Điều kiện | Hệ quả |
|---|---|---|
| **Thắng chương** | Hạ boss cuối chương | Mở chương tiếp, `+nguyên hồn`, `−2 Độ Nứt` |
| **Chết** | Máu = 0 | Về hub, `+1 Độ Nứt`, mở ký ức |
| **Bỏ run** | Menu → "Rời đi" | Như chết nhưng **không** `+1 Độ Nứt`; mất toàn bộ thưởng run |
| **Thua boss** | Chết trong phòng boss | Như chết, nhưng boss giữ 30% máu ở lần gặp sau (trong cùng run? **không** — run kết thúc, lần sau boss đầy máu) |

> Quyết định: **không** có "checkpoint giữa run". Một run là một đơn vị. Đây là ràng buộc để giữ tính roguelite.

---

## 7. Thời lượng và nhịp

### 7.1 Mục tiêu thời lượng

| Hạng mục | Mục tiêu | Ghi chú |
|---|---|---|
| Một run chap I | 25–30 phút | Người mới: 35–40 |
| Một run chap II | 28–35 phút | |
| Một run chap III | 20–25 phút | Ngắn hơn nhưng căng hơn |
| Một chiến dịch (1 phe) | 8–12 giờ | ~15–20 run |
| Hoàn thành cả hai phe | 18–25 giờ | |
| 100% (mọi ban phước, mọi ký ức) | 40–60 giờ | |

### 7.2 Nhịp nghỉ

- Sau mỗi phòng: **2–4 giây** (chọn thưởng, đọc thoại ngắn).
- Sau mỗi 3 phòng: **một khoảng lặng** — cho phép người chơi đứng thở.
- Sau khi chết: **6 giây** (xem §4.1).
- Trong hub: **không giới hạn**.

> **Luật:** không bao giờ có hai phòng chiến đấu nặng liên tiếp mà không có lựa chọn. Người chơi phải luôn có **ít nhất một** quyết định giữa hai trận.

### 7.3 Lưu và thoát

| Tình huống | Hành vi |
|---|---|
| Thoát giữa run | Run **bị huỷ**. Cảnh báo rõ trước khi thoát. |
| Thoát ở hub | Lưu ngay. |
| Crash | Khôi phục về hub với trạng thái trước run. |

**Luật:** roguelite không có save-scum. Nhưng cũng **không** được làm mất dữ liệu meta. Xem [11](11-DU-LIEU-LUU-TRU-VA-TIET-KIEM.md).

---

## 8. Trải nghiệm người chơi mục tiêu — ba chân dung

### 8.1 "Người thử" (0–2 giờ)

- Chơi chap I, chết 5–8 lần, thắng boss lần thứ 3.
- Kết luận: "Đánh đã tay, nhưng hơi khó."
- **Phải** thấy: combat mượt, boss đẹp, chết có lý do.
- **Không** được thấy: hệ thống phức tạp, menu rối.

### 8.2 "Người chơi" (10–20 giờ)

- Hoàn thành một phe, bắt đầu phe kia.
- Kết luận: "Hai phe khác nhau thật."
- **Phải** thấy: ban phước đa dạng, thiên ân có tác dụng, chap II khác chap I.
- **Không** được thấy: nội dung lặp lại rõ rệt.

### 8.3 "Người ở lại" (40+ giờ)

- Hoàn thành cả hai phe, mở kết thúc 3.
- Kết luận: "Mình vẫn chưa biết sự thật."
- **Phải** thấy: ký ức mới, thoại biến đổi, nhiệm vụ ẩn.
- **Không** được thấy: "hết nội dung".

---

## 9. Những gì cắt khỏi v1.0

| Tính năng | Lý do cắt | Có thể thêm ở |
|---|---|---|
| Co-op 2 người | Nhân đôi chi phí AI, netcode | v1.5 |
| PvP | Cân bằng riêng | Không |
| Chế độ endless | Loãng cốt truyện | v1.2 (sau khi xong truyện) |
| Trang bị ngẫu nhiên (Diablo-like) | Loãng thiết kế tay | Không |
| Cây kỹ năng | Xung đột với ban phước | Không |
| Nhiều save slot | Không cần thiết | v1.1 |
| Chế độ "chỉ kể chuyện" | Chi phí riêng | Cân nhắc sau |

---

## Lịch sử phiên bản

| 1.0 | 2026-11-17 | Tạo mới | DeepSeek Harness |
