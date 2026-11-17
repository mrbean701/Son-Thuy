# SƠN THỦY — Project Brief (Phase 0)

**Cập nhật:** 2026-11-17 · **Loại:** architecture overview + risk register + backlog
**Nguồn:** `Son_Thuy_Final/Son_Thuy_Tong_Hop.md` (nội dung), `SON_THUY_Project_Proposal_and_Roadmap_v1.0.md` (kế hoạch), `docs/DECISIONS.md` (quyết định), repo thật (bằng chứng).
**Không thay thế** roadmap; đây là bản "hiện trạng vs đích" để biết đang đứng ở đâu.

> **Trạng thái phiên 2026-11-17: Discovery — nghiên cứu + tài liệu, KHÔNG phải sản xuất.**
> Phần P1–P2 dưới đây là **prototype kỹ thuật** (greybox, không art), dùng để kiểm chứng cơ chế; nó không phải sản phẩm.
> Bàn giao đầy đủ + câu hỏi còn chặn: `docs/NEXT-SESSION-BRIEF.md`.
**Sửa lần 2 (2026-11-17):** R-05 viết lại — bản đầu kết luận sai vì tin tên file; đã mở cả 10 ảnh và đối chiếu lại.

---

## 1. Tóm tắt một đoạn

Game 2.5D roguelike kiểu Hades, bối cảnh Sơn Tinh / Thủy Tinh, Unity 6000.6.9f1 URP 2D.
Baseline **chạy được**: project compile 0 error / 0 warning, 3 scene (Encounter01, SampleScene, SonTinh3D_Test; chỉ Encounter01 nằm trong Build Settings), 4 sprite, 3 mesh 3D AI.
Từ P1–P2 đã có gameplay thật: collider + di chuyển 8 hướng, camera 3/4, arena, attack/skill/dash, AI 2 archetype quái, HUD tối giản (2026-11-17, t47). Còn thiếu: âm thanh, animation adapter, roguelite core.
Camera đích vừa chốt **3/4 top-down** (D-001) → scene side-scroller hiện tại là scaffold bỏ được.
Rủi ro lớn nhất hiện tại **không phải code mà là vận hành**: chưa có commit nào ngoài `45ea537`; toàn bộ source còn untracked — xem `git status` để biết số hiện thời, và project
phụ thuộc một đường dẫn tuyệt đối ngoài repo.

---

## 2. Hiện trạng đã kiểm chứng (2026-11-17)

| Hạng mục | Kết quả | Bằng chứng |
|---|---|---|
| Unity compile | ✅ 0 `error CS`, 0 `warning CS` | `Unity.exe -batchmode -quit`, exit 0, log `logs/unity-check.log` dòng 557 `Exiting batchmode successfully now!` |
| Scene trong Build Settings | ✅ 2 scene (P1) | `SonThuy/ProjectSettings/EditorBuildSettings.asset` → `Encounter01.unity` + `Arena_03.unity` |
| Package baseline | ✅ 56 dep (1 package trỏ `file:` ngoài repo — R-02), URP 17.6.0, Input System 1.19.0, glTFast 6.21.0 | `SonThuy/Packages/manifest.json` |
| Script C# hiện có | **12 file** (2026-11-17, sau P1) | 2 greybox `Assets/Scripts/Greybox/{PlayerMover,BackdropFit}.cs` · 3 Editor `Assets/Editor/{SonTinhBuilder,BuildScript,SceneCapture}.cs` · `Assets/Welcome/Welcome2DScript.cs` · P1: `Scripts/Player/{PlayerMotor8Way,Facing8}.cs`, `Scripts/CameraRig/CameraRig3Quarter.cs` · test: `Tests/EditMode/{Facing8Tests,ArenaSceneTests}.cs`, `Tests/PlayMode/MotorPlayModeTests.cs` |
| Sprite gameplay | ⚠️ 4 PNG front-view (concept, không phải production) | `SonThuy/Assets/Sprites/` |
| Mesh 3D AI | ✅ 3 GLB | `Assets/Generated/AI3D/{SonTinh_Body,ThuyBinh,SonTinh}_*.glb` |
| Bản vá race MCP | ✅ còn hiệu lực | grep `live.when === void 0` trong `resources/app.asar` → 1 hit |
| Bridge MCP Unity / Blender | ❌ đang tắt | không có listener `6400`/`9876`; `Unity.exe`/`blender.exe` không chạy |
| Version control | ❌ chưa có commit nào ngoài `45ea537`; toàn bộ source còn untracked | `git status --porcelain` (xem số hiện thời); nhánh `main` chỉ có commit `45ea537` |
| Test / CI / build | ✅ có (P1) — **107 test EditMode + 42 PlayMode** (tính đến t47 — ảnh chụp 2026-11-17); build Windows **thành công** | asmdef `SonThuy.Tests.EditMode`/`.PlayMode`, `SonThuy/Assets/Tests/`; `Assets/Editor/BuildScript.cs` → `BuildScript.BuildWindows` (output `%TEMP%/sonthuy-build/SonThuy.exe`, exit 0) |

> **Ghi chú 2026-11-17 (sau khi P1 chốt):** các con số thống kê trong bảng trên (dep, script, scene, test/CI, untracked) là **ảnh chụp tại thời điểm rà soát** và **sẽ còn trôi** khi P2 thêm code; riêng build + test là **đã chạy thật** bằng batchmode, không phải suy đoán.

---

## 3. Kiến trúc mục tiêu

Theo roadmap §5.4, nhiều module dưới đây vẫn **chưa tồn tại**. Tính đến **2026-11-17 (sau P2 player kit)** có **41 file `.cs`** (24 gameplay/editor + 17 test);
đã có thật `Player/Movement` (`PlayerMotor8Way` + `CharacterController`, D-009/D-010), `Player/Facing` (`Facing8`),
`Game Core/Camera` (`CameraRig3Quarter`), arena `Assets/Scenes/Arena_03.unity`, build `Assets/Editor/BuildScript.cs`;
asmdef: `SonThuy.Player`, `SonThuy.Combat`, `SonThuy.UI` (D-018), `SonThuy.Tests.EditMode`, `SonThuy.Tests.PlayMode`. `Combat` đã có (`PlayerAttack` + `ArcHitbox` D-011, `IDamageable`, `TrainingDummy`, `PlayerHealth`, `PlayerDash` D-012, `PlayerSkill` + `SpearProjectile`). **Chưa có:** state machine,
animation adapter, enemy AI (mới 2/3 archetype: Thủy Binh + Thủy Xạ), roguelite core. `UI/HUD` ✅ đã có (`PlayerHud` + asmdef `SonThuy.UI` — D-018).
Đây là bản đồ đích để biết đặt code vào đâu (số file sẽ còn tăng trong lúc P2 đang làm):

> **Ghi chú API:** `PlayerAttack.SwingSeconds` (giây kể từ đầu swing) là mốc để tính cửa sổ huỷ đòn 80 ms — GDD §2.7 tính từ đầu **SWING**, không phải đầu state.

```text
Game Core
├── Game Flow / State
├── Input / Camera
├── Audio / Save / Scene Flow
│
├── Player
│   ├── Movement          ← thay PlayerMover.cs hiện tại (đang chỉ đi trục X)
│   ├── State Machine
│   ├── Animation Adapter
│   └── Equipment
│
├── Combat
│   ├── Attack / Hitbox / Hurtbox
│   ├── Damage / Knockback
│   ├── Status Effects
│   └── Combat Events
│
├── Actors
│   ├── Enemy AI
│   ├── Elite AI
│   └── Boss State Machines
│
├── Run Systems
│   ├── Room / Encounter Manager
│   ├── Run Manager
│   ├── Reward Selection
│   └── Seed / Run History
│
├── Ability Systems
│   ├── Weapons / Blessings / Curses / Synergies
│
├── Meta Progression
│   └── Hub / Hồn Tinh / Permanent Upgrades
│
└── Presentation
    └── Sprite / Animation · VFX / Shader · UI · Audio
```

**Quyết định kiến trúc đã có hiệu lực:**
- **D-001** camera 3/4 top-down → `Player` di chuyển 8 hướng, không phải 1 trục.
- **D-002** gameplay dùng sprite 2D; 3D chỉ cho hero shot/boss intro → `Presentation/Sprite` là đường găng, `Generated/AI3D` không nằm trong gameplay loop.

**Phạm vi v0.1 (roadmap §4.2) — mốc phải khóa, không mở rộng:**
1 nhân vật (Sơn Tinh) · 1 vũ khí (Giáo) · movement + combo + dash + 1 skill · 3 quái thường + 1 elite · 1 boss · 1 biome · 5 phòng · 8–10 Ban Phước · 3–5 Nguyền Rủa · 3–5 nâng cấp Hồn Tinh · 1 Hub · Victory/Death/loop.

---

## 4. Risk register

Mức độ: **C** = chặn tiến độ / mất dữ liệu · **T** = tốn công, gây sai · **Th** = phiền.

| ID | Rủi ro | Mức | Bằng chứng | Xử lý |
|---|---|---|---|---|
| R-01 | **Không có version control: chưa có commit nào ngoài `45ea537`.** Mọi thứ sau commit `45ea537` chưa được bảo vệ; `git clean -xdff` xoá sạch project Unity, toàn bộ `Art/3D`, `docs/`. | **C** | `git status --porcelain` → mọi file còn untracked (số hiện thời xem `git status`) | Commit baseline. Vi phạm roadmap §16 điều 1 ("có version control"). **Đang chờ user quyết.** |
| R-02 | **Project phụ thuộc đường dẫn tuyệt đối ngoài repo** — clone ở máy khác là không mở được. | **C** | `SonThuy/Packages/manifest.json:3` → `"com.coplaydev.unity-mcp": "file:C:/Users/thang/.dsh/runtimes/unity-mcp/MCPForUnity"` | Vendor package vào `Packages/MCPForUnity` (hoặc pin git URL), rồi mới commit. |
| R-03 | **Bản vá race MCP mất khi DSH cập nhật** → lỗi `unknown tool` quay lại khi gọi nhiều tool `mcp__unity__*` cùng lúc. | **C** | `docs/unity/RACE-FIX.md`; patch hiện còn (1 hit grep) | Sau mỗi lần update DSH: `grep -c "live.when === void 0" app.asar`; nếu 0 → rollback từ `app.asar.bak-racefix` hoặc vá lại. |
| R-04 | **LFS chưa có hiệu lực, thiếu pattern.** `.gitattributes` chưa track; không có `*.glb`, `*.jpg`. Commit trước khi sửa là đưa binary vào object store vĩnh viễn. | **C** | `.gitattributes` untracked; `git lfs ls-files` rỗng | Sửa `.gitattributes` → commit riêng → rồi mới commit `Assets/` + `Art/`. |
| R-05 | **Tên file đánh lừa: tên là kiến trúc, nội dung là art bible nhân vật.** 10 file là turnaround · poster phe · bảng đầu · bộ vũ khí, nhưng tên ghi mặt tiền / sảnh đón tiếp / bếp ăn / phòng ngủ / bản vẽ. Ai tin tên file sẽ kết luận sai — **brief này từng kết luận sai đúng như vậy và đã sửa.** | **T** | đã mở cả 10 ảnh; bảng ở `docs/art/REFERENCE-MANIFEST.md` §1; `08_Phong_Ngu_Master.webp` khớp 6/6 vũ khí `Tong_Hop.md` §4 | ✅ Đã đóng bằng `docs/art/REFERENCE-MANIFEST.md` (P0-3). Quy tắc: tra bảng, không suy từ tên. |
| R-06 | **Drift giữa canon và implementation.** Canon ghi 3/4 nhưng scene dựng side-scroller; pauldron canon vai trái nhưng sprite V1 vẽ vai phải. | **T** | `docs/DECISIONS.md` D-001/D-003; `docs/HANDOFF.md` §4 | Đã lập `docs/DECISIONS.md`; quy tắc mới: mọi scene/asset phải trỏ được về một D-ID. |
| R-07 | **`bash` tool hỏng trên máy này** (WSL `execvpe(/bin/bash) failed`), kể cả `run_in_background`. | **T** | tái hiện 2026-11-17: `exitCode 1`, stderr `execvpe(/bin/bash) failed` | Dùng `win_bash`. Đã ghi HANDOFF §5. |
| R-08 | **Trellis không dựng nổi vật mảnh chéo người** → giáo gãy, lưỡi rời (đã xảy ra 1 lần). | **T** | `Art/3D/raw/20261117-005054-sontinh-trellis.glb` (bị loại); ART-PIPELINE §"V1" | Luôn tách vũ khí khỏi ảnh nguồn 3D; prop cứng dựng tay trong Blender. |
| R-09 | **URP 2D Renderer bỏ qua đèn 3D** → screenshot 3D sai/đen. | **T** | HANDOFF §5; ART-PIPELINE bước 5 | Gán tạm `Assets/Settings/Preview3D_URP.asset`, chụp xong trả lại `UniversalRP.asset`. |
| R-10 | **Chưa có Art Bible, và GDD v0.1 chưa được người duyệt** — `docs/GDD-v0.1.md` (609 dòng) là **bản nháp do agent viết**, chưa qua user; Art Bible (style lock + bảng hướng + palette) vẫn chưa tồn tại. Roadmap §10 đòi các artifact này để nghiệm thu Phase 0. | **T** | `docs/GDD-v0.1.md` có (P0-5 ✅); `docs/art/` chỉ có CANON + MANIFEST + ART-PIPELINE, **không có Art Bible**; GDD §8 còn 12 dòng "giả định" chờ user chốt | User duyệt GDD v0.1 (hoặc chỉ chỗ sửa) rồi chốt §8; Art Bible gộp từ CANON + STYLE-LOCK + REFERENCE-MANIFEST. |
| R-11 | ~~**Không có test tự động, không có build.**~~ **ĐÃ ĐÓNG 2026-11-17 (P1)**: 22 test EditMode + 6 PlayMode xanh (nay **107 + 42**, tính đến t47), `BuildScript.BuildWindows` build Windows thành công. | — | `SonThuy/Assets/Tests/` (asmdef EditMode + PlayMode), `Assets/Editor/BuildScript.cs`; số test là **ảnh chụp 2026-11-17** | ✅ Không cần xử lý; mở lại nếu test đỏ hoặc build hỏng |
| R-12 | **Rác lọt vào commit**: `.agent-teams/`, `.tmp-tpl/` không nằm trong `.gitignore`. | **Th** | `git status` liệt kê cả 2 ở dạng `??` | Thêm vào `.gitignore` cùng lúc sửa `.gitattributes`. |
| R-13 | **8 hướng: ĐÃ CÓ lời giải một phần — cái còn thiếu là NÉT VẼ, không còn là hướng.** Trước 2026-11-17 pipeline không ra nổi 8 hướng (model edit sai ±20–30°, mất pauldron ở góc side, đổi tay cầm giáo). Nay **8/8 hướng đã render từ mesh** (B1, xoay 8 góc, pitch 30° — D-006) kèm **skeleton COCO-18 cùng camera**. Spec kỹ thuật đã đủ (**D-006** pitch 30°, **D-007** H = 340 px / PPU 154,5 / 17 frame/hướng). Phần còn thiếu **duy nhất**: **bước C (vẽ tay ra sprite production)** đang **hoãn, chưa có người đảm nhận**. **Cập nhật 2026-11-17:** ControlNet openpose **chạy được** (`--backend diffusion=cpu`, 196–233 s/ảnh) nhưng **không giữ canon** — pauldron **0/8**, phía giáo **3/8**, hướng mặt **4/8**, mất cel-shading ⇒ user **DỪNG đường AI** (**D-016**); kết luận không đổi: cái thiếu vẫn là **nét vẽ**. | **T** | `Art/Concepts/ref/8dir/` (19 PNG) + `Art/Concepts/ref/8dir/v2_spear/` (19 file + `aligned/` 16); `Art/Concepts/ref/8dir/cn/` (**8 ảnh nháp AI — KHÔNG canon**, D-016); `docs/art/DIRECTIONS.md` **§0.5.1**; `docs/DECISIONS.md` **D-016** | Chốt **người vẽ bước C** (Q1 §8 DIRECTIONS) — **quyết định còn lại duy nhất**; spec kỹ thuật đã đóng: **340 px / PPU 154,5 / 17 frame/hướng** (D-007). |

---

## 5. Backlog ưu tiên

Thứ tự dưới đây là **thứ tự thực thi**, không phải danh sách tuỳ chọn. P0 phải xong trước khi mở gameplay, vì sửa sau sẽ đắt hơn nhiều.

### P0 — Chặn tiếp cận (làm được ngay, không cần Unity mở)

| # | Việc | Đầu ra | Phụ thuộc |
|---|---|---|---|
| P0-1 | Sửa `.gitattributes` (thêm `*.glb`, `*.jpg`) + `.gitignore` (`.agent-teams/`, `.tmp-tpl/`) rồi commit **riêng** | LFS có hiệu lực trước khi binary vào lịch sử | chờ user (đang chọn "chưa commit") |
| P0-2 | Vendor `MCPForUnity` vào `Packages/` hoặc pin git URL | Project clone được ở máy khác | — |
| P0-3 | ✅ **XONG 2026-11-17** — `docs/art/REFERENCE-MANIFEST.md`: phân loại 10 ảnh gốc + Concepts + asset Unity + khoảng trống | Hết nhầm tên file ↔ nội dung (R-05, roadmap D-10) | — |
| P0-4 | ✅ **XONG 2026-11-17** — D-004: **8 hướng** · D-005: **flat cel 1 lớp shadow** · D-006: **góc chụp ref = 30°** (ortho 2,930766, khung 1024² — camera CHỤP ref, không phải camera game) · D-007: **H = 340 px · PPU 154,5 · 17 frame/hướng** · D-008: **camera trong game phẳng, pitch 0, mặt phẳng XY** | `docs/DECISIONS.md` | user chọn 8 hướng + chốt góc chụp ref + chốt phương án A + 17 frame |
| P0-5 | ✅ **XONG 2026-11-17** — GDD tối thiểu v0.1: 1 nhân vật, 1 vũ khí, 3 quái, 8–10 Ban Phước, quy tắc Hồn Tinh khi chết (**bản nháp, chờ user duyệt** — xem R-10) | `docs/GDD-v0.1.md` | P0-4 |

### P1 — Unity Foundation (roadmap Giai đoạn 1)

| # | Việc | Đầu ra |
|---|---|---|
| P1-1 | ✅ **XONG 2026-11-17** — Player controller **8 hướng** + facing (`PlayerMotor8Way`, `Facing8`; asmdef `SonThuy.Player`; `CharacterController` 0,35 m ở chân — D-009/D-010), thay `PlayerMover.cs` | Di chuyển mượt trong scene test 3/4 |
| P1-2 | ✅ **XONG 2026-11-17** — Camera rig 3/4 (`CameraRig3Quarter`, pitch 0 — D-008) | Camera đúng D-001 |
| P1-3 | ◐ **MỘT PHẦN** — asmdef đã dựng: `SonThuy.Player`, `SonThuy.Combat`, `SonThuy.UI`, `SonThuy.Tests.EditMode`, `SonThuy.Tests.PlayMode`; `Game.Core`/`Game.Combat` **chưa có** | `Game.Core`, `Game.Player`, `Game.Combat`... |
| P1-4 | ✅ **XONG 2026-11-17** — `Assets/Editor/BuildScript.cs` → `BuildScript.BuildWindows` (build Windows **thành công**) + **107 test EditMode · 42 PlayMode** (tính đến t47) | Build Windows + test xanh |
| P1-5 | ✅ **XONG 2026-11-17** — Arena greybox `Assets/Scenes/Arena_03.unity`: sàn 20×14 m, 6 khối, 4 tường bao, 4 material URP/Unlit (`ST_Greybox{Floor,Block,Wall,Player}`); có trong Build Settings | Phòng chơi hoàn chỉnh |

> Số liệu test (**107 EditMode + 42 PlayMode**, tính đến t47) là **ảnh chụp 2026-11-17** — số sẽ trôi khi P2 thêm test.

### P2 — Combat Prototype (Giai đoạn 2)

| # | Việc | Đầu ra |
|---|---|---|
| P2-1 | ✅ **XONG 2026-11-17** — combo 3 đòn GDD §2.4: `PlayerAttack` + `ArcHitbox.Query` (D-011) + `IDamageable`, dummy HP 100; sát thương/knockback theo frame data | 1 đòn đánh có phản hồi |
| P2-2a | ✅ **XONG 2026-11-17** — `PlayerHealth`: HP 100, i-frame 600 ms, hurtstun 0.25 s (speed 0 + ActionLocked), knockback qua impulse; DEATH khoá input 1.5 s / pha fade 1.0 s (chỉ cờ + log, UI để P3) | Player sống/chết đúng luật |
| P2-2b | ✅ **XONG 2026-11-17** — dash: 3,5 m / 0,18 s / 2 charge / hồi 1,2 s / i-frame 20–140 ms qua `PlayerHealth.StartInvulnerability`; huỷ được windup–recovery, **không** huỷ được hurtstun | Dash đúng quãng, đúng i-frame |
| P2-2 | ✅ **XONG 2026-11-17** — dash (P2-2b) + **skill Linh Khí Rồng** (`PlayerSkill` + `SpearProjectile`): dmg 35 · cooldown 8 s (tính từ đầu cast) · bay 6 m @14 m/s · xuyên 3 mục tiêu, mỗi mục tiêu sau −25% (35 → 26,25 → 19,69) · cast 250 ms ×0,20 tốc độ · **không** i-frame · giáo về sau 1,2 s · huỷ: attack→skill từ 80 ms đầu swing, skill→dash từ 0 ms | Bộ hành động v0.1 |
| P2-3 | ◐ **ĐANG LÀM** — **Thủy Binh ✅** (`ThuyBinhBrain` trên `EnemyBrain` + `EnemyHealth`): AI **9 state** (Idle/Alert/Approach/Telegraph/Attack/Recover/Reposition/Stagger/Death), telegraph **0,50 s** đổi màu, reach **1,6 m** cung **60°**, **không đổi hướng sau telegraph**, cách giữ **1,4 m**, poise **1** → stagger **0,3 s** · **Thủy Xạ ✅** (`ThuyXaRangedBrain` trên cùng `EnemyBrain` — D-015): HP **26**, dmg **6**, **1,8 m/s**, telegraph **0,70 s**, vạch ngắm **8 m × 0,15 m** khoá **0,2 s** trước khi bắn, đạn **7 m/s** xuyên **0**, lùi **2,4 m/s** khi player **< 4 m**, **2 phát** rồi nghỉ **2,4 s** · **còn Thủy Xà** | Đánh được trong 1 phòng |
| P2-4 | ✅ **ĐÃ CÓ Ở P1-5** — 1 arena 3/4 greybox | Phòng chơi hoàn chỉnh |
| P2-5 | ✅ **XONG 2026-11-17 (t47, HUD tối giản)** — `PlayerHud` (uGUI, asmdef `SonThuy.UI`): thanh máu 3 ngưỡng màu, 2 chấm dash 18 px, thanh hồi skill; dựng lúc chạy, ScreenSpaceCamera, không ăn click (D-018). Icon ban phước/nguyền rủa để P3 | HP đọc được khi chơi |

> **ĐỂ MỞ:** dash xuyên quái thường, không xuyên boss/elite (GDD §2.5) — chưa có quái. Skill còn 3 điểm mở: giáo là capsule placeholder, bảng huỷ đòn mới 2/5 ô, cast bị dash huỷ vẫn mất cooldown — xem `docs/DECISIONS.md` §Còn mở. Quái **đã** đi vòng được vật cản (D-017).

### P3 — Roguelite Core (Giai đoạn 3)

Blessing/Curses data-driven · Room/Encounter manager · Run manager · Reward selection · Victory/Death flow.

### P4 — Nội dung & Ship

Boss prototype · art production (sprite 3/4) · audio · build Windows kiểm tra hiệu năng.

---

## 6. Điều kiện nghiệm thu Phase 0 (theo roadmap §10, §16)

Phase 0 chỉ được coi là xong khi:

1. ✅ Có baseline mở/compile được — **đã có** (0 error, 0 warning, exit 0).
2. ❌ Project nằm dưới version control — **chưa** (R-01).
3. ✅ Có danh sách hiện trạng: chức năng thật / placeholder / TODO / lỗi — **brief này đáp ứng** (§2 + §4).
4. ✅ Có risk register + backlog — **brief này đáp ứng** (§4 R-01..R-13, §5 P0–P4).
5. ❌ Clone được ở môi trường sạch — **chưa** (R-02).
6. ✅ Không viết lại project trước khi biết phần nào cần giữ — **giữ nguyên**, mọi thay đổi có D-ID.

**Còn đúng 2 điều kiện chưa đạt** — mục 2 (**version control**, R-01) và mục 5 (**clone được ở máy sạch**, R-02); cả hai thuộc nhóm P0 ở §5. Mục 3 và 4 đã đạt bằng chính brief này (§2 + §4 + §5).

---

## 7. Câu hỏi mở

| ID | Câu hỏi | Chặn gì |
|---|---|---|
| ~~Q-01~~ | ✅ Đã chốt: **8 hướng** (D-004) | — |
| ~~Q-02~~ | ✅ Đã chốt: **flat cel, 1 lớp shadow** (D-005) | — |
| Q-03 | Có chấp nhận `MCPForUnity` là dependency ngoài repo không? | R-02, tính portability của project |

Đã chốt: D-001 (camera 3/4) · D-002 (2D gameplay + 3D hero shot) · D-003 (pauldron vai trái) · **D-004 (8 hướng sprite)** · **D-005 (flat cel, 1 lớp shadow)** · **D-006 (góc chụp ref 30°)** · **D-007 (340 px · PPU 154,5 · 17 frame/hướng)** · **D-008 (camera game phẳng, pitch 0)** · **D-009 (CharacterController)** · **D-010 (va chạm 0,35 m ở chân)** — xem `docs/DECISIONS.md`.
