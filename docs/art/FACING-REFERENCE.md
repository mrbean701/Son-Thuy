# FACING-REFERENCE — Quy ước phụ kiện theo 8 hướng

Tài liệu cho **artist vẽ tay**: mỗi hướng trong 8 hướng (D-004) thì pauldron, giáo và các phần
bị che nằm ở đâu trong khung hình. Đây là mục ☐ *"Bảng quy ước phụ kiện theo hướng"* trong
`docs/art/DIRECTIONS.md` §7 (dòng 358).

- **Nguồn đo**: 8 ảnh `Art/Concepts/ref/8dir/v2_spear/aligned/shaded_yaw000..315.png`
  (1024×1024 RGBA, đáy thân đã canh y=960, tâm x=512) + 8 ảnh `aligned/skel_yaw*.png` cùng
  camera, cùng phép căn (khung xương OpenPose-18 do pipeline này render từ mesh).
- **Camera**: ortho, pitch 30° chúc xuống (D-001), scale 2.930766, 1024², góc nhìn từ **phía nam**
  (screen-up = bắc). Mọi toạ độ dưới đây là **pixel trong khung 1024×1024, gốc trên-trái**;
  nửa TRÁI = x < 512, nửa PHẢI = x > 512.
- **Màu/chi tiết**: ảnh Workbench một màu xám ⇒ ref **không** có thông tin màu (màu lấy từ CANON.md).
- **Không sửa ảnh, không render lại** — tài liệu này chỉ đo trên ref đã có.

## §0 Cách đo (để kiểm lại được)

| Đại lượng | Cách đo |
|---|---|
| Phía + toạ độ **giáo** | Lọc pixel ấm (`r−b > 12`, `alpha > 200`) — cả 4 object giáo (cán gỗ, đai, mũi, dải buộc) đều ấm, toàn bộ thân là xám lạnh. Mũi = pixel ấm có y nhỏ nhất; đuôi = y lớn nhất; cx = trung bình x toàn bộ pixel ấm. |
| Giáo **trước hay sau thân** | Đếm pixel giáo nằm trong khoảng y của thân tại cùng cột x mà **phía trên và dưới đều có pixel thân** (≤45 px) ⇒ giáo vẽ đè lên thân = giáo ở phía gần camera. |
| Phía **pauldron** | Mesh là **một khối xám duy nhất**, pauldron không tách màu ⇒ đo bằng marker **LShoulder (#55FF00)** trên `skel_yaw*.png` (cùng camera, cùng phép căn). **"Độ lộ" = số pixel marker LShoulder còn nhìn thấy / số pixel LShoulder lớn nhất trong 8 hướng** — Workbench tôn trọng depth nên marker bị che đúng như lưới. |
| Phần **bị che** | (a) marker khớp bị che → đếm pixel; (b) chân: quét hàng y=600..955, đếm số **nhánh** (run ≥4 px) — 2 nhánh = hai chân tách rời, 1 nhánh = hai chân chồng nhau. |
| **Hướng mặt** | Marker mũi (#FF0000) lệch x so với marker cổ (#FF5500). Mũi lệch **dương** = mặt quay sang phải ảnh; **âm** = sang trái; **mất hoàn toàn** = mặt quay ra sau (mũi bị đầu che). |

**100% = hướng mà pauldron lộ nhiều nhất trong 8 hướng: yaw225 / NW** (434 px marker LShoulder).
Số pixel LShoulder đo được: 000 **401** · 045 **233** · 090 **141** · 135 **318** · 180 **415** ·
225 **434** · 270 **433** · 315 **427**. Thang 0–100% này so sánh được giữa các hướng, nhưng **bão hoà**
ở nửa pauldron phía gần (180–315 đều 95–100%) — muốn biết pauldron có bị thân che hay không thì đọc
thêm cột "Phần bị che" ở §1.

## §1 Bảng 8 hướng

**Tra nhanh cho artist** (mỗi dòng một câu, không cần đọc số đo):

- **S (yaw000)**: pauldron nửa **PHẢI** ảnh, giáo dựng bên **TRÁI**, mặt chính diện.
- **SE (yaw045)**: pauldron nửa **PHẢI** ảnh nhưng đã bị thân che gần nửa, giáo chéo trước ngực bên **TRÁI**, mặt 3/4 về phía người xem.
- **E (yaw090)**: pauldron chỉ còn chồng vảy sau vai **xa** (gần tâm ảnh), giáo ở ria **PHẢI** cắt ngang thân, mặt profile phải.
- **NE (yaw135)**: pauldron nửa **TRÁI** ảnh, giáo vươn cao bên **PHẢI**, mặt khuất hoàn toàn.
- **N (yaw180)**: pauldron nửa **TRÁI** ảnh, giáo dựng bên **PHẢI**, lưng chính diện.
- **NW (yaw225)**: pauldron nửa **TRÁI** ảnh, khúc cầm giáo khuất sau hông, mặt khuất hoàn toàn.
- **W (yaw270)**: pauldron phủ trọn vai phía trước (gần tâm ảnh), nửa dưới giáo khuất sau thân, mặt profile trái.
- **SW (yaw315)**: pauldron nửa **PHẢI** ảnh, giáo dựng bên **TRÁI**, mặt 3/4 về phía người xem.

| yaw | Facing8 | Phía **giáo** trong ảnh | Phía **pauldron** (vai trái) | Phần bị che | Một câu cho artist |
|---|---|---|---|---|---|
| **000** | **S** — nhìn thẳng vào người xem | **TRÁI** (cx 360); mũi **(327, 210)**, đuôi **(399, 852)** | **PHẢI** (LShoulder x **588.9**), lộ **92.4%** | Lưng (khuất hoàn toàn); hai chân tách rời 292 hàng; giáo cắt ngang 969 px thân | Chính diện: pauldron nhô cao bên **phải** ảnh, giáo dựng dọc bên **trái** (tay phải), mũi giáo cao hơn đỉnh đầu ~20 px |
| **045** | **SE** — chếch phải, mặt hướng về người xem | **TRÁI** (cx 442); mũi **(467, 220)**, đuôi **(416, 859)** | **PHẢI** (x **556.1**), lộ **53.7%** — đã bị thân che gần nửa | Mạn trái + tay trái phía xa; 273 hàng tách chân | Xoay 45° sang phải: pauldron vẫn ở nửa phải nhưng chỉ còn hơn nửa, giáo chéo trước ngực |
| **090** | **E** — profile phải | **PHẢI** (cx 567); mũi **(640, 206)**, đuôi **(496, 879)** | **GẦN TÂM, hơi trái** (x **494.5**), lộ **32.5%** — pauldron ở vai **xa**, chỉ còn mép sau | Mạn trái, tay trái (marker cổ tay trái 231 vs phải 408), tai trái (64 vs 201), một bên mặt | Profile phải: pauldron chỉ là chồng vảy sau vai trái, giáo ở ria **phải** và cắt ngang thân (2894 px trước thân — nhiều nhất 8 hướng) |
| **135** | **NE** — quay lưng chếch phải | **PHẢI** (cx 652); mũi **(729, 157)**, đuôi **(576, 893)** | **TRÁI** (x **442.9**), lộ **73.3%** | **Mặt trước bị che hoàn toàn** (mũi 0 px marker); 188 hàng tách chân | Nhìn chếch sau-phải: thấy lưng + pauldron ở nửa **trái**, không vẽ mặt, giáo vươn cao bên phải |
| **180** | **N** — nhìn thẳng lưng | **PHẢI** (cx 664); mũi **(696, 96)**, đuôi **(624, 883)** — giáo dài nhất 8 hướng (span 787 px) | **TRÁI** (x **434.1**), lộ **95.6%** | Toàn bộ mặt trước; 297 hàng tách chân (nhiều nhất) | Chính diện lưng: pauldron ở nửa **trái**, giáo dựng bên **phải**, mũi giáo vươn tới y=96 (gần đỉnh khung) |
| **225** | **NW** — quay lưng chếch trái | **PHẢI** (cx 566) nhưng **bị thân che**: chỉ thấy y=21…568, đuôi cán thật mất hẳn | **TRÁI** (x **471.4**), lộ **100%** — pauldron lộ **nhiều nhất trong 8 hướng** | Mặt trước; **tay phải ở phía xa** (vai phải 327 vs trái 434) ⇒ cán giáo khuất từ ngang hông xuống; 153 hàng tách chân | Xoay 45° sang trái + quay lưng: pauldron ở nửa **trái**, giáo chỉ còn phần trên, khúc cầm bị thân che |
| **270** | **W** — profile trái | **TRÁI** (cx 420); mũi **(382, 17)**, **đuôi cán bị che** — chỉ thấy tới y=416 | **GẦN TÂM, hơi phải** (x **521.8**), lộ **99.8%** — pauldron ở vai **gần**, phủ trọn vai trước | **Tay phải + vai phải ở phía xa** (cổ tay phải 233 vs trái 404; vai phải 150); một bên mặt; **nửa dưới giáo** bị thân che; chỉ 40/356 hàng tách chân (chân chồng nhau) | Profile trái: pauldron chiếm trọn vai phía trước, giáo chỉ thấy phần trên ngực, nửa dưới khuất sau thân |
| **315** | **SW** — chếch trái, mặt hướng về người xem | **TRÁI** (cx 351); mũi **(295, 96)**, đuôi **(445, 780)** | **PHẢI** (x **578.1**), lộ **98.4%** — vai trái là phía gần | Mạn phải ở phía xa (vai phải 249 vs trái 427); 193 hàng tách chân | Xoay 45° sang trái nhưng mặt vẫn về phía người xem: pauldron ở nửa **phải**, giáo dựng bên **trái**, thấy rõ 3/4 trước |

### §1b Số đo gốc (kiểm lại được)

| yaw | mũi nhân vật (x, y, n) | lệch mũi−cổ | RShoulder (x, n) | LShoulder (x, n) | cổ tay P (x, n) | cổ tay T (x, n) | giáo cx · n · px-trước-thân | hàng 2 nhánh chân |
|---|---|---|---|---|---|---|---|---|
| 000 | (513.5, 341.5, 88) | **+2.3** | (433.8, 404) | (588.9, 401) | (407.5, 422) | (615.1, 414) | 360 · 6451 · 969 | 292 |
| 045 | (563.5, 294.4, 78) | **+65.6** | (443.6, 427) | (556.1, 233) | (458.7, 417) | (605.4, 405) | 442 · 6969 · 1295 | 273 |
| 090 | (592.2, 264.7, 50) | **+96.8** | (500.9, 430) | (494.5, 141) | (549.0, 408) | (545.2, 231) | 567 · 7024 · 2894 | 243 |
| 135 | **mất (0 px)** | — | (554.3, 434) | (442.9, 318) | (607.6, 394) | (460.7, 371) | 652 · 7438 · 2007 | 188 |
| 180 | **mất (0 px)** | — | (588.7, 412) | (434.1, 415) | (615.3, 375) | (407.3, 367) | 664 · 7063 · 867 | 297 |
| 225 | **mất (0 px)** | — | (582.6, 327) | (471.4, 434) | (564.9, 372) | (417.9, 387) | 566 · 3202 · 281 | 153 |
| 270 | (430.8, 266.8, 51) | **−95.7** | (528.0, 150) | (521.8, 433) | (477.4, 233) | (473.5, 404) | 420 · 4021 · 399 | 40 |
| 315 | (461.5, 295.9, 79) | **−62.4** | (465.5, 249) | (578.1, 427) | (416.1, 414) | (563.1, 409) | 351 · 5004 · 862 | 193 |

Cột "lệch mũi−cổ" = x(mũi) − x(cổ): dương ⇒ mặt quay sang **phải** ảnh, âm ⇒ sang **trái**,
mất ⇒ quay ra **sau**. Dãy giá trị +2 → +66 → +97 → (mất×3) → −96 → −62 khớp đúng một vòng
xoay 45° một bước ⇒ **8 ảnh ứng đúng 8 hướng, không lệch hướng nào**.

## §2 Quy tắc bất biến (rút từ 8/8 ảnh, không phải suy diễn)

1. **Pauldron CHỈ có ở vai TRÁI** (D-003). Trong cả 8 ảnh, phụ kiện nằm đúng phía marker
   LShoulder, không bao giờ ở phía RShoulder — kể cả 000 (nửa phải ảnh) và 180 (nửa trái ảnh).
2. **Giáo LUÔN ở tay PHẢI**: 8/8 hướng, cx(giáo) cùng phía với x(cổ tay phải)
   (000 360/407.5 · 045 442/458.7 · 090 567/549.0 · 135 652/607.6 · 180 664/615.3 ·
   225 566/564.9 · 270 420/477.4 · 315 351/416.1).
3. **Giáo luôn ở phía NGOÀI của tay phải** (cán nghiêng 5° ra ngoài): |cx(giáo)−512| >
   |x(cổ tay phải)−512| ở 8/8 — chênh rõ nhất 090 (+55 vs +37) và 315 (+161 vs +96);
   sát nhất 225 (+54 vs +52.9, chênh 1.1 px) ⇒ đừng vẽ cán trùng trục cánh tay.
4. **Bên nào quay vào camera thì pauldron lộ, bên kia bị thân che**. Độ lộ (thang §0, 0–100%):
   000 92.4% · 045 53.7% · 090 **32.5%** · 135 73.3% · 180 95.6% · 225 **100%** · 270 99.8% · 315 98.4%.
   ⇒ 090 là hướng pauldron **khó vẽ nhất** (chỉ còn mép sau vai); **225 và 270** là hai hướng pauldron
   lộ trọn — 270 phủ vai **gần** nên thấy rõ mặt trên pauldron nhất.
5. **Tay phải ở phía XA camera ⇒ cán giáo bị thân che**: chỉ xảy ra ở **225** và **270**
   (đuôi cán mất hẳn, ảnh chỉ còn y≥21 / y≤416). Ở 090 (tay phải phía gần) giáo cắt ngang thân
   nhiều nhất (2894 px) — tức nửa dưới cán **vẽ đè lên** thân, không phải sau lưng.
6. **yaw000 và yaw180 KHÔNG phải ảnh gương của nhau — đừng flip** (đúng với D-004).
   Số đo: mũi giáo 000 **(327, 210)** ↔ 180 **(696, 96)**: 1024−327 = 697 ≈ 696 ⇒ x gương khớp,
   nhưng **y lệch 114 px** (210 vs 96) vì giáo nghiêng 10° về trước nên ở 000 mũi ngả về phía
   camera (thấp), ở 180 ngả ra xa (cao). Đuôi cán 000 (399, 852) ↔ 180 (624, 883): x gương khớp
   (1024−399 = 625), y vẫn lệch 31 px. ⇒ Flip chỉ đúng phần x, sai phần y.
7. **Chân**: hai chân chỉ tách rời rõ ở 000/180 (292 / 297 hàng có 2 nhánh) và còn tách ở
   045/090 (273 / 243); ở 135/225/315 tách ~150–190 hàng; ở **270 gần như chồng khít (40 hàng)**
   ⇒ hướng 270 vẽ một khối chân, chân xa chỉ nhô mũi bàn chân.
8. **Mặt**: mũi còn thấy ở 000/045/090/270/315; **mất hoàn toàn ở 135/180/225** (0 px marker,
   mũi bị đầu/hair che) ⇒ từ ~135° trở đi (nửa sau) **không vẽ mắt–mũi–miệng**, chỉ vẽ gáy/tóc.

## §3 Cảnh báo — ref CHƯA trả lời được (đừng bịa)

1. **Biểu cảm / chi tiết mặt**: mesh mặt là blockout, mắt–miệng không đọc được ở cự ly gần
   (đã ghi trong `docs/art/ART-PIPELINE.md`). Ref **không** cho biết kiểu mắt, lông mày, biểu cảm.
2. **Tư thế chiến đấu**: chỉ có **1 pose đứng** (A-pose, tay phải cầm giáo thấp ngang hông).
   Không có pose đâm / ném / niệm chú / đi / chạy ⇒ **tay cầm khi tấn công là chưa có ref**.
3. **Cách cầm giáo**: cán đi qua **tâm khối nắm đấm** (blockout, không có ngón) — không có ref
   cho tư thế ngón/bàn tay, cũng không có ref cho việc đổi tay cầm.
4. **Màu sắc**: Workbench 1 màu xám ⇒ 0 thông tin màu. Màu lấy từ `CANON.md` (flat cel, 1 lớp
   shadow — D-005), không lấy từ ref này.
5. **Ruy băng teal**: dải vải sau lưng **có** trong mesh và thấy ở 090/135/180/225, nhưng dính
   liền khối thân nên **không đo được hướng buông**; màu teal cũng không có trong ref.
   ⇒ mục "ruy băng teal buông về phía nào" trong DIRECTIONS §7 **vẫn ☐**.
6. **Chi tiết nhỏ**: dây buộc, đinh tán, viền vải dưới 1024² không phân giải được.
7. **Ánh sáng / bóng đổ**: Workbench đã tắt shadow ⇒ ref không cho hướng sáng. (D-005: 1 lớp
   shadow tone — vẽ theo CANON, không theo ref.)
8. **Camera khác**: ref chỉ có **pitch 30°** (D-001). Không có bản eye-level hay top-down 90°
   ⇒ nếu đổi camera phải render lại, không suy từ ref này được.
9. **Khung xương là rig ƯỚC LƯỢNG** theo tỷ lệ cơ thể (mesh gốc không có armature) ⇒ toạ độ khớp
   trong §1b đúng đến ±3 px, đừng dùng làm số đo giải phẫu.

## §4 Ánh xạ yaw render ↔ Facing8 (artist và code nói cùng ngôn ngữ)

`SonThuy/Assets/Scripts/Player/Facing8.cs`: enum **đếm theo chiều kim đồng hồ từ North**,
`North = 0, NorthEast = 1, East = 2, SouthEast = 3, South = 4, SouthWest = 5, West = 6, NorthWest = 7`,
và **giá trị enum = cột sprite sheet**. Hướng trong code: north = +Y, east = +X.

| Facing8 | (int) = cột sheet | yaw render | File ref |
|---|---|---|---|
| North | 0 | **180** | `shaded_yaw180.png` |
| NorthEast | 1 | **135** | `shaded_yaw135.png` |
| East | 2 | **90** | `shaded_yaw090.png` |
| SouthEast | 3 | **45** | `shaded_yaw045.png` |
| South | 4 | **0** | `shaded_yaw000.png` |
| SouthWest | 5 | **315** | `shaded_yaw315.png` |
| West | 6 | **270** | `shaded_yaw270.png` |
| NorthWest | 7 | **225** | `shaded_yaw225.png` |

**Công thức**: `yaw = (180 − 45 × (int)Facing + 360) mod 360` — suy từ: mesh có forward = **−Y**,
camera đứng ở **−Y** nhìn về +Y (screen-up = +Y = bắc, screen-right = +X = đông), nên
facing(θ) = (sin θ, −cos θ); cho bằng vector của code (sin, cos) ⇒ θ = 180° − 45°·(int)Facing.

Kiểm chứng độc lập bằng pixel (§1b, cột *lệch mũi−cổ*): 000 → +2 (mặt về phía người xem = S),
090 → +97 (mặt sang phải ảnh = E), 270 → −96 (sang trái = W), 045/315 → ±62…66 (SE/SW),
135/180/225 → mũi mất (mặt quay ra sau = N/NE/NW). Khớp 8/8 với bảng trên.

> **Quy ước vẽ**: "South" = nhân vật quay mặt **về phía người xem** (camera đứng phía nam).
> Nếu artist vẽ theo "hướng 12 giờ = lên ảnh" thì phải đọc bảng này, không đọc tên hướng theo cảm giác.

## §5 Nguồn & tái lập

- Ảnh đo: `Art/Concepts/ref/8dir/v2_spear/aligned/shaded_yaw000..315.png` + `.../skel_yaw000..315.png`.
- Script đo (characters, **ngoài repo**, không commit):
  `C:/Users/thang/AppData/Local/Temp/t25_j.py` (marker khớp, palette OpenPose-18 sau chuẩn hoá
  chromaticity) · `t25_s.py` / `t25_s2.py` (mặt nạ ấm/lạnh, mũi–đuôi giáo, giáo-trước-thân,
  hàng 2 nhánh chân) · `t25_sheet.py` (contact 4×2) · `t25_z.py` (zoom vai 090/270).
- Ảnh montage kiểm tra: `C:/Users/thang/AppData/Local/Temp/t25_sheet.png`,
  `C:/Users/thang/AppData/Local/Temp/t25_shoulder.png`.
- Số liệu §1b là bản in nguyên văn của 2 script trên; mọi ngưỡng đã ghi ở §0.
