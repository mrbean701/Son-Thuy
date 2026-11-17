# SƠN THỦY — REFERENCE MANIFEST

**Lập:** 2026-11-17 · **Trạng thái:** đã đối chiếu từng file bằng cách **mở ảnh và xem** (không suy từ tên file).
**Mục đích:** chấm dứt việc đoán nội dung asset từ tên file. Roadmap §15 D-10 yêu cầu file này.

---

## 0. Quy tắc vàng

> **Tên file trong `Son_Thuy_Final/` KHÔNG mô tả nội dung.** Chúng là tên cũ của một bộ ảnh kiến trúc
> (mặt tiền, sảnh đón tiếp, bếp ăn, phòng ngủ, bản vẽ mặt bằng). Nội dung thật là **art bible nhân vật**.
> Đọc bảng §1 trước khi dùng bất kỳ file nào.

Bốn quy tắc dùng asset:

1. Không bao giờ suy nội dung từ tên file — tra bảng §1.
2. Khi import vào Unity, **đổi tên theo nội dung** (đã là quy ước trong `AGENTS.md`).
3. `09`, `10` **không bao giờ** dùng làm reference sinh sprite (semi-realistic, khác kỹ thuật shade — D-005).
4. Mỗi asset dùng cho production phải trỏ được về một D-ID trong `docs/DECISIONS.md`.

---

## 1. `Son_Thuy_Final/` — bộ 10 ảnh chốt (13/11/2026)

| File | Kích thước | Nội dung thật (đã mở xem) | Vai trò | Dùng được cho | KHÔNG dùng cho |
|---|---|---|---|---|---|
| `01_Mat_Tien_Chinh_Night.webp` | 1120×2240 | Poster key-art phe **Sơn Tinh**: full body + portrait + khối chỉ số, chữ "SON TINH FACTION — SPEAR OF THE TEAL DRAGON" | Moodboard phe | Palette ấm (đồng/teal), không khí phe Sơn | Ref pose — có chữ và nhiều panel |
| `02_Mat_Tien_Chinh_Day.webp` | 1280×1920 | Poster key-art phe **Thủy Tinh**, chữ "TIDE OF THE BLUE STORM" | Moodboard phe | Palette lạnh (navy/cyan) | Ref pose |
| `03_Goc_Nghiem_Thu.webp` | 1920×1280 | **Turnaround Sơn Tinh 6 pose**: 4 hướng (front · back · side-phải · side-trái) + 2 pose combat | ⭐ **CANON REF chính** (D-003 dựa trên file này) | Ref gốc cho mọi sprite Sơn Tinh; tra đúng vai pauldron + tay cầm giáo | Dùng thẳng làm sprite (có nền, nhiều pose trên 1 khung) |
| `04_Chi_Tiet_Lam_Dong.webp` | 1920×1280 | **Turnaround Thủy Tinh 6 pose** | ⭐ **CANON REF chính** phe Thủy | Ref gốc cho Thủy Tinh / Thủy Binh | Như trên |
| `05_Sanh_Don_Tiep.webp` | 1920×1280 | **Bảng đầu Sơn Tinh 6 góc**: front · 3/4 · back · 2 profile · góc ngửa | Chi tiết mặt | Portrait UI, cutscene, biểu cảm | Sinh sprite toàn thân |
| `06_Phong_Khach_Lon.webp` | 1920×1280 | **Bảng đầu Thủy Tinh 6 góc** | Chi tiết mặt | Như trên | Như trên |
| `07_Bep_An.webp` | 1920×1280 | **Giáo Đồng Sơn Tinh**: 1 toàn thân + 2 ô zoom lưỡi giáo | Chi tiết vũ khí | Dựng giáo 2D/3D; đối chiếu `Tong_Hop.md` §2 | — |
| `08_Phong_Ngu_Master.webp` | 1920×1280 | **Bộ 6 vũ khí**: Rìu Dung Nham · Kiếm Ngọc · Búa Sấm · Dao Lửa · Giáo Rồng · Khiên Núi | ⭐ Canon vũ khí | Khớp **6/6** với `Tong_Hop.md` §4 | — |
| `09_Ban_Ve_Mat_Bang.webp` | 1120×2240 | Sơn Tinh toàn thân **semi-realistic**, nền núi tối | Moodboard | Hướng ánh sáng / chất liệu | Chuẩn dựng sprite (D-005 loại) |
| `10_Ban_Ve_Chi_Tiet.webp` | 1120×2240 | Thủy Tinh toàn thân **semi-realistic**, nền bão tối | Moodboard | Như trên | Như trên |

**Kết luận §1:** bộ 10 file **đúng là art bible nhân vật**, không phải render kiến trúc như tên gọi.
`08` là bằng chứng mạnh nhất: 6 vũ khí trong ảnh trùng khớp 1-1 với danh sách vũ khí ở `Tong_Hop.md` §4.

---

## 2. `Art/Concepts/` — nơi chứa thử nghiệm, **không phải canon**

| Đường dẫn | Nội dung | Trạng thái |
|---|---|---|
| `ref/ref-sontinh-turnaround.png` | Bản PNG tách từ `03_Goc_Nghiem_Thu.webp`, dùng làm input cho edit ảnh | Công cụ, không phải canon |
| `ref/poses/*.png` | 6 crop pose + 1 ảnh sheet: `front`, `back`, `side-left`, `side-right`, `battle-a`, `battle-b`, `_sheet` | ⚠️ Chỉ để **tra cứu**. `CONCEPT-TEST-05` đã chứng minh crop hẹp làm pose **tệ hơn** khi sinh ảnh |
| `raw/` (37 file ảnh + sidecar `.json`) | Kết quả test pipeline sinh ảnh Vilao, 2026-11-16 | ❌ **Không phải canon.** Sidecar `.json` giữ prompt + seed |
| `approved/` | **KHÔNG TỒN TẠI** | Bước 5 của `CANON.md` §7 **chưa thực hiện** → chưa có ảnh nào được duyệt |
| `CONCEPT-TEST-01..08.md` | Nhật ký 8 lượt thử model (giá, thời gian, kết luận) | Tài liệu kỹ thuật, đọc trước khi chọn model |

Bài học đã kiểm chứng trong các log này (dùng lại, đừng thử lại):

- `TEST-01`: model rẻ ra **semi-realistic cel-shade**, lệch khỏi sheet comic line-art phẳng → phải khoá style bằng edit từ turnaround, không bằng prompt.
- `TEST-05`: **model không pose-lock** — sai ±20–30°, mất pauldron ở góc side, đổi tay cầm giáo. Muốn khoá pose phải dùng ControlNet openpose hoặc vẽ tay.
- `TEST-05`: **crop hẹp làm pose tệ hơn** so với đưa cả sheet làm ref.

---

## 3. Asset đã nằm trong Unity

| Đường dẫn | Nội dung | Trạng thái theo D-001/D-002 |
|---|---|---|
| `SonThuy/Assets/Sprites/Char_SonTinh_Front.png` | Sơn Tinh front view | ❌ Concept. Sai pauldron (vẽ vai phải, D-003) và sai hướng (front, D-001) |
| `SonThuy/Assets/Sprites/Enemy_ThuyBinh.png` | Thủy Binh front view | ❌ Concept, không phải sprite production |
| `SonThuy/Assets/Sprites/Enemy_ThuyXa.png` | **Thủy Xà (rắn)** front view — tên file cũ đánh lừa, không phải Thủy Xạ | ❌ Concept |
| `SonThuy/Assets/Sprites/Boss_GiaoLong.png` | Giao Long front view | ❌ Concept |
| `SonThuy/Assets/Generated/AI3D/SonTinh_Body_AI3D.glb` | Mesh Sơn Tinh 7.646 vert, đúng vai trái | ✅ Dùng cho hero shot (D-002) + có thể làm nguồn dựng pose 3D |
| `SonThuy/Assets/Generated/AI3D/ThuyBinh_AI_Trellis.glb` | Mesh Thủy Binh 12.512 vert | ✅ Hero shot / blockout |
| `SonThuy/Assets/Generated/AI3D/SonTinh_AI_Trellis.glb` | Bản Trellis cũ | ⚠️ Giữ làm đối chiếu, không dùng |
| `SonThuy/Assets/Prefabs/Char_SonTinh_3D.prefab` | Prefab từ mesh 3D | ✅ Dùng cho scene 3D |

### 3.1 Ref 8 hướng **ngoài Unity** (chưa import) — 2026-11-17

| Đường dẫn | Nội dung | Trạng thái |
|---|---|---|
| `Art/Concepts/ref/8dir/` | **19 PNG**: 8 `shaded_yaw000…315` (Sơn Tinh **không giáo**) · 8 `skel_yaw000…315` (skeleton COCO-18) · 3 ảnh so tilt `tilt25/30/35_yaw000` | **Ref HÌNH HỌC** dựng từ mesh 3D (B1), **góc chụp ref** pitch **30°** (D-006; camera trong game **phẳng** — D-008), ortho 2,930766, khung 1024² — **KHÔNG phải sprite production** |
| `Art/Concepts/ref/8dir/v2_spear/` | **19 file** gốc: 8 `shaded_yaw…` (**có giáo**) · 8 `skel_yaw…` · `_contact`/`_grip`/`_overlay`; thêm `aligned/` **16 file** (8 shaded + 8 skeleton đã canh khung) | **Ref HÌNH HỌC** bản có giáo — **KHÔNG phải sprite production**; bước vẽ tay (C) đang hoãn |
| `Art/Concepts/ref/8dir/cn/` | **8 ảnh NHÁP do AI sinh** (`cn_yaw000…315_v1.png`) + `_contact.png` — ControlNet openpose trên **SD1.5 base**, 512², 12 steps, 196–233 s/ảnh | ⚠️ **KHÔNG phải canon, KHÔNG dùng để dựng sprite** — pauldron **0/8**, hướng mặt **4/8**, phía giáo **3/8**, mất cel-shading. Chỉ **tham chiếu kỹ thuật**; **D-016** đã dừng đường AI |

> Cả 2 bộ ref (và bộ `cn/` nháp) **chưa import vào Unity** và **không được** dùng làm sprite gameplay. Chúng lấp khoảng trống "8 hướng chưa có ref" ở §4; 4 diễn viên còn lại vẫn chưa có mesh/ref.
>
> Dùng làm ref hình học cho sprite **340 px** theo **D-007** (PPU 154,5): **thu theo alpha-bbox** — mỗi ảnh thu sao cho chiều cao alpha-bbox của nhân vật = **340 px**, hệ số lấy từ **yaw000** rồi dùng chung cho cả 8 hướng (Sơn Tinh hiện tại: **0,408**; bbox 8 hướng 792–864 px, sai lệch ≤ 3,7% phải giữ); cửa sổ cao 340 px với **đáy = hàng 960** của ảnh ref đã căn (khung 1024², D-006).

---

## 4. Khoảng trống — cái gì **chưa có** (tính đến 2026-11-17)

| Thiếu | Ảnh hưởng | Đóng ở đâu |
|---|---|---|
| Sprite 3/4 production-ready cho **bất kỳ hướng nào** | Không có gameplay art thật; 4 sprite hiện tại là front view | P4 / sau khi có pose-lock |
| Bảng ref cho **8 hướng** (D-004) | Sheet `03` chỉ có 4 hướng + 2 pose combat; thiếu 4 hướng chéo | ✅ **Đã có ref hình học 8/8 hướng** (§3.1, pitch 30° — D-006). Còn thiếu **nét vẽ** (bước C, đang hoãn) |
| **Thủy Tướng** (elite) | không có ảnh concept nào | phải vẽ mới 8 hướng — chặn phòng 4 |
| Tileset / tilemap đấu trường | Không dựng được phòng chơi | P2-4 |
| Prop môi trường (đá, cây, nước) | Arena trống | P2-4 |
| UI / HUD (máu, Ban Phước) | Không hiển thị được gameplay | P3 |
| VFX (lửa, nước, sét) | Đòn đánh không có phản hồi | P2-1 |
| Thủy Tinh full 3D | Boss intro phe Thủy chưa làm được | P4 |

---

## 5. Nguồn sự thật (thứ tự ưu tiên khi mâu thuẫn)

1. `docs/DECISIONS.md` — quyết định đã chốt, **thắng mọi thứ khác**.
2. `docs/art/CANON.md` §1–§6 — style block, tỷ lệ, palette, canon nhân vật.
3. `Son_Thuy_Final/Son_Thuy_Tong_Hop.md` — nội dung game (nhưng §7 "10 file đã chốt" chỉ nói **có** file, không nói file nào là gì; bảng §1 này mới là bản đồ).
4. `Art/Concepts/CONCEPT-TEST-0x.md` — bằng chứng kỹ thuật về pipeline, không phải quyết định thiết kế.
