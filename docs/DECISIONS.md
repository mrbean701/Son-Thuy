# Nhật ký quyết định — Sơn Thủy

Ghi lại các quyết định **không thể để AI tự chọn**, kèm lý do và hệ quả.
Quyết định đã chốt thì không mở lại; muốn đổi thì sửa ở đây rồi mới sửa asset.

---

## D-001 — Camera: 3/4 top-down (Hades) · CHỐT 2026-11-17

**Quyết định:** game dùng góc nhìn **3/4 top-down** như Hades.

**Lý do:** đúng nguồn sự thật `Son_Thuy_Final/Son_Thuy_Tong_Hop.md` §1
("Roguelike 2.5D hành động, góc nhìn từ trên xéo xuống giống Hades");
cũng là góc nhìn của thể loại roguelike hành động mà dự án nhắm tới.

**Hệ quả:**
- `SonThuy/Assets/Scenes/Encounter01.unity` (side-scroller, camera size 4.2 nhìn ngang)
  **chỉ còn là scaffold** — không phải hình dạng đích. Không cần cứu scene này.
- Sprite gameplay phải vẽ theo hướng 3/4, **không dùng front view**.
  Hiện 4 sprite trong `SonThuy/Assets/Sprites/` đều là front view → là concept/reference, không phải sprite production.
- `SonThuy/Assets/Scripts/Greybox/PlayerMover.cs` (chỉ đi trục X) không còn đúng mô hình di chuyển → phải làm lại 8 hướng.

## D-002 — Hình thức art: 2D cho gameplay, 3D cho hero shot · CHỐT 2026-11-17

**Quyết định:** gameplay dùng **sprite 2D vẽ tay/AI**. Mesh 3D chỉ dùng cho
**hero shot và boss intro** (cộng vai trò cũ: blockout tỷ lệ + reference pose).

**Lý do:** giữ đúng Hades style ở phần chơi nhưng vẫn tận dụng mesh Trellis đã sinh
(Sơn Tinh body 7.646 vert, Thủy Binh 12.512 vert) ở cảnh cần xoay góc.
Render sprite sheet toàn bộ từ 3D bị loại: cần retopo + rig + texture 2K cho mọi asset.

**Hệ quả:**
- Pipeline Trellis/Blender **vẫn giữ**, nhưng không nằm trên đường găng của gameplay.
- Ưu tiên P0 "giáo riêng cho Sơn Tinh" hạ mức: giá 2D vẽ thẳng vào sprite gameplay;
  giá 3D chỉ cần khi làm hero shot.
- `docs/art/ART-PIPELINE.md`, mục Quy ước dùng, dòng 39 ("Art cuối cùng của game vẫn là sprite 2D") vẫn đúng, thêm ngoại lệ hero shot.

## D-003 — Pauldron Sơn Tinh ở vai TRÁI · CHỐT (giữ nguyên CANON §3)

**Quyết định:** giáp vai ở **vai TRÁI**, giáo cầm tay PHẢI.

**Lý do:** thắng theo đa số **5/6 pose** trong sheet gốc (3/4 pose hướng: front, back, side-phải + 2/2 pose combat; chỉ pose side nhìn trái là lệch); model 3D V2 (`SonTinh_Body_AI3D.glb`)
đã dựng đúng vai trái → giữ nguyên 3D, không sửa.

**Hệ quả:** sprite V1 `Char_SonTinh_Front.png` là bản **bị lật ngang** so với sheet — pauldron sang vai phải **và** giáo sang tay TRÁI (sai cả hai) ⇒ **không dùng làm ref**, phải vẽ lại.
Bản V2 `20261116-204611-sontinh-sprite-edit.jpg` đã đúng vai — dùng làm reference.

> **Đính chính 2026-11-17 (rà soát chéo t3):** sheet `03` **không** vẽ pauldron vai phải ở pose front. Pose front, back, side-phải và 2 pose combat đều **đúng vai TRÁI** (5/6); chỉ pose **side nhìn sang trái** (ô dưới-trái của sheet) là lệch. Câu "nguồn gốc mâu thuẫn" cũ trong `docs/art/CANON.md` §3 mô tả ngược và đã sửa cùng ngày.

---

## D-004 — Số hướng sprite: **8 hướng** ngay từ đầu · CHỐT 2026-11-17

**Quyết định:** mọi diễn viên gameplay vẽ **8 hướng** (N, NE, E, SE, S, SW, W, NW).
Áp dụng cho Sơn Tinh, 3 quái thường, elite, boss — không làm bản 4 hướng rồi mở rộng sau.

**Lý do:** ở camera 3/4 (D-001), di chuyển chéo chiếm phần lớn thời gian chơi; 4 hướng + lật ngang
làm nhân vật "trượt băng" khi đi chéo. Ưu tiên độ đọc hướng hơn chi phí art.

**Hệ quả — biết trước để không bất ngờ:**
- Khối lượng **gấp đôi** so với 4 hướng. v0.1 có 6 diễn viên ⇒ **48 bộ hướng**, chưa tính frame animation.
- **Không sinh được bằng prompt + 1 sheet.** `Art/Concepts/CONCEPT-TEST-05` đã đo: model sai ±20–30°,
  mất pauldron ở góc side, đổi tay cầm giáo. Crop hẹp còn tệ hơn.
  → Phải khoá pose bằng **ControlNet openpose** (`control_v11p_sd15_openpose` đã có trong ComfyUI)
  hoặc **vẽ tay**, hoặc **dựng pose từ mesh 3D** có sẵn (D-002).
- `Son_Thuy_Final/03_Goc_Nghiem_Thu.webp` có **6 pose = 4 hướng (front, back, side-phải, side-trái) + 2 pose combat**
  (khớp 1-1 với 6 crop trong `Art/Concepts/ref/poses/`) → **thiếu 4 hướng chéo**, cần bổ sung ref trước khi vẽ.
- Lật ngang **không còn** là cơ chế tiết kiệm hướng; chỉ còn dùng cho VFX và chi tiết đối xứng.
- 4 sprite trong `SonThuy/Assets/Sprites/` không dùng được cho hướng nào.

## D-005 — Kỹ thuật shade: **flat cel, 1 lớp shadow, viền đậm** · CHỐT 2026-11-17

**Quyết định:** sprite phẳng theo comic line-art — 1 tông shadow mềm, không gradient, không airbrush.
**Không** dùng kỹ thuật shade nhiều lớp của Hades.

**Lý do:** `docs/art/CANON.md` §1 đã khoá sẵn style block
("flat cel color fills with ONE soft shadow tone only, no gradients, no airbrush");
`CONCEPT-TEST-01` ghi nhận model rẻ sinh ra "semi-realistic cel-shade" tức là **lệch** khỏi chuẩn này.
Cần chốt để mọi prompt edit sau đó cùng một hướng.

**Làm rõ thuật ngữ:** "Hades style" trong `Tong_Hop.md` §1 được hiểu là
**bố cục, góc máy, màu rực, biểu cảm mạnh** — *không* phải kỹ thuật tô bóng nhiều lớp.
Ghi ở đây để lần sau không phải tranh luận lại.

**Hệ quả:**
- Atlas nhẹ, đọc tốt ở 128px; chi phí vẽ tay thấp hơn shade nhiều lớp.
- Hero shot 3D (D-002) **không** bị ràng buộc bởi rule này — render 3D giữ chất liệu thật.

## D-006 — Pitch camera 3/4 = **30°** · CHỐT 2026-11-17

**Quyết định:** camera 3/4 (D-001) dùng **pitch 30° xuống**, orthographic. Thông số render đi kèm, đã dùng thật:
`ortho_scale = 2,930766`, khung **1024²**, yaw 8 mốc 0/45/…/315°.

> **Đọc đúng:** 30° là **góc nâng khi render bộ ref từ mesh 3D**, **không** phải độ nghiêng camera trong game
> (camera trong game **pitch 0**, mặt phẳng XY) — xem **D-008** về mặt phẳng trong game.

**Lý do:** toàn bộ bộ ref 8 hướng hiện có (`Art/Concepts/ref/8dir/`, `Art/Concepts/ref/8dir/v2_spear/`) đã render ở
pitch này; đổi pitch bây giờ = **render lại 16 ảnh** (8 shaded + 8 skeleton) rồi canh lại khung, không đổi lại lợi ích gì.
Trước đó `docs/art/DIRECTIONS.md` §7.2 chỉ đề xuất "25–35°" và §8 Q2 để ngỏ — user chốt **30°** thay vì để ngỏ.

**Hệ quả:**
- **D-004 (8 hướng) và D-005 (flat cel 1 lớp shadow) giữ nguyên.** D-006 chỉ khoá góc máy, không đổi số hướng hay kỹ thuật shade.
- Mọi render ref/skeleton về sau phải dùng đúng **pitch 30°** + `ortho_scale` **2,930766** + khung **1024²**; lệch pitch là ref không dùng được cho 8 hướng.
- Số đo **px height + PPU** và **số frame/hướng** đã chốt ở **D-007** (H = 340 px · PPU 154,5 · 17 frame/hướng).

> **Hoãn: bước vẽ tay (step C).** User trả lời **"để duyệt sau"** cho câu "ai vẽ bước C" ⇒ **chưa có người đảm nhận**,
> **sprite production CHƯA bắt đầu**. Bộ ref hiện tại (`ref/8dir/`, `ref/8dir/v2_spear/`) là **ref hình học** — mesh 3D
> render + skeleton — **không phải sprite production**, không được import làm sprite gameplay.
> Mở lại khi có người vẽ, hoặc khi chốt "không ai vẽ" (Q1 của `docs/art/DIRECTIONS.md` §8).

## D-007 — Độ phân giải sprite và ngân sách frame v0.1 — **CHỐT 2026-11-17**

**Quyết định:** vẽ sprite gameplay ở **H = 340 px** cho nhân vật cao **2,20 m** ⇒ **PPU = 154,5** (= 340 / 2,2).
Ngân sách frame v0.1: **17 frame/hướng** = idle **4** · đi **8** · trúng đòn **1** · chết **4** ⇒ **136 frame/diễn viên**
⇒ **816 frame cho 6 diễn viên** (D-004: 8 hướng × 6 diễn viên). Combat/attack để đợt sau: mỗi đòn **+3–5 frame/hướng**.

**Lý do (suy ra từ D-006, không phải sở thích):** camera orthographic **7** ⇒ khung dọc **14 m** ⇒ 1080p cho
**1080 / 14 = 77,14 px/m** ⇒ nhân vật 2,20 m **luôn hiển thị 170 px** ở 1080p và **340 px** ở 4K, bất kể vẽ bao nhiêu pixel.
Vẽ **340 px** = đúng **gấp đôi** độ phân giải hiển thị 1080p ⇒ thu ½ chính xác, không răng cưa, còn dư nét cho 4K.

**Hệ quả:**
- **Pivot sprite = đáy-giữa** — chân nhân vật ở `y = 0` của khung sprite; idle/đi/trúng đòn/chết dùng chung pivot này.
- Bộ ref 8 hướng hiện có render ở **349 px/m**; muốn dùng làm ref hình học cho sprite 340 px thì **thu theo alpha-bbox**:
  mỗi ảnh ref thu sao cho **chiều cao alpha-bbox của nhân vật = 340 px**, đo trên **chính ảnh ref sẽ dùng**; hệ số tính
  riêng cho **từng diễn viên**, lấy **yaw000 (mặt trước)** làm chuẩn và **dùng chung một hệ số cho cả 8 hướng** của diễn
  viên đó — không scale riêng từng hướng, tránh nhân vật phình/xẹp khi đổi hướng. Với Sơn Tinh hiện tại: bbox yaw000 =
  **833 px** ⇒ hệ số **0,408**; 8 hướng còn lại có bbox **792–864 px** nên **không** dùng hệ số riêng — giữ 0,408 cho cả
  bộ, sai lệch tối đa **±3,7%** là dao động silhouette thật, phải giữ. Cửa sổ cắt cao **340 px** với **đáy = hàng 960**
  của ảnh ref đã căn (ảnh 1024², D-006).
- Checklist `docs/art/DIRECTIONS.md` §7.2: **px + PPU** và **số frame/hướng** → **✅ CHỐT (D-007)**; spec kỹ thuật
  của nhóm A **đã đóng** (camera + sheet 8 hướng + tỷ lệ khung). Nhóm A còn **3 mục ☐** (bảng quy ước phụ kiện theo
  hướng, ảnh shade chuẩn, cặp prompt) và **người vẽ bước C** (Q1 §8 — "để duyệt sau") vẫn **hoãn**.
- Vẫn **KHÔNG** có sprite production nào được bắt đầu — bước vẽ tay còn **HOÃN** (blockquote ở D-006).

> Tỷ lệ cắt được **ĐO** theo alpha-bbox từng diễn viên (quy tắc ở trên), **không phải hằng số cố định** — 833 px là chiều cao silhouette **đã chiếu ở 30°** (cos30 cho chiều cao + sin30 cho bề dày thân), không bằng chiều cao thân × px/m.

## D-008 — Hai mặt phẳng: camera trong game **phẳng**, **30°** là góc chụp ref — **CHỐT 2026-11-17**

**Quyết định:**
- (a) Camera **trong game**: **orthographic, pitch = 0**, nhìn vuông góc mặt phẳng **XY**, `orthographicSize` **7**;
  nhân vật di chuyển trên **XY** với **z khoá 0** (`PlayerMotor8Way`).
- (b) **30°** của D-006 là **góc nâng khi RENDER bộ ref 8 hướng từ mesh 3D**, **không** phải góc camera trong game.
- (c) Cảm giác 3/4 top-down đến từ **nét vẽ** (sprite được vẽ như nhìn từ trên xuống 30°), **không** do camera nghiêng.

**Lý do:**
1. GDD §7.1 ghi phòng **20 × 14 m** và camera ortho **7** ⇒ **2 × 7 = 14 m** = đúng chiều sâu phòng — tác giả GDD
   giả định camera **phẳng**.
2. Camera nghiêng thật sẽ **bóp méo sprite XY theo cos(pitch)** và buộc chuyển toàn bộ sang mặt phẳng **XZ** +
   physics 3D — đổi kiến trúc, không phải chỉnh thông số.
3. Code hiện tại **đã đúng như vậy**: `SonThuy/Assets/Scripts/CameraRig/CameraRig3Quarter.cs:22` đặt `pitch = 0`,
   `:17` `orthographicSize = 7`; comment đầu file ghi rõ 3/4 đến từ **art**, không từ độ nghiêng camera.

**Hệ quả:**
- **D-006 giữ nguyên nội dung** (30° vẫn là góc chụp ref); D-006 chỉ thêm một câu trỏ sang D-008 để khỏi đọc nhầm.
- **D-007 (PPU 154,5) không đổi** — vẫn suy từ ortho 7 ⇒ 14 m ⇒ 77,14 px/m.
- Muốn camera nghiêng thật về sau: **mở D mới** + chuyển sang mặt phẳng XZ; **không** được lặng lẽ đổi `pitch` trong rig.
- Ghi nhận lệch tài liệu (ngoài biên t19 — cần task khác): `docs/GDD-v0.1.md:94` ("Camera orthographic, nghiêng 1 góc
  cố định") và `:97` ("Vector di chuyển tính trong mặt phẳng XZ") vẫn nói theo camera nghiêng;
  comment `SonThuy/Assets/Scripts/Player/PlayerMotor8Way.cs:10` và `:26` cũng còn chữ "tilted 3/4 camera".

---

## D-009 — Va chạm di chuyển dùng **CharacterController**, không ghi `transform.position` — **CHỐT 2026-11-17**

**Quyết định:**
- Actor (bắt đầu từ player) di chuyển bằng **`CharacterController.Move`** trên mặt phẳng **XY**, z khoá 0 — **bỏ**
  cách ghi thẳng `transform.position` hiện tại của `PlayerMotor8Way`.
- **Thay** `CapsuleCollider` của player bằng **`CharacterController`** — cùng footprint, nên hình học va chạm không đổi,
  chỉ có thêm phản hồi va chạm. Kích thước **thật** của khối va chạm do **D-010** quyết (bán kính 0.35 m, ở **chân**), không phải 0.5 m tạm thời của t26.
- Arena có **tường bao 4 cạnh** tại `x = ±10`, `y = ±7` (sàn 20 × 14 m).
- **Không** dùng gravity (game phẳng có chủ ý, D-008): mỗi frame gọi `Move(velocity * dt)` với thành phần z = 0.

**Lý do:**
1. Đo thật (t24, `C:/Users/thang/AppData/Local/Temp/team-unity-dev-t24-playmode-3.log`) dòng 914:
   `playerStart=(-4.500,-3.500) playerFinal=(-14.294,-3.500) maxPenetration=1.000m passedThrough=True` — player
   **xuyên trọn** khối và **đi ra ngoài sàn**, vì dòng 940 xác nhận `rigidbody=False -> the motor writes transform.position`.
2. `CharacterController` cho **trượt dọc tường** sẵn có, không phải tự viết sweep + slide (chỗ dễ sinh lỗi góc/khe).
3. Nó chạy **cùng frame** với input (không qua `FixedUpdate`), nên PlayMode test **tất định** — không phải chờ đối chiếu
   vận tốc vật lý và không cần nội suy.
4. Giữ **toàn bộ** collider 3D hiện có của greybox (`BoxCollider` trên 6 khối) — không phải dựng lại arena.

**Hệ quả / giới hạn đã chấp nhận:**
- Actor **không bị đẩy** bởi lực vật lý. Knockback phải áp như **impulse vào vận tốc** của controller, không dùng `AddForce`.
- Khi cần quái **xô đẩy nhau**, phải **mở D mới** (Rigidbody dynamic hoặc solver tách rời) — không nhồi vào D-009.
- `PlayerMotor8Way` vẫn giữ API công khai (`Velocity`, `CurrentSpeed`, `InputDirection`, `HasInput`, `Facing`, `FacingChanged`)
  để test và tầng animation không phải sửa theo.
- PlayMode test t24 phải đổi kỳ vọng: `passedThrough=False`, `endedInsideBlock=False`, và thêm ca đi vào tường bao.

**Bổ sung 2026-11-17 — impulse cho knockback (không `AddForce`):**
- `PlayerMotor8Way` lộ thêm `ApplyImpulse(Vector2)`, `ImpulseVelocity` (chỉ đọc) và serialized `impulseDamping = 40 m/s²`
  (`PlayerMotor8Way.cs:31`, `:88`, `:97`).
- Impulse **tách khỏi vận tốc input**: cộng vào chuyển động, bị triệt dần `impulseDamping * dt` (`:150`) nên vẫn đẩy được khi
  `SpeedMultiplier = 0` (hurtstun), và **bị zero khi `Move` bị chặn** ⇒ knockback **không xuyên tường**.

---

## D-010 — Khối va chạm là **đường tròn 0,35 m ở CHÂN**, không phải thân cao 2 m — **CHỐT 2026-11-17**

**Quyết định:**
- Khối va chạm của actor là **footprint ở chân**: `CharacterController` radius **0.35 m**, height **0.70 m**
  (= 2 × radius ⇒ tiết diện **XY là đường tròn** bán kính 0.35), **center (0, 0, 0)**, `minMoveDistance = 0`.
- `transform.position` của actor là **điểm chân** (pivot chân). Mesh placeholder (capsule primitive 2 m) nằm trong
  **child** lệch **+1 m theo y**, để hình người đứng **trên** điểm va chạm chứ không lơ lửng quanh nó.
- Tốc độ/gia tốc/giảm tốc lấy đúng **GDD §2.2**: **4.5 m/s · 40 m/s² · 55 m/s²** (thay placeholder 5 / 60 / 80).

**Lý do:**
1. Thế giới là **mặt phẳng XY**, trục **y là bắc–nam trên màn hình**, **không phải trục cao**. Capsule dọc Y cao 2 m
   cho tiết diện XY **1.0 × 2.0 m** ⇒ actor bị chặn **1 m về phía nam và 1 m về phía bắc** — sai bản chất top-down.
   Đo thật t26: `CharacterController(radius=0.500, height=2.000, center=(0.000,1.000,0.000))` ⇒ khối va chạm nằm ở
   y ∈ [py, py+2] trong khi mesh hiển thị y ∈ [py−1, py+1] — **lệch 1 m**, prop thấp nửa dưới sẽ bị đi xuyên.
2. **GDD §2.2** đã ghi bán kính va chạm **0.35 m** — con số thiết kế, không phải suy ra từ greybox.
3. Sprite sẽ vẽ **pivot ở chân** (D-004 · D-007) ⇒ va chạm phải ở chân để chân không lọt vào tường khi đầu còn xa tường.

**Hệ quả / giới hạn đã chấp nhận:**
- **Thân trên được phép chồng lên footprint của khối** — bình thường với top-down; camera **pitch 0** (D-008) làm khối
  chỉ hiện mặt bằng nên độ cao phải do **nét vẽ** môi trường gánh, không do collider.
- `laneEnd` khi đi vào tường đổi từ **9.420** (= 10 − 0.5 − 0.08) thành **≈9.570** (= 10 − 0.35 − 0.08) — test PlayMode
  phải assert theo biên **≤ 10** chứ không theo con số tuyệt đối của bán kính.- Nếu sau này cần va chạm **theo thân** (ví dụ quái to), **mở D mới** — không nhồi vào D-010.

---

## D-011 — Hitbox của đòn đánh là **cung quét bằng số** (`ArcHitbox.Query`), không phải trigger 2D + layer — **CHỐT 2026-11-17**

**Quyết định:**
- Đòn đánh **không** bật/tắt `Collider2D` trigger theo layer (`PlayerHitbox` → `EnemyHurtbox`). Mỗi đòn gọi đúng **một lần**
  `ArcHitbox.Query(origin, direction, reach, arcDegrees, mask)` — `SonThuy/Assets/Scripts/Combat/ArcHitbox.cs:38`.
- `Query` = `Physics.OverlapSphere` (dạng `NonAlloc`, `:59`) trong **mặt phẳng XY**, rồi **lọc góc** ≤ `arcDegrees / 2`
  quanh `direction`, và **dedupe theo mục tiêu**: `IDamageable` lấy bằng `GetComponentInParent` (`:66`) nên một mục tiêu
  nhiều collider vẫn chỉ trúng **một lần** mỗi đòn — đúng ý GDD §2.4 (“HashSet chống trúng 2 lần một mục tiêu”).
- Điểm ngắm của mục tiêu là `collider.transform.position` = **pivot chân** (D-010), không phải tâm `bounds` của collider
  (dummy cao 2 m có tâm bounds ở trên đầu, dùng nó thì reach bị hụt).

**Lý do:**
1. Toàn bộ arena còn là **greybox 3D**; dựng thêm layer + `Collider2D` trigger cho từng đòn là cấu hình thừa và dễ lệch
   giữa scene với prefab, trong khi va chạm di chuyển đã là `CharacterController` 3D (D-009).
2. Hình học là **toán thuần** (`IsInArc`) ⇒ test được bằng số, không cần scene: biên **59°/61°**, reach **1.79/1.81**.
3. Mỗi đòn **đúng một lần query** ⇒ thứ tự trúng **không phụ thuộc** thứ tự va chạm vật lý hay thời điểm bật/tắt trigger;
   kết quả là **hàm của vị trí/hướng tại lúc bắt đầu pha active**.

**Hệ quả / giới hạn đã chấp nhận:**
- Cần **“hitbox bật/tắt theo frame”** (VFX nhiều đợt, đòn nhiều pha, hitbox sống qua nhiều frame) ⇒ **mở D mới**.
- Muốn chống trúng hai lần **phải giữ dedupe trong `Query`**; bỏ nó là mất bảo đảm “1 đòn 1 lần/mục tiêu”.
- GDD v0.1 §2.4 vẫn mô tả cơ chế trigger 2D của bản thiết kế gốc; đã thêm chú thích trỏ D-011 ở cuối `docs/GDD-v0.1.md:153`.

**Đính chính 2026-11-17 — phải loại trừ chính attacker:**
- `ArcHitbox.Query` / `QueryNonAlloc` nhận thêm `Transform attacker` và **loại mọi collider thuộc attacker** (`ArcHitbox.cs:39`, `:50`).
- Lý do (bug thật, t32): từ khi player có `PlayerHealth` (`Combat/PlayerHealth.cs:20`) thì **chính player là `IDamageable`** và
  `CharacterController` của nó ở **khoảng cách 0** nằm trong **mọi** cung nó quét ⇒ mỗi đòn **tự đánh mình** (hp 88, log
  “swing cancelled by a hit”, `speedMultiplier=0`), làm đỏ **3 test PlayMode**. Đã có test hồi quy `Swing_NeverDamagesItsOwnSource`.
- **Quy tắc**: bất kỳ actor nào trở thành `IDamageable` thì nơi gọi cung **PHẢI** truyền `attacker` — hợp đồng của D-011, không phải tuỳ chọn.

## D-012 — Motor có **kênh vận tốc thứ ba “scripted”** cho chuyển động có ngân sách — **CHỐT 2026-11-17**

**Quyết định:**
- `PlayerMotor8Way` có **ba kênh vận tốc**: **input** (người chơi) · **impulse** (knockback, bleed dần — D-009 bổ sung) ·
  **scripted** (dash/skill, tiêu theo **quãng**).
- API scripted (`PlayerMotor8Way.cs:113`, `:116`, `:124`, `:143`): `DriveScripted(Vector2 velocity, float seconds, float distance)`,
  `ClearScriptedVelocity()`, cùng hai thuộc tính **chỉ đọc** `IsScripted` và `ScriptedVelocity`.
- Ngân sách tiêu theo **QUÃNG** chứ không theo thời gian: `seconds` chỉ là **trần thời gian an toàn**, còn `distance`
  quyết quãng đi được ⇒ dash luôn **đúng 3,5 m** bất kể frame time.
- `PlayerAttack.CancelAttack()` **tự trả** `SpeedMultiplier = 1` và `ActionLocked = false` (`PlayerAttack.cs:189-190`);
  nếu không thì dash huỷ đòn sẽ để actor **kẹt ở ×0.40**.

**Lý do:**
1. `ApplyImpulse` bị **bleed 40 m/s²** (D-009 bổ sung) nên không giữ được **quãng/thời gian** của dash — cùng một
   impulse cho quãng khác nhau khi frame time khác nhau.
2. **D-009 cấm `AddForce`**; không được dịch chuyển bằng `Rigidbody`.
3. Mọi chuyển động vẫn phải qua **`CharacterController.Move`** để **tường chặn được dash** (scripted bị zero khi `Move` bị chặn).

**Hệ quả / giới hạn đã chấp nhận:**
- Hệ thống nào cần **“đẩy đúng X mét trong Y giây”** (dash, skill lao, knockback có quãng cố định) dùng **scripted**,
  **không** cộng dồn vào input.
- Scripted **đè** input trong thời gian hiệu lực (`PlayerMotor8Way.cs:192`, `:235`); hết ngân sách thì tự `ClearScriptedVelocity()`.
- **Để mở:** dash xuyên quái thường, không xuyên boss/elite (**GDD §2.5**) — chưa có quái để kiểm.

## D-013 — Quái thường **CÓ** nhận knockback khi trúng đòn — **CHỐT 2026-11-17**

**Quyết định:**
- Quái thường **có** nhận knockback: `DamageInfo.Knockback` được áp như **impulse** lên motor của quái (D-009), **không** đổi facing.
- Đòn 3 của player (knockback **3,0 m** theo GDD §2.4) bị **KẸP ở 2,0 m** để quái không văng khỏi sàn; khi kẹp thì ghi log `KNOB_CAPPED`.

**Lý do:**
1. GDD **không nói gì** về chuyện này — im lặng thì quái đứng như tượng và đánh mất cảm giác đẩy.
2. **Không đổi facing** nên không phá luật telegraph §3.3 (hướng chốt lúc bắt đầu telegraph).
3. Kẹp **2,0 m** là để giữ quái trong arena mà **không** phải thêm system va chạm mới.

**Hệ quả / có thể đổi:**
- Đây là quyết định **CẢM GIÁC**, đổi được sau playtest; nếu đổi thì sửa **hằng số trong `EnemyHealth`**, không phải sửa DECISIONS này (chỉ thêm ghi chú ngày).

Đã nối 2026-11-17 (t40): `EnemyHealth.ApplyDamage` (`EnemyHealth.cs:145-148`) → `EnemyBrain.ApplyKnockback` (`EnemyBrain.cs:447-474`), cap **2,0 m** qua `MaxKnockbackMetres`, log `KNOB` / `KNOB_CAPPED` — log thật: `[ThuyBinh] KNOB_CAPPED requested=3m travel=2m cap=2m speed=15.492->12.649` · `body=(0,-4.923,0) floorOk=True`.

## D-014 — `DamageInfo.Knockback` là **vận tốc (m/s)**, không phải mét — **CHỐT 2026-11-17**

**Quyết định:**
- `DamageInfo.Knockback` (`Combat/IDamageable.cs:17-18`) mang **vận tốc, đơn vị m/s** — không phải số mét.
- **Người GỬI** chịu trách nhiệm quy đổi từ số mét trong GDD: `v = sqrt(2 · damping · mét)` (damping = tốc độ tiêu impulse của motor, D-009).
- **Người NHẬN** áp thẳng `v` làm impulse, **không** quy đổi lại.

**Lý do:**
1. Motor chỉ hiểu **vận tốc** (`PlayerMotor8Way.ApplyImpulse`); nếu người gửi đưa mét thì người nhận không có cách nào biết damping của chính nó.
2. t40 đo được hậu quả của việc trộn đơn vị: đòn 1 chỉ đẩy **0.002 m** thay vì **0.400 m** (`travel = v²/(2a)` với v = 0,4), và `KNOB_CAPPED` **không bao giờ bật** (logs = 0).

**Nợ kỹ thuật — ✅ ĐÃ TRẢ 2026-11-17 (t46):**
- Hai chỗ quy đổi đã **gộp về một helper**: `Assets/Scripts/Combat/KnockbackSpeed.cs` — `FromMetres(metres, damping)` (:28) · `FromMetres(metres, motor, fallback)` (:39) · `TravelMetres(velocity, damping)` (:46) · `FallbackDamping = 40` (:18) · `MinimumDamping = 0.01` (:21).
- `PlayerAttack.cs:295` gọi `KnockbackSpeed.FromMetres(step.KnockbackMetres, _motor)`; `EnemyBrain.ImpulseSpeedFor` **giữ nguyên chữ ký public** (:299, :311) và chỉ **delegate** sang helper (:303, :313) nên test cũ không phải sửa.
- Toàn bộ `SonThuy/Assets/Scripts` còn **đúng 1** chỗ `Mathf.Sqrt` — `KnockbackSpeed.cs:31` (grep 2026-11-17).

**Hệ quả:**
- Mọi actor mới (**boss, elite**) phải quy đổi trước khi gửi; không được đưa thẳng số mét vào `DamageInfo.Knockback`.
- Test hồi quy đã có: `ThuyBinhPlayModeTests.cs:217` `Knockback_FirstSwing_PushesTheEnemyAboutFortyCentimetres` (0,4 ± 0,12 m) và `:256` `Knockback_ThirdSwing_IsCappedAtTwoMetres_AndStaysOnTheFloor` (kẹp 2,0 ± 0,18 m + đòi `KNOB_CAPPED` logs > 0); log đo được ≈ 0,40 / ≈ 0,60 / ≈ 1,99 m.

## D-015 — `EnemyBrain` là **điểm mở rộng (extension point)**, không phải class đóng — **CHỐT 2026-11-17**

**Quyết định:**
- `EnemyBrain` giữ **9 state dùng chung** cho mọi quái thường; hành vi riêng nằm ở lớp con.
- Các thành phần chuyển **private → `protected` / `protected virtual`** để quái con override:
  `TickApproach` (:322) · `TickTelegraph` (:346) · `EnterTelegraph` (:351) · `EnterAttack` (:360) · `EnterRecover` (:383) · `EnterReposition` (:391) · `OnStateChanged` (:423) · `SetState` (:411) · `SetCooldown` (:428) · `CooldownRemaining` (:434) · `SetLockedDirection` (:440) · `Move` (:567) · `ConfigureArchetype` (:212),
  cùng các **overload nhận tốc độ**: `StepTowardsTarget` (:472, :478) và `StepAwayFromTarget` (:494, :500).

**Lý do:**
1. Nếu đóng, **2 quái đã buộc phải có 2 bản state machine**: Thủy Xạ khác Thủy Binh ở **4 nhịp** — dải giữ khoảng cách **5–7 m**, **lùi khi player < 4 m**, **volley 2 phát**, **đạn bay**.
2. Hành vi **Thủy Binh KHÔNG đổi** — **26 test PlayMode cũ vẫn xanh** sau khi đổi visibility.
3. Khi có Thủy Xà / Thủy Tướng / Giao Long: sửa **1 chỗ** thay vì **3 bản sao**.

**Hệ quả / rủi ro đã chấp nhận:**
- Sửa state machine gốc giờ **ảnh hưởng MỌI quái** ⇒ mọi task đụng `EnemyBrain` phải **chạy lại toàn bộ test quái** (Thủy Binh + Thủy Xạ).
- Nếu một con cần hành vi **khác hẳn** thì **tách class riêng**, không nhồi thêm `virtual`.

**Số đo code (2026-11-17):** `Actors/EnemyBrain.cs` **672 dòng** · `Actors/ThuyXaRangedBrain.cs` **453 dòng** · `Combat/EnemyProjectile.cs` **333 dòng**.

---

## D-016 — **DỪNG** đường AI sinh sprite cho v0.1 — **CHỐT 2026-11-17** (quyết định của **user**)

**Quyết định:**
- **Không** đầu tư thêm vào pipeline sinh sprite bằng AI cho **v0.1**.
- **8 ảnh nháp** `Art/Concepts/ref/8dir/cn/` **giữ lại làm bằng chứng kỹ thuật**, **KHÔNG** dùng làm ref canon.

**Lý do (số đo 2026-11-17):**
- Canon sai: **pauldron 0/8**, **phía giáo 3/8**, hướng mặt đúng **4/8** — dù ControlNet openpose đã **chạy được** (`--backend diffusion=cpu`, 196–233 s/ảnh 512²).
- Checkpoint phù hợp **chưa có** trên máy: `v1-5-pruned-emaonly` là SD1.5 base ⇒ kéo sang cổ trang Trung Hoa, **bỏ cel-shading** (trái D-005).
- Bước **C (vẽ tay)** vẫn **bắt buộc** ⇒ AI chỉ thêm một tầng sai lệch phải sửa.

**Hệ quả:**
- **R-13 KHÔNG đóng** — vẫn thiếu **nét vẽ**; ref hình học + skeleton là **đầu vào cho artist thật**, không phải đầu ra.
- Chi tiết kỹ thuật + đính chính log cũ (3 log là **stable-diffusion.cpp**, `sd-cli.exe` **SIGSEGV `EXIT=139`**) ở `docs/art/DIRECTIONS.md` **§0.5.1**.
- Chỉ mở lại đường AI khi có **checkpoint cel/anime hoặc LoRA Sơn Tinh** + **control thứ 2 (depth/canny)** để khoá hướng lưng.

## D-017 — Quái thường **TỰ đi vòng** vật cản (không cần NavMesh) — **CHỐT 2026-11-17**

**Quyết định:** quái thường không dừng trước vật cản; `EnemyBrain` tự phát hiện bị chặn bằng **số đo** và chọn phía đi vòng — không thêm NavMesh, không thêm package.
- **Đo bị chặn:** mỗi cửa sổ **0,15 s** (`BlockSampleSeconds`, `EnemyBrain.cs:122`) so **quãng thực đi** với `speed × dt`; dưới **40 %** (`BlockedFraction`, :125) trong **hai cửa sổ liền** (`BlockedSamplesForDetour`, :128) ⇒ bắt đầu đi vòng.
- **Chọn phía:** hai đầu dò dài **2 m ±90°** (`SideProbeDistance`, :131); hoà ⇒ phía có đầu dò **gần tâm sàn** hơn; **quy ước hoà cuối cùng: TRÁI**.
- **Bám mặt khối** với khe cố định `FollowClearance = 0,45 m` (:134); **mở lại** đường thẳng khi sweep **bán kính thân 0,43 m** (`BodyProbeRadius`, :149; dùng ở :776) tới player **hết** vật cản.
- **Đổi phía ≤ 1 lần / 0,8 s** (`DetourFlipCooldown`, :137) để thân không rung; log `PATH_AROUND` / `PATH_OPEN` / `PATH_FLIP`.

**Bằng chứng (t44, cùng skeleton/mesh greybox):**
- Trước sửa: `(g) HEAD_ON result=STUCK … walked=1.67m waited=6s`.
- Sau sửa: `REACHED waited=3.131s PATH_AROUND side=left flips=0`.
- `APPROACH_CLEAR` **1,766 s** so mốc số học **1,786 s** = **−1,1 %** (ngưỡng 5 %); `CORRIDOR` khe **1,2 m** → `REACHED`.

**Hệ quả:**
- Áp cho **mọi** brain gọi `StepTowardsTarget` ⇒ **Thủy Xạ cũng đi vòng**; 6/6 ca Thủy Xạ vẫn xanh.
- Đầu dò **lọc actor** (:792) ⇒ quái **KHÔNG** đi vòng quanh quái khác — vẫn đúng dòng "quái không bị kẹp/đẩy bởi nhau".

## D-018 — HUD **dựng lúc chạy**, chụp được bằng RenderTexture — **CHỐT 2026-11-17**

**Quyết định:** HUD tối giản của P2 là uGUI thuần, **dựng bằng code lúc chạy**, chụp ảnh nghiệm thu được qua RenderTexture — không serialize vào scene, không dùng Canvas Overlay.
- **Assembly riêng `SonThuy.UI`** (`SonThuy/Assets/Scripts/UI/SonThuy.UI.asmdef`) — references `SonThuy.Player` + `SonThuy.Combat` + `UnityEngine.UI`.
  HUD **chỉ đọc** API public (`PlayerHealth`, `PlayerDash`, `PlayerSkill`); **0 file** trong `Combat/` và `Player/` bị sửa vì HUD.
- **Canvas dựng trong `Awake`**, không serialize: `PlayerHud.EnsureBuilt()` (`PlayerHud.cs:127`) gọi từ `Awake()` (:103-105); `Arena_03.unity` **không** chứa Canvas / CanvasScaler / GraphicRaycaster nào.
  Lý do: YAML của Canvas phụ thuộc phiên bản Unity (field serialize đổi giữa các bản) nên rất dễ làm hỏng scene greybox dùng chung.
  Hệ quả đã chấp nhận: **HUD không hiện trong Scene view** lúc chưa bấm Play — muốn thấy phải vào PlayMode hoặc gọi `EnsureBuilt()` tường minh (đường chụp ảnh: `Assets/Editor/SceneCapture.cs`).
- **`renderMode = ScreenSpaceCamera`** (`PlayerHud.cs:138`; `planeDistance = 10` :146, `sortingOrder = 100` :147) thay vì `ScreenSpaceOverlay`.
  Lý do: Canvas Overlay **không** được render vào `RenderTexture` của camera ⇒ ảnh nghiệm thu chụp qua RenderTexture sẽ **trắng HUD** dù chơi thật vẫn thấy; trên màn hình thật hai chế độ cho kết quả giống hệt.
- **Không ăn input:** canvas **không** có `GraphicRaycaster` (:155) và mọi `Image` đặt `raycastTarget = false` (:394, :414) ⇒ HUD không chặn click/aim.
  Bằng chứng từ probe của t47: log `HUD_INPUT RAYCAST target=<none> raycastTargets=0 graphicRaycaster=False`.
- **3 widget:** thanh máu đổi màu theo ngưỡng **> 60 % xanh** (`HealthyThreshold = 0.60f`, :30) · **30–60 % vàng** (`WoundedThreshold = 0.30f`, :31) · **< 30 % đỏ**; **2 chấm dash** cạnh **18 px** (`DashDotSize = 18f`, :24); thanh hồi skill `fillAmount = 1 − cooldown / 8 s` (:209-210, đọc `PlayerSkill.CooldownSeconds`).

**Hệ quả:**
- Số test lên **107 EditMode + 42 PlayMode** (t47 thêm **5 ca HUD**, `Assets/Tests/PlayMode/HudPlayModeTests.cs`).
- HUD là **tối giản, không art**: không icon ban phước/nguyền rủa, không tooltip, không animation — phần đó vẫn thuộc **P3** (GDD §6.4).
- Sửa bố cục HUD chỉ chạm `PlayerHud.cs`; **không phải mở lại scene**, không sinh prefab.
- Đổi về Overlay sẽ làm **ảnh nghiệm thu trắng HUD** — nếu ai đó đổi, phải chụp lại before/after.

## D-019 — Pipeline art: AI ra ý tưởng → artist hoàn thiện → agent dựng asset · CHỐT 2026-11-27

**Quyết định:** (user, phiên 2026-11-27) art đi qua **4 bước cố định**:

1. **Model sinh ảnh** tạo *idea art* (nhiều phương án, rẻ, không cần đúng canon).
2. **Artist** hoàn thiện / chỉnh sửa phương án được chọn cho đúng canon và đúng cảm giác Hades.
3. **Agent điều khiển Unity/Blender** dựng asset từ art đã duyệt (sprite frame, rig, mesh, prefab, import).
4. **Thiếu chi tiết → trả lại artist** (quay về bước 2), không để agent tự "sáng tác" thêm.

**Lý do:** AI mạnh ở khâu *khám phá phương án* và *thao tác cơ học trên asset*; artist giữ phần *thẩm mỹ và canon*.
Đây cũng là cách duy nhất giữ được yêu cầu "Hades style vẽ tay" trong khi vẫn dùng được model sinh ảnh.

**Ranh giới với D-016 (vẫn hiệu lực):**
- Bước 1 **không** tạo sprite gameplay cuối. Bước 3 **không** "vẽ" — chỉ dựng/ghép/rig/import từ art đã duyệt.
- Muốn AI sinh thẳng sprite cuối cùng vẫn phải mở lại **D-016** bằng bằng chứng canon ≥ 10/10 (hiện 0/8 pauldron đúng vai).

**Hệ quả:**
- `Art/Concepts/raw/` + sidecar `.json` là **đầu vào hợp lệ** của bước 1 — không phải rác.
- Bước 2 cần người thật ⇒ vẫn phụ thuộc câu hỏi mở "ai vẽ" (`docs/NEXT-SESSION-BRIEF.md` §6 Q1). Chưa trả lời được thì **pilot 136 frame** (1 diễn viên × 8 hướng × 17 frame, D-007) là cổng bắt buộc trước khi cam kết 816 frame.
- Bước 3 dùng MCP Unity (49 tool, bridge `127.0.0.1:6400`) và Blender bridge (port 9876). Mọi asset vào **staging** rồi mới lên production (MASTER §9.1).
- Mỗi asset phải có provenance: model, prompt, seed, ngày, người sửa (MASTER §9.5 `asset_manifest.json`). Ảnh không có provenance không lên production.
- Không dùng bước 3 để sinh hàng loạt rồi bỏ bước 2: đó là đường quay lại D-016 đã bị bác.

---

## Còn mở

- **Q-03: có chấp nhận `MCPForUnity` là dependency ngoài repo không?**
  (`SonThuy/Packages/manifest.json:3` trỏ `file:C:/Users/thang/.dsh/runtimes/unity-mcp/MCPForUnity`.)
  Chặn R-02 (project không clone được ở máy khác). Chưa chặn việc vẽ/viết code.
- ~~PPU / kích thước sprite trong Unity~~ — ✅ **đã chốt 2026-11-17: D-007** (H = **340 px** · PPU **154,5** · **17 frame/hướng**).
- Model giáo của skill là capsule placeholder #2FD3C0 — thay bằng sprite giáo 8 hướng khi Art xong (D-004/D-007).
- Bảng huỷ đòn GDD §2.7 mới làm 2 ô (attack→skill 80 ms, skill→dash 0 ms); các ô còn lại (skill→attack, dash→skill, hurt→dash) chưa implement.
- Cast bị dash huỷ vẫn mất cooldown 8 s (không refund) — chủ ý của bản v0.1; nếu playtest thấy phạt quá thì mở D mới.
- Quái KHÔNG bị kẹp/đẩy bởi nhau (chưa có hệ xô đẩy) — mở D mới khi có 2+ quái cùng phòng.
- Đòn của quái không có knockback lên quái khác; `DamageInfo.Knockback` hiện chỉ player dùng để đẩy quái và quái dùng để đẩy player.
- ~~Nợ kỹ thuật (D-014)~~ — ✅ **đã trả 2026-11-17 (t46):** một helper `Combat/KnockbackSpeed.cs` (`FromMetres` / `TravelMetres`), `PlayerAttack` + `EnemyBrain.ImpulseSpeedFor` đều delegate; Scripts còn đúng 1 `Mathf.Sqrt`.
- ~~Quái KHÔNG đi vòng được vật cản~~ — ✅ **đã đóng 2026-11-17 (t44, ghi thành D-017):** `HEAD_ON` từ `STUCK` thành `REACHED` (`PATH_AROUND side=left flips=0`); quy tắc + số đo ở **D-017**.
- **Thân đạn của `EnemyProjectile` là capsule placeholder cyan 0,5 × 0,16 m** (chưa có prefab art); thay art chỉ chạm **một method** `BuildBody` (`Combat/EnemyProjectile.cs:282`).
