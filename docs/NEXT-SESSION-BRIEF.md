# Sơn Thủy — bàn giao cho session sau (2026-11-17)

**Đọc mục 0 trước.** Nếu bạn định mở Unity và viết code ngay, đọc mục 0 và mục 6 trước đã.

---

## 0. Phiên này là gì — và không là gì

**Mục đích:** Discovery. Nghiên cứu, chốt quyết định thiết kế, chuẩn bị tài liệu để người khác xây game.
**Không phải:** sản xuất game, không phải làm demo, không phải dựng art production.

**Kết quả thật của phiên:** ba thứ.
1. **Bộ tài liệu thiết kế** — GDD v0.1, 18 quyết định, risk register, backlog, art bible tham chiếu (mục 2).
2. **Bộ ref art hình học** — 8 hướng có giáo + skeleton COCO-18, render từ mesh 3D (mục 3).
3. **Một prototype kỹ thuật** — greybox, để trả lời vài câu hỏi kỹ thuật, KHÔNG phải game.

**Về prototype — đọc kỹ:** nó là **capsule và hộp màu**, không dùng một sprite nào đã có. Đó là chủ ý:
nó chỉ để chứng minh va chạm, camera, test, build, input chạy được. Nó **đã bị user bác** vì trông như
hộp di chuyển và vì được làm trước khi thiết kế chốt. Hệ quả cho bạn:

- **Đừng đánh giá dự án qua prototype.** Nó không đại diện cho hình ảnh, cảm giác, hay phạm vi game.
- **Đừng nâng cấp nó thành sản phẩm.** Muốn có bản chơi thật thì phải qua bước art (mục 3) trước.
- Giữ nó như **harness kỹ thuật**: nơi chạy test, nơi kiểm một thay đổi cơ chế. Nếu nó cản trở, bỏ được.

---

## 1. Thứ tự đọc

| # | File | Vì sao |
|---|---|---|
| 1 | `AGENTS.md` | Luật dự án + skill phải gọi trước khi làm Unity |
| 2 | `docs/NEXT-SESSION-BRIEF.md` | File này |
| 3 | `docs/HANDOFF.md` | Trạng thái + việc tiếp theo |
| 4 | `docs/DECISIONS.md` | D-001..D-018, mỗi quyết định kèm lý do — đừng đảo lại nếu không có bằng chứng mới |
| 5 | `docs/GDD-v0.1.md` | Thiết kế chi tiết: vòng lặp, player kit, quái, ban phước, số liệu |
| 6 | `docs/PROJECT-BRIEF.md` | Risk register R-01..R-13 + backlog P0..P4 |
| 7 | `docs/art/REFERENCE-MANIFEST.md` | **Bắt buộc trước khi dùng bất kỳ asset nào** — tên file nằm trong `Son_Thuy_Final/` là tên kiến trúc cũ, không mô tả nội dung |

Còn lại đọc khi cần: `docs/art/CANON.md` (canon nhân vật), `docs/art/DIRECTIONS.md` (đường đi của art + chi phí),
`docs/art/FACING-REFERENCE.md` (bảng phụ kiện 8 hướng cho artist), `docs/CONSISTENCY-REVIEW.md` (biên bản rà soát chéo),
`docs/unity/*` (môi trường, patch race, pipeline Blender).

---

## 2. Bản đồ tài liệu (số dòng thật, 2026-11-17)

| File | Dòng | Nội dung | Mức tin cậy |
|---|---|---|---|
| `docs/GDD-v0.1.md` | 612 | 8 mục: core loop · player kit · 5 kẻ địch · 10 ban phước/4 nguyền rủa/5 hồn tinh · nhịp phòng · thắng-thua · bảng số liệu · giả định | Cao — nhưng **chưa được người duyệt** (R-10) |
| `docs/DECISIONS.md` | 401 | D-001..D-018 + mục Còn mở | Cao — là biên bản, mỗi cái có lý do |
| `docs/PROJECT-BRIEF.md` | 194 | Kiến trúc module + R-01..R-13 + P0..P4 | Cao về rủi ro; số liệu repo là ảnh chụp, sẽ trôi |
| `docs/CONSISTENCY-REVIEW.md` | 214 | 24 mâu thuẫn đã tìm + trạng thái đóng từng mục | Cao — dùng để biết cái gì đã hết mâu thuẫn |
| `docs/HANDOFF.md` | 175 | Trạng thái, môi trường, đường dẫn, bài học | Cao |
| `docs/art/DIRECTIONS.md` | 444 | 3 phương án tạo sprite 8 hướng, đo thật trên máy, chi phí, cổng G0..G5 | Cao — đây là tài liệu quan trọng nhất cho bước art |
| `docs/art/FACING-REFERENCE.md` | 159 | Phụ kiện nào lộ/che ở từng hướng, toạ độ đo từ ảnh ref | Cao — dùng làm brief cho artist |
| `docs/art/REFERENCE-MANIFEST.md` | 108 | 10 ảnh gốc thật sự là gì + asset trong Unity + khoảng trống | Cao |
| `docs/art/CANON.md` | 104 | Canon nhân vật: pauldron vai TRÁI, giáo tay PHẢI, 6 vũ khí | Cao |
| `docs/PLAY-GUIDE.md` | 62 | Cách chạy prototype + phím | Chỉ dùng cho harness |

---

## 3. Nghệ thuật: cái gì thật sự có, cái gì không

**Có — nhưng không phải sprite:**
- `Son_Thuy_Final/` 10 ảnh: 01/02 poster phe, 03/04 turnaround 6 pose (Sơn Tinh / Thủy Tinh), 05/06 bảng đầu 6 góc, 07 giáo + zoom, 08 bộ 6 vũ khí, 09/10 moodboard semi-realistic. **Tên file là tên kiến trúc cũ** — tra manifest.
- `Art/Concepts/raw/` 37 ảnh concept + sidecar; `Art/Concepts/ref/poses/` 6 crop pose.
- `Art/Concepts/ref/8dir/` 19 PNG 1024²: 8 hướng shaded + 8 skeleton COCO-18 + 3 ảnh so pitch (từ mesh, Workbench).
- `Art/Concepts/ref/8dir/v2_spear/` 20 file: 8 hướng **có giáo** + 8 bản aligned (đáy 960, tâm x 512) + contact/overlay/grip.
- `Art/Concepts/ref/8dir/cn/` 8 ảnh AI nháp + contact — **không canon**, giữ làm bằng chứng kỹ thuật (D-016).

**Không có:**
- **Không có sprite production.** 0 frame nào vẽ tay cho gameplay.
- Khối lượng cần: 6 diễn viên × 8 hướng × 17 frame = **816 frame**, ở H = 340 px, PPU 154,5 (D-007).
- Ước 10–20 phút/frame ⇒ **136–272 giờ artist**. Đây là biến số lớn nhất còn lại của dự án.
- **Người vẽ: chưa có.** Bước C trong DIRECTIONS bị HOÃN theo quyết định của user — không tự đẩy.

**Cạm bẫy art đã gặp, đừng lặp:** `Assets/Sprites/Char_SonTinh_Front.png` là bản **lật ngang** — pauldron sang vai phải,
giáo sang tay trái, tức sai cả hai so với canon (D-003). Đừng dùng nó làm ref. Tương tự: `Enemy_ThuyXa.png` là **Thủy Xà (rắn)**,
không phải quái bắn xa; quái bắn xa trong GDD (`enemy_thuy_xa_ranged`) chưa có asset.

---

## 4. Kỹ thuật: 12 phát hiện không được quên

1. **URP Renderer2D không vẽ mesh 3D với material `URP/Lit`.** Phải `URP/Unlit`. Bằng chứng: ảnh pipeline shipped + Unlit và ảnh pipeline 3D + Unlit **byte-identical** ⇒ không cần đổi render pipeline, chỉ đổi material. Đây là lý do greybox ban đầu trông như một khối phẳng.
2. **asmdef không thể reference `Assembly-CSharp`** (assembly định nghĩa sẵn). Muốn test được code gameplay thì phải tách assembly riêng — hiện có 7: `SonThuy.Player`, `.Combat`, `.Actors`, `.UI`, `.Game`, `SonThuy.Tests.EditMode`, `.PlayMode`.
3. **Camera trong game phẳng, pitch 0, mặt phẳng XY** (D-008) — cảm giác 3/4 do nét vẽ, không do nghiêng camera. Góc **30° là góc chụp ref từ mesh 3D** (D-006). Nhầm hai thứ này là dựng sai hệ toạ độ: GDD từng ghi XZ, đã sửa thành XY.
4. **Sprite: H = 340 px cho nhân vật 2,20 m ⇒ PPU 154,5; 17 frame/hướng** (idle 4 · đi 8 · trúng 1 · chết 4) — D-007. Cắt ref thì **đo theo alpha bbox**, không dùng hằng số tỷ lệ.
5. **Mesh 3D không có rig**: `Art/3D/blend/sontinh_ai3d.blend` có 7.646 vert, 0 vertex group, không armature ⇒ chỉ xoay được A-pose. Muốn animation thì phải rig trước (chưa làm).
6. **ControlNet chạy được**, nhưng chỉ bằng cờ `--backend diffusion=cpu` (đẩy unet sang CPU). Nguyên nhân chết cũ là `sd-cli.exe` SIGSEGV `EXIT=139` ngay bước denoise đầu, không phải thiếu VRAM hay thiếu preprocessor. Chất lượng lệch canon ⇒ D-016 dừng đường AI cho v0.1.
7. **Di chuyển bằng `CharacterController.Move`**, không ghi `transform.position` (D-009 — ghi trực tiếp thì xuyên khối và rơi khỏi sàn; đã đo).
8. **Va chạm ở CHÂN, không ở thân**: radius 0,35 · height 0,70 · center (0,0,0) · `transform.position` = điểm chân · mesh placeholder lệch +1 m trong child `Visual` (D-010). Thân trên **được phép** chồng lên footprint của khối — bình thường với top-down.
9. **Hitbox là cung quét `ArcHitbox.Query`, không phải `Collider2D` trigger** (D-011). Mọi nơi gọi cung **phải truyền `attacker`**, nếu không actor tự đánh mình — bug này đã xảy ra thật.
10. **Knockback = m/s, không phải mét** (D-014). Người gửi quy đổi bằng `KnockbackSpeed.FromMetres(metres, damping)`; toàn repo còn đúng **một** `Mathf.Sqrt`. Quái nhận knockback, kẹp 2,0 m (D-013).
11. **Ba kênh vận tốc** (D-012): input · impulse (tắt dần theo `impulseDamping` 40) · scripted (dash, tiêu theo quãng nên đúng 3,5 m bất kể frame time).
12. **`EnemyBrain` là điểm mở rộng** (D-015): 13 hook `protected virtual`; quái tự phát hiện bị chặn bằng số đo và đi vòng theo mặt khối (D-017). Thêm archetype mới = kế thừa, không sửa base.

---

## 5. Mười tám quyết định đã chốt

| ID | Nội dung | Ghi chú |
|---|---|---|
| D-001 | Camera 3/4 top-down kiểu Hades | scene side-scroller cũ chỉ là scaffold |
| D-002 | Gameplay 2D, 3D chỉ cho hero shot / boss intro | |
| D-003 | Pauldron vai TRÁI, giáo tay PHẢI | sprite V1 bị lật ⇒ không dùng |
| D-004 | 8 hướng sprite ngay từ đầu, không flip | 48 bộ hướng cho 6 diễn viên |
| D-005 | Flat cel 1 lớp shadow, viền đậm | "Hades style" = bố cục/màu, không phải shade nhiều lớp |
| D-006 | Góc chụp ref = 30° | góc của máy render ref, không phải camera game |
| D-007 | H = 340 px · PPU 154,5 · 17 frame/hướng | 816 frame tổng |
| D-008 | Camera game orthographic pitch 0, mặt phẳng XY | cảm giác 3/4 do nét vẽ |
| D-009 | `CharacterController.Move` thay vì ghi transform | |
| D-010 | Va chạm ở chân, r 0,35 m | mesh lệch +1 m trong child Visual |
| D-011 | Hitbox = cung quét, phải loại trừ attacker | |
| D-012 | Ba kênh vận tốc: input · impulse · scripted | |
| D-013 | Quái nhận knockback, kẹp 2,0 m | |
| D-014 | `Knockback` = m/s, một helper quy đổi | |
| D-015 | `EnemyBrain` là extension point | 13 hook |
| D-016 | DỪNG đường AI sinh sprite cho v0.1 | quyết định của user |
| D-017 | Quái đi vòng vật cản | đo bằng số, không bằng cảm giác |
| D-018 | HUD dựng lúc chạy, `ScreenSpaceCamera` | Overlay không render vào RenderTexture |

---

## 6. Câu hỏi chặn — chỉ user hoặc leader trả lời được

**Đây là lý do phiên này dừng. Không có câu trả lời thì mọi việc code tiếp theo đều là đoán.**

1. **Ai vẽ sprite?** Người dùng tự vẽ · artist thuê · hay chưa ai. Cần 136–272 giờ cho 816 frame. Không có câu trả lời này thì không có bản chơi thật.
2. **Một lượt chơi dài bao nhiêu?** GDD đang giả định ~4:20/phòng. Con số này quyết định số phòng, số quái, nhịp thưởng.
3. **Thắng và thua nghĩa là gì?** GDD mới có "HP = 0 thì màn hình Death". Chưa có đích đến, chưa có meta progression.
4. **Phạm vi v0.1?** Bao nhiêu phòng, bao nhiêu boss, có meta layer hay không.
5. **Giữ prototype kỹ thuật hay bỏ?** Nếu bỏ thì mất nơi chạy 154 test; nếu giữ thì phải cấm nó bị coi là sản phẩm.

---

## 7. Trạng thái repo — những gì đang dở

- **Git: 1 commit duy nhất `45ea537`.** Toàn bộ source còn untracked (R-01). Đây là rủi ro lớn nhất và đã treo suốt phiên. `.gitattributes` đã có LFS cho png/psd/fbx/glb/jpg/webp… nhưng **LFS chưa hiệu lực** vì chưa commit.
- **`Arena_03.unity` đang ở trạng thái CHƯA KIỂM:** đã sửa sàn 20 → 26 m, dời khối, bật clamp camera, và test constants đã đổi theo (`Tests/EditMode/ArenaSceneTests.cs:39` `ArenaWidth = 26f`) — nhưng **test suite chưa được chạy lại** sau thay đổi đó (task bị huỷ giữa lúc làm). Muốn biết đúng/sai thì chạy đúng một lệnh ở mục 8, đừng tin tài liệu này.
- `.agent-teams/`, `.tmp-tpl/` đã được thêm vào `.gitignore` nhưng chưa commit.
- **Package phụ thuộc đường dẫn tuyệt đối ngoài repo** (R-02): `Packages/manifest.json:3` trỏ `file:C:/Users/thang/.dsh/runtimes/unity-mcp/MCPForUnity`. Máy khác clone repo sẽ không mở được project.
- Bản patch chống race của DSH sẽ bị ghi đè mỗi lần update (R-03).

---

## 8. Chạy và kiểm (khi thật sự cần)

```
# Test (mỗi lần chỉ 1 tiến trình Unity batchmode)
Unity.exe -projectPath "E:\Project\Son Thuy\SonThuy" -batchmode -quit \
  -runTests -testPlatform EditMode -testResults <out.xml> -logFile <out.log>

# Build
Unity.exe -projectPath "E:\Project\Son Thuy\SonThuy" -batchmode -quit \
  -executeMethod BuildScript.BuildWindows -logFile <out.log>
```

- Build script luôn mở `Assets/Scenes/Arena_03.unity` (`BuildScript.PlayableScenePath`), **bỏ qua thứ tự Build Settings** — vì index 0 là Encounter01 và bản build đầu tiên đã mở sai scene.
- Prototype: `C:/Users/thang/AppData/Local/Temp/sonthuy-play/SonThuy.exe` (đi 8 hướng, J/chuột trái đánh, Space/Shift dash, K/chuột phải skill, Esc pause). Đây là harness, không phải game.
- Test hiện có: **107 EditMode + 47 PlayMode** (con số này là trước thay đổi sàn 26 m ở mục 7).

---

## 9. Bài học môi trường (máy này)

- **`bash` tool hỏng** (`WSL ... execvpe(/bin/bash) failed`). Dùng `win_bash` cho mọi lệnh shell.
- **Chỉ một tiến trình Unity batchmode** một lúc. Chạy hai cái là tranh lock project.
- `git status --porcelain` đếm 9 dòng = 9 **đối tượng cấp đầu** (Art/, SonThuy/, docs/…), không phải 9 file.
- Scene YAML tham chiếu component bằng **GUID**, nên `grep` theo tên script ra 0 hit — phải grep theo GUID trong file `.meta`.
- Trong batchmode, Input System nuốt key event nếu cửa sổ không focus ⇒ test PlayMode phải override lớp đọc input (các component đều có `protected virtual bool …Pressed` để làm việc này).
- Chụp cửa sổ game: `PrintWindow` (chụp được cả cửa sổ không foreground). `ScreenCapture` trong batchmode trả `CAPTURE_FAILED reason=null-texture`.
- Đọc kích thước/ghép ảnh: dùng Python kèm sẵn của harness (`load_workspace_dependencies().python`), Pillow có sẵn. Máy không có lệnh `file`.

---

## 10. Những chỗ phiên này làm sai — để khỏi lặp

1. **Tin tên file thay vì mở ảnh.** Kết luận "10 ảnh là render kiến trúc" là sai; nội dung thật là art bible nhân vật. Đã sửa R-05, nhưng bài học: mọi kết luận về asset phải mở asset ra xem.
2. **Đặt cổng nghiệm thu bất khả.** Có lúc yêu cầu "mũi cao hơn vai 60–100 px ở MỌI hướng" — bất khả về hình học (spread 89,7 px > cửa sổ 40 px). Cổng phải kiểm bằng số học trước khi giao.
3. **Đẩy build/demo khi thiết kế chưa chốt.** Đây là lý do phiên này bị dừng. Prototype không có art thì không chứng minh được gì về game, và còn tạo cảm giác sai về sản phẩm.
4. **Tiêu chí nghiệm thu vô nghĩa.** "PNG > 20 KB mới là ảnh thật" — màu phẳng nén tốt nên ảnh thật vẫn nhỏ. Bằng chứng đúng là số đo + mắt người.
5. **Brief ghi số sai.** Đã hai lần: "3 đòn = 220 ms" (thật 300), "4 đòn 12 thì chết" (thật 3 đòn vì combo 12/12/20 > 40 HP). Member bắt được cả hai. Số trong brief phải chép từ GDD, không tính nhẩm.

---

## 11. Nếu được hỏi "giờ làm gì"

**Không code.** Trả lời đúng là: chờ mục 6 có câu trả lời.
Việc không cần chờ ai, và đáng làm trước:

1. **Commit baseline** (P0-1) — đóng R-01. Chưa commit thì mọi thứ khác đều có thể mất.
2. **Chạy lại test suite** để đóng trạng thái chưa kiểm của `Arena_03` (mục 7).
3. **Chốt người vẽ sprite** rồi mới mở pipeline art (DIRECTIONS §cổng G0–G5).
4. Đọc GDD và **duyệt hoặc sửa** — hiện GDD do một member viết, chưa có người duyệt (R-10).
