# SƠN THỦY — Rà soát chéo tài liệu (consistency review)

**Ngày:** 2026-11-17 · **Người thực hiện:** doc-writer · **Task:** t3 (team son-thuy-dev)
**Trạng thái:** chỉ ghi nhận — **không sửa** tài liệu nào trong lượt này. Mỗi dòng là một việc sửa độc lập; thứ tự đề xuất ở §5.

**Phạm vi:** docs/GDD-v0.1.md (609 dòng) · docs/PROJECT-BRIEF.md (178) · docs/DECISIONS.md (94) · docs/art/REFERENCE-MANIFEST.md (95).
**Đối chiếu chéo với:** Son_Thuy_Final/Son_Thuy_Tong_Hop.md (nguồn sự thật nội dung, 30 dòng) · docs/art/CANON.md (90) · SON_THUY_Project_Proposal_and_Roadmap_v1.0.md · docs/HANDOFF.md · repo thật (SonThuy/, Art/Concepts/, Son_Thuy_Final/).

**Mức độ**

| Mức | Nghĩa | Hạn xử lý |
|---|---|---|
| 🔴 Cao | số liệu dùng để implement / cân bằng, hai chỗ cho hai giá trị khác nhau | sửa **trước** khi code cơ chế đó |
| 🟠 Vừa | khẳng định sai, dẫn chiếu hỏng, hoặc hiện trạng đã lệch repo | sửa trong lần chạm file kế tiếp |
| 🟡 Thấp | câu chữ, bằng chứng cũ, thiếu mục trong bảng | gom sửa một lượt |

**Kết quả: 24 mâu thuẫn — 1 🔴 · 11 🟠 · 12 🟡.**
Không có mâu thuẫn về **số hướng** (8 hướng nhất quán ở cả 5 tài liệu) và **không có module path lạ** — danh sách đã kiểm ở §4.
**Trạng thái đóng (t6, 2026-11-17):** H-1 và **M-6..M-11** đã đóng — đối chiếu trước/sau ở **§6**. M-1..M-5 và L-1..L-12 **còn mở** (ngoài phạm vi t6).

---

## 1. 🔴 Cao

| ID | Chỗ mâu thuẫn | file:dòng | Mức | Cách sửa |
|---|---|---|---|---|
| H-1 | Thời lượng combo: câu "44 sát thương trong **1.00 s**" nhưng ngay sau đó là "(300 + 300 + 540 ms)" = **1140 ms**. Hệ quả: DPS thật = 44 / 1.14 ≈ **38.6**, không phải 44 — mọi số suy ra từ 44 DPS trong §7.4 (Thủy Binh "≈1 combo", DPS 55 sau nâng cấp, boss "~16 s") đều lệch ~14%. | docs/GDD-v0.1.md:149; lan sang docs/GDD-v0.1.md:568, :569, :573 | 🔴 | Chọn một: **(a)** giữ frame data → sửa thành "44 sát thương / 1.14 s ⇒ 38.6 DPS" rồi tính lại toàn bộ §7.4; **(b)** giữ 1.00 s → cắt 140 ms ở recovery (ví dụ đòn 3: 300 → 160 ms) rồi kiểm lại cảm giác đòn. Không được chỉ sửa chữ "1.00 s" mà để §7.4 nguyên. |

---

## 2. 🟠 Vừa

| ID | Chỗ mâu thuẫn | file:dòng | Mức | Cách sửa |
|---|---|---|---|---|
| M-1 | Độ trễ màn hình Death: **1.5 s** (§2.8) vs **1.0 s** (§6.2) cho cùng một sự kiện. | docs/GDD-v0.1.md:216 ↔ docs/GDD-v0.1.md:483 | 🟠 | Chốt 1 giá trị rồi sửa chỗ còn lại (đề xuất 1.5 s khoá input + 1.0 s fade, ghi rõ hai pha). |
| M-2 | Telegraph Thủy Tướng: bảng tổng hợp ghi **0.40–0.55 s**, nhưng chi tiết §3.6 chỉ có 0.50 s và 0.40 s, §7.2 ghi **0.40–0.50 s**. | docs/GDD-v0.1.md:238 ↔ docs/GDD-v0.1.md:320-321, :544 | 🟠 | Sửa ô §3.1 thành 0.40–0.50 s. |
| M-3 | Telegraph Giao Long: bảng tổng hợp ghi **0.60–0.90 s**, nhưng §3.7 có *Long Trảo* 0.55 s và *Phun Nước* 0.65 s, §7.2 ghi **0.55–0.90 s**. | docs/GDD-v0.1.md:239 ↔ docs/GDD-v0.1.md:347-348, :544 | 🟠 | Sửa ô §3.1 thành 0.55–0.90 s. |
| M-4 | Trần sát thương boss bị vượt: *Phun Nước* là "12 × 3 tia" ⇒ tối đa 36, trong khi bảng tổng hợp và §7.2 ghi sát thương Giao Long là **12–22**. Không nói rõ 1 người chơi có thể trúng cả 3 tia hay chỉ 1. | docs/GDD-v0.1.md:347 ↔ docs/GDD-v0.1.md:239, :542 | 🟠 | Ghi rõ luật trúng (đề xuất: mỗi tia trúng tối đa 1 lần, 3 tia độc lập ⇒ trần 36) rồi sửa range thành 12–36; hoặc hạ mỗi tia còn 7 (7×3 = 21) để khớp trần 22. |
| M-5 | *Húc khiên* của Thủy Tướng là đòn **"nặng" xuyên i-frame** nhưng telegraph ghi "viền **trắng**", trong khi quy chuẩn §3.8 quy định **Đỏ = đòn nặng/xuyên i-frame**. Người chơi sẽ học sai mã màu. | docs/GDD-v0.1.md:321 ↔ docs/GDD-v0.1.md:361 | 🟠 | Đổi *Húc khiên* sang viền **đỏ**, hoặc sửa §3.8 để có ngoại lệ tường minh (không nên — mất tính "đọc màu"). |
| M-6 | Số pose của sheet ref bị mô tả **3 kiểu khác nhau và đều sai**. Ảnh thật 03_Goc_Nghiem_Thu.webp (đã mở) và thư mục crop Art/Concepts/ref/poses/ cho thấy **6 pose = 4 hướng (front, back, side-phải, side-trái) + 2 combat (battle-a, battle-b)**. Tài liệu ghi: "front · back · side · **3 pose combat**" (manifest §1), "4 hướng + **3** combat" (manifest §4), "front / back / side / **3 combat**" (D-004). | docs/art/REFERENCE-MANIFEST.md:29; docs/art/REFERENCE-MANIFEST.md:81; docs/DECISIONS.md:64-65 | 🟠 | Sửa cả 3 chỗ về "**4 hướng (front, back, 2 side) + 2 combat**". **Giữ nguyên kết luận "thiếu 4 hướng chéo"** — kết luận đó vẫn đúng (8 − 4 = 4). Chỉ sửa số pose combat 3 → 2. |
| M-7 | Dẫn chiếu **không tồn tại**: "Tong_Hop **§6** nói Giao Long là biểu tượng thiên nhiên rồng nước" — Son_Thuy_Tong_Hop.md chỉ có §1, §2, §3, §4, §7, §8 (**không có §5, §6**) và chuỗi "Giao Long" xuất hiện **0 lần** trong toàn file. Câu này đang là lý do biện minh cho tên boss. | docs/GDD-v0.1.md:586 | 🟠 | Viết lại: "Tong_Hop §1 chỉ nói 'boss', **không nêu tên boss và không nhắc Giao Long**; tên lấy từ asset Boss_GiaoLong.png + docs/HANDOFF.md §3.2". Bỏ hẳn "§6". |
| M-8 | Hiện trạng module sai: "**chưa có module nào** trong số này tồn tại — hiện chỉ có **4 script rời trong Assets/Scripts/Greybox/**". Thực tế **7 file .cs**, và chỉ **2** file nằm trong Greybox. Đã có Player/Facing8.cs, Player/PlayerMotor8Way.cs (10:34) và CameraRig/CameraRig3Quarter.cs (10:41) — tức Player/Movement + Game Core/Camera đã khởi động. | docs/PROJECT-BRIEF.md:40 (và :28) | 🟠 | Sửa thành "hiện có 7 script: 2 greybox + 3 script P1 (Player, CameraRig) + 2 script tiện ích (Editor, Welcome)"; đổi câu "chưa có module" thành "Player/Movement và Game Core/Camera mới có bản nháp". Ghi kèm mốc thời gian để lần sau biết đây là ảnh chụp. |
| M-9 | R-10 và P0-5 tự mâu thuẫn với repo: R-10 ghi "ls docs/ chỉ có 7 file; **không có GDD**", trong khi docs/GDD-v0.1.md đã tồn tại (609 dòng) và P0-5 (:125) chính là việc sinh nó — nhưng P0-5 không được đánh dấu ✅ như P0-3/P0-4. | docs/PROJECT-BRIEF.md:106 và docs/PROJECT-BRIEF.md:125 | 🟠 | Đóng R-10: ghi "✅ Đã đóng — GDD v0.1 + brief + risk register có trong docs/". Thêm ✅ **XONG 2026-11-17** cho P0-5. |
| M-10 | Bảng nghiệm thu Phase 0 tự phủ định: mục 3 và 4 đánh dấu **❌** nhưng ngay sau đó ghi "**brief này đáp ứng**". Người đọc sẽ kết luận Phase 0 còn thiếu 4 điều kiện thay vì 2. | docs/PROJECT-BRIEF.md:161-162 | 🟠 | Đổi 2 dấu ❌ thành ✅ (giữ nguyên câu "brief này đáp ứng"). Sau đó câu "**Còn 2 điều kiện** (mục 2 và 5)" ở :166 mới khớp. |
| M-11 | Ghi chú "nguồn gốc mâu thuẫn pauldron" mô tả **sai ảnh nguồn**: tài liệu nói "sheet vẽ pauldron **vai phải** ở pose front", nhưng crop Art/Concepts/ref/poses/front.png (mở trực tiếp) cho thấy pauldron ở **vai TRÁI** nhân vật (bên phải người xem) và giáo cầm **tay phải** — tức pose front **đúng canon**. Cái thật sự bị lật là sprite V1 Char_SonTinh_Front.png: pauldron sang vai phải, giáo sang **tay trái** (D-003 hiện chỉ nêu lỗi pauldron, bỏ sót lỗi tay cầm giáo). | docs/art/CANON.md:39-40; Art/Concepts/CONCEPT-TEST-05.md:31; liên quan docs/DECISIONS.md:45-46 | 🟠 | Không đổi kết luận D-003 (vai TRÁI vẫn đúng). Sửa ghi chú CANON §3 thành: "pose front của sheet đã đúng vai trái; sprite V1 (do model edit) mới là bản bị lật". Ở CONCEPT-TEST-05 **không sửa log** — thêm dòng "Ghi chú 2026-11-17: đã kiểm lại ảnh, pose front đúng vai trái" như cách đã làm ở :36. Bổ sung vào D-003: V1 sai **cả** pauldron và tay cầm giáo. |

---

## 3. 🟡 Thấp

| ID | Chỗ mâu thuẫn | file:dòng | Mức | Cách sửa |
|---|---|---|---|---|
| L-1 | Sát thương Thủy Tướng ở bảng tổng hợp ghi **14**, nhưng chi tiết có 14 (*Đâm giáo*) và 10 (*Húc khiên*), §7.2 ghi **10–14**. | docs/GDD-v0.1.md:238 ↔ docs/GDD-v0.1.md:542 | 🟡 | Sửa ô §3.1 thành 10–14. |
| L-2 | Màu telegraph "**đỏ-cam**" của Thủy Xà không có trong bảng màu §3.8 (Trắng / Đỏ / Cyan). | docs/GDD-v0.1.md:306 ↔ docs/GDD-v0.1.md:361 | 🟡 | Đổi về "viền đỏ" (đòn nặng) hoặc thêm "cam" vào §3.8 kèm nghĩa. |
| L-3 | Độ dài run: "một run đầy đủ ≈ **4 phút**" (§5) vs "**~240 s**" (§7.3) vs phép cộng thực tế 220 s chiến đấu + 4×8 s chọn thưởng + 2×4 s chuyển cảnh = **260 s (4:20)**. | docs/GDD-v0.1.md:449 ↔ docs/GDD-v0.1.md:561 | 🟡 | Ghi "≈ 260 s (4:20)" ở cả 2 chỗ, hoặc nêu rõ chỉ tính thời gian chiến đấu. |
| L-4 | Khuyến nghị đặt PlayerConfig / EnemyConfig trong Ability Systems/Weapons — nhánh đó theo cây module (roadmap §5.4, brief §3) là nơi chứa WeaponDefinition, không phải config người chơi/quái. | docs/GDD-v0.1.md:575 | 🟡 | Đổi thành "Game Core (config chung) hoặc thư mục Assets/_Project/Config/" theo roadmap §5.6. |
| L-5 | Input map tự trùng phím: **Esc** vừa là Pause vừa là "bỏ qua cutscene"; **Chuột trái** vừa là đánh thường vừa là "tương tác / chọn reward". | docs/GDD-v0.1.md:126, :129, :130-131 | 🟡 | Cutscene dùng Space hoặc A; reward selection dùng 1/2/3 hoặc chỉ nhận chuột khi state = RewardSelect. |
| L-6 | Bảng ghi "**6 crop pose**" nhưng liệt kê **7** mục (6 pose + _sheet). | docs/art/REFERENCE-MANIFEST.md:48 | 🟡 | "6 crop pose + 1 ảnh sheet". |
| L-7 | Bảng "Khoảng trống" (§4) không liệt kê **Thủy Tướng (elite)** — GDD §3.1 khẳng định elite **không có asset nào**, nhưng manifest §4 chỉ nói chung "sprite cho bất kỳ hướng nào". | docs/art/REFERENCE-MANIFEST.md:76-86 ↔ docs/GDD-v0.1.md:248 | 🟡 | Thêm dòng: "Concept Thủy Tướng (elite) — không có ảnh nào, phải vẽ mới 8 hướng — chặn phòng 4". |
| L-8 | GDD §8 mô tả manifest ở **thì hiện tại** theo trạng thái cũ: "manifest dòng 67 ghi Enemy_ThuyXa.png là 'Thủy Xạ'" — dòng 67 hiện đã ghi "**Thủy Xà (rắn)** … không phải Thủy Xạ", nên câu này tự mâu thuẫn với chính vế sau ("đã được sửa ngày 2026-11-17"). | docs/GDD-v0.1.md:585 ↔ docs/art/REFERENCE-MANIFEST.md:67 | 🟡 | Đổi sang thì quá khứ: "manifest **trước đây** ghi sai; **đã sửa** 2026-11-17 dòng 67". |
| L-9 | Dẫn chiếu dạng "mục" tới một bullet: "docs/art/ART-PIPELINE.md mục 'Art cuối cùng của game vẫn là sprite 2D'" — trong file đó không có heading này, chỉ có bullet đậm ở dòng 39 (mục "Quy ước dùng"). | docs/DECISIONS.md:36 ↔ docs/art/ART-PIPELINE.md:39 | 🟡 | Đổi thành "mục *Quy ước dùng*, dòng 39". |
| L-10 | "**55 dep**" — SonThuy/Packages/manifest.json hiện có **56** dependency. | docs/PROJECT-BRIEF.md:27 | 🟡 | Sửa thành 56 (hoặc "56 dep, trong đó 1 package file: ngoài repo — R-02"). |
| L-11 | "**373 file** untracked" — git status --porcelain -uall hiện trả **387** (tăng do docs/, scripts P1 và .agent-teams/ mới). | docs/PROJECT-BRIEF.md:33 (và :97) | 🟡 | Đổi thành "387 file untracked (2026-11-17 10:47)" — hoặc bỏ số tuyệt đối, giữ mốc commit 45ea537. |
| L-12 | "Baseline chạy được: … **2 scene**" — SonThuy/Assets/Scenes/ có **3** scene: Encounter01.unity, SampleScene.unity, SonTinh3D_Test.unity (file thứ 3 có từ 01:03, trước lúc brief cập nhật 10:29). | docs/PROJECT-BRIEF.md:13 | 🟡 | Sửa thành 3 scene (1 scene trong Build Settings — dòng :26 vẫn đúng). |

---

## 4. Đã kiểm — **không** mâu thuẫn (để lần sau khỏi rà lại)

| Hạng mục | Kết quả | Bằng chứng |
|---|---|---|
| **Số hướng sprite** | 8 hướng nhất quán ở **cả 5** tài liệu | docs/DECISIONS.md:52 · docs/art/CANON.md:85 · docs/PROJECT-BRIEF.md:83, :131 · docs/GDD-v0.1.md:95 · docs/art/REFERENCE-MANIFEST.md:81 · AGENTS.md |
| **48 bộ hướng** | 6 diễn viên × 8 = 48, khớp ở 3 nơi | docs/DECISIONS.md:59 · docs/GDD-v0.1.md:606 · docs/HANDOFF.md:96 |
| **Phạm vi v0.1** | 1 nhân vật / 1 vũ khí / 3 quái thường / 1 elite / 1 boss / 1 biome / 5 phòng khớp roadmap §4.2; GDD chốt 10 Ban Phước · 4 Nguyền Rủa · 5 Hồn Tinh — **nằm trong** khoảng 8–10 / 3–5 / 3–5 nên không phải mâu thuẫn | SON_THUY_Project_Proposal_and_Roadmap_v1.0.md:113-130 · docs/PROJECT-BRIEF.md:87 · docs/GDD-v0.1.md:4, :383, :403, :417 |
| **Module path** | Toàn bộ dòng "Module đích" trong GDD dùng đúng tên nhánh của cây module; cây brief §3 = roadmap §5.4 đúng từng dòng | docs/GDD-v0.1.md:11-18 + các dòng "Module đích" · docs/PROJECT-BRIEF.md:43-80 · SON_THUY_Project_Proposal_and_Roadmap_v1.0.md:191-235 |
| **Tên quái & id asset** | Thủy Binh / Thủy Xà / Thủy Xạ / Thủy Tướng / Giao Long khớp giữa GDD và manifest; enemy_thuy_xa = Thủy Xà (rắn) đúng là con có asset, Thủy Xạ dùng id enemy_thuy_xa_ranged và **không** có asset | docs/GDD-v0.1.md:245-249, :314 · docs/art/REFERENCE-MANIFEST.md:65-68 |
| **Vũ khí** | 6 vũ khí trong ảnh 08 khớp 1-1 với Tong_Hop.md §4 (Rìu dung nham, Kiếm ngọc, Búa sấm, Giáo rồng, Dao lửa, Khiên núi); Giáo Đồng khớp §2 | docs/art/REFERENCE-MANIFEST.md:34 · Son_Thuy_Final/Son_Thuy_Tong_Hop.md:15, :23 |
| **Kích thước 10 ảnh gốc** | 10/10 khớp bảng manifest (1120×2240 · 1280×1920 · 1920×1280 ×6 · 1120×2240 ×2) | Pillow đọc trực tiếp 10 file Son_Thuy_Final/*.webp |
| **Số vert mesh** | 7.646 (Sơn Tinh body) và 12.512 (Thủy Binh) khớp ở 4 chỗ | docs/DECISIONS.md:29 · docs/art/REFERENCE-MANIFEST.md:69-70 · docs/HANDOFF.md:64, :66 |
| **Asset trong Unity** | 4 sprite PNG + 3 GLB đúng như brief và manifest mô tả | ls SonThuy/Assets/Sprites, ls SonThuy/Assets/Generated/AI3D |
| **Khoảng trống art** | Art/Concepts/approved/ **không tồn tại**; raw/ = **37 ảnh + 18 sidecar**; CONCEPT-TEST-01..08.md = **8 file** — khớp manifest §2 | ls Art/Concepts/raw, ls Art/Concepts |
| **Bằng chứng compile** | logs/unity-check.log dòng **557** đúng là "Exiting batchmode successfully now!"; **0** error CS, **0** warning CS | sed -n '550,560p' logs/unity-check.log, grep -c |
| **Build Settings** | đúng **1** scene Assets/Scenes/Encounter01.unity | SonThuy/ProjectSettings/EditorBuildSettings.asset |
| **Phiên bản package** | URP **17.6.0**, Input System **1.19.0**, glTFast **6.21.0** | SonThuy/Packages/manifest.json:12, :16, :18 |
| **Bridge MCP đang tắt** | không có listener 6400/9876 — đúng như brief ghi ở :32 | netstat -ano (không thấy cổng nào) |
| **Dẫn chiếu roadmap** | Roadmap §15 D-10 tồn tại thật (dòng 797) và §15/§16 đều có; D-001 dẫn Tong_Hop §1 đúng; GDD:584 dẫn HANDOFF dòng 60 đúng | grep -n '^#' SON_THUY_Project_Proposal_and_Roadmap_v1.0.md · sed -n '60p' docs/HANDOFF.md |

---

## 5. Thứ tự sửa đề xuất (theo file, để không ai sửa chồng)

| # | File | Số mục | Danh sách ID | Ghi chú |
|---|---|---:|---|---|
| 1 | docs/GDD-v0.1.md | 13 | H-1, M-1, M-2, M-3, M-4, M-5, M-7, L-1, L-2, L-3, L-4, L-5, L-8 | H-1 phải sửa **trước khi** implement combo (§2.4) |
| 2 | docs/PROJECT-BRIEF.md | 6 | M-8, M-9, M-10, L-10, L-11, L-12 | M-8/M-9/L-11/L-12 là **trôi hiện trạng** — nên sửa **sau** khi P1 xong, kèm mốc thời gian |
| 3 | docs/art/REFERENCE-MANIFEST.md | 3 | M-6, L-6, L-7 | Chỉ sửa số pose combat 3 → 2, giữ nguyên "thiếu 4 hướng chéo" |
| 4 | docs/DECISIONS.md | 2 | M-6, L-9 | D-003: thêm hệ quả "V1 sai cả tay cầm giáo" |
| 5 | docs/art/CANON.md | 1 | M-11 | Kết luận canon **không đổi** |

> **Ghi chú phạm vi:** báo cáo này chỉ xét **tính nhất quán**, không phán xét số liệu có hợp lý về thiết kế (ví dụ 44 DPS có đúng nhịp game không). Các mục liên quan hiện trạng repo (M-8, L-10, L-11, L-12) là ảnh chụp lúc 2026-11-17 10:47 và **sẽ còn trôi** trong lúc P1 đang được viết.

---

## 6. Trạng thái đóng (t6 — 2026-11-17)

Bảng §1–§3 giữ nguyên làm **biên bản**, không xoá. Dưới đây là trạng thái sau khi sửa kèm dòng chứng cứ — số dòng là **sau khi sửa**; riêng GDD, mọi dòng từ 149 trở xuống đã dịch **+1** so với bảng gốc (thêm 1 dòng ghi chú ở §2.4).

| ID | Trạng thái | Đã sửa ở | Bằng chứng (dòng sau sửa) |
|---|---|---|---|
| H-1 | ✅ Đóng | `docs/GDD-v0.1.md` §2.4 + §7.4 | :149 "44 sát thương trong **1.14 s** (… = 1140 ms) ⇒ **DPS ≈ 38.6**"; :150 ghi rõ lý do sửa, frame data không đổi; §7.4: :569 DPS 38.6 (thực tế 22–27), :570 Thủy Binh chết ở đòn 3 (~0.75–0.85 s), :571 Thủy Tướng 180/27 ≈ 6.7 s, :572 Giao Long 900/27 ≈ 33 s, :574 DPS 48 ⇒ boss ~19 s |
| M-6 | ✅ Đóng | `docs/art/REFERENCE-MANIFEST.md`:29, :81 · `docs/DECISIONS.md`:66-67 | :29 "4 hướng (front · back · side-phải · side-trái) + 2 pose combat"; :81 "4 hướng + 2 pose combat"; DEC:66 "6 pose = 4 hướng … + 2 pose combat (khớp 1-1 với 6 crop `Art/Concepts/ref/poses/`)"; kết luận "thiếu 4 hướng chéo" **giữ nguyên** ở DEC:67 |
| M-7 | ✅ Đóng | `docs/GDD-v0.1.md`:587 | Citation mới = asset `Boss_GiaoLong.png` + `docs/HANDOFF.md` §3.2; thêm "Tong_Hop không nêu tên boss, không nhắc Giao Long"; kèm ghi chú đã sửa vì sao |
| M-8 | ✅ Đóng | `docs/PROJECT-BRIEF.md`:28, :36, :42-46 | :28 "**9 file** (2026-11-17 10:53)" + danh sách đường dẫn; :42-46 = 2 greybox + 2 Editor + 1 Welcome + 3 P1 + 1 test, nêu rõ `Player/Movement` và `Game Core/Camera` mới là bản nháp; :36 thêm ghi chú "số thống kê repo là ảnh chụp, cập nhật sau P1" (L-10/L-11/L-12 **không** sửa theo lệnh) |
| M-9 | ✅ Đóng | `docs/PROJECT-BRIEF.md`:111, :130 | R-10 mới = "**Chưa có Art Bible, và GDD v0.1 chưa được người duyệt**"; P0-5 đánh ✅ **XONG 2026-11-17** (kèm "bản nháp, chờ user duyệt") |
| M-10 | ✅ Đóng | `docs/PROJECT-BRIEF.md`:166-167, :171 | Mục 3 và 4 đổi ❌ → ✅ (kèm dẫn §2/§4/§5); câu kết: "**Còn đúng 2 điều kiện chưa đạt** — mục 2 (version control, R-01) và mục 5 (clone máy sạch, R-02)" |
| M-11 | ✅ Đóng | `docs/art/CANON.md`:33, :39-40 · `docs/DECISIONS.md`:42, :45-48 · `Art/Concepts/CONCEPT-TEST-05.md`:32 | CANON §3: sheet đúng vai TRÁI **5/6** (front, back, side-phải, 2 combat; chỉ pose side nhìn trái lệch), bản bị lật là sprite V1; D-003 thêm hệ quả "lật ngang, sai cả tay cầm giáo ⇒ không dùng làm ref" + khối Đính chính; TEST-05 **chỉ thêm ghi chú có ngày**, log cũ giữ nguyên |
| N-2 | ✅ **ĐÓNG 2026-11-17 (t51)** | `SonThuy/Assets/Scripts/Combat/PlayerAttack.cs`:48-50, :295 · `Combat/KnockbackSpeed.cs` | :50 `public float KnockbackMetres;` · :295 `KnockbackSpeed.FromMetres(step.KnockbackMetres, _motor)` — receiver giữ `DamageInfo.Knockback` (m/s), hết trùng nghĩa |

### 6.1 Kiểm chứng (chạy 2026-11-17)

| Lệnh | Kỳ vọng | Kết quả |
|---|---|---|
| `grep -rn "1\.00 s" docs/ Art/` | chỉ còn trong biên bản này | chỉ `docs/CONSISTENCY-REVIEW.md:26` (trích dẫn lịch sử, không xoá được) — **GDD 0 hit** |
| `grep -rn "3 combat\|3 pose combat" docs/ Art/` | 0 hit ngoài biên bản | 0 hit ngoài `CONSISTENCY-REVIEW.md` |
| `grep -rn "Tong_Hop §6" docs/` | 0 hit | 0 hit |
| `grep -n "4 file\|4 script" docs/PROJECT-BRIEF.md` | 0 hit | 0 hit |
| `grep -rn "44 DPS\|DPS ≈ 55\|25–30 DPS\|180 / 28\|900 / 26" docs/` | 0 hit ngoài biên bản | 0 hit ngoài `CONSISTENCY-REVIEW.md` |
| `grep -rn "Mathf\.Sqrt" SonThuy/Assets/Scripts` | **1** hit (D-014 đã gộp) | ✅ 1 hit — `Combat/KnockbackSpeed.cs:31` (2026-11-17) |

**Còn mở sau t6:** M-1 (death delay 1.5 vs 1.0 s), M-2/M-3 (range telegraph), M-4 (trần sát thương Phun Nước 36 vs 22), M-5 (màu telegraph Húc khiên) và L-1..L-12 — chưa có phán quyết trong t6. → **Đã có phán quyết của captain (t14) — xem §7.**

---

## 7. Phán quyết của captain (2026-11-17, t14)

Thi hành đúng 17 phán quyết dưới đây; không mục nào bị tự diễn giải lại. Dòng ghi là **dòng thật sau khi sửa** (xem ghi chú lệch dòng ở §8.1).

| ID | Phán quyết (1 dòng) | file:dòng đã sửa |
|---|---|---|
| M-1 | Ghi rõ **hai pha** ở cả hai chỗ: khoá input 1.5 s, trong đó 1.0 s là pha chuyển/fade + hiện màn hình Death | `docs/GDD-v0.1.md`:217, :484 |
| M-2 | Telegraph Thủy Tướng `0.40–0.55 s` → `0.40–0.50 s` (chi tiết §3.6/§7.2 giữ nguyên) | `docs/GDD-v0.1.md`:239 |
| M-3 | Telegraph Giao Long `0.60–0.90 s` → `0.55–0.90 s` (chi tiết §3.7/§7.2 giữ nguyên) | `docs/GDD-v0.1.md`:240 |
| M-4 | Giữ `12`/tia, thêm luật trúng "mỗi tia tối đa 1 lần/lần phun, 3 tia = 3 hitbox độc lập, ăn tối đa 36"; range boss `12–22` → `12–36`; thêm câu worst-case ở §7.4 | `docs/GDD-v0.1.md`:348 (luật), :240 + :543 (range), :575 (worst case) |
| M-5 | Telegraph Húc khiên `viền trắng` → `viền đỏ`; §3.8 giữ đúng 3 màu | `docs/GDD-v0.1.md`:322 |
| L-1 | Sát thương Thủy Tướng `14` → `10–14` (khớp §7.2) | `docs/GDD-v0.1.md`:239 |
| L-2 | Telegraph Thủy Xà `viền đỏ-cam` → `viền đỏ` | `docs/GDD-v0.1.md`:307 |
| L-3 | `≈ 4 phút` và `~240 s` → `≈ 260 s (4:20)`, chú thích cộng dồn đặt ở chỗ đầu tiên | `docs/GDD-v0.1.md`:450, :562 |
| L-4 | Config khuyến nghị `Game Core`, hoặc `Assets/_Project/Config/` theo roadmap §5.6 | `docs/GDD-v0.1.md`:577 |
| L-5 | Skip cutscene = `Space` (bỏ `Esc`); reward = `1`/`2`/`3`, chuột trái chỉ nhận khi state = `RewardSelect`; pause vẫn `Esc` | `docs/GDD-v0.1.md`:131, :129 |
| L-6 | `6 crop pose` → `6 crop pose + 1 ảnh sheet` | `docs/art/REFERENCE-MANIFEST.md`:48 |
| L-7 | Thêm dòng Thủy Tướng (elite) vào bảng khoảng trống §4 | `docs/art/REFERENCE-MANIFEST.md`:91 |
| L-8 | Câu về manifest:67 viết sang **quá khứ** ("trước đây ghi … đã sửa ngày 2026-11-17 (dòng 67)") | `docs/GDD-v0.1.md`:587 |
| L-9 | Dẫn `ART-PIPELINE.md`, mục Quy ước dùng, dòng 39 (không sửa ART-PIPELINE) | `docs/DECISIONS.md`:36 |
| L-10 | `55 dep` → `56 dep (1 package trỏ file: ngoài repo — R-02)` | `docs/PROJECT-BRIEF.md`:27 |
| L-11 | Bỏ số tuyệt đối file untracked ở cả 3 chỗ, giữ mốc `45ea537` + "xem `git status` để biết số hiện thời" | `docs/PROJECT-BRIEF.md`:16, :33, :102 |
| L-12 | `2 scene` → `3 scene (Encounter01, SampleScene, SonTinh3D_Test); chỉ Encounter01 nằm trong Build Settings` | `docs/PROJECT-BRIEF.md`:13 |

### 7.1 Ghi chú thi hành

- **Lệch dòng so với phán quyết:** M-2, M-3, M-4, M-5, L-1, L-2, L-3, L-4, L-8 trong văn bản phán quyết trỏ tới dòng **thấp hơn 1** so với file hiện tại (t6 đã chèn 1 dòng ở GDD:150, đẩy toàn bộ phần sau xuống 1). Đã áp **theo nội dung** (mỗi chuỗi khớp đúng 1 lần, có assertion) và ghi dòng thật ở bảng trên. Không mục nào phải hand_back.
- **Không sửa ngoài phạm vi:** `docs/art/ART-PIPELINE.md`, `docs/art/CANON.md`, `docs/HANDOFF.md`, `docs/art/DIRECTIONS.md` không bị đụng; `SonThuy/**` và `Art/**` không bị đụng (t14 chỉ đọc).
- **2 mâu thuẫn mới phát hiện, KHÔNG tự sửa** (chờ phán quyết): (a) `docs/GDD-v0.1.md`:308 vẫn ghi "thân co lại + viền **cam**" cho Thủy Xà — màu thứ ba nằm ngoài bảng 3 màu ở :362, trong khi L-2 chỉ sửa :307; (b) `docs/GDD-v0.1.md`:129 sau khi thi hành L-5, hàng "Tương tác / chọn reward" không còn phím bàn phím nào cho **tương tác thường** (chuột trái bị giới hạn trong `RewardSelect`) — cần captain gán phím cho tương tác.

## 8. Kiểm chứng đóng (t14, chạy 2026-11-17)

| Lệnh | Kỳ vọng | Kết quả |
|---|---|---|
| `grep -n '0.40–0.55 s\|0.60–0.90 s\|đỏ-cam\|chậm 1.0 s\|4 phút\|~240 s\|55 dep\|373 file\|387 file' docs/GDD-v0.1.md docs/PROJECT-BRIEF.md` | rỗng | ✅ **0 hit** (exit 1) |
| `grep -n '12–36' docs/GDD-v0.1.md` | 2 dòng: :240, :543 | ✅ `240: … \| 900 \| 12–36 \| 3.0 m/s \| 0.55–0.90 s \| …` và `543: \| Sát thương \| 8 \| 6 \| 10 \| 10–14 \| 12–36 \|` |
| `grep -c '1.5 s' docs/GDD-v0.1.md` | ≥ 2 | ✅ **4** (:217, :484 luật hai pha; :572 chuyển phase boss cũ; :351 bất tử chuyển phase) |

**Còn mở:** không còn mục nào của 17 mục ở §7. Hai điểm nêu ở §7.1 (màu `cam` ở :308, phím tương tác ở :129) đã được đóng ở **§9** (t15).

---

## 9. Ba mục đóng sau t14 (t15, 2026-11-17)

| ID | Phán quyết | file:dòng | Trước → Sau |
|---|---|---|---|
| a | Màu `cam` là màu thứ ba ngoài bảng 3 màu §3.8 → đổi sang `đỏ` | `docs/GDD-v0.1.md`:309 | `- **Telegraph đọc thế nào:** thân co lại + viền **cam** = …` → `… thân co lại + viền **đỏ** = …`; bảng 3 màu §3.8 (:363) **giữ nguyên** |
| b | Tách hàng gộp thành 2 hàng: tương tác thường có phím riêng, chọn reward theo state | `docs/GDD-v0.1.md`:129-130 | `\| Tương tác / chọn reward \| 1/2/3 (chọn reward); chuột trái chỉ nhận khi state = RewardSelect \| A, D-pad \|` → **2 hàng**: `\| Tương tác (cửa / rương / bệ) \| E \| A (East) \| chỉ khi đứng trong vùng trigger \|` + `\| Chọn reward \| 1 / 2 / 3; chuột trái chỉ nhận khi state = RewardSelect \| D-pad \|` |
| c | Làm rõ Space không xung đột với Dash, Pause là overlay toàn cục | `docs/GDD-v0.1.md`:131-132 | `\| Pause \| Esc \| Start \| \|` → `… \| Start \| overlay toàn cục, hoạt động cả khi đang cutscene \|`; `\| Bỏ qua cutscene \| Space \| B \| \|` → `… \| B \| chỉ trong cutscene — gameplay input bị khoá nên không xung đột với Dash \|` |

### 9.1 Ghi chú về nút gamepad ở mục (b)

Phán quyết ghi ``A`` **(West)**, nhưng **West đã là `X`** — đánh thường (`docs/GDD-v0.1.md`:126: `\| Đánh thường \| Chuột trái / J \| X (West) \|`). Bảng §2.3 dùng `X`=West, `B`=South, `Y`=North, nên nút còn lại `A` nằm ở **East**; Start đã là Pause. Theo đúng chỉ dẫn "nếu trùng thì chọn nút trống và ghi rõ nút đó", hàng mới ghi **`A` (East)** — cùng nút captain chỉ định, chỉ sửa nhãn vị trí để không đè lên `X` (West). Không có nút nào khác bị đổi.

### 9.2 Kiểm chứng (chạy 2026-11-17)

| Lệnh | Kết quả |
|---|---|
| `grep -n 'cam' docs/GDD-v0.1.md` | **5 hit, tất cả là chữ "camera"**, không còn hit nào về màu: :96 "không phải hướng camera" · :457 "camera zoom nhẹ 0.3 s" · :464 "camera orthographic size 7" · :495 "camera không cắt" · :598 "camera orthographic size 7" |
| `grep -n 'Space' docs/GDD-v0.1.md` | 2 hit: :127 `Dash \| Space / Shift \| B (South)` và :132 `Bỏ qua cutscene \| Space \| B \| chỉ trong cutscene — gameplay input bị khoá nên không xung đột với Dash` |
| `grep -n 'Tương tác' docs/GDD-v0.1.md` | 1 hit: `129: \| Tương tác (cửa / rương / bệ) \| E \| A (East) \| chỉ khi đứng trong vùng trigger \|` |
| `wc -l docs/GDD-v0.1.md` | **611 trước → 612 sau** (+1: một hàng tách thành hai) |

**Không đổi số cân bằng nào:** telegraph Lao xé vẫn **0.60 s** (:308), damage 10, knockback 3 m; bảng §7.2 (HP / sát thương / tốc độ / telegraph / DPS) giữ nguyên toàn bộ.

## 10. Phát hiện mới sau D-013 / D-014 (2026-11-17)

| # | Mâu thuẫn | file:dòng | Mức | Cách sửa |
|---|---|---|---|---|
| N-1 | Comment của struct nói knockback là “**metres**”, trong khi **D-014** chốt đơn vị là **vận tốc m/s** — đúng loại nhầm đơn vị đã gây lỗi chỉ đẩy 0,002 m ở t40 | `SonThuy/Assets/Scripts/Combat/IDamageable.cs:17` | 🟠 | Đổi comment thành “Knockback impulse velocity in m/s …”; **ngoài biên task tài liệu này** (file code — unity-dev sửa) |
| N-2 | `PlayerAttack.AttackStep.Knockback` là **mét** (đọc từ frame data GDD §2.4) nhưng trùng tên field với `DamageInfo.Knockback` là **m/s** | `SonThuy/Assets/Scripts/Combat/PlayerAttack.cs:48-50`, `:295` | 🟡 | ✅ **ĐÓNG 2026-11-17 (t51)**: field đã đổi tên thành **`KnockbackMetres`** (`PlayerAttack.cs:50`; comment `:48` nêu rõ đơn vị theo D-014), còn người nhận vẫn đọc `DamageInfo.Knockback` (**m/s**) ⇒ **hết trùng nghĩa**; quy đổi đi qua `KnockbackSpeed.FromMetres` (`:295`) |
| N-3 | Blockquote “Trạng thái 2026-11-17 … code chưa có `KNOB_CAPPED`” cuối D-013 đã **hết đúng** sau t40 | `docs/DECISIONS.md:290` (cũ) | 🟡 | ✅ **Đã đóng 2026-11-17 (t45)**: thay bằng dòng “Đã nối 2026-11-17 (t40): … cap 2,0 m, log `KNOB_CAPPED`.” — cùng dòng :290 |
| — | Số test cũ (81/26) **không** được ghi ở biên bản này; chỉ có số script ("9 file") ở mục M-8 :113 | — | — | Không cần sửa (đã `grep` xác nhận); số test hiện hành **107/37** (tính đến t46) chỉ ghi ở BRIEF và HANDOFF |

## 11. Phát hiện sau D-015 / Thủy Xạ (t48 — 2026-11-17)

| # | Mâu thuẫn | file:dòng | Mức | Cách sửa |
|---|---|---|---|---|
| N-4 | **VÙNG CHẾT 4,0–5,0 m của Thủy Xạ**: GDD §3.4 yêu cầu giữ khoảng **5–7 m** nhưng chỉ nói lùi khi player **< 4 m**; code lùi đúng ngưỡng đó (`GddRetreatBelow = 4f`), nên quái **ngừng lùi ngay khi vượt 4 m** và vẫn đứng ngoài dải ưa thích. Kịch bản (b) RETREAT của t43 chỉ đo được **0,75 m** (3,50 → 4,25 m) — đúng như thiết kế, nhưng lộ khoảng trống. **Chưa sai** (GDD không hứa sẽ lùi tới 5 m) | docs/GDD-v0.1.md:298 · `SonThuy/Assets/Scripts/Actors/ThuyXaRangedBrain.cs:70` (đọc, không sửa) | 🟡 | **Không sửa GDD** (ngoài biên task này). Cần playtest: nếu thấy quái đứng lửng lơ ở 4–5 m thì hoặc **nâng ngưỡng lùi lên 5 m**, hoặc đổi luật thành “lùi tới khi vào dải 5–7 m” — mở D mới khi chốt |

**Đã đồng bộ cùng t48:** D-015 (EnemyBrain là extension point) tại `docs/DECISIONS.md:310-327`; P2-3 Thủy Xạ ✅ + số test **94/35** tại `docs/PROJECT-BRIEF.md:34, :115, :142, :145, :155` và `docs/HANDOFF.md:90, :95, :100-104` — *(số lúc đó; nay **107/37**, t51.)*
