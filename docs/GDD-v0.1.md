# SƠN THỦY — GDD tối thiểu v0.1

**Phiên bản:** 0.1 · **Ngày:** 2026-11-17 · **Trạng thái:** dùng để lập trình prototype
**Phạm vi:** Vertical Slice v0.1 theo roadmap §4.2 — 1 nhân vật (Sơn Tinh) · 1 vũ khí (Giáo Đồng) · movement + combo + dash + 1 skill · 3 quái thường + 1 elite + 1 boss · 1 biome · 5 phòng · 10 Ban Phước · 4 Nguyền Rủa · 5 nâng cấp Hồn Tinh · 1 Hub · Victory/Death/loop.

**Nguồn nội dung:** `Son_Thuy_Final/Son_Thuy_Tong_Hop.md` là **nguồn sự thật duy nhất** về nội dung.
Mọi con số, hành vi, tên quái, tên Ban Phước **không** có trong file đó đều được khai ở §8.
**Nguồn cấu trúc:** `docs/PROJECT-BRIEF.md` §3 (cây module), `docs/DECISIONS.md` D-001…D-005, `docs/art/CANON.md` §1–§6.

**Quy ước module:** mỗi cơ chế dưới đây ghi `Module đích:` theo đúng tên nhánh trong cây
`PROJECT-BRIEF.md` §3 — `Game Core/{Game Flow, Input, Camera, Audio, Save, Scene Flow}`,
`Player/{Movement, State Machine, Animation Adapter, Equipment}`,
`Combat/{Attack-Hitbox-Hurtbox, Damage-Knockback, Status Effects, Combat Events}`,
`Actors/{Enemy AI, Elite AI, Boss State Machines}`,
`Run Systems/{Room-Encounter Manager, Run Manager, Reward Selection, Seed-Run History}`,
`Ability Systems/{Weapons, Blessings, Curses, Synergies}`,
`Meta Progression/{Hub, Hồn Tinh, Permanent Upgrades}`,
`Presentation/{Sprite-Animation, VFX-Shader, UI, Audio}`.

---

## 1. Core loop + cấu trúc run

### 1.1 Core loop (nguyên văn nguồn)

> Vào ngục → đánh phòng → Ban Phước + Nguyền Rủa → boss → chết → về bản doanh nâng Hồn Tinh vĩnh viễn
> — `Son_Thuy_Tong_Hop.md` §1

Diễn giải vòng lặp ở cấp màn hình:

```text
Hub (bản doanh)                     ← Meta Progression/Hub
  └─ chọn nâng cấp Hồn Tinh          ← Meta Progression/Hồn Tinh
  └─ bấm "Vào Ngục"
        ↓
Run bắt đầu (seed mới)              ← Run Systems/Run Manager
        ↓
Phòng 1 → dọn sạch → chọn Ban Phước ← Room-Encounter Manager + Reward Selection
Phòng 2 → dọn sạch → chọn Ban Phước
Phòng 3 → dọn sạch → chọn Ban Phước
Phòng 4 (elite) → dọn sạch → chọn Ban Phước
Phòng 5 (boss Giao Long)
        ↓
   ┌────┴─────┐
Thắng        Chết
   ↓            ↓
Victory      Death (Hồn Tinh đã nhặt được vẫn giữ)
   └────┬─────┘
        ↓
Quay về Hub → nâng Hồn Tinh → run mới
```

**Module đích:** `Run Systems/Run Manager` (vòng đời run) · `Game Core/Game Flow` (state toàn cục) · `Game Core/Scene Flow` (nạp scene Hub ↔ Dungeon) · `Meta Progression/Hồn Tinh` (tiền tệ vĩnh viễn).

### 1.2 Trạng thái run (state machine cấp cao)

| State | Vào từ | Ra tới | Điều kiện |
|---|---|---|---|
| `Boot` | — | `Hub` | load save xong |
| `Hub` | `Boot`, `Death`, `Victory` | `RunStart` | người chơi bấm "Vào Ngục" |
| `RunStart` | `Hub` | `RoomActive` | sinh seed, reset HP, áp nâng cấp Hồn Tinh |
| `RoomActive` | `RunStart`, `RewardSelect` | `RoomClear` | toàn bộ quái trong phòng chết |
| `RoomClear` | `RoomActive` | `RewardSelect` hoặc `BossIntro` | phòng < 5 → reward; phòng 5 → boss |
| `RewardSelect` | `RoomClear` | `RoomActive` (phòng kế) | người chơi chọn xong 1 Ban Phước |
| `BossIntro` | `RoomClear` (phòng 5) | `RoomActive` (boss) | hết cutscene intro (D-002: 3D hero shot) |
| `Death` | `RoomActive` | `Hub` | HP người chơi ≤ 0 |
| `Victory` | `RoomActive` (boss chết) | `Hub` | Giao Long HP ≤ 0 |
| `Paused` | `RoomActive` | (quay lại state cũ) | phím pause |

**Module đích:** `Game Core/Game Flow` (`GameStateMachine`) · `Run Systems/Run Manager` (`RunController`).

### 1.3 Dữ liệu một run

| Trường | Kiểu | Ghi chú |
|---|---|---|
| `runSeed` | `int` | dùng cho chọn reward + spawn; ghi vào run history |
| `currentRoomIndex` | `int` 1…5 | |
| `playerHp` / `playerMaxHp` | `float` | max = 100 + nâng cấp Hồn Tinh |
| `blessings` | `List<BlessingId>` | tối đa 4 (1 mỗi phòng thường/elite) |
| `curses` | `List<CurseId>` | gắn kèm Ban Phước Nặng |
| `soulShards` | `int` | Hồn Tinh nhặt trong run — **giữ lại khi chết** |
| `roomsCleared` | `int` | ghi run history |

**Module đích:** `Run Systems/Run Manager` · `Run Systems/Seed-Run History` · `Game Core/Save` (chỉ lưu `soulShards` + nâng cấp, **không** lưu state run đang chơi — quy tắc roadmap §5.5).

---

## 2. Player kit

Nhân vật chơi được: **Sơn Tinh**, vũ khí **Giáo Đồng** (giáo 1 mũi, cán gỗ dài thẳng, lưỡi hình lá đồng khắc zigzag + vòng tròn đồng tâm, linh khí rồng teal — `Tong_Hop.md` §2).

### 2.1 Hướng nhìn và số hướng — D-001 + D-004 + D-008

- Gameplay là **3/4 top-down** như Hades (**D-001**). Camera orthographic **không nghiêng** (pitch 0), nhìn vuông góc mặt phẳng **XY**, không xoay; cảm giác 3/4 top-down đến từ **nét vẽ** của sprite, không từ độ nghiêng camera (**D-008**).
- Sprite nhân vật vẽ **8 hướng** (N, NE, E, SE, S, SW, W, NW) — **D-004**. **Không** dùng lật ngang để tiết kiệm hướng; lật ngang chỉ còn cho VFX và chi tiết đối xứng.
- Facing là **hướng cuối cùng của vector input**, không phải hướng camera. Khi input = 0, giữ facing cũ.
- Vector di chuyển tính trong mặt phẳng **XY**, độ sâu z khoá 0 (**D-008**); sprite chọn theo 8 sector 45° của facing.
- Sprite gameplay là **2D vẽ tay**; mesh 3D chỉ dùng cho hero shot / boss intro (**D-002**) → không nằm trên đường găng của gameplay.
- Kỹ thuật shade: **flat cel, 1 lớp shadow, viền đậm** (**D-005**). Không gradient, không airbrush.
- Canon nhân vật: **pauldron vai TRÁI**, giáo cầm tay **PHẢI** (**D-003**, CANON §3). Mọi frame 8 hướng phải giữ đúng vai này.

**Module đích:** `Player/Movement` · `Player/Animation Adapter` · `Presentation/Sprite-Animation`.

### 2.2 Di chuyển 8 hướng

| Thuộc tính | Giá trị |
|---|---|
| Tốc độ cơ bản | 4.5 m/s |
| Số hướng | 8 (chuẩn hoá theo 45° sector) |
| Gia tốc | 40 m/s² (đạt tốc độ tối đa trong ~0.11 s) |
| Giảm tốc khi nhả input | 55 m/s² (dừng trong ~0.08 s) |
| Hệ số tốc độ khi đang đánh | ×0.40 |
| Hệ số tốc độ khi đang cast skill | ×0.20 |
| Tốc độ khi bị hurt | 0 (hurtstun 0.25 s) |
| Va chạm | capsule bán kính 0.35 m; trượt dọc tường, không kẹt góc (D-010: va chạm là footprint ở CHÂN, không phải thân 2 m; CharacterController radius 0.35, height 0.70) |

Input chéo (NE, SE, SW, NW) **không** bị giảm tốc độ (chuẩn hoá vector). Không có "trượt băng": đổi hướng 180° tốn 0.11 s theo gia tốc trên, không teleport facing.

**Module đích:** `Player/Movement` (`PlayerMotor`, thay `Assets/Scripts/Greybox/PlayerMover.cs` hiện chỉ đi trục X — D-001 nêu rõ phải làm lại 8 hướng) · `Game Core/Input`.

### 2.3 Input map (Input System 1.19.0)

| Hành động | Keyboard + Mouse | Gamepad | Ghi chú |
|---|---|---|---|
| Di chuyển | WASD / phím mũi tên | Left Stick | Vector2, đọc raw |
| Đánh thường | Chuột trái / `J` | `X` (West) | có input buffer 0.15 s |
| Dash | `Space` / `Shift` | `B` (South) | |
| Skill (Linh Khí Rồng) | Chuột phải / `K` | `Y` (North) | |
| Tương tác (cửa / rương / bệ) | `E` | `A` (East) | chỉ khi đứng trong vùng trigger |
| Chọn reward | `1` / `2` / `3`; chuột trái chỉ nhận khi state = `RewardSelect` | D-pad | |
| Pause | `Esc` | `Start` | overlay toàn cục, hoạt động cả khi đang cutscene |
| Bỏ qua cutscene | `Space` | `B` | chỉ trong cutscene — gameplay input bị khoá nên không xung đột với Dash |

- Dùng **một** `InputActionAsset` (`SonThuyInput.inputactions`) sinh class C# — không đọc `Input.GetKey` trực tiếp.
- Có **rebinding runtime** cho keyboard + gamepad (lưu vào save), nhưng v0.1 chỉ cần map mặc định chạy được.
- Input buffer 0.15 s cho đánh/dash: bấm trong cửa sổ này sẽ được nhớ và thực thi khi state cho phép.

**Module đích:** `Game Core/Input` (`InputReader` phát event, không cho phép class gameplay đọc thiết bị trực tiếp).

### 2.4 Combo đánh thường (Giáo Đồng)

Chuỗi **3 đòn**, mỗi đòn là một hitbox quét cung trước mặt.

| Đòn | Sát thương | Windup | Active (hitbox bật) | Recovery | Reach | Cung quét | Knockback |
|---|---:|---:|---:|---:|---:|---:|---:|
| 1 — Đâm thẳng | 12 | 80 ms | 60 ms | 160 ms | 1.8 m | 120° | 0.4 m |
| 2 — Gạt ngang | 12 | 80 ms | 60 ms | 160 ms | 2.0 m | 140° | 0.6 m |
| 3 — Đâm lao | 20 | 140 ms | 100 ms | 300 ms | 2.4 m | 90° | 3.0 m |

- Tổng một chuỗi: **44 sát thương** trong **1.14 s** (80+60+160 + 80+60+160 + 140+100+300 = 1140 ms) nếu đánh liên tục ⇒ **DPS ≈ 38.6** (44 / 1.14).
- *Đã sửa 2026-11-17 (rà soát chéo t3):* bản trước ghi tổng thời lượng là một giây trong khi frame data cộng lại là 1140 ms. **Frame data không đổi** (windup/active/recovery giữ nguyên); chỉ sửa câu chữ và các số DPS suy ra ở §7.4.
- **Chain window:** 0.25 s tính từ lúc recovery bắt đầu. Bấm trong cửa sổ → đòn kế; bấm ngoài → combo reset về đòn 1 sau 0.45 s không đánh.
- Hitbox bật/tắt bằng `Collider2D` **trigger**, layer `PlayerHitbox`, chỉ va `EnemyHurtbox`. Mỗi hitbox có `HashSet` chống trúng 2 lần một mục tiêu trong cùng một đòn. (D-011: bản v0.1 dùng `ArcHitbox.Query` thay trigger+layer; dedupe theo mục tiêu nằm trong `Query`).
- Không có "hitstop" dài: 40 ms hitstop cho đòn 1–2, 90 ms cho đòn 3.

**Module đích:** `Player/State Machine` (`PlayerAttackState`) · `Combat/Attack-Hitbox-Hurtbox` · `Combat/Damage-Knockback` · `Combat/Combat Events` (phát `OnHit` cho VFX/âm thanh) · `Presentation/VFX-Shader`.

### 2.5 Dash + i-frame

| Thuộc tính | Giá trị |
|---|---|
| Quãng đường | 3.5 m |
| Thời gian | 0.18 s (tốc độ ≈ 19.4 m/s) |
| Số lần dùng | 2 charge |
| Hồi 1 charge | 1.20 s |
| **i-frame** | từ **20 ms đến 140 ms** kể từ lúc bấm → **120 ms bất tử** |
| Huỷ được gì | recovery của đòn đánh, windup đòn đánh, cast skill (từ 0 ms) |
| Không huỷ được | hurtstun (0.25 s), hiệu ứng Nguyền Rủa đang trói |
| Va chạm | xuyên qua quái thường, **không** xuyên boss/elite |

- Dash theo hướng input; input = 0 → dash theo facing.
- Dash không gây sát thương ở mặc định. Ban Phước `Gióng — Ngựa Sắt` biến dash thành đòn gây 10 sát thương.

**Module đích:** `Player/State Machine` (`PlayerDashState`) · `Combat/Damage-Knockback` (i-frame/hurtbox) · `Player/Movement`.

### 2.6 Skill: Linh Khí Rồng

Ném Giáo Đồng phóng ra, mang linh khí rồng teal (đúng `Tong_Hop.md` §2).

| Thuộc tính | Giá trị |
|---|---|
| Sát thương | 35 |
| Cooldown | 8.0 s |
| Tầm bay | 6.0 m |
| Tốc độ projectile | 14 m/s |
| Xuyên mục tiêu | 3 (giảm 25% sát thương mỗi mục tiêu sau) |
| Stagger gây ra | 0.5 s |
| Cast time | 250 ms (khoá di chuyển xuống ×0.20) |
| i-frame khi cast | **không có** |

- Giáo bay đi rồi quay về tay (1.2 s) — trong lúc chưa về, đòn đánh thường **vẫn** dùng được (dùng bản giáo "linh khí" cùng chỉ số).
- Trúng nhiều mục tiêu không cộng dồn stagger.

**Module đích:** `Player/State Machine` (`PlayerSkillState`) · `Player/Equipment` (gắn `WeaponDefinition` dạng ScriptableObject, roadmap §5.5) · `Ability Systems/Weapons` · `Combat/Attack-Hitbox-Hurtbox`.

### 2.7 Cửa sổ huỷ đòn (cancel window) — bảng gộp

| Từ state | Sang state | Mở từ | Đóng ở |
|---|---|---|---|
| Attack 1/2 | Attack kế | 0 ms (sau windup) | hết recovery + 0.25 s buffer |
| Attack 1/2/3 | Dash | 80 ms (bắt đầu active) | hết recovery |
| Attack 1/2/3 | Skill | 80 ms | hết recovery |
| Dash | Attack | 140 ms (hết i-frame) | hết dash |
| Dash | Skill | 140 ms | hết dash |
| Skill cast | Dash | 0 ms | hết cast (250 ms) |
| Hurt | Dash | **không mở** | — |

**Module đích:** `Player/State Machine` (mỗi state tự khai báo `CanCancelInto`).

### 2.8 Nhận sát thương và chết

| Thuộc tính | Giá trị |
|---|---|
| HP tối đa (base) | 100 |
| i-frame sau khi trúng đòn | 600 ms |
| Hurtstun | 250 ms |
| Knockback nhận vào | 2.0 m (đòn nhẹ) / 4.0 m (đòn nặng) |
| Chết | HP ≤ 0 → state `Death` → khoá input **1.5 s**; trong đó **1.0 s** là pha chuyển/fade + hiện màn hình Death |

- Không có "stagger" cho người chơi ở v0.1 (không bị ngắt combo bởi đòn nhẹ) — trừ Nguyền Rủa.
- Khi HP ≤ 0: dừng AI, phát `OnPlayerDeath`, `Run Manager` chốt run.

**Module đích:** `Combat/Damage-Knockback` · `Combat/Status Effects` (i-frame, hurtstun) · `Player/State Machine` · `Run Systems/Run Manager` · `Presentation/UI` (màn hình Death).

---

## 3. Kẻ địch

Toàn bộ là phe **Thủy Tinh** — ngôn ngữ hình khối lạnh: san hô, vỏ, vây, xúc tu; mềm, cong, ướt; viền mảnh hơn + 1 điểm cyan phát sáng (CANON §6). Mọi con phải đọc được phe chỉ bằng silhouette đen ở 64 px (CANON §6).

**Tổng: 3 quái thường + 1 elite + 1 boss.**

### 3.1 Bảng tổng hợp

| # | Tên | Loại | Vai trò | HP | Sát thương | Tốc độ | Telegraph | Cách né |
|---|---|---|---:|---:|---:|---:|---:|---|
| 1 | **Thủy Binh** | Thường | Lính cận chiến, dồn người chơi | 40 | 8 | 2.2 m/s | 0.50 s | Lùi 2 m hoặc dash xuyên qua |
| 2 | **Thủy Xạ** | Thường | Bắn xa, phá thế đứng | 26 | 6 | 1.8 m/s | 0.70 s | Đi ngang khỏi đường ngắm; đạn 7 m/s né được bằng đi bộ |
| 3 | **Thủy Xà** | Thường | Lao thẳng, phạt đứng yên | 30 | 10 | 3.4 m/s | 0.60 s | Dash vuông góc (i-frame 120 ms) hoặc vòng ra sau |
| 4 | **Thủy Tướng** | **Elite** | Neo phòng, chia cắt không gian | 180 | 10–14 | 2.5 m/s | 0.40–0.50 s | Bám góc chết sau khiên; punish sau đòn nặng |
| 5 | **Giao Long** | **Boss** | Bài kiểm tra cuối run | 900 | 12–36 | 3.0 m/s | 0.55–0.90 s | Đọc telegraph, dash xuyên đòn quét, dùng khoảng trống của sóng |

**Trạng thái asset (đối chiếu trước khi implement):**

| Diễn viên | Id asset | Concept có sẵn? |
|---|---|---|
| Thủy Binh | `enemy_thuy_binh` | ✅ `SonThuy/Assets/Sprites/Enemy_ThuyBinh.png` (front-view, chưa phải sprite 8 hướng) |
| Thủy Xà (rắn, lao thẳng) | `enemy_thuy_xa` | ✅ `Enemy_ThuyXa.png` + `Art/Concepts/raw/20261116-210002-thuy-xa-flare.png` (CONCEPT-TEST-03) |
| Thủy Xạ (bắn xa) | `enemy_thuy_xa_ranged` | ❌ **không có** — vẽ mới |
| Thủy Tướng (elite) | `enemy_thuy_tuong` | ❌ **không có** — vẽ mới |
| Giao Long (boss) | `boss_giao_long` | ✅ `Boss_GiaoLong.png` (front-view) + chưa có mesh 3D cho hero shot (D-002) |

**Module đích:** `Actors/Enemy AI` (1–3) · `Actors/Elite AI` (4) · `Actors/Boss State Machines` (5) · `Presentation/Sprite-Animation` (8 hướng mỗi con — D-004).

### 3.2 Trạng thái AI dùng chung

```text
Spawn → Idle → Alert (phát hiện player trong bán kính aggro)
      → Approach (giữ khoảng cách ưa thích)
      → Telegraph (khoá hướng, phát màu/viền cảnh báo)
      → Attack (hitbox bật)
      → Recover (không thể đổi hướng)
      → Reposition (lùi/áp lại)
      ↺
Nhánh phụ: Stagger (nhận đủ poise damage) · Hurt (phản ứng trúng đòn) · Death
```

| Tham số chung | Giá trị |
|---|---|
| Bán kính aggro | 8 m |
| Thời gian Recover | 0.30–0.60 s (tuỳ con) |
| Cooldown giữa 2 đòn | 1.2–2.4 s |
| Poise (số lần trúng để stagger) | Thủy Binh 1 · Thủy Xạ 1 · Thủy Xà 1 · Thủy Tướng 2 · Giao Long: không stagger ở phase 1 |
| Chống trúng lặp | mỗi đòn của player chỉ trúng 1 lần / 1 quái |

**Module đích:** `Actors/Enemy AI` (base class `EnemyBrain` dùng chung) · `Combat/Status Effects` (stagger) · `Combat/Combat Events`.

### 3.3 Thủy Binh — quái thường cận chiến

- **Vai trò:** lực lượng đông, ép người chơi phải di chuyển; dạy đọc telegraph lần đầu.
- **Hình:** lính vảy cá xanh thẫm, đinh ba lính nhỏ 3 mũi ngắn, cán gỗ đồng thau (đúng `Tong_Hop.md` §2 "Đinh ba lính").
- **Đòn:** *Đâm đinh ba* — telegraph **0.50 s** (giơ đinh ba ngang vai, viền cyan nhấp nháy), active 0.12 s, reach 1.6 m, cung 60°, damage 8, knockback 2 m.
- **Telegraph đọc thế nào:** đinh ba hạ thấp + viền cyan → 0.5 s sau hitbox bật. Không bao giờ đổi hướng sau khi telegraph bắt đầu.
- **Cách né:** lùi > 1.6 m, hoặc dash xuyên qua lưng (i-frame 120 ms > active 120 ms — sát nút, phải dash đúng nhịp).
- **AI:** `Approach` giữ khoảng 1.4 m → `Telegraph` → `Attack` → `Recover` 0.35 s → `Reposition`. Nếu > 3 con cùng phòng, tối đa 2 con được `Attack` đồng thời (token system) để tránh bị đánh hội đồng không né được.
- **Số lượng trong v0.1:** tối đa 2 con / phòng.

**Module đích:** `Actors/Enemy AI` (`ThuyBinhBrain`).

### 3.4 Thủy Xạ — quái thường tầm xa

- **Vai trò:** phá thế đứng yên, buộc người chơi phải di chuyển liên tục; tạo áp lực chéo với Thủy Binh.
- **Asset:** ⚠️ **chưa có** — không có concept nào cho Thủy Xạ, phải vẽ mới 8 hướng (D-004). **Đừng** dùng `SonThuy/Assets/Sprites/Enemy_ThuyXa.png`: file đó là **Thủy Xà (rắn)**, xem §3.5.
- **Hình:** thân mảnh, cung san hô / ống phun nước, 1 điểm cyan ở đầu ống.
- **Đòn:** *Phun tia* — telegraph **0.70 s** (hiện **đường ngắm** mảnh màu cyan dài 8 m, dày 0.15 m), rồi bắn 1 projectile tốc độ 7 m/s, damage 6, xuyên 0 mục tiêu.
- **Telegraph đọc thế nào:** đường ngắm xuất hiện = sẽ bắn dọc đúng đường đó; đường ngắm **khoá** 0.2 s trước khi bắn (không bám theo người chơi nữa) → có 0.2 s để bước ra.
- **Cách né:** đi bộ ngang 0.5 m là đủ (đạn 7 m/s chậm hơn tốc độ chạy 4.5 m/s theo phương vuông góc); hoặc dash.
- **AI:** luôn giữ khoảng cách 5–7 m (`Retreat` nếu player < 4 m, tốc độ lùi 2.4 m/s); `Telegraph` → `Attack` → `Recover` 0.5 s. Bắn 2 phát liên tiếp rồi nghỉ 2.4 s.
- **Số lượng trong v0.1:** tối đa 2 con / phòng.

**Module đích:** `Actors/Enemy AI` (`ThuyXaRangedBrain`) · `Combat/Attack-Hitbox-Hurtbox` (projectile).

### 3.5 Thủy Xà — quái thường lao thẳng

- **Vai trò:** phạt thói quen đứng yên đánh; dạy dùng i-frame của dash đúng lúc.
- **Asset:** ✅ có concept — `SonThuy/Assets/Sprites/Enemy_ThuyXa.png` và `Art/Concepts/raw/20261116-210002-thuy-xa-flare.png` (CONCEPT-TEST-03: mào đầu hình quạt, 2 tay có vuốt, thân cuộn). Vẫn là concept front-view, **chưa** phải sprite production 8 hướng.
- **Hình:** rắn nước uốn, vây lưng, đầu dẹt; chuyển động uốn sóng.
- **Đòn:** *Lao xé* — telegraph **0.60 s** (rút người lại thành lò xo, viền đỏ), rồi lao thẳng 5 m với tốc độ 9 m/s, damage 10, knockback 3 m, dừng khi trúng tường (choáng 0.8 s — **cửa sổ punish**).
- **Telegraph đọc thế nào:** thân co lại + viền đỏ = sẽ lao theo hướng facing hiện tại. Hướng **khoá** ngay khi telegraph bắt đầu → chỉ cần bước ngang.
- **Cách né:** dash vuông góc với hướng lao (i-frame 120 ms phủ trọn cửa sổ lao qua người); hoặc đi bộ 1.5 m ngang trong 0.6 s.
- **AI:** `Approach` nhanh (3.4 m/s) → khi cách 5 m thì `Telegraph` → `Charge` → trúng tường thì `Stagger` 0.8 s → `Recover` → lặp. Không có đòn tầm gần.
- **Số lượng trong v0.1:** tối đa 2 con / phòng.

**Module đích:** `Actors/Enemy AI` (`ThuyXaSerpentBrain`) · `Player/Movement` (va tường).

> **Quy ước đặt tên & asset:** "Thủy Xạ" (bắn xa) và "Thủy Xà" (rắn) trùng nhau khi bỏ dấu → class là `ThuyXaRangedBrain` và `ThuyXaSerpentBrain`. **Id asset bám theo cái CÓ THẬT, không bám theo tên class:** `enemy_thuy_xa` = **Thủy Xà (rắn, lao thẳng)** — đây là con đã có concept; quái **bắn xa** dùng id riêng `enemy_thuy_xa_ranged` và **chưa có asset nào**. Không dùng `ThuyXaBrain` trần.

### 3.6 Thủy Tướng — elite

- **Vai trò:** neo phòng 4; chia cắt không gian bằng đòn rộng, buộc người chơi phải chọn góc đánh.
- **Hình:** to hơn Thủy Binh ~1.6×, giáp lamellar xanh đen viền đồng (đúng mô tả Thủy Tinh ở `Tong_Hop.md` §3), cầm **khiên san hô** + đinh ba dài.
- **Đòn 1 — *Đâm giáo*:** telegraph **0.50 s** (giơ đinh ba ngang, đường ngắm dày 0.3 m dài 3.5 m), damage 14, knockback 3 m.
- **Đòn 2 — *Húc khiên*:** telegraph **0.40 s** (hạ vai, viền đỏ), lao 2.5 m, damage 10, knockback 4 m, **phá i-frame của dash nếu trúng** (đòn "nặng" — bỏ qua i-frame được bật trước đó 20 ms; vẫn né được bằng cách **không đứng trong đường**).
- **Poise:** 2 — phải gây 2 lần stagger trong 3 s mới ngắt được đòn; nếu không, nó vẫn tung đòn tới hết animation.
- **Enrage:** khi HP < 50%, cooldown giữa 2 đòn giảm 25%, đòn 2 xuất hiện 2 lần liên tiếp.
- **Cách né:** đứng sau lưng khiên (góc 180° phía sau lưng nhận +25% sát thương); sau *Húc khiên* có 0.7 s `Recover` — cửa sổ punish chính.
- **AI:** `Approach` (2.5 m/s, đi chậm, không đổi hướng khi telegraph) → chọn đòn theo khoảng cách (< 2.5 m → *Húc khiên*, 2.5–4 m → *Đâm giáo*) → `Recover` → `Reposition`.

**Module đích:** `Actors/Elite AI` (`ThuyTuongBrain`) · `Combat/Damage-Knockback` (đòn "nặng" xuyên i-frame) · `Combat/Status Effects` (poise).

### 3.7 Giao Long — boss

- **Vai trò:** bài kiểm tra cuối run; dạy đọc nhiều telegraph cùng lúc và quản lý không gian.
- **Hình:** rồng nước khổng lồ, vảy xanh đen, vây lưng san hô, 1 điểm cyan phát sáng ở mắt. Intro dùng **hero shot 3D** (D-002).
- **HP:** 900, chia **2 phase** (Phase 2 khi HP ≤ 50%).

**Đòn Phase 1:**

| Đòn | Telegraph | Damage | Vùng | Cách né |
|---|---|---:|---|---|
| *Đớp* | 0.70 s (há mõm, viền đỏ) | 18 | nón 3.0 m, 70° | lùi hoặc dash sang bên |
| *Quật đuôi* | 0.60 s (đuôi nâng, viền trắng) | 14 | vòng 360°, bán kính 3.5 m | dash **xuyên qua** thân (i-frame 120 ms) hoặc chạy ra ngoài |
| *Thủy Triều* | 0.90 s (mặt sàn sáng lên) | 16 | vòng sóng lan từ tâm, tốc độ 6 m/s | đứng trong **khoảng trống** của vòng (2 khe 60° đối xứng) hoặc dash qua sóng |

**Đòn Phase 2 (thêm):**

| Đòn | Telegraph | Damage | Vùng | Cách né |
|---|---|---:|---|---|
| *Phun Nước* | 0.65 s | 12 × 3 tia — mỗi tia trúng người chơi tối đa 1 lần trong một lần phun; 3 tia là 3 hitbox độc lập — đứng trong cả 3 tia ăn tối đa 36 | 3 projectile hình quạt, tốc độ 9 m/s | đi ngang; 3 tia có khe 0.8 m |
| *Long Trảo* | 0.55 s (bóng tay trên sàn) | 22 | 2 vòng tròn bán kính 2 m, đặt theo vị trí người chơi lúc telegraph bắt đầu | di chuyển khỏi vòng **trước khi** telegraph kết thúc |

- **Chuyển phase:** HP = 50% → bất tử 1.5 s, gầm, đổi màu viền sang cyan đậm, xoá toàn bộ projectile. Không có cutscene giữa phase (giữ nhịp).
- **Poise:** không stagger ở phase 1; phase 2 stagger 1 lần duy nhất mỗi 12 s (cho 1.2 s punish).
- **Luân phiên đòn:** dùng **deck** (rút không hoàn lại) — đảm bảo 2 đòn giống nhau không ra liên tiếp; mỗi đòn ít nhất 1 lần trong 30 s.
- **Khoảng nghỉ:** 1.2 s giữa 2 đòn, 2.0 s sau *Thủy Triều*.

**Module đích:** `Actors/Boss State Machines` (`GiaoLongBrain` + `GiaoLongPhaseController`) · `Presentation/VFX-Shader` (telegraph) · `Presentation/Audio` (audio cue khớp telegraph — quan trọng hơn hình).

### 3.8 Telegraph — quy chuẩn chung

| Yếu tố | Quy định |
|---|---|
| Màu | Trắng = đòn thường · Đỏ = đòn nặng/xuyên i-frame · Cyan = đòn phe Thủy (đúng CANON §6) |
| Hình | Luôn là hình học **chính xác** của vùng sát thương (không "gần đúng") |
| Thời lượng tối thiểu | 0.40 s (dưới ngưỡng này không kịp phản ứng) |
| Âm thanh | mỗi telegraph có 1 cue riêng, phát ở 0 ms của telegraph |
| Huỷ | Telegraph **không** bị huỷ bởi trúng đòn (trừ khi đủ poise → vào `Stagger`) |

**Module đích:** `Presentation/VFX-Shader` (vẽ telegraph) · `Presentation/Audio` · `Combat/Combat Events` (phát sự kiện `OnTelegraphStart`).

---

## 4. Ban Phước · Nguyền Rủa · Hồn Tinh

### 4.1 Quy tắc chọn thưởng

- Dọn sạch phòng 1–4 → mở **Reward Selection**: hiện **3 Ban Phước** ngẫu nhiên (không trùng đã có), chọn 1.
- Một trong 3 lựa chọn (ngẫu nhiên 35%, tăng lên 50% từ phòng 3) là **Ban Phước Nặng**: hiệu ứng mạnh hơn nhưng **gắn kèm 1 Nguyền Rủa** ngẫu nhiên. Người chơi thấy rõ cả 2 trước khi chọn.
- Tối đa **4 Ban Phước** / run (1 mỗi phòng thường/elite). Không có Ban Phước ở phòng boss.
- Chọn xong không thể đổi. Bỏ qua (skip) được → nhận 2 Hồn Tinh thay thế.
- Ban Phước thuộc `Ability Systems/Blessings`, dữ liệu là `ScriptableObject` (`BlessingDefinition`) có `id` ổn định, không phụ thuộc tên hiển thị (roadmap §5.5).

**Module đích:** `Run Systems/Reward Selection` · `Ability Systems/Blessings` · `Ability Systems/Curses` · `Ability Systems/Synergies` · `Presentation/UI`.

### 4.2 Ban Phước — 10 mục

Tên lấy từ truyện cổ tích Việt Nam theo định hướng `Tong_Hop.md` §4 ("Hệ thống Ban Phước từ truyện cổ tích Việt Nam, họa tiết trống đồng thật").

| # | Ban Phước | Nguồn truyện | Hiệu ứng (1 dòng) |
|---|---|---|---|
| 1 | Gióng — Ngựa Sắt | Thánh Gióng | Dash gây 10 sát thương và +1 charge dash. |
| 2 | Thạch Sanh — Đàn Thần | Thạch Sanh | Đòn thứ 3 của combo gây choáng (stagger) 0.8 s lên mọi quái trúng đòn. |
| 3 | Tấm Cám — Chim Vàng | Tấm Cám | Mỗi mạng giết được hồi 4 HP. |
| 4 | Lang Liêu — Bánh Chưng | Sự tích bánh chưng | Cuối mỗi phòng nhận thêm 1 Hồn Tinh. |
| 5 | Âu Cơ — Trăm Trứng | Âu Cơ | Hồi sinh 1 lần / run với 30% HP tối đa. |
| 6 | Thần Trụ Trời — Cột Chống | Thần Trụ Trời | Khi HP < 30%, sát thương gây ra +30%. |
| 7 | Chử Đồng Tử — Gậy Thần | Chử Đồng Tử | Skill nổ sóng xung kích bán kính 2 m, 15 sát thương. |
| 8 | Sơn Tinh — Dời Núi | Sơn Tinh Thủy Tinh | Miễn nhiễm knockback; đòn 3 +25% sát thương. |
| 9 | Lạc Long Quân — Vảy Rồng | Lạc Long Quân | Giảm 20% sát thương nhận từ đòn cận chiến. |
| 10 | Cây Tre Trăm Đốt — Tre Chắn | Cây tre trăm đốt | 15 s một lần, chặn hoàn toàn 1 đòn (không nhận sát thương, không knockback). |

**Module đích:** `Ability Systems/Blessings` (mỗi mục = 1 `BlessingDefinition` + 1 `IBlessingEffect`), hook vào `Combat/Combat Events` và `Run Systems/Run Manager`.

### 4.3 Nguyền Rủa — 4 mục

| # | Nguyền Rủa | Hiệu ứng (1 dòng) |
|---|---|---|
| 1 | Mưa Dầm | Tốc độ di chuyển −15%. |
| 2 | Sét Đánh | Mỗi đòn đánh trúng địch, bản thân chịu 1 sát thương (không kích hoạt i-frame). |
| 3 | Lụt Dâng | 10 s một lần, toàn phòng gây 3 sát thương lên người chơi (bỏ qua i-frame, có cảnh báo 1 s). |
| 4 | Máu Loãng | HP tối đa −15% (làm tròn xuống 5). |

- Nguyền Rủa **không** tự mất; tồn tại hết run.
- Không cộng dồn cùng loại (nếu roll trùng, đổi sang loại khác).
- Nguyền Rủa phải hiện thành **icon + tooltip** thường trực trên HUD — người chơi phải luôn biết mình đang chịu gì.

**Module đích:** `Ability Systems/Curses` · `Combat/Status Effects` (Lụt Dâng, Sét Đánh) · `Player/Movement` (Mưa Dầm) · `Presentation/UI` (HUD icon).

### 4.4 Hồn Tinh — 5 nâng cấp vĩnh viễn

Hồn Tinh là tiền tệ **vĩnh viễn**, kiếm trong run và **giữ lại kể cả khi chết** (đúng core loop: "chết → về bản doanh nâng Hồn Tinh vĩnh viễn").

| # | Nâng cấp | Hiệu ứng mỗi cấp | Cấp tối đa | Giá mỗi cấp |
|---|---|---|---:|---:|
| 1 | Hồn Tinh Thân | +10 HP tối đa | 5 | 5 |
| 2 | Hồn Tinh Lực | +5% sát thương toàn bộ | 5 | 6 |
| 3 | Hồn Tinh Nhanh | −8% hồi chiêu dash | 3 | 6 |
| 4 | Hồn Tinh Bền | +1 charge dash | 1 | 12 |
| 5 | Hồn Tinh Sáng | Reward Selection hiện 4 lựa chọn thay vì 3 | 1 | 15 |

- Thu nhập: **1 Hồn Tinh** mỗi phòng dọn sạch (phòng 1–4) · **+2** khi giết boss · **+1** phụ từ Ban Phước Lang Liêu.
- Run chết ở phòng 3 ≈ 2–3 Hồn Tinh; run hoàn thành ≈ 6–7. Tổng chi phí mở hết: 5×5 + 5×6 + 3×6 + 12 + 15 = **100** → lộ trình dài hạn, không mở hết trong v0.1.
- Nâng cấp áp dụng **lúc bắt đầu run** (state `RunStart`), không áp dụng giữa run.

**Module đích:** `Meta Progression/Hồn Tinh` · `Meta Progression/Permanent Upgrades` · `Meta Progression/Hub` · `Game Core/Save` (schema có version — roadmap §5.5).

---

## 5. Nhịp phòng

**5 phòng** cho 1 biome (đúng roadmap §4.2). Thứ tự cố định ở v0.1 (chưa procedural — roadmap §3 nói dùng phòng thiết kế tay trước).

| Phòng | Tên | Loại encounter | Thành phần | Thời lượng mục tiêu | Mục đích dạy |
|---|---|---|---:|---:|---|
| 1 | Phòng Thềm Núi | Đơn giản | 1 Thủy Binh + 1 Thủy Xạ | **25 s** | đọc telegraph, né đường ngắm |
| 2 | Phòng Thủy Triều | Áp lực chéo | 2 Thủy Binh + 1 Thủy Xạ | **30 s** | quản lý 2 hướng cùng lúc |
| 3 | Phòng Xà Uốn | Cơ động | 2 Thủy Xà + 1 Thủy Binh | **30 s** | dùng i-frame của dash |
| 4 | Phòng Tinh Anh | Elite | 1 Thủy Tướng + 2 Thủy Binh | **45 s** | chọn góc, punish sau đòn nặng |
| 5 | Phòng Long | Boss | 1 Giao Long (2 phase) | **90 s** | tổng hợp toàn bộ kỹ năng |

**Tổng thời gian chiến đấu mục tiêu: ~220 s (3 ph 40).** Cộng 4 màn chọn thưởng (~8 s mỗi màn) + 2 lần chuyển cảnh (~4 s) ⇒ **một run đầy đủ ≈ 260 s (4:20)** (220 s chiến đấu + 4×8 s chọn thưởng + 2×4 s chuyển cảnh), một run chết sớm ≈ 1 phút.

Nhịp trong một phòng:

```text
Cửa mở (0.5 s) → quái spawn (stagger 0.3 s mỗi con, cách nhau 0.2 s)
→ giao chiến → con cuối chết → hitstop 120 ms → camera zoom nhẹ 0.3 s
→ [phòng 1–4] Reward Selection (game pause) → cửa sang phòng kế
→ [phòng 5] Victory
```

- **Không** có phòng nghỉ, không có shop, không có rẽ nhánh ở v0.1.
- Quái còn lại khi người chơi chết **không** reset; run kết thúc ngay.
- Phòng có kích thước **20 × 14 m**, camera orthographic size **7**, không cuộn (arena tĩnh) — đúng D-001 (3/4 top-down), khác scaffold side-scroller hiện tại.

**Module đích:** `Run Systems/Room-Encounter Manager` (`RoomDefinition` ScriptableObject + `EncounterSpawner`) · `Game Core/Camera` · `Game Core/Scene Flow` · `Presentation/UI`.

---

## 6. Điều kiện thắng/thua và chuyển cảnh

### 6.1 Thắng

| Điều kiện | Hệ quả |
|---|---|
| Giao Long HP ≤ 0 (phòng 5) | hitstop 200 ms → slow-motion 0.5 s → state `Victory` |
| — | Cộng Hồn Tinh (+2 boss, +1 nếu Lang Liêu) → lưu save |
| — | Màn hình Victory: số phòng, thời gian, Hồn Tinh nhận, nút "Về bản doanh" |
| — | Bấm nút → `Hub`, run state **xoá sạch** (không giữ Ban Phước) |

### 6.2 Thua

| Điều kiện | Hệ quả |
|---|---|
| HP người chơi ≤ 0 | state `Death` → khoá input **1.5 s**; trong đó **1.0 s** là pha chuyển/fade + hiện màn hình Death |
| — | Hồn Tinh **đã nhặt được vẫn giữ** (đây là điểm "roguelite", không phải roguelike thuần) |
| — | Ban Phước / Nguyền Rủa / tiến độ phòng **mất hết** |
| — | Nút "Về bản doanh" → `Hub` |

### 6.3 Chuyển cảnh — bảng

| Từ | Tới | Kiểu | Thời gian |
|---|---|---|---:|
| `Hub` → `Run` | fade đen + logo | 0.8 s |
| Phòng n → phòng n+1 | cửa mở, camera không cắt | 0.5 s |
| `RoomClear` → `RewardSelect` | overlay UI (không nạp scene) | 0.3 s |
| `RoomClear` (phòng 5) → `BossIntro` | cutscene 3D hero shot (D-002) | 3.0 s, bỏ qua được |
| `Death` / `Victory` → `Hub` | fade đen | 1.0 s |

- Không nạp lại scene giữa các phòng: 1 scene `Dungeon`, 5 `RoomDefinition` spawn theo index. Chỉ `Hub` và `Dungeon` là 2 scene riêng.
- Nếu người chơi pause giữa run rồi thoát game: run **bị huỷ** (không lưu), Hồn Tinh đã nhặt **vẫn giữ** — tránh save-scum.
- Mọi chuyển cảnh phải khoá input và dừng `Time.timeScale` nếu có animation UI.

**Module đích:** `Game Core/Game Flow` · `Game Core/Scene Flow` · `Run Systems/Run Manager` · `Presentation/UI` · `Presentation/VFX-Shader` (fade).

---

## 7. Bảng số liệu

Toàn bộ số dưới đây là **nguồn sự thật cho implementation v0.1** — không có giá trị "tuỳ chỉnh" nào khác trong code.

### 7.1 Người chơi

| Chỉ số | Giá trị | Đơn vị |
|---|---:|---|
| HP tối đa (base) | 100 | HP |
| Tốc độ di chuyển | 4.5 | m/s |
| Gia tốc / giảm tốc | 40 / 55 | m/s² |
| Tốc độ khi đánh | ×0.40 | hệ số |
| Sát thương đòn 1 / 2 / 3 | 12 / 12 / 20 | HP |
| Tổng combo | 44 | HP |
| Reach đòn 1 / 2 / 3 | 1.8 / 2.0 / 2.4 | m |
| Cung quét đòn 1 / 2 / 3 | 120 / 140 / 90 | độ |
| Chain window | 0.25 | s |
| Input buffer | 0.15 | s |
| Dash — quãng đường | 3.5 | m |
| Dash — thời gian | 0.18 | s |
| Dash — số charge / hồi | 2 / 1.20 | charge / s |
| **Dash — i-frame** | **20 → 140 (120 ms)** | **ms** |
| **i-frame khi trúng đòn** | **600** | **ms** |
| Hurtstun | 250 | ms |
| Skill — sát thương | 35 | HP |
| Skill — cooldown | 8.0 | s |
| Skill — tầm / tốc độ | 6.0 / 14 | m / (m/s) |
| Skill — cast time | 250 | ms |
| Knockback nhận (nhẹ / nặng) | 2.0 / 4.0 | m |
| Hitstop đòn 1–2 / đòn 3 | 40 / 90 | ms |

### 7.2 Kẻ địch

| Chỉ số | Thủy Binh | Thủy Xạ | Thủy Xà | Thủy Tướng (elite) | Giao Long (boss) |
|---|---:|---:|---:|---:|---:|
| HP | 40 | 26 | 30 | 180 | 900 |
| Sát thương | 8 | 6 | 10 | 10–14 | 12–36 |
| Tốc độ | 2.2 m/s | 1.8 m/s | 3.4 m/s | 2.5 m/s | 3.0 m/s |
| Telegraph | 0.50 s | 0.70 s | 0.60 s | 0.40–0.50 s | 0.55–0.90 s |
| Active hitbox | 0.12 s | — (projectile) | 0.55 s (lao) | 0.10–0.15 s | 0.15–0.40 s |
| Recover | 0.35 s | 0.50 s | 0.80 s (trúng tường) | 0.30–0.70 s | 1.2–2.0 s |
| Cooldown đòn | 1.8 s | 2.4 s | 2.0 s | 1.6 s | 1.2 s |
| Poise | 1 | 1 | 1 | 2 | ∞ (P1) / 1 mỗi 12 s (P2) |
| Projectile speed | — | 7 m/s | — | — | 9 m/s (P2) |
| Bán kính aggro | 8 m | 8 m | 8 m | 8 m | toàn phòng |
| Số con tối đa / phòng | 2 | 2 | 2 | 1 | 1 |

### 7.3 Phòng & run

| Chỉ số | Giá trị |
|---|---:|
| Số phòng | 5 |
| Kích thước phòng | 20 × 14 m |
| Camera orthographic size | 7 |
| Thời gian chiến đấu mục tiêu / run | 220 s |
| Thời gian 1 run đầy đủ (mục tiêu) | ≈ 260 s (4:20) |
| Run chết sớm nhất (phòng 1) | ~30 s |
| Hồn Tinh / run hoàn thành | 6–7 |
| Hồn Tinh / run chết ở phòng 3 | 2–3 |

### 7.4 Kiểm tra cân bằng (sanity check)

- **DPS người chơi** ≈ 44 sát thương / 1.14 s combo = **38.6 DPS** khi đứng đánh liên tục; thực tế ~22–27 DPS sau khi né (uptime 60–70%).
- **Thời gian diệt 1 Thủy Binh** = 40 / 44 < 1 combo ⇒ chết ở đòn thứ 3, ~0.75–0.85 s kể từ đòn đầu (cả chuỗi 1.14 s). ✔ đúng ý "quái thường chết nhanh".
- **Thời gian diệt Thủy Tướng** = 180 / 27 ≈ 6.7 s thuần đánh ⇒ thực tế ~20–25 s phòng 4. ✔ khớp mục tiêu 45 s khi có 2 Thủy Binh.
- **Thời gian diệt Giao Long** = 900 / 27 ≈ 33 s thuần đánh; cộng né + 1.5 s chuyển phase ⇒ **70–100 s**. ✔ khớp mục tiêu 90 s.
- **Số đòn chịu được** = 100 HP / 8–14 sát thương ≈ 7–12 đòn sai ⇒ cho phép học bằng sai. ✔
- Sau 4 Ban Phước + 5 cấp Hồn Tinh Lực (+25%), DPS ≈ 48 (38.6 × 1.25) ⇒ boss ~19 s thuần đánh. Trần tăng lực vẫn dưới ngưỡng "phá game" vì HP boss 900.
- **Phun Nước worst case:** 36 là worst case khi người chơi ăn đủ 3 tia; DPS trung bình đã tính không đổi.

**Module đích:** §7 là **nguồn dữ liệu**, không phải cơ chế — giá trị được đọc bởi `Player/Movement`, `Combat/Damage-Knockback`, `Combat/Status Effects` (i-frame/hurtstun), `Actors/Enemy AI`, `Actors/Elite AI`, `Actors/Boss State Machines`, `Run Systems/Room-Encounter Manager`. Khuyến nghị gom thành `ScriptableObject` config (`PlayerConfig`, `EnemyConfig`) trong `Game Core`, hoặc thư mục `Assets/_Project/Config/` theo roadmap §5.6 — không hard-code rải rác, để cân bằng lại không phải sửa logic.

---

## 8. Giả định

Mọi dòng dưới đây **không** có trong `Son_Thuy_Final/Son_Thuy_Tong_Hop.md` — cần user xác nhận hoặc chốt khi implement.

giả định: **toàn bộ số liệu §7** (HP, sát thương, tốc độ, cooldown, i-frame ms, thời lượng phòng) do tài liệu này đặt ra để có mốc lập trình; nguồn gốc không có con số nào.
giả định: **Thủy Binh** và **Thủy Xà** có asset concept sẵn (`SonThuy/Assets/Sprites/Enemy_ThuyBinh.png`, `Enemy_ThuyXa.png`, `Art/Concepts/raw/20261116-210002-thuy-xa-flare.png`; `docs/HANDOFF.md` dòng 60 nhắc "Thủy Xà") — tên lấy từ asset, Tong_Hop không nêu tên quái nào.
giả định: **Thủy Xạ** (bắn xa) **không có asset nào** — tên và toàn bộ hành vi là mới, phải vẽ sprite 8 hướng từ đầu. `docs/art/REFERENCE-MANIFEST.md` dòng 67 ghi `Enemy_ThuyXa.png` là "Thủy Xạ" nhưng đó là **Thủy Xà (rắn)** theo `Art/Concepts/CONCEPT-TEST-03.md`; manifest trước đây ghi `Enemy_ThuyXa.png` là Thủy Xạ; đã sửa ngày 2026-11-17 (dòng 67).
giả định: boss **Giao Long** lấy từ asset concept `SonThuy/Assets/Sprites/Boss_GiaoLong.png` và `docs/HANDOFF.md` §3.2; `Son_Thuy_Tong_Hop.md` §1 chỉ nói "boss" và **không nêu tên boss, không nhắc "Giao Long"** ở bất kỳ mục nào. *Đã sửa 2026-11-17: bản trước dẫn một mục không tồn tại trong Tong_Hop — file chỉ có §1–4, §7, §8 (không có mục thứ 5 và thứ 6).*
giả định: elite **Thủy Tướng** hoàn toàn mới — không có trong Tong_Hop, không có asset concept, không có trong manifest.
giả định: tên gọi 10 Ban Phước (Gióng, Thạch Sanh, Tấm Cám, Lang Liêu, Âu Cơ, Thần Trụ Trời, Chử Đồng Tử, Sơn Tinh, Lạc Long Quân, Cây Tre Trăm Đốt) mới chỉ có **định hướng** "từ truyện cổ tích Việt Nam" (Tong_Hop §4); tên cụ thể và hiệu ứng là do tài liệu này đặt.
giả định: **Nguyền Rủa gắn kèm Ban Phước Nặng** (35%/50% xác suất, tối đa 4 Ban Phước/run) — Tong_Hop chỉ nêu "Ban Phước + Nguyền Rủa" là một bước trong core loop, không nói cơ chế ràng buộc.
giả định: hồi sinh 1 lần của Ban Phước **Âu Cơ** chưa có cơ chế nào trong Tong_Hop bảo đảm; đây là quyết định thiết kế nhằm tạo "lựa chọn phòng thủ".
giả định: **Hồn Tinh là tiền tệ giữ lại khi chết**, và run đang chơi không được lưu; Tong_Hop §1 chỉ nói "nâng Hồn Tinh vĩnh viễn", chưa nói rõ tài nguyên nào mất/giữ (roadmap §3 cũng ghi điểm này là "cần làm rõ").
giả định: thu nhập Hồn Tinh (1/phòng, +2 boss, +1 Lang Liêu) và 5 nâng cấp với giá 5/6/6/12/15 do tài liệu này đặt.
giả định: cấu trúc run **5 phòng tuyến tính, không rẽ nhánh, không shop, không phòng nghỉ** — roadmap §3 nêu "chưa có số biome, loại phòng, nhánh đường, cửa hàng"; v0.1 chọn tuyến tính.
giả định: thứ tự và thành phần encounter từng phòng (§5) do tài liệu này đặt.
giả định: kích thước phòng 20×14 m, camera orthographic size 7 — chưa có trong nguồn; D-001 chỉ chốt **góc nhìn** 3/4, không chốt số đo.
giả định: 1 scene `Dungeon` + 1 scene `Hub`, không nạp lại scene giữa các phòng — quyết định kỹ thuật, không có trong nguồn.
giả định: input map WASD + chuột + gamepad, có input buffer 0.15 s và rebinding runtime — Tong_Hop không nêu; dự án đã có Input System 1.19.0 nên dùng nó.
giả định: cửa sổ huỷ đòn (§2.7) do tài liệu này đặt, chưa có trong nguồn.
giả định: đòn "nặng" của Thủy Tướng **xuyên i-frame** — cơ chế mới, dùng để tạo đòn phải né bằng vị trí thay vì bằng dash.
giả định: quy chuẩn telegraph (§3.8: màu, thời lượng tối thiểu 0.40 s, âm thanh) do tài liệu này đặt.
giả định: boss có 2 phase, ngưỡng 50% HP, deck luân phiên đòn không lặp liền — Tong_Hop không nêu cấu trúc phase.
giả định: giới hạn tối đa 2 quái cùng loại / phòng và token system "tối đa 2 con attack đồng thời" — thiết kế chống bị hội đồng, không có trong nguồn.
giả định: hitstop 40/90 ms, slow-motion chiến thắng 0.5 s, thời gian chuyển cảnh trong §6.3 do tài liệu này đặt.
giả định: **Linh Khí Rồng** là tên skill ném giáo — "linh khí rồng teal" có trong Tong_Hop §2 nhưng đó là mô tả **vũ khí**, không phải tên skill.
giả định: palette và hình khối quái dùng CANON §5–§6; CANON là bản nháp "sửa được, nhưng sửa thì phải sinh lại ảnh" (CANON dòng 4) — nếu đổi palette thì §7 không đổi nhưng mọi asset phải vẽ lại.
giả định: **art chưa tồn tại** cho 6 diễn viên 8 hướng (48 bộ hướng, D-004) — `docs/art/REFERENCE-MANIFEST.md` §1 ghi rõ `approved/` chưa tồn tại và 4 sprite trong Unity đều là front-view concept.
giả định: **Giao Long dùng hero shot 3D ở intro** (D-002) trong khi gameplay là sprite 2D — chưa có asset 3D nào cho Giao Long (`Assets/Generated/AI3D/` chỉ có Sơn Tinh + Thủy Binh).
giả định: tên biome "Ngục Thủy" / bối cảnh hang nước dưới chân núi — Tong_Hop chỉ nói "vào ngục", không mô tả biome.
giả định: không có cốt truyện, không có thoại, không có cutscene ngoài boss intro — roadmap §3 ghi "chưa có tuyến truyện", v0.1 giữ nguyên trạng.
