# Bàn giao dự án Sơn Thủy — trạng thái & việc tiếp theo

Cập nhật: 2026-11-17 (Discovery) · **bổ sung 2026-11-27 (đợt S0 — vá nền repo)**. Dùng file này làm điểm khởi đầu cho session mới.

> **2026-11-27 — S0 xong: Phase 0 đạt cả 6 điều kiện nghiệm thu.**
> Toàn repo đã commit + push (`main` và `unity` cùng `bb8f488`; `main` là default trên GitHub). MCP for Unity đã **vendor**
> trong `SonThuy/Packages/com.coplaydev.unity-mcp` nên clone máy khác mở được (đóng R-02/Q-03). LFS hiệu lực (165 file).
> Thêm `README.md` + `LICENSE`. Test đo lại trên Unity 6000.6.9f1: **110 EditMode + 47 PlayMode, 0 fail**.
> Master document v1.1 vào repo ở `docs/MASTER-v1.1.md` (đọc khối ERRATA trước). Quyết định mới: **D-019** (pipeline art 4 bước).
> Cái còn chặn bước sang Phase 1 **không phải hạ tầng** mà là 2 quyết định của user: duyệt GDD v0.1 (R-10) và chốt **người vẽ bước C** (Q-01 §8 DIRECTIONS).

> **DỪNG TOÀN BỘ 2026-11-17 (yêu cầu của user) — phiên này là Discovery, không phải sản xuất.**
> Mục đích của phiên: nghiên cứu, chốt quyết định, viết tài liệu để người khác xây game. Việc build đã bị dừng.
> **Đọc `docs/NEXT-SESSION-BRIEF.md` trước file này** — nó nói rõ cái gì là sản phẩm nghiên cứu và cái gì chỉ là harness kỹ thuật.
>
> Bản build ở `C:/Users/thang/AppData/Local/Temp/sonthuy-play/SonThuy.exe` là **prototype kỹ thuật (capsule + hộp màu, 0 sprite)**,
> không đại diện cho game và đã bị user bác. Đừng đánh giá dự án qua nó, đừng nâng cấp nó thành sản phẩm; nó chỉ để chạy test và kiểm cơ chế.
> Trạng thái kỹ thuật (đo lại 2026-11-27, Unity 6000.6.9f1 batchmode): **110 EditMode + 47 PlayMode, 0 fail** — `logs/test-editmode.xml`, `logs/test-playmode.xml`.
> Repo: **R-01 ĐÃ ĐÓNG 2026-11-27** — toàn bộ đã commit và push, `main` + `unity` cùng một commit.

---

## 1. Dự án là gì

Game **2.5D roguelike** kiểu Hades, bối cảnh Sơn Tinh / Thủy Tinh, engine **Unity** (URP 2D).
Nguồn sự thật về nội dung: `Son_Thuy_Final/Son_Thuy_Tong_Hop.md` (30 dòng) + `SON_THUY_Project_Proposal_and_Roadmap_v1.0.md` (44 KB).
Luật dự án: `AGENTS.md` ở root — đọc trước khi làm bất cứ gì.
Hiện trạng + risk register + backlog: `docs/PROJECT-BRIEF.md`.
**Bộ tài liệu thiết kế chi tiết (19 file, 2026-11-17): `docs/son-thuy/00-README.md`** — lộ trình 7 giai đoạn, kiến trúc Unity, cốt truyện 3 chương, gameplay/hệ thống, nghệ thuật, cân bằng hai phe, model/plugin/skill, risk register + nguồn dẫn, và 3 phụ lục (thoại thiên ân, bảng tên, kịch bản mở đầu). Đọc file 00 trước.
Quyết định thiết kế đã chốt: `docs/DECISIONS.md` (D-001 camera 3/4, D-002 art, D-003 pauldron,
D-004 **8 hướng sprite**, D-005 **flat cel 1 lớp shadow**, D-006 **góc chụp ref 30°**, D-007 **H = 340 px · PPU 154,5 · 17 frame/hướng**, D-008 **camera game phẳng · 30° là góc chụp ref**, D-009 **va chạm bằng `CharacterController`**, D-010 **va chạm 0,35 m ở chân**, D-011 **hitbox là cung quét `ArcHitbox`, loại trừ người tấn công**, D-012 **ba kênh vận tốc (input · impulse · scripted)**, D-013 **quái nhận knockback, kẹp 2,0 m**, D-014 **`Knockback` = m/s, người gửi quy đổi qua `KnockbackSpeed`**, D-015 **`EnemyBrain` là điểm mở rộng (13 hook)**, D-016 **DỪNG đường AI sinh sprite**, D-017 **quái đi vòng vật cản**, D-018 **HUD dựng lúc chạy, chụp bằng RenderTexture**).
**Bước vẽ tay sprite production (C) đang HOÃN** — chưa có người đảm nhận; sprite production **chưa bắt đầu** (D-006).

**Đã chốt:** project Unity đặt trong workspace này (`E:\Project\Son Thuy\SonThuy`), template **Universal 2D**.
**Art direction:** Hades style, sprite 2D vẽ tay/AI 2D. Ảnh semi-realistic (file 09, 10 trong bộ gốc) chỉ là moodboard.

---

## 2. Môi trường (đã cài, dùng lại được)

| Thành phần | Vị trí / trạng thái |
|---|---|
| Unity Editor | `D:\App\Unity\6000.6.9f1\Editor\Unity.exe` — **6000.6.9f1**, license Personal đã kích hoạt |
| Unity project | `E:\Project\Son Thuy\SonThuy` (URP 2D, `Packages/manifest.json` 56 dep, có `com.coplaydev.unity-mcp` + `com.unity.cloud.gltfast`) |
| MCP Unity bridge | stdio, `127.0.0.1:6400`; 49 tool `mcp__unity__*`. EditorPrefs `MCPForUnity.UseHttpTransport=false` đã set → mở Editor là bridge tự chạy |
| Blender | `D:\App\Blender\blender.exe` — **5.3.0**; cầu BlenderMCP ở `C:\Users\thang\.dsh\runtimes\blender-mcp` (socket 9876) |
| Python | `C:\Users\thang\AppData\Local\Programs\Python\Python312\python.exe` (có PIL, certifi) |
| API key | `C:\Users\thang\.dsh\secrets\vilao-api-key.txt`, `fal-api-key.txt` (nguồn gốc: `E:\Tài liệu\api deepseek.txt`) |
| Vilao MCP | connector `custom-vilao` (serverName `vilao`), 3 tool: `vilao_list_image_models`, `vilao_generate_image`, `vilao_edit_image`. Server: `C:\Users\thang\.dsh\runtimes\vilao-mcp\vilao_mcp_server.py`, sync bằng `Tools\images\deploy-vilao-mcp.cmd` |
| ComfyUI | Desktop 0.6.2, `D:\App\ComfyUI` — **chưa dùng**, `custom_nodes` rỗng |

### Cách khởi động phiên làm việc
```bash
# 1. Mở Unity project (bridge tự lên sau ~30 s)
"D:\App\Unity\6000.6.9f1\Editor\Unity.exe" -projectPath "E:\Project\Son Thuy\SonThuy"

# 2. Mở Blender kèm cầu (nếu cần 3D)
powershell -NoProfile -Command "Start-Process 'D:\App\Blender\blender.exe' -ArgumentList '\"E:\Project\Son Thuy\Art\3D\blend\sontinh_ai3d.blend\"','--python','C:\Users\thang\.dsh\runtimes\blender-mcp\start_bridge.py'"
```
Kiểm tra: resource `mcpforunity://instances` phải trả 1 instance; `blender_bridge status` → `blender_reachable: true`.

---

## 3. Đã làm xong

### 3.1 Kỹ thuật / hạ tầng
- **Sửa lỗi "unknown tool" của tool MCP** (race giữa admission của step và re-registration tool).
  Vá trong `resources\app.asar` của DeepSeek Harness (`dsh-tools/lib/index.js`, `toolSet.view` fallback theo tên), backup `app.asar.bak-racefix`. Chi tiết + rollback: `docs/unity/RACE-FIX.md`.
  ⚠️ **Nếu DSH cập nhật, bản vá mất** → lỗi `unknown tool` quay lại khi gọi nhiều tool MCP cùng lúc.
- **Pipeline Blender→Unity**: FBX export, chuẩn hoá scale, URP Lit, xoay 180°. Ghi ở `docs/unity/BLENDER-PIPELINE.md`.
- **Hạ tầng art**: `Art/Concepts/STYLE-LOCK.md` (style block + negative prompt), `docs/art/CANON.md` (palette hex, tỷ lệ, quy ước 2 phe), `docs/art/ART-PIPELINE.md` (pipeline 3D).

### 3.2 Asset đã sinh (có file thật)
| Loại | File | Ghi chú |
|---|---|---|
| Sơn Tinh (concept) | `Art/Concepts/raw/20261116-203822-son-tinh.jpg` … + `Char_SonTinh_Front.png` | sprite nền trong suốt, 673×957 |
| Thủy Tinh (concept) | `Art/Concepts/raw/20261116-203835-thuy-tinh.jpg` | chưa cắt nền thành sprite |
| Quái | `ThuyBinh_*`, `giao-long-single`, `ThuyXa` | Thủy Xà + Giao Long + Thủy Binh |
| Môi trường | `env-sontinh-shrine.jpg`, `env-thuytinh-palace.jpg` | 1376×768, dùng làm backdrop |
| Prop/icon | `prop-spear-teal-dragon.png`, `icons-blessings-3.png` | giáo + 3 icon ban phước |
| Sprite trong Unity | `SonThuy/Assets/Sprites/{Char_SonTinh_Front, Enemy_ThuyBinh, Enemy_ThuyXa, Boss_GiaoLong}.png` | đã cắt nền trong suốt |
| 3D — Thủy Binh | `Art/3D/raw/20261117-003638-thuybin-trellis.glb` → `Assets/Generated/AI3D/` | 12.512 vert / 15.600 tri, texture 1024 |
| 3D — Sơn Tinh (có giáo, lỗi) | `Art/3D/raw/20261117-005054-sontinh-trellis.glb` | giáo gãy → loại |
| 3D — Sơn Tinh thân | `Art/3D/raw/20261117-005643-sontinh-body-trellis.glb` + `Art/3D/blend/sontinh_ai3d.blend` | **7.646 vert / 9.430 tri, cao 2,2 m**, có trong Blender **và** Unity |
| **Ref 8 hướng** (không giáo) | `Art/Concepts/ref/8dir/` — 19 PNG: 8 `shaded_yaw000…315`, 8 `skel_yaw…` (COCO-18), 3 ảnh so tilt 25/30/35° | render B1, pitch **30°** (D-006), 1024², ortho 2,930766 — **ref hình học**, chưa phải sprite |
| **Ref 8 hướng** (có giáo) | `Art/Concepts/ref/8dir/v2_spear/` — 19 file + `aligned/` 16 file | bản có giáo; `_contact`/`_grip`/`_overlay` để kiểm điểm chạm bàn tay — **ref hình học** |

### 3.3 Scene Unity
- `Assets/Scenes/Encounter01.unity` — cảnh 2D: backdrop đền Sơn Tinh, camera ortho 4.2 pos (0.6, 2, −10), 4 sprite (Sơn Tinh, Thủy Binh, Thủy Xà, Giao Long) + script `PlayerMover` (đi ngang), `BackdropFit`.
- `Assets/Scenes/SonTinh3D_Test.unity` — cảnh 3D để xem mesh AI + blockout, camera `PreviewCamera`, 2 đèn, sàn.
- `Assets/Scenes/Arena_03.unity` **(P1)** — arena greybox top-down: sàn 20×14 m, 6 khối, 4 tường bao, 4 material URP/Unlit;
  player `PlayerMotor8Way` + `CameraRig3Quarter` (pitch 0 — D-008), va chạm `CharacterController` 0,35 m ở chân (D-009/D-010).
  Có trong Build Settings cùng `Encounter01`.
- `Assets/Generated/Imported/SonTinh_Blockout.fbx` + `Assets/Prefabs/Char_SonTinh_3D.prefab` (blockout 20 mesh / 2.091 vert, dựng bằng `Assets/Editor/SonTinhBuilder.cs`).

---

## 4. Việc còn lại (theo thứ tự ưu tiên)

### P0 — hoàn thiện nhân vật chính
1. **Giáo riêng**: sinh 3D từ `Art/Concepts/raw/20261116-220714-prop-spear-teal-dragon.png` bằng `Tools/models/fal_3d.py`, gắn vào tay phải trong `sontinh_ai3d.blend`, xuất lại GLB → Unity.
2. **Mặt còn mờ**: texture 2K (fal `fal-ai/trellis` với `texture_size: 2048`) hoặc dựng lại riêng phần đầu. Hiện mắt/chi tiết mặt không đọc được ở cận cảnh.

### P1 — ✅ XONG 2026-11-17 (movement · camera · arena · build · test)
- 8 hướng (`PlayerMotor8Way` + `Facing8`; `CharacterController` 0,35 m ở chân — D-009/D-010) · camera rig 3/4 pitch 0
  (`CameraRig3Quarter`, D-008) · arena `Arena_03` (sàn 20×14, 6 khối, 4 tường bao) · `BuildScript.BuildWindows` build được ·
  **107 test EditMode + 42 PlayMode** xanh (tính đến t47 — ảnh chụp 2026-11-17, sẽ trôi).
- **Chưa** làm: parallax backdrop — dời xuống P3. UI/HUD ✅ đã có ở P2 (HUD tối giản 2026-11-17, t47 — D-018).

### P2 — combat (ĐANG LÀM — ưu tiên hiện tại)
3. ✅ **Combo 3 đòn — XONG 2026-11-17**: frame data GDD §2.4 + §7.2 (`PlayerAttack`), hitbox cung `ArcHitbox.Query`
   (D-011 + đính chính attacker 2026-11-17), dummy HP 100; test **107 EditMode + 42 PlayMode** (tính đến t47).
3a. ✅ **Player nhận sát thương — XONG 2026-11-17**: `PlayerHealth` HP 100, i-frame 600 ms, hurtstun 0.25 s (speed 0 + ActionLocked), knockback qua impulse (D-009 bổ sung); DEATH khoá input 1.5 s / fade 1.0 s — chỉ cờ + log, UI để P3.
4. ✅ **Dash — XONG 2026-11-17**: 3,5 m / 0,18 s / 2 charge / hồi 1,2 s / i-frame 20–140 ms qua `PlayerHealth.StartInvulnerability`;
   huỷ được windup–recovery, **không** huỷ được hurtstun (D-012).
4a. ✅ **Skill Linh Khí Rồng — XONG 2026-11-17**: `PlayerSkill` + `SpearProjectile` — dmg 35 · cooldown 8 s (tính từ đầu cast) · bay 6 m @14 m/s · xuyên 3 mục tiêu (−25% mỗi mục tiêu sau) · cast 250 ms ×0,20 tốc độ · **không** i-frame · giáo về sau 1,2 s · huỷ: attack→skill từ 80 ms đầu swing, skill→dash từ 0 ms.
5. ◐ **ĐANG LÀM** — **3 archetype quái + AI state** (**Thủy Binh · Thủy Xạ · Thủy Xà**): **Thủy Binh ✅** AI **9 state**
   (Idle/Alert/Approach/Telegraph/Attack/Recover/Reposition/Stagger/Death), telegraph **0,50 s** đổi màu, reach **1,6 m** cung **60°**,
   **không đổi hướng sau telegraph**, cách giữ **1,4 m**, poise **1** → stagger **0,3 s** · **Thủy Xạ ✅** (`ThuyXaRangedBrain` — D-015):
   HP **26**, dmg **6**, **1,8 m/s**, telegraph **0,70 s**, vạch ngắm **8 m × 0,15 m** khoá **0,2 s** trước khi bắn, đạn **7 m/s** xuyên **0**,
   lùi **2,4 m/s** khi player **< 4 m**, **2 phát** rồi nghỉ **2,4 s**; **còn Thủy Xà** — đánh được trong `Arena_03`.
6. ✅ **HUD tối giản — XONG 2026-11-17 (t47)**: `PlayerHud` (asmdef `SonThuy.UI`, D-018) — thanh máu 3 ngưỡng màu, 2 chấm dash 18 px, thanh hồi skill `1 − cooldown/8 s`; **icon ban phước/nguyền rủa để P3**.

> **ĐỂ MỞ:** dash xuyên quái thường, không xuyên boss/elite (GDD §2.5) — chưa có quái. Skill còn 3 điểm mở: giáo là capsule placeholder, bảng huỷ đòn mới 2/5 ô, cast bị dash huỷ vẫn mất cooldown — xem `docs/DECISIONS.md` §Còn mở. Quái **đã** đi vòng được vật cản (D-017).

### P3 — nội dung
7. Sprite/anim quái (Thủy Xà, Giao Long đã có concept; **bước C đang hoãn**).
8. Phòng/môi trường Thủy cung (`env-thuytinh-palace.jpg`) + parallax backdrop 2D.
9. Âm thanh (chưa có gì) · build Windows kiểm tra hiệu năng.

### Quyết định đã chốt 2026-11-17 — chi tiết ở `docs/DECISIONS.md`
- **D-001 Camera: 3/4 top-down (Hades)**. Hệ quả: `Encounter01` (side-scroller) **chỉ là scaffold**, không phải hình dạng đích; `PlayerMover.cs` (chỉ trục X) phải làm lại 8 hướng; sprite gameplay vẽ hướng 3/4, không dùng front view.
- **D-002 Art: 2D cho gameplay, 3D cho hero shot / boss intro**. Mesh Trellis giữ nhưng ra khỏi đường găng gameplay → P0.1 (giáo riêng) hạ mức, chỉ cần cho hero shot.
- **D-003 Pauldron vai TRÁI**. Sprite V1 `Char_SonTinh_Front.png` vẽ sai vai → phải vẽ lại; 3D V2 đã đúng, không sửa.
- **D-004 8 hướng sprite**. Hệ quả: v0.1 có **48 bộ hướng** (6 diễn viên × 8); sheet `03_Goc_Nghiem_Thu.webp` mới có 4 hướng → thiếu 4 hướng chéo; model edit **không** pose-lock (`CONCEPT-TEST-05`), phải ControlNet openpose hoặc dựng pose từ mesh 3D.
- **D-005 Flat cel, 1 lớp shadow, viền đậm**. "Hades style" hiểu là bố cục/màu, không phải tô bóng nhiều lớp.
- **D-006 Pitch camera 3/4 = 30°**. Toàn bộ ref 8 hướng render ở pitch này (ortho 2,930766, khung 1024²); đổi pitch = render lại 16 ảnh. D-004 + D-005 **giữ nguyên**. Kèm quyết định **hoãn bước C (vẽ tay)** — chưa có người đảm nhận, **sprite production CHƯA bắt đầu**; hai bộ `ref/8dir/` chỉ là **ref hình học**.
- **D-007 H = 340 px · PPU 154,5 · 17 frame/hướng**. Nhân vật 2,20 m; camera ortho 7 ⇒ 1080p hiển thị **170 px**, 4K **340 px** ⇒ vẽ 340 px = gấp đôi 1080p, thu ½ không răng cưa. Ngân sách v0.1: idle 4 · đi 8 · trúng đòn 1 · chết 4 = **136 frame/diễn viên** ⇒ **816 frame**/6 diễn viên. Pivot **đáy-giữa**; combat để đợt sau (+3–5 frame/đòn/hướng).
- **D-008 Hai mặt phẳng — camera trong game PHẲNG (pitch 0, mặt phẳng XY, ortho size 7); 30° là góc chụp ref**. Cảm giác 3/4 đến từ **nét vẽ**, không do camera nghiêng; nghiêng thật sẽ bóp méo sprite theo `cos(pitch)` và phải chuyển sang mặt phẳng XZ. `CameraRig3Quarter.cs:22` đã là `pitch = 0`; D-006/D-007 **giữ nguyên**.

Bảng phân loại 10 ảnh gốc + Concepts + asset Unity: **`docs/art/REFERENCE-MANIFEST.md`** (tên file không nói nội dung).

Còn mở (chưa chặn): **người vẽ bước C** — px/PPU và số frame/hướng **đã chốt 2026-11-17 (D-007)**.

---

## 5. Bài học vận hành (đừng lặp lại)

- `bash` + `run_in_background` **hỏng** trên máy này (lỗi WSL `execvpe(/bin/bash)`); dùng `win_bash` cho tiến trình nền.
- `mcp__unity__*` có thể báo `unknown tool` khi gửi nhiều lệnh MCP cùng lúc **nếu bản vá asar không còn**; gọi tuần tự hoặc dùng `batch_execute`.
- `execute_code` của Unity dùng **CodeDom C# 6**: không `using` đầu file, phải fully-qualify, API obsolete cũng thành lỗi compile.
- `execute_code` **không tham chiếu được assembly của project** → gọi qua reflection (`AppDomain.CurrentDomain.GetAssemblies()` → `Assembly-CSharp-Editor`). Thêm file `.cs` phải `AssetDatabase.Refresh(ForceUpdate)` + `CompilationPipeline.RequestScriptCompilation()`.
- Project mặc định **URP 2D Renderer** ⇒ **đèn 3D bị bỏ qua**. Muốn chụp 3D phải tạm gán `Assets/Settings/Preview3D_URP.asset` cho `QualitySettings.renderPipeline` + `GraphicsSettings.defaultRenderPipeline`, chụp xong **trả lại `Assets/Settings/UniversalRP.asset`**.
- `blender_bridge run_python` chạy trên **main thread** của Blender: script dài/render sẽ chặn socket và làm Blender thoát. Gửi script ngắn; **không render EEVEE qua bridge** (crash 2 lần trên RX 580). Đánh giá hình ảnh bằng viewport Material Preview hoặc render trong Unity.
- Trellis không dựng nổi **vật mảnh chéo người** (cây giáo) → luôn tách vũ khí khỏi ảnh nguồn 3D.
- Ảnh nguồn cho image-to-3D: **1 vật thể, nền sáng trơn, vuông 1024**, chiếm ~880 px.
- API Vilao: base `https://api.vilao.ai/v1`, `Authorization: Bearer sk-...`; lỗi 402 hết tiền, 403 model chưa subscribe (prefix quyết định seller). Metadata `supports_edit` không đáng tin.
- fal: queue `https://queue.fal.run`, header `Authorization: Key <FAL_KEY>`; tải file từ `v3.fal.media` phải dùng certifi (Windows Python thiếu CA).

---

## 6. Chi phí đã tiêu

| Khoản | Số tiền |
|---|---|
| Vilao (ảnh 2D, 21 lượt) | **1.473đ** |
| fal.ai (3 lượt Trellis: Thủy Binh + Sơn Tinh V1 + V2) | ≈ **$0,08** |
| Blender, Unity, công cụ | 0đ |

Bộ model ảnh đang dùng: `vux2/gemini-nano-banana-2.1` (55đ, giữ canon, có edit) · `skm/gpt-image-2.6-flare` (148đ, nét, prop/quái) · `qsh/gemini-3.1-flash-lite-image` (20đ, nháp). **Loại:** `dw/xai/grok-imagine-image` (502 từ seller), `rk/pln/flux` (chất lượng kém).

---

## 7. Session mới nên mở mode nào

- **Mode khuyến nghị:** coding agent mặc định (không cần AgentTeams), permission **workspace-write** trên `E:\Project\Son Thuy`.
  Lý do: công việc còn lại là code C# + thao tác Unity/Blender qua MCP, không cần fan-out nhiều agent.
- Nếu muốn chạy **song song** art (Vilao/fal) và code (Unity) thì mới cần AgentTeams: 1 member `art`, 1 member `unity`.
- **Câu lệnh mở đầu gợi ý:**
  > Đọc `docs/HANDOFF.md`, `AGENTS.md`, `docs/art/CANON.md`. Kiểm tra Unity bridge + Blender bridge. Sau đó làm P0.1 (giáo riêng cho Sơn Tinh).
- **Skill phải gọi trước khi làm Unity** (theo AGENTS.md): `unity-cli` (cài/mở/build/test), `unity-mcp-orchestrator` (49 tool MCP), `2d-pixel-perfect` / `sprite-editor` (sprite), `urp-postprocessing` (shader/PP).

---

## 8. Ghi chú ngoài phạm vi

Repo `E:\Project\Agent-Team` (fork plugin `@nami/dsh-agent-teams`) là **dự án khác**, đã sửa xong BUG-030 (delete/halt) và verify E2E; backlog còn `t166` (F1–F4). Không liên quan Sơn Thủy.
