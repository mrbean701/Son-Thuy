# SƠN THỦY — Project Master Document v1.1

> **Đây là bản lưu trong repo của tài liệu `SON_THUY_Project_Master_Document_v1.1.md` (27/11/2026).**
> Nội dung gốc giữ nguyên từ dấu `---` bên dưới. Phần ERRATA phía trên do phiên 2026-11-27 thêm vào để
> tài liệu không mâu thuẫn với repo. **Khi errata và thân tài liệu nói khác nhau thì errata thắng**;
> nhưng cả hai đều thua `docs/DECISIONS.md` (biên bản quyết định có lý do + bằng chứng) và thua code thật.

## ERRATA 2026-11-27 — đọc trước khi dùng tài liệu này

| # | Tài liệu gốc nói | Thực tế trong repo | Nguồn |
|---|---|---|---|
| E-1 | "Nội dung repository chưa được kiểm tra đầy đủ" (dòng 10, ghi chú dòng 1065) — coi Phase 0 là việc P0 | Phase 0 đã làm: audit ở `docs/PROJECT-BRIEF.md` (R-01…R-13), 24 mâu thuẫn đã rà trong `docs/CONSISTENCY-REVIEW.md` | 2 file đó |
| E-2 | "10 file ảnh không được đính kèm… cần đưa vào repository" (§2.5, D-12) | Đã track từ commit `45ea537` (`Son_Thuy_Final/`, 12 file) và đã phân loại trong `docs/art/REFERENCE-MANIFEST.md` | `git ls-files Son_Thuy_Final` |
| E-3 | §3: 8 điểm "chưa đủ thông tin trong tài liệu gốc" | `docs/GDD-v0.1.md` (612 dòng) đã trả lời phần lớn: 5 quái / 10 Ban Phước / 4 Nguyền Rủa / 5 Hồn Tinh — **nhưng chưa được user duyệt** (R-10) | GDD-v0.1 |
| E-4 | §15 tự đánh số **D-01…D-14** | Repo dùng **D-001…D-018** đã chốt kèm lý do. Hai namespace trùng hình thức ⇒ map bằng bảng dưới, **không** mở lại quyết định đã chốt | `docs/DECISIONS.md` |
| E-5 | §5.2 dòng 194: "Cần xác nhận bằng prototype: **độ nghiêng camera**" | **Đã chốt D-008**: camera trong game PHẲNG, pitch 0, mặt phẳng XY; 30° (D-006) chỉ là góc chụp ref từ mesh. Nghiêng camera thật sẽ bóp méo sprite theo cos(pitch) | D-006/D-008 |
| E-6 | §9.2 "chốt canvas/pivot/PPU/frame rate sau PoC" | **Đã chốt D-007**: H = 340 px · PPU 154,5 · 17 frame/hướng ⇒ 816 frame cho 6 diễn viên | D-007 |
| E-7 | §5.1 "Unity 6.3 LTS" | Project pin **6000.6.9f1** (`SonThuy/ProjectSettings/ProjectVersion.txt`). Không đổi version giữa dự án — sửa tài liệu, không sửa project | ProjectVersion.txt |
| E-8 | D-08 "DSH có hỗ trợ remote MCP/OAuth không?" | Host có connector streamable-HTTP + OAuth. `mcp.higgsfield.ai/mcp` và `bridge.higgsfield.ai/mcp` trả **401** (server sống, cần auth) ⇒ transport không phải rào cản, **nhưng chưa nối** | đo 2026-11-27 |
| E-9 | D-12/D-13 còn mở | D-12 **đóng** (E-2). D-13 ComfyUI **hoãn** theo D-016 (ControlNet 196–233 s/ảnh, canon pauldron 0/8) | D-016 |
| E-10 | §14 phát hành/thương mại | Vẫn mở. Thêm một rủi ro cụ thể: `09_Ban_Ve_Mat_Bang.webp` còn watermark "Meta AI" ⇒ không dùng cho bản thương mại | REFERENCE-MANIFEST |

### Map D-01…D-14 (§15 của tài liệu gốc) → trạng thái thật

| Doc | Nội dung | Trạng thái thật |
|---|---|---|
| D-01 | Hai phe vận hành thế nào | v0.1 chỉ Sơn Tinh, Thủy Tinh để sau (phạm vi khoá ở PROJECT-BRIEF §3). Cơ chế đổi phe vẫn **mở** |
| D-02 | Sơn Tinh cầm giáo hay rìu | **Đã tách**: giáo = vũ khí nhân vật chơi được (tay PHẢI); rìu = của Sơn Tinh deity/boss — `docs/art/CANON.md` |
| D-03 | Render approach cuối | **Đã chốt**: URP 2D + camera phẳng (D-001/D-002/D-008) |
| D-04 | Môi trường có cần 3D | **Đã chốt**: gameplay 2D; 3D chỉ hero shot / boss intro / blockout (D-002) |
| D-05 | Nền tảng phát hành | PC trước, Steam là ứng viên — **chưa chốt cửa hàng** |
| D-06 | Quy mô cuối | Indie thương mại; phạm vi v0.1 đã khoá |
| D-07 | Quy tắc tài nguyên khi chết | Có bản nháp trong GDD (Hồn Tinh) — **cần user duyệt** (R-10) |
| D-08 | DSH MCP compatibility | **Đã trả lời một phần** (E-8): transport + OAuth có; chưa chạy PoC Higgsfield |
| D-09 | Higgsfield Starter entitlement | **Mở** — cần đăng nhập tài khoản xác nhận FLUX.2 Pro/Unlimited |
| D-10 | Model catalog theo từng bề mặt | **Mở** — phải đọc catalog thật của từng bề mặt |
| D-11 | Audio workflow | **Mở** — repo hiện 0 file audio; nên test TTS tiếng Việt trước |
| D-12 | 10 ảnh reference ở đâu | **ĐÓNG** |
| D-13 | Mức dùng ComfyUI | **HOÃN** (D-016) |
| D-14 | Quy chuẩn asset runtime | **ĐÓNG** cho sprite (D-007) và va chạm (D-010); poly budget / rig convention còn mở |

### Phần tài liệu gốc vẫn đúng, nên giữ

Tách đúng 3 bề mặt Higgsfield (MCP / Blender Bridge / API) và 3 bề mặt billing; cấm dùng video Genjutsu làm animation gameplay; đòi `asset_manifest.json` có provenance; §16 từ chối báo cáo tự đánh giá của Worker.

---

# SƠN THỦY — PROJECT MASTER DOCUMENT

**Phiên bản:** 1.1  
**Ngày cập nhật:** 27/11/2026  
**Nền tảng engine đã chọn:** Unity  
**Định hướng:** Action Roguelike/Roguelite 2.5D lấy cảm hứng từ Hades, dựa trên truyền thuyết Sơn Tinh – Thủy Tinh  
**Repository:** https://github.com/mrbean701/Son-Thuy  
**Tài liệu đầu vào:** `Son_Thuy_Tong_Hop.md` (chốt ngày 12/11/2026), Project Proposal v1.0 và các quyết định bổ sung về Unity, DSH Agent Teams, Higgsfield, Blender, MCP và pipeline AI creative production.

> **Trạng thái tài liệu:** Đây là bản tổng hợp định hướng và đề xuất. Chưa phải GDD cuối cùng, cũng chưa phải báo cáo audit source code. Nội dung repository chưa được kiểm tra đầy đủ đến cấp scene, prefab, script, package và build; vì vậy không giả định những hệ thống được đề xuất dưới đây đã tồn tại.

---

## 0. Cách đọc tài liệu

Các nội dung được đánh dấu theo ba trạng thái:

- **ĐÃ CHỐT:** Có trong tài liệu thiết kế gốc hoặc được người dùng xác nhận trực tiếp.
- **ĐỀ XUẤT:** Phương án kỹ thuật/sản xuất được khuyến nghị để phát triển dự án.
- **CẦN XÁC NHẬN:** Quyết định chưa được chốt hoặc cần kiểm tra bằng source, thử nghiệm, báo giá hay điều khoản cấp phép.

Không coi các model, MCP, giá API hoặc package bên ngoài là thành phần đã cài đặt chỉ vì chúng được nêu trong tài liệu này.

## Lịch sử phiên bản

| Phiên bản | Ngày | Thay đổi chính |
|---|---|---|
| 1.0 | 15/11/2026 | Tổng hợp đề xuất sản phẩm, Unity, AI asset strategy, DSH và roadmap ban đầu |
| 1.1 | 27/11/2026 | Chốt Higgsfield làm creative platform; coding models đảm nhiệm code game; Blender là nơi hoàn thiện 3D; cập nhật MCP/API, credit, Genjutsu và asset handoff |

# 1. Tóm tắt điều hành

## 1.1. Tầm nhìn sản phẩm

**SƠN THỦY** là game hành động góc nhìn top-down/isometric 2.5D, mỹ thuật vẽ tay, lấy cảm hứng từ Hades nhưng xây dựng bản sắc riêng từ thần thoại Việt Nam. Người chơi bước vào các khu vực chiến đấu, đánh bại quái vật, lựa chọn Ban Phước và chấp nhận Nguyền Rủa, đối đầu Boss, sau đó quay về bản doanh để dùng Hồn Tinh nâng cấp vĩnh viễn.

## 1.2. Quyết định chiến lược

1. **Unity là engine chính thức.** Không phát triển song song Godot và Unity.
2. **Ưu tiên PC trước.** Steam là kênh thương mại ứng viên; chưa chốt độc quyền Steam hay phát hành đa cửa hàng.
3. **Định hướng hình ảnh:** game 2.5D, ưu tiên nhân vật/đối thủ 2D vẽ tay và môi trường phân lớp chiều sâu. Có thể dùng 3D cho props, công trình, địa hình hoặc asset phù hợp; không chuyển toàn bộ game sang 3D nếu chưa có quyết định thiết kế mới.
4. **DSH là trung tâm điều phối.** Master coding agent quản lý GDD, kiến trúc, backlog, routing, tích hợp, chất lượng và nghiệm thu.
5. **Higgsfield là nền tảng Design & Creative Production chính.** Dùng cho image/video và các tác vụ creative được tài khoản/công cụ hỗ trợ; Higgsfield là platform chứa nhiều model/công cụ, không phải một model đơn lẻ và không thay thế coding agent.
6. **Coding models phụ trách Software Engineering.** Toàn bộ code Unity/C#, gameplay, systems, editor tooling, debugging, testing, build và technical documentation do coding models trong DSH đảm nhiệm.
7. **Blender là nơi hoàn thiện asset 3D.** Modeling cleanup, topology, UV, texture, material, baking, rigging, animation và export được thực hiện ở Blender khi phù hợp. Unity nhận asset đã duyệt để tích hợp và vận hành.
8. **Unity MCP là cầu nối cho Unity Editor.** Higgsfield có hai đường tích hợp cần phân biệt: Higgsfield MCP cho generation và Higgsfield Blender Bridge cho thao tác với Blender add-on/scene đang mở.
9. **ComfyUI là công cụ bổ sung, không phải phụ thuộc bắt buộc.** Chỉ đưa vào khi cần workflow local/advanced, custom nodes, ControlNet/LoRA, batch hoặc xử lý mà Higgsfield chưa đáp ứng.
10. **Không khóa kiến trúc vào một model.** Chọn model theo task và catalog thực tế trên từng bề mặt: web, Blender plugin, MCP hay API. FLUX.2 Pro là một lựa chọn hình ảnh mà người dùng ghi nhận có trong gói Starter; không mặc định model này có trong Blender dropdown hoặc API catalog.
11. **Không mở rộng nội dung trước khi có combat prototype và vertical slice chơi được.**

## 1.3. Quyết định vai trò AI mới — đã chốt ngày 27/11/2026

| Thành phần | Vai trò chính | Không chịu trách nhiệm thay cho |
|---|---|---|
| DSH Master Coding Agent | Điều phối dự án, phân tích yêu cầu, GDD logic, architecture, task routing, review và nghiệm thu | Không tự tạo toàn bộ media asset |
| Coding Models/Workers | Unity C#, gameplay, combat, AI logic, systems, tools, test, debugging, build | Không tự ý thay đổi Art Bible hoặc asset đã duyệt |
| Higgsfield Platform | Image/video/creative generation, character/reference work và các tính năng audio/voice được hỗ trợ | Không thay thế lập trình game hoặc quyết định gameplay |
| Higgsfield Blender Plugin/Bridge | Tạo nội dung và thao tác trong Blender theo chức năng plugin/Bridge | Không đảm bảo asset tự động đạt chuẩn game-ready |
| Blender | Hoàn thiện mesh, UV, texture, materials, rig/animation, baking và export | Không thay thế Unity runtime/render pipeline |
| Unity + Unity MCP | Tích hợp asset, prefab, scene, URP material, Animator, VFX, test và build | Không phải nơi bắt buộc phải tô lại texture từ đầu |

**Nguyên tắc quan trọng:** Higgsfield là creative platform/toolchain. DSH vẫn cần một Agent/Worker có khả năng hiểu brief, chuẩn hóa prompt, đưa reference, kiểm soát credit và đánh giá đầu ra. Không coi Higgsfield là một autonomous game designer hoặc coding agent.

## 1.4. Mục tiêu sản phẩm đầu tiên

Tạo một **Playable Vertical Slice v0.1**: một nhân vật/phe, một vũ khí chính, một khu vực, một chuỗi phòng, một Boss, hệ thống Ban Phước/Nguyền Rủa cơ bản, vòng lặp chết–về bản doanh–nâng cấp–chơi lại. Chất lượng của vertical slice là cơ sở để quyết định mở rộng nội dung và ngân sách.

# 2. Thiết kế gốc đã chốt

Nguồn: `Son_Thuy_Tong_Hop.md`, ngày 12/11/2026.

## 2.1. Tổng quan

| Thuộc tính | Nội dung gốc |
|---|---|
| Tên tạm | SƠN THỦY |
| Thể loại | Roguelike hành động 2.5D |
| Góc nhìn | Từ trên xéo xuống, tham chiếu Hades |
| Art direction | Vẽ tay 2D, viền đậm, màu rực, biểu cảm mạnh |
| Bối cảnh | Sơn Tinh và Thủy Tinh là các biểu tượng thiên nhiên khổng lồ |
| Core loop | Vào ngục → đánh phòng → Ban Phước + Nguyền Rủa → Boss → chết → về bản doanh → nâng Hồn Tinh vĩnh viễn |

## 2.2. Nhân vật chính và hai phe

**Một nhân vật chính, hai phe — đã chốt trong tài liệu gốc.**

- Dáng/mặt chuẩn lấy từ ảnh tham chiếu phe Sơn Tinh: cao, ngực trần cơ bắp, vai rộng, tóc đen búi cao, trâm vàng.
- **Phe Sơn Tinh:** giáo một mũi duy nhất; cán gỗ dài thẳng; lưỡi hình lá đồng, khắc zigzag và vòng tròn đồng tâm; linh khí rồng màu teal.
- **Phe Thủy Tinh:** đinh ba lính nhỏ, đơn giản; ba mũi ngắn thẳng; cán gỗ, đồng thau.

## 2.3. Thiết kế hai vị thần

- **Sơn Tinh:** ngực trần sáu múi, giáp vai phẳng không nhô, họa tiết zigzag và dải nổi, rìu có mép trơn bạc.
- **Thủy Tinh:** khuôn mặt trẻ, ranh mãnh; tóc ướt tím đen; giáp lamellar xanh đen viền đồng.

## 2.4. Vũ khí và Ban Phước

- Giáo đồng có linh khí rồng.
- Bộ vũ khí dự kiến: Rìu dung nham, Kiếm ngọc, Búa sấm, Giáo rồng, Dao lửa, Khiên núi.
- Ban Phước lấy cảm hứng từ truyện cổ tích Việt Nam, sử dụng họa tiết trống đồng.

## 2.5. Asset tham chiếu

Tài liệu gốc ghi nhận **10 file ảnh đã chốt**. Tuy nhiên, 10 file ảnh không được đính kèm trực tiếp trong bản Markdown nguồn mà tôi đã đọc. Cần đưa chúng vào repository hoặc thư mục reference có versioning để Agent có thể truy cập.

## 2.6. Next steps ban đầu

- Vẽ sprite.
- Tạo vũ khí.
- Tạo tileset.
- Viết GDD chi tiết.
- Xây dựng prototype Unity.

# 3. Những điểm thiết kế cần làm rõ trước khi khóa GDD

Đây là các điểm chưa đủ thông tin trong tài liệu gốc; không tự ý xem là đã quyết định.

| Vấn đề | Vì sao cần làm rõ | Đề xuất xử lý |
|---|---|---|
| Roguelike hay Roguelite | Có Hồn Tinh nâng cấp vĩnh viễn sau khi chết, thường gần với cấu trúc Roguelite hơn | Tạm gọi Action Roguelite; xác nhận quy tắc mất/giữ tài nguyên và tiến trình |
| Cách dùng hai phe | Chưa rõ đổi phe trong lượt, chọn phe đầu lượt hay hai tuyến chơi riêng | Bản v0.1 chỉ triển khai Sơn Tinh; thiết kế interface để thêm Thủy Tinh sau |
| Nhân vật chính và hai vị thần | Thiết kế Sơn Tinh có rìu, nhưng vũ khí chính phe Sơn Tinh của nhân vật là giáo | Tách rõ nhân vật chơi được, boss/thần và vũ khí của từng thực thể |
| Quy mô cốt truyện | Chưa có tuyến truyện, vai trò của Sơn Tinh/Thủy Tinh và lý do nhân vật vào ngục | Viết narrative outline ngắn trước, không mở rộng thoại/cutscene ở prototype |
| Cấu trúc ngục | Chưa có số biome, loại phòng, nhánh đường, cửa hàng và event | Dùng phòng thiết kế thủ công và room template trước khi làm procedural generation lớn |
| Hệ thống Ban Phước/Nguyền Rủa | Mới có ý tưởng, chưa có chỉ số, điều kiện, độ hiếm và synergy | Data-driven bằng ScriptableObject; bắt đầu với một pool nhỏ |
| 10 ảnh chốt | Chưa audit được độ đồng nhất và khả năng chuyển thành sprite/animation | Tạo Reference Library và Art Bible, kiểm tra từng ảnh |
| Phát hành | Chưa chốt nền tảng, mô hình thương mại và quốc gia phát hành | Lấy PC làm mục tiêu kỹ thuật trước; rà soát pháp lý theo thị trường trước khi bán |

# 4. Định hướng sản phẩm và phạm vi phát triển

## 4.1. Định vị

- Game hành động single-player, ưu tiên phản hồi chiến đấu và khả năng chơi lại.
- Bản sắc mỹ thuật Việt Nam phải thể hiện qua hình dáng nhân vật, trang bị, hoa văn, kiến trúc, sinh vật, âm thanh và cách diễn giải thần thoại; không chỉ dán họa tiết trống đồng lên asset fantasy thông thường.
- Hades là tham chiếu về nhịp độ, góc nhìn, cách bố trí phòng, combat feedback và cấu trúc run; không sao chép nhân vật, asset, UI, cốt truyện hoặc nhận diện của game khác.

## 4.2. Vertical Slice v0.1 — phạm vi đề xuất

| Thành phần | Phạm vi v0.1 |
|---|---:|
| Nhân vật chơi được | 1 — Sơn Tinh |
| Phe chơi được | 1 |
| Vũ khí | 1 — Giáo |
| Hành động cốt lõi | Di chuyển, đánh thường/combo, dash, một kỹ năng đặc biệt |
| Quái thường | 3 loại |
| Quái tinh anh | 1 loại |
| Boss | 1 |
| Khu vực/biome | 1 |
| Phòng chiến đấu | 5 phòng hoặc 5 biến thể phòng |
| Ban Phước | 8–10 lựa chọn |
| Nguyền Rủa | 3–5 lựa chọn |
| Nâng cấp Hồn Tinh | 3–5 nâng cấp |
| Bản doanh | 1 không gian cơ bản |
| Kết quả lượt chơi | Victory, Death, quay về Hub, bắt đầu lượt mới |

**Không đưa vào v0.1:** tất cả vũ khí, hai phe hoàn chỉnh, nhiều biome, nhiều Boss, cốt truyện dài, multiplayer, live service, hệ thống crafting lớn.

## 4.3. Tiêu chí nghiệm thu Vertical Slice

- Mở game, bắt đầu run, vào phòng và hoàn thành chuỗi phòng.
- Nhân vật có movement, facing, attack, hit reaction, dash và death.
- Đòn đánh có hitbox/hurtbox, sát thương, knockback hoặc phản hồi tương đương.
- Quái có state/AI và có thể gây sát thương.
- Boss có telegraph và ít nhất một chu kỳ/tổ hợp đòn có thể học và né.
- Sau phòng có reward selection; Ban Phước và Nguyền Rủa thay đổi gameplay thực sự.
- Khi chết, run state được kết thúc đúng; Hồn Tinh và tiến trình vĩnh viễn được giữ theo quy tắc.
- Người chơi quay về Hub, nâng cấp và bắt đầu run mới.
- Không có lỗi blocker/crash đã biết trong luồng chơi chuẩn.
- Có build Windows chạy trên môi trường sạch và có hướng dẫn khởi chạy.

# 5. Công nghệ và Unity Technical Direction

## 5.1. Engine

**Đã chốt:** Unity.

**Đề xuất baseline:** Unity 6.3 LTS, khóa ở một patch cụ thể đã kiểm thử; không tự động nâng phiên bản giữa sprint. Theo trang Unity Support, Unity 6.3 LTS được hỗ trợ đến tháng 12/2027; cần kiểm tra release notes và package compatibility trước khi nâng patch.

Tham khảo: https://unity.com/releases/unity-6/support

## 5.2. Render approach

**Đề xuất ưu tiên:** URP 2D Renderer, orthographic camera, nhân vật/đối thủ/vũ khí chủ yếu là sprite 2D, môi trường chia lớp để tạo chiều sâu 2.5D.

Thành phần:

- SpriteRenderer, SortingGroup và Transparency Sort Axis để xử lý thứ tự trước/sau.
- Tilemap hoặc các lớp environment sprite cho mặt sàn và vật thể kiến trúc.
- URP 2D Lights nếu hiệu quả hình ảnh thực tế phù hợp với art direction.
- Animator/AnimationClip cho animation nhân vật và quái.
- Particle System, TrailRenderer và Shader Graph cho VFX.
- Có thể bổ sung mesh/prop 3D riêng lẻ nếu giúp tăng chiều sâu hoặc tiết kiệm thời gian; không bắt buộc chuyển toàn bộ game thành 3D.

**Cần xác nhận bằng prototype đồ họa:** độ nghiêng camera, cách xử lý chiều sâu, tỷ lệ sprite, độ phân giải thiết kế và mức dùng 3D trong môi trường.

## 5.3. Package/technology baseline

| Thành phần | Đề xuất | Ghi chú |
|---|---|---|
| Engine | Unity 6.3 LTS | Khóa patch sau audit |
| Render | URP 2D Renderer | Thử nghiệm ánh sáng và sorting |
| Language | C# | Coding convention thống nhất |
| Input | Input System | Keyboard/controller-ready |
| Camera | Cinemachine 3 hoặc camera controller riêng | Chỉ dùng nếu thực sự cần tính năng của package |
| 2D animation | Animator; Unity 2D Animation khi cần rig | Không nhất thiết mọi nhân vật đều rig |
| Data | ScriptableObject | Dữ liệu định nghĩa nội dung |
| Runtime state | Plain C# data/state | Không sửa asset definition khi đang chạy game |
| UI | uGUI + TextMeshPro hoặc UI Toolkit có kiểm chứng | Chọn một hướng chính cho gameplay UI |
| Testing | Unity Test Framework | EditMode và PlayMode tests |
| Version control | Git + LFS khi cần | Bảo toàn `.meta` và GUID |

## 5.4. Kiến trúc module

```text
Game Core
├── Game Flow / State
├── Input / Camera
├── Audio / Save / Scene Flow
│
├── Player
│   ├── Movement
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
│   ├── Weapons
│   ├── Blessings
│   ├── Curses
│   └── Synergies
│
├── Meta Progression
│   ├── Hub
│   ├── Hồn Tinh
│   └── Permanent Upgrades
│
└── Presentation
    ├── Sprite / Animation
    ├── VFX / Shader
    ├── UI
    └── Audio
```

## 5.5. Quy tắc dữ liệu

- Dùng ScriptableObject để định nghĩa vũ khí, quái, Ban Phước, Nguyền Rủa, nâng cấp và cấu hình phòng.
- Runtime state (máu, hiệu ứng đang có, lựa chọn trong lượt, tài nguyên run) phải tách khỏi asset định nghĩa.
- Save system dùng schema có version; có cơ chế kiểm tra dữ liệu hỏng và backup.
- Lưu ID ổn định cho content, không phụ thuộc tên hiển thị hoặc đường dẫn file.
- Không dùng ScriptableObject asset làm save file của người chơi.

Ví dụ cấu hình định nghĩa vũ khí:

```csharp
[CreateAssetMenu(menuName = "SonThuy/Weapon Definition")]
public class WeaponDefinition : ScriptableObject
{
    public string weaponId;
    public string displayName;
    public float baseDamage;
    public float attackCooldown;
    public float attackRange;
    public GameObject weaponPrefab;
}
```

Đây là ví dụ kiến trúc, chưa phải mã nguồn đã được tích hợp vào repository.

## 5.6. Cấu trúc thư mục Unity đề xuất

```text
Son-Thuy/
├── Assets/
│   └── _Project/
│       ├── Art/
│       │   ├── Characters/
│       │   ├── Enemies/
│       │   ├── Bosses/
│       │   ├── Weapons/
│       │   ├── Environment/
│       │   └── UI/
│       ├── Animations/
│       ├── Audio/
│       ├── Materials/
│       ├── VFX/
│       ├── Prefabs/
│       ├── Scenes/
│       ├── Scripts/
│       │   ├── Core/
│       │   ├── Player/
│       │   ├── Combat/
│       │   ├── Enemies/
│       │   ├── Bosses/
│       │   ├── Weapons/
│       │   ├── Abilities/
│       │   ├── Roguelite/
│       │   ├── Progression/
│       │   └── Save/
│       ├── Data/
│       │   ├── Weapons/
│       │   ├── Blessings/
│       │   ├── Curses/
│       │   ├── Enemies/
│       │   └── Upgrades/
│       └── Settings/
├── Packages/
├── ProjectSettings/
├── Tests/
└── Documentation/
```

Đây là cấu trúc mục tiêu; không đổi toàn bộ repository sang cấu trúc này trước khi audit những gì đang có.

# 6. AI Creative Production — Higgsfield-first Strategy

## 6.1. Quyết định đã chốt

**Higgsfield là nền tảng Design & Creative Production chính của SƠN THỦY.** Coding models không được giao vai trò thay thế nền tảng creative này. Coding models vẫn có thể viết prompt template, kiểm tra metadata, tạo tool và tích hợp pipeline, nhưng việc sinh media được định tuyến qua Higgsfield hoặc provider được Master phê duyệt.

Higgsfield là một platform tập hợp nhiều model và công cụ; model khả dụng thay đổi theo bề mặt sử dụng:

- Website Higgsfield.
- Blender plugin.
- Higgsfield MCP.
- Higgsfield Blender Bridge.
- Higgsfield API.
- CLI/skills (nếu DSH/client được hỗ trợ).

Không giả định model có trên website sẽ xuất hiện trong Blender plugin, MCP hoặc API. Trước mỗi workflow, DSH phải lấy model catalog/tool list thực tế và kiểm tra quyền của tài khoản.

## 6.2. Các đầu việc giao cho Higgsfield

| Nhóm công việc | Đầu ra mong muốn | Ghi chú |
|---|---|---|
| Image/concept design | Character concept, reference sheet, vũ khí, quái, Boss, environment concept | Cần Art Bible và reference chuẩn |
| Image editing/variation | Chỉnh chi tiết, biến thể trang phục, chất liệu, bố cục | Không tự ý thay đổi đặc điểm đã khóa |
| 2D art support | Icon, key art, background, visual reference, texture source | Ảnh đầu ra cần xử lý thành asset runtime |
| Video/cinematic | Teaser, trailer, cutscene concept, combat visualization | Không dùng video AI làm animation gameplay mặc định |
| Audio/voice | Voiceover, character voice, dubbing/voice clone nếu tính năng/tài khoản cho phép | API catalog không đồng nghĩa có standalone audio model |
| 3D/Blender | Scene blockout, model, character animation và creative operations trong Blender | Model vẫn phải được Blender Technical Artist/Worker kiểm tra |
| Motion transformation | Genjutsu Motion Transfer/Object Swap, video restyle | Dùng cho cinematic và motion reference; không phải mocap FBX |

## 6.3. Higgsfield Blender Plugin và model/tool catalog

Trang chính thức: https://higgsfield.ai/plugins/blender

Theo trang plugin được kiểm tra ngày 27/11/2026, Higgsfield for Blender yêu cầu Blender 5.1 trở lên và hỗ trợ Windows/macOS. Plugin có thanh công cụ nổi trong 3D Viewport, đăng nhập tài khoản Higgsfield và thực hiện inference trên cloud. Máy không cần GPU mạnh để chạy inference Higgsfield; GPU vẫn ảnh hưởng tới viewport, Cycles/EEVEE render và những tác vụ Blender chạy local.

Các tab/chức năng được công bố:

- **Scene Builder:** mô tả một set/scene để tạo object, layout và light thành geometry có thể chỉnh sửa trong scene Blender.
- **3D Model:** tạo mesh từ prompt hoặc ảnh tham chiếu; trang plugin mô tả kết quả có topology và materials.
- **Character Animation:** tạo rig/weight và keyframes theo bones/actions tiêu chuẩn Blender.
- **Image:** tạo ảnh và đưa kết quả vào scene dưới dạng image plane hoặc liên kết vào material.
- **Video:** tạo video từ workflow/model được hỗ trợ.
- **Camera:** công cụ camera trong plugin.
- **Asset:** xem generation gần đây/thư viện và đưa kết quả vào scene.

Model được liệt kê trên trang Blender tại thời điểm kiểm tra:

| Tác vụ trong Blender | Model được trang plugin liệt kê | Vai trò |
|---|---|---|
| Image | Nano Banana 2, GPT Image, Seedream 5.0 Pro, Z Image | Concept, reference, image/material source |
| Video | Seedance 2.5 | Video/cinematic trong plugin |
| 3D Model | Meshy 5 | Text/image-to-3D theo chức năng hiện có |
| Upscale | Các upscaler trong catalog plugin | Tăng độ phân giải ảnh theo nhu cầu |
| Scene Builder/Character Animation | Công cụ/tính năng riêng của plugin; không công bố model nền cụ thể trên trang feature | Tạo scene/rig/animation trong Blender |

**FLUX.2 Pro và gói Starter:** người dùng cho biết gói Starter đang xem có quyền sử dụng FLUX.2 Pro. Tuy nhiên, trang Blender plugin tại thời điểm kiểm tra không liệt kê FLUX.2 Pro trong các model Image được nêu. Vì vậy:

- Có thể sử dụng FLUX.2 Pro trên đúng bề mặt website/tài khoản được cấp quyền.
- Không giả định FLUX.2 Pro xuất hiện trong dropdown Image của Blender.
- Khi cần FLUX.2 Pro làm reference cho Blender, tạo trên bề mặt được hỗ trợ rồi tải ảnh hoặc đưa qua thư viện/đường dẫn import được plugin hỗ trợ.
- Nếu muốn gọi FLUX.2 Pro qua API, phải kiểm tra model ID có trong API catalog riêng; catalog API có thể khác catalog website.

**Chi phí:** plugin dùng credit của tài khoản Higgsfield; giá/credit hiển thị trên nút Generate và có thể phụ thuộc model, cấu hình và số variants. Kiểm tra trước khi chạy batch. Không giả định mọi quyền Unlimited trên website được áp dụng giống hệt khi chạy qua tích hợp.

## 6.4. Higgsfield MCP, Blender Bridge và API — phân biệt rõ

Ba phương thức này có mục đích khác nhau và không được dùng lẫn endpoint.

### A. Higgsfield MCP — generation từ AI agent

- Endpoint: `https://mcp.higgsfield.ai/mcp`
- Kết nối tài khoản Higgsfield với một MCP-compatible agent.
- Tài liệu Higgsfield công bố các tính năng generation ảnh/video, nhân vật và một số chức năng voice/creative tùy quyền tài khoản.
- Không cần API key thông thường; đăng nhập/cấp quyền tài khoản.
- Generation qua MCP trừ credit theo mức tiêu chuẩn. Unlimited/free generation áp dụng trên website không tự động chuyển sang MCP.

### B. Higgsfield Blender Bridge — thao tác Blender đang mở

- Endpoint: `https://bridge.higgsfield.ai/mcp`
- Cần cài Higgsfield Blender add-on, đăng nhập và mở Blender scene.
- Cho phép agent kết nối tới add-on/scene đang chạy để thực hiện công việc trong Blender theo tool được expose.
- Đây là bridge khác với endpoint Higgsfield MCP thông thường.
- Một yêu cầu DSH chỉ được xem là tích hợp thành công sau khi test được đọc scene, tạo object test, thay đổi an toàn và nhận lại kết quả/ảnh viewport.

### C. Higgsfield API — tích hợp lập trình trực tiếp

- API console: https://open.higgsfield.ai/
- Docs: https://docs.higgsfield.ai/
- API host: `https://api.higgsfield.ai`
- Billing API độc lập với subscription/credits của website; nạp USD trước và tính phí theo từng generation/configuration.
- Catalog API là catalog riêng, có thể khác các model hiển thị trên website hoặc Blender plugin.
- Tác vụ thường bất đồng bộ: gửi request, nhận request ID, poll status hoặc dùng webhook, rồi tải kết quả về kho nội bộ.
- Tài liệu API hiện nêu không có standalone audio models trong catalog; một số video model có thể tạo audio native trong clip. Tính năng voiceover/voice clone/dubbing trên website/MCP phải kiểm tra riêng theo quyền tài khoản.

**Quy tắc DSH:** dùng Blender Bridge khi cần thao tác trong scene Blender đang mở; dùng Higgsfield MCP khi cần gọi creative generation từ agent; dùng API khi cần tích hợp backend có kiểm soát request, webhook, billing và logging. Không gọi API riêng nếu MCP/plugin đã đáp ứng workflow và ngân sách.

## 6.5. Genjutsu — video transformation và motion reference

Genjutsu là công cụ biến đổi video của Higgsfield, không phải một image model hoặc công cụ xuất skeleton animation.

Các mode đã được công bố:

- **Motion Transfer:** lấy chuyển động/camera/timing của video nguồn và dựng lại scene/nhân vật theo reference.
- **Object Swap:** thay đối tượng được chỉ định trong video và cố gắng giữ phần còn lại của shot.
- **Genjutsu Restyle:** redraw video với phong cách mới, giữ motion/timing/camera theo mô tả sản phẩm.

Tài liệu website Genjutsu nêu video tham chiếu 4–30 giây, tối đa 30 ảnh reference và output tới 1080p. Model/API endpoint có thể có giới hạn tham số khác, ví dụ số reference được nhận bởi API; luôn dùng schema của endpoint cụ thể.

Ứng dụng SƠN THỦY:

- Tạo cinematic combat từ video reference.
- Tạo trailer/teaser nhân vật và Boss.
- Tạo motion reference để artist dựng lại animation trong Blender.
- Thử phong cách/diện mạo nhân vật ở các cảnh khác nhau.

**Không dùng đầu ra Genjutsu làm animation gameplay trực tiếp** trừ khi có pipeline riêng để tách frame, làm sạch silhouette/alpha, thống nhất pivot/timing và được kiểm thử trong Unity. Video output không mặc nhiên là mocap data, rig hay FBX animation.

## 6.6. Blender là nơi hoàn thiện 3D asset

Blender là source-authoring workspace cho 3D asset. Higgsfield tạo/đưa asset vào scene; Blender Technical Art workflow chịu trách nhiệm kiểm tra và hoàn thiện.

Các tác vụ thực hiện trong Blender:

- Mesh cleanup, normals, topology/retopology khi cần.
- Scale, origin/pivot và naming.
- UV unwrap và UV packing.
- Texture creation/painting, material setup và texture baking.
- PBR maps: Base Color, Normal, Roughness, Metallic, AO, Emission khi cần.
- Rigging, skinning, weight paint và animation cleanup.
- LOD/decimation hoặc tối ưu polygon khi phù hợp.
- Render preview và export.

**Không cần chuyển sang Unity để tô texture từ đầu.** Unity nhận mesh/animation và texture đã hoàn thiện. Trong Unity có thể phải tạo hoặc remap URP Material, Shader Graph, import settings, compression và lighting; đây là bước tích hợp runtime, không phải bắt buộc làm lại toàn bộ texture.

Định dạng handoff đề xuất:

| Loại | Định dạng chính | Ghi chú |
|---|---|---|
| Mesh/rig/animation | FBX | Kiểm tra scale, axis, armature và clips |
| Alternative mesh exchange | GLB/glTF | Dùng khi pipeline đã kiểm tra compatibility |
| Texture maps | PNG/TGA | Không nhúng tất cả texture trong FBX |
| Source project | BLEND | Lưu file nguồn có thể chỉnh sửa |
| Metadata | JSON/YAML/Markdown | Asset ID, version, map list, polycount, scale, license |

Unity có thể remap shader vì node shader của Blender không được chuyển đổi nguyên vẹn sang URP. Ưu tiên cấu hình Principled BSDF/PBR chuẩn và bake các hiệu ứng đặc thù thành texture map khi cần.

## 6.7. Các công cụ bổ sung — chỉ tích hợp khi có lý do

| Công cụ | Vai trò | Trạng thái đề xuất |
|---|---|---|
| ComfyUI + Comfy MCP | Workflow node-based, batch, local models, LoRA/ControlNet, custom image/video/audio pipelines | Optional; không bắt buộc cho v0.1 |
| Tripo API | Đối chứng/tùy chọn tạo 3D từ text/image | Benchmark khi Meshy/Higgsfield không đáp ứng |
| Meshy | Model generation/texture/rigging theo catalog và gói hiện có | Đã có mặt trong Blender plugin catalog được liệt kê |
| Blender built-in tools | UV, texture paint, material, bake, rig, animation, export | Thành phần sản xuất chuẩn |
| Unity 2D Animation/Spine | Gameplay sprite/rig animation | Chọn theo kết quả prototype |

Không mua hoặc cài nhiều công cụ trùng chức năng trước khi chạy benchmark trên một asset thật của SƠN THỦY.

# 7. MCP và công cụ kết nối DSH – Higgsfield – Blender – Unity

## 7.1. Các connector chính

| Connector | Endpoint/repository | Vai trò |
|---|---|---|
| Higgsfield MCP | `https://mcp.higgsfield.ai/mcp` | Generation ảnh/video và creative tools từ MCP-compatible agent |
| Higgsfield Blender Bridge | `https://bridge.higgsfield.ai/mcp` | Agent làm việc với Higgsfield add-on và Blender scene đang mở |
| Higgsfield API | `https://api.higgsfield.ai` | Backend integration bằng REST/SDK, USD prepaid balance riêng |
| CoplayDev MCP for Unity | https://github.com/CoplayDev/unity-mcp | Điều khiển Unity Editor, asset, scene, prefab, animation, VFX, test/build theo tool được bật |
| Comfy MCP | https://github.com/Comfy-Org/comfy-mcp | Optional workflow control cho ComfyUI |

Không dùng nhầm endpoint. `mcp.higgsfield.ai` và `bridge.higgsfield.ai` là hai connector khác nhau.

## 7.2. Quy trình thiết lập và kiểm thử kết nối

### Higgsfield MCP

1. Kiểm tra DSH có hỗ trợ remote HTTP/Streamable HTTP và OAuth hay không.
2. Thêm connector `https://mcp.higgsfield.ai/mcp` bằng cơ chế xác thực được DSH hỗ trợ.
3. Đăng nhập và cấp quyền tài khoản.
4. Refresh tool list; kiểm tra đọc credit/catalog nếu các tool tương ứng được expose.
5. Chạy một image generation thử có giới hạn chi phí.
6. Xác nhận file đầu ra, metadata và credit deduction.

### Higgsfield Blender Bridge

1. Cài Blender 5.1+ và Higgsfield Blender add-on từ trang chính thức.
2. Mở Blender, đăng nhập Higgsfield và mở một file test.
3. Thêm connector `https://bridge.higgsfield.ai/mcp` trong DSH nếu transport/auth được hỗ trợ.
4. Test read scene/objects.
5. Tạo một cube hoặc object test tại vị trí có thể xóa an toàn.
6. Sửa material/transform và chụp viewport.
7. Save thành file test riêng; không thao tác trực tiếp file production khi chưa nghiệm thu.

### Unity MCP — CoplayDev

Repository: https://github.com/CoplayDev/unity-mcp  
Docs: https://coplaydev.github.io/unity-mcp/

Dùng làm connector chính cho Unity Editor. Cần kiểm tra release tương thích với Unity version đã pin, bật tool groups theo nhu cầu và không để Worker không liên quan thao tác đồng thời một Editor instance.

### DSH compatibility gate

Chưa có bằng chứng trong tài liệu này rằng mọi phiên bản DSH đều hỗ trợ remote MCP, OAuth, nhiều MCP server hoặc transport tương ứng. Trước khi cấu hình production, kiểm tra:

- MCP transport được hỗ trợ: stdio, HTTP/SSE hoặc Streamable HTTP.
- OAuth/credential flow được hỗ trợ.
- Tool discovery và refresh.
- Timeout/job polling cho generation bất đồng bộ.
- Worker isolation và concurrent request limits.
- Quyền truy cập file system/download.

Nếu thiếu transport hoặc OAuth, tạo adapter/gateway riêng chỉ sau khi kiểm tra bảo mật; không hardcode cấu hình giả định vào tài liệu vận hành.

## 7.3. Kiến trúc điều phối cập nhật

```text
DSH MASTER (Coding Model)
  ├── Game Design / Systems Workers (Coding Models)
  ├── Unity Architecture / Gameplay Workers (Coding Models)
  ├── QA / Build Workers (Coding Models)
  └── Creative / Technical Art Worker
        ├── Higgsfield MCP ───────> Image / Video / Creative generation
        ├── Higgsfield Bridge ────> Blender open scene / Scene Builder / 3D / Animation
        ├── Higgsfield API ───────> Optional backend generation jobs
        └── Blender tools/scripts > UV / Texture / Material / Cleanup / Export

Approved Asset Package
  └── Unity MCP (CoplayDev)
        ├── Import model/sprite/texture/audio
        ├── Configure importer/material/prefab/Animator
        ├── Assemble scene and VFX
        └── Run tests / capture evidence / build

Unity Project
  └── Generated Staging → Technical Review → Art Review → Approved → Production
```

ComfyUI không nằm trên đường đi bắt buộc. Chỉ đưa vào giữa Higgsfield và hậu kỳ khi cần workflow đặc thù.

## 7.4. Bảo mật và vận hành

- Không ghi API key, OAuth token hoặc secret vào Git, prompt, scene, ScriptableObject hay asset.
- Dùng credential store/secret manager theo khả năng môi trường DSH.
- Giới hạn quyền connector theo nhiệm vụ; ưu tiên read-only trước khi cấp write.
- Tạo file/scene test riêng khi thử bridge.
- Log request ID, model ID, provider, credit/cost estimate, output location và trạng thái job.
- Giới hạn concurrency; không để nhiều Worker cùng chỉnh sửa một Blender scene/Unity Editor một lúc.
- Lưu kết quả ra kho asset nội bộ; không phụ thuộc thư viện cloud của nhà cung cấp làm bản sao duy nhất.

# 8. DSH Agent Teams — Hybrid Creative + Coding

## 8.1. Vai trò và ranh giới

| Agent/Thành phần | Năng lực nền | Trách nhiệm | Không được tự ý |
|---|---|---|---|
| Master / Game Director | Coding/reasoning model | GDD logic, kiến trúc, backlog, routing, merge, nghiệm thu, kiểm soát budget | Bỏ qua kiểm thử hoặc tự duyệt asset khi chưa có evidence |
| Game Design Worker | Coding/reasoning model | Combat design, enemy design, balance, room/reward design, quy tắc game | Thay đổi asset/reference đã khóa |
| Unity Architecture Worker | Coding model | Project setup, module boundary, C# interfaces, assembly definitions | Thay đổi render/pipeline baseline không qua Master |
| Gameplay Worker | Coding model | Player, combat, enemy AI, Boss state machine | Sửa scene/prefab ngoài phạm vi task |
| Roguelite Systems Worker | Coding model | Run, rooms, blessings, curses, meta progression, save | Sửa dữ liệu production đã duyệt không có migration |
| Creative/Art Director Worker | DSH agent dùng công cụ Higgsfield | Diễn giải Art Bible, chuẩn bị prompt/reference, duyệt concept và yêu cầu rework | Viết lại gameplay hoặc tự ý đổi thiết kế đã chốt |
| 3D/Technical Art Worker | DSH agent + Higgsfield/Blender | Modeling cleanup, UV, texture, materials, rig, animation, export | Đẩy asset chưa kiểm tra vào production |
| QA Worker | Coding model + Unity Test Framework | EditMode/PlayMode, regression, reproduction, visual checklist | Chỉ báo PASS dựa trên code compile |
| Build/Documentation Worker | Coding model/tooling | Build, CI, changelog, technical docs, asset manifest | Thay đổi version/package mà không ghi nhận |

**Higgsfield không phải Worker coding độc lập.** DSH Creative/Art Worker là agent điều phối; Higgsfield cung cấp model, tool và creative execution. Coding models vẫn chịu trách nhiệm tích hợp bằng code và kiểm tra tính sử dụng của asset.

## 8.2. Quy trình phối hợp

1. Master xác định feature và acceptance criteria.
2. Game Design Worker mô tả gameplay/visual requirements nếu cần.
3. Creative/Art Worker tạo brief, reference, prompt và gửi yêu cầu đến đúng công cụ Higgsfield.
4. Blender Technical Art Worker nhận output, hoàn thiện 3D asset và tạo package handoff.
5. Unity Worker viết code và tích hợp asset đã duyệt.
6. QA test trong Unity; Art Director kiểm tra consistency; Master nghiệm thu.

Với task chỉ liên quan code, không cần gọi Higgsfield. Với task chỉ tạo concept, chưa cần gọi Unity.

## 8.3. Quy tắc parallel và file ownership

- Mỗi task có mục tiêu, input, output, interface, file ownership, acceptance criteria.
- Worker code chạy branch/worktree riêng.
- Asset Worker làm việc trong thư mục staging riêng hoặc file `.blend` riêng; không cùng lúc chỉnh một Blender scene production.
- Không cho nhiều Worker sửa cùng Scene, Prefab, ScriptableObject hoặc `.blend` trong một thời điểm.
- Unity `.meta` files phải được version control; không xóa `.meta` khi không hiểu tác động GUID.
- Master tích hợp cuối cùng; chạy compile, test và build sau merge.
- Mọi asset phải lưu prompt, model/tool, workspace/billing surface, reference, license/terms, ngày tạo, version và trạng thái duyệt.
- Generation job bất đồng bộ phải có request ID, status và retry policy; retry có thể tiêu credit nếu tác vụ thành công ở lần sau.
- Không đánh dấu complete chỉ vì code đã sinh hoặc model đã tạo; cần chạy/test/visual review theo loại đầu ra.

## 8.4. Mẫu task cho Worker

```text
TASK ID:
OBJECTIVE:
DOMAIN: GAME_DESIGN | CODE | CREATIVE | BLENDER | UNITY_INTEGRATION | QA | BUILD
CONTEXT / GDD REFERENCE:
INPUTS / REFERENCE ASSETS:
FILES/AREAS ALLOWED TO CHANGE:
FILES/AREAS OUT OF SCOPE:
REQUIRED INTERFACES / HANDOFF FORMAT:
ACCEPTANCE CRITERIA:
TESTS / VISUAL CHECKS TO RUN:
COST / CREDIT LIMIT (if creative generation):
EXPECTED OUTPUTS:
RISKS / DEPENDENCIES:
REPORT FORMAT:
```

# 9. Asset Production Pipeline — Higgsfield → Blender → Unity

## 9.1. Nguyên tắc nguồn gốc và trạng thái

- Higgsfield tạo hoặc biến đổi nội dung creative theo model/tool được phép.
- Blender là source-authoring và nơi hoàn thiện 3D asset.
- Với 2D artwork, giữ bản nguồn/reference và tạo phiên bản runtime phù hợp (sprite, atlas, icon, background hoặc texture).
- Unity chỉ nhận phiên bản đã qua technical review và art review.
- Không ghi đè asset approved; tạo phiên bản mới.

Trạng thái chuẩn:

```text
REQUESTED
  → BRIEF / ART BIBLE CHECKED
  → REFERENCE APPROVED
  → GENERATED (HIGGSFIELD)
  → POST-PROCESS (BLENDER / IMAGE TOOL)
  → IMPORTED TO STAGING
  → TECHNICAL REVIEW
  → ART REVIEW
  → APPROVED
  → UNITY INTEGRATION
  → PRODUCTION
```

Nếu lỗi: `REWORK` hoặc `REJECTED`; ghi lý do và asset/version thay thế.

## 9.2. Art Bible bắt buộc

- Bảng màu và chất liệu chủ đạo.
- Tỷ lệ cơ thể, chiều cao, đầu/vai và scale nhân vật.
- Silhouette của Sơn Tinh, Thủy Tinh, quái và Boss.
- Góc nhìn, camera angle, hướng sáng và phối cảnh.
- Quy chuẩn line weight, outline, shading và mức chi tiết.
- Hoa văn văn hóa Việt, trống đồng và quy định sử dụng motif.
- Quy chuẩn vũ khí, icon, UI, VFX và vật liệu.
- Quy chuẩn sprite: canvas, pivot, PPU, frame rate, frame naming và animation timing.
- Quy chuẩn 3D: scale/unit, pivot/origin, naming, poly budget, UV, texture resolution, material slots, skeleton và LOD khi cần.
- Negative prompts và lỗi hình ảnh không chấp nhận.

## 9.3. Quy trình 2D

1. DSH Creative Worker lấy reference đã duyệt và chuẩn bị prompt.
2. Higgsfield tạo concept/character sheet/icon/background theo tool phù hợp.
3. Chọn output đạt yêu cầu; không batch quá lớn trước khi duyệt style.
4. Làm sạch ảnh, alpha/background, tách layer hoặc cắt frame nếu cần.
5. Nếu animation: chuẩn hóa frame order, canvas, pivot và timing; không mặc định video AI là sprite sheet sạch.
6. Import vào Unity staging; kiểm tra alpha thật, sprite mode, PPU, pivot, compression, filter mode và sorting layer.
7. Art review trong camera/game scene thực tế.

## 9.4. Quy trình 3D trong Blender

1. DSH mô tả asset, reference, kích thước, poly budget và yêu cầu gameplay.
2. Dùng Higgsfield Blender plugin/Bridge để tạo blockout, mesh hoặc animation nếu phù hợp.
3. Blender Technical Art Worker kiểm tra topology, normals, scale, pivot, naming và mesh density.
4. Retopology/decimation khi cần; không giữ mesh thô chỉ vì nhìn đẹp ở viewport.
5. UV unwrap và pack.
6. Tạo/chỉnh texture trong Blender (Texture Paint, image textures hoặc workflow AI phù hợp); cấu hình PBR materials.
7. Bake map cần thiết: Base Color, Normal, Roughness, Metallic, AO, Emission theo nhu cầu.
8. Nếu có nhân vật: rig, skinning, weight paint, animation cleanup và root motion convention.
9. Kiểm tra material/animation trên preview render và animation playback.
10. Lưu `.blend` source; export FBX/GLB và texture map riêng.
11. Unity Integration Worker import vào staging và remap material sang URP.

**Texture được hoàn thiện trong Blender khi đó là lựa chọn phù hợp. Unity không phải nơi cần tô lại texture từ đầu.** Unity có thể phải thiết lập lại shader/material vì Blender shader graph không chuyển nguyên vẹn sang URP.

## 9.5. Chuẩn handoff Blender → Unity

```text
Asset_ID/
├── Source/
│   └── ST_AssetName_v001.blend
├── Export/
│   ├── ST_AssetName_v001.fbx
│   └── Animations/ (if applicable)
├── Textures/
│   ├── ST_AssetName_BaseColor.png
│   ├── ST_AssetName_Normal.png
│   ├── ST_AssetName_Roughness.png
│   ├── ST_AssetName_Metallic.png
│   └── ST_AssetName_AO.png
├── Preview/
│   ├── viewport.png
│   └── material_preview.png
└── asset_manifest.json
```

Các map không cần thiết có thể bỏ qua. `asset_manifest.json` lưu asset ID, version, authoring tool, Higgsfield model/tool (nếu có), reference IDs, scale, dimensions, polygon count, texture size, material list, animation clips, source license/terms, creation timestamp và review status.

## 9.6. Unity import/integration

- Model: kiểm tra scale, axis, normals, mesh compression, rig type và animation clips.
- Material: remap sang URP Lit/Shader Graph; kiểm tra texture color space (sRGB/linear), normal map import type và tiling.
- Sprite: kiểm tra alpha, PPU, pivot, filter, compression và sorting.
- Animation: kiểm tra root motion, loop, transition, event và frame timing.
- Prefab: kiểm tra reference, collider, sorting, layer, VFX và component dependencies.
- Performance: kiểm tra draw calls, overdraw, texture memory, polygon/vertex count và CPU/GPU cost.

## 9.7. Naming convention

```text
ST_Player_SonTinh_Concept_v001.png
ST_Player_SonTinh_ReferenceSheet_v001.png
ST_Player_SonTinh_Idle_Down_v001.png
ST_Weapon_Spear_SonTinh_v001.blend
ST_Weapon_Spear_SonTinh_v001.fbx
ST_Enemy_WaterMinion_Concept_v001.png
ST_Boss_ThuyTinh_Model_v001.blend
ST_VFX_Spear_TealDragon_v001.png
ST_Blessing_ThunderDragon_Icon_v001.png
```

# 10. Roadmap phát triển

Các thời lượng là ước lượng lập kế hoạch ban đầu; cần điều chỉnh sau repository audit. Với mô hình mới, creative pipeline được kiểm thử sớm nhưng không sản xuất hàng loạt asset trước khi gameplay được kiểm chứng.

## Giai đoạn 0 — Repository Audit & Baseline

**Ưu tiên P0.**

- Clone và lập inventory repository.
- Xác định Unity Editor version, Packages, ProjectSettings, scenes, prefabs, scripts và assets.
- Mở project trên môi trường sạch; chạy compile, main scene và build hiện có.
- Liệt kê chức năng thực sự đã chạy, placeholder, TODO và lỗi.
- Kiểm tra `.meta`, Git history, branch, license và asset provenance.
- Tạo architecture overview, risk register và backlog.

**Nghiệm thu:** có baseline chạy được hoặc báo cáo lỗi cụ thể; xác định phần giữ/sửa/thay thế; không viết lại project trước khi audit.

Ước lượng: 2–5 ngày sau khi truy cập source và môi trường Unity.

## Giai đoạn 1 — Unity Foundation

- Khóa Unity Editor version và package versions.
- Thiết lập URP 2D, camera, sorting, input, audio và scene flow.
- Tạo module/assembly definitions.
- Player movement/facing và state machine cơ bản.
- Thiết lập test/build script tối thiểu.

**Nghiệm thu:** project sạch mở được; scene test chạy; nhân vật di chuyển/đổi hướng; không compile error; có build nội bộ.

Ước lượng: 1–2 tuần.

## Giai đoạn 1.5 — Creative Stack Proof of Concept

**Chạy song song có kiểm soát với Foundation; không được trì hoãn combat prototype.**

- Kiểm tra gói/tài khoản Higgsfield và model catalog thực tế trên website.
- Cài Higgsfield Blender plugin trên Blender 5.1+.
- Kết nối thử Higgsfield MCP và Blender Bridge nếu DSH hỗ trợ transport/auth.
- Kết nối CoplayDev Unity MCP.
- Tạo một concept nhân vật, một weapon concept, một prop 3D và một video reference.
- Dùng Blender kiểm tra UV/material/export; đưa một asset test sang Unity.
- Ghi lại credit usage, thời gian, lỗi, định dạng và chất lượng đầu ra.

**Nghiệm thu:** DSH gọi được tool hoặc xác định chính xác connector/adapter còn thiếu; ít nhất một asset 2D và một asset 3D hoàn tất staging → review → Unity import; credit/cost log có thật.

Ước lượng: 3–7 ngày tùy khả năng MCP client và account access.

## Giai đoạn 2 — Combat Prototype

- Giáo Sơn Tinh, attack/combo cơ bản.
- Dash và một special attack.
- Damage, hitbox/hurtbox, knockback, hit reaction.
- 3 loại quái với hành vi khác nhau.
- Một arena và một mini-boss/boss prototype.
- VFX/audio phản hồi cơ bản; asset có thể dùng placeholder được duyệt.

**Nghiệm thu:** người chơi chiến đấu trong một phòng; đòn đánh, né, sát thương và AI hoạt động; gameplay được người thật thử và điều chỉnh.

Ước lượng: 2–4 tuần.

## Giai đoạn 3 — Roguelite Core

- Run Manager.
- Room/Encounter Manager.
- Reward selection.
- Seed để tái hiện run/test.
- Blessing/Curses data-driven.
- Victory/Death flow.

**Nghiệm thu:** chơi được một run qua nhiều phòng; reward ảnh hưởng build; kết thúc run đúng.

Ước lượng: 2–4 tuần.

## Giai đoạn 4 — Hub & Meta Progression

- Hub/bản doanh.
- Hồn Tinh và nâng cấp vĩnh viễn.
- Mở khóa cơ bản.
- Save schema/versioning, load, backup và migration test.

**Nghiệm thu:** sau khi chết, tiến trình vĩnh viễn được giữ đúng; nâng cấp có tác dụng; có thể bắt đầu run mới.

Ước lượng: 2–3 tuần.

## Giai đoạn 5 — Art Production & Vertical Slice

- Hoàn thiện Art Bible và reference sheets.
- Higgsfield tạo concept/visual assets; dùng Blender hoàn thiện 3D asset; coding models xây importer/editor tooling nếu cần.
- Hoàn thiện sprite, animation, vũ khí, environment, quái và Boss.
- VFX, UI, audio và game feel.
- Hoàn thiện một khu vực và chuỗi phòng.
- Cân bằng gameplay và UX.

**Nghiệm thu:** bản chơi thử có chất lượng gần mục tiêu mỹ thuật; người ngoài dự án có thể chơi mà không cần người phát triển hướng dẫn liên tục; asset nguồn có thể chỉnh sửa và trace được.

Ước lượng: 4–6 tuần sau khi core systems ổn định.

## Giai đoạn 6 — Content Production & Release Preparation

- Mở rộng phe Thủy Tinh và bộ vũ khí.
- Thêm biome, quái, elite, Boss, blessing, curse.
- Cốt truyện, hội thoại, cutscene.
- Cân bằng, accessibility, performance, regression.
- Build, store page, trailer, localization và legal review.

**Nghiệm thu:** đạt phạm vi phát hành được khóa trong GDD; build ổn định; có quy trình cập nhật và hỗ trợ người chơi.

Ước lượng: 4–9 tháng hoặc hơn, phụ thuộc phạm vi nội dung và số lượng tài sản.

# 11. Backlog ưu tiên

| Priority | Công việc | Owner chính | Đầu ra |
|---|---|---|---|
| P0 | Audit repository | Master + QA/Build Worker | Báo cáo hiện trạng và baseline |
| P0 | Xác nhận Unity version/render pipeline | Unity Architecture Worker | Technical baseline |
| P0 | Thu gom 10 ảnh reference và tạo Art Bible | Creative/Art Worker | Reference library |
| P0 | Chốt định nghĩa hai phe và vai trò Sơn Tinh/Thủy Tinh | Master + Game Design Worker | Design decisions |
| P0 | Kiểm tra Higgsfield Starter/catalog/credit surface | Creative/Art Worker | Model-access matrix và cost test |
| P0 | Test Higgsfield Blender Plugin/Bridge | Technical Art Worker | Blender PoC và connector report |
| P0 | Test Higgsfield MCP trong DSH | Master/Integration Worker | Connection + generation evidence |
| P1 | Player Controller | Gameplay Worker | Movement/facing/animation prototype |
| P1 | Combat Framework | Gameplay Worker | Attack/damage/hitbox/dash |
| P1 | Enemy AI | Gameplay Worker | Ba archetype quái |
| P1 | Combat test room | Gameplay + QA | Playable combat prototype |
| P1 | Tích hợp CoplayDev Unity MCP | Unity Architecture Worker | Editor automation được kiểm chứng |
| P2 | Blessing/Curses data | Roguelite Systems Worker | Ability pool v0.1 |
| P2 | Room/Run Manager | Roguelite Systems Worker | Run loop |
| P2 | Save/Meta Progression | Roguelite Systems Worker | Hồn Tinh và Hub |
| P2 | Chuẩn asset handoff Blender → Unity | Technical Art + Unity Worker | Manifest/export/import rules |
| P3 | Higgsfield → Blender art production | Creative + Technical Art | Approved 3D/2D assets |
| P3 | Boss/Vertical Slice art | Creative + Gameplay + QA | Vertical slice hoàn chỉnh |
| P4 | Genjutsu/cinematic/voice | Creative Worker | Trailer/cutscene/audio test |
| P4 | ComfyUI/Comfy MCP (nếu cần) | Technical Art Worker | Workflow bổ sung có benchmark |

# 12. Ngân sách và kiểm soát chi phí AI

## 12.1. Nguyên tắc billing Higgsfield

Phân biệt ít nhất ba bề mặt thanh toán:

| Bề mặt | Cơ chế | Quy tắc DSH |
|---|---|---|
| Higgsfield website/subscription | Plan + credits; một số model/tính năng có thể được gắn Unlimited theo điều kiện của plan | Có thể tận dụng quyền lợi web được cấp; xác nhận model, resolution và quota trên tài khoản |
| Higgsfield MCP / plugin / CLI / Blender plugin | Generation qua integration thường dùng credit theo giá tiêu chuẩn; không mặc định hưởng Unlimited/free website generation | Hiển thị/ghi nhận credit cost trước mỗi job; không batch lớn khi chưa duyệt |
| Higgsfield API | USD prepaid balance riêng, pay-per-generation; API catalog và giá có thể khác website | Chỉ dùng khi cần backend integration; estimate trước, log request ID/cost, kiểm tra expiry/terms |

Theo tài liệu Higgsfield API, API balance tách biệt subscription website; tài liệu MCP nêu generation qua MCP trừ credit tiêu chuẩn; trang Blender plugin hiển thị credit cost trên nút Generate. Cần đối chiếu account billing trước khi chạy production.

## 12.2. Quy tắc DSH cost control

- Tách ngân sách image, video, 3D, voice/audio và API.
- Mỗi task creative có credit/USD cap và số biến thể tối đa.
- Hiển thị cost estimate trước khi chạy nếu endpoint hỗ trợ.
- Draft/preview trước full render.
- Không chạy 4K hoặc nhiều variants cho concept chưa duyệt.
- Ghi provider, model ID, surface (web/MCP/Blender/API), request ID, credit/cost và output asset ID.
- Có retry policy và kiểm tra trạng thái job trước khi gửi lại để tránh duplicate charge.
- DSH phải đọc catalog/rate hiện tại; không hardcode đơn giá trong router.
- Tự dừng khi đạt giới hạn task/sprint và yêu cầu Master phê duyệt tăng hạn mức.

## 12.3. Gói Starter và FLUX.2 Pro

Người dùng cho biết gói Starter đang xem có quyền sử dụng FLUX.2 Pro. Ghi nhận đây là entitlement theo tài khoản/gói đang được người dùng xem, không phải bảo đảm model có mặt trên tất cả bề mặt tích hợp.

- Dùng FLUX.2 Pro ở website theo đúng điều kiện hiển thị trong account plan.
- Không mặc định quyền Unlimited trên website áp dụng cho MCP hoặc Blender plugin.
- Không mặc định FLUX.2 Pro nằm trong Blender plugin model list hoặc Higgsfield API catalog.
- Nếu cần model trong automation, kiểm tra dropdown/model catalog/API docs thực tế và giá/credit tương ứng.

## 12.4. Audio và API limitation

Tài liệu API Higgsfield hiện nêu chưa có standalone audio model trong API catalog; một số video models có native audio là tùy chọn. Trong khi đó, các tính năng voiceover, voice cloning và dubbing có thể có trên website/MCP tùy plan. Không đưa audio API độc lập vào kiến trúc bắt buộc trước khi xác minh endpoint.

## 12.5. Phần cứng local

- Inference của Higgsfield Blender plugin chạy trên cloud theo trang plugin; không cần GPU mạnh chỉ để gọi generation.
- GPU vẫn ảnh hưởng đến Blender viewport, Cycles/EEVEE local render và Unity Editor/game testing.
- ComfyUI local model là nhánh khác và phụ thuộc GPU/VRAM, backend, RAM, driver và workflow.
- Không cam kết model local chạy ổn trên cấu hình hiện tại nếu chưa benchmark.
- Có thể dùng cloud/API cho generation nặng; dùng local Blender để chỉnh sửa và Unity để kiểm thử.

# 13. Rủi ro và biện pháp kiểm soát

| Rủi ro | Tác động | Giải pháp |
|---|---|---|
| Asset AI không đồng nhất | Game thiếu bản sắc, nhân vật đổi diện mạo | Art Bible, reference sheets, Higgsfield prompt/reference governance, approval gate |
| Sprite sheet sai frame/pivot | Animation lỗi trong game | Kiểm tra frame, pivot, timing trong Unity |
| AI 3D mesh không game-ready | Nặng, UV/rig lỗi | Blender cleanup, UV/texture/retopo, poly budget và Unity import validation |
| MCP/Bridge thao tác sai asset/scene | Hỏng project hoặc ghi đè | Staging, file copy, versioning, backup, read-only first và approval trước write |
| Nhiều Agent sửa cùng file | Merge conflict, mất reference | File ownership, branch/workspace cô lập |
| Code sinh nhưng không chạy | Tiến độ giả | Build/test nghiệm thu bắt buộc |
| Quá nhiều hệ thống trước combat | Scope creep | Khóa vertical slice v0.1 |
| Video AI không phù hợp gameplay animation | Frame không ổn định | Chỉ dùng video AI cho cinematic/marketing |
| GPU local không đáp ứng | Viewport/render/test chậm hoặc model local không chạy | Tách cloud generation và local authoring; benchmark; fallback cloud/API |
| License model/asset không rõ | Rủi ro thương mại | Lưu license, model/provider, invoice và terms |
| Website Unlimited bị hiểu nhầm là áp dụng cho MCP/Blender/API | Credit hao nhanh | Phân biệt billing surface; test cost trước; không hardcode giả định Unlimited |
| DSH không hỗ trợ remote MCP/OAuth | Không kết nối được Higgsfield | Compatibility test; adapter/gateway an toàn nếu cần |
| Higgsfield credits/API balance bị tiêu hao ngoài dự kiến | Vượt ngân sách | Cost estimate, hiển thị bề mặt billing, per-task cap, approval và logging |

# 14. Phát hành và thương mại hóa

**Đề xuất chiến lược:** làm bản single-player PC trước, ưu tiên offline-first và local save trong v0.1 để tránh tạo backend không cần thiết. Có thể xem xét Steam là kênh phân phối quốc tế sau khi có vertical slice.

Trước khi phát hành tại Việt Nam hoặc thị trường khác, cần rà soát riêng:

- Phân loại game và thủ tục pháp lý tương ứng với cách game vận hành thực tế.
- Quyền sở hữu và quyền sử dụng code, hình ảnh, âm thanh, font, plugin và model output.
- License của Unity, asset store package, MCP và model weights/API.
- Phân loại độ tuổi và nội dung bạo lực.
- Điều khoản nền tảng phân phối, hoàn tiền, privacy và dữ liệu người chơi.

Không xem việc đăng game lên Steam là thay thế tự động cho nghĩa vụ pháp lý tại Việt Nam. Cần xác minh quy định có hiệu lực tại thời điểm phát hành và cấu trúc nhà phát hành.

# 15. Các quyết định còn chờ xác nhận

| ID | Quyết định | Khuyến nghị/trạng thái hiện tại |
|---|---|---|
| D-01 | Hai phe hoạt động thế nào? | v0.1 chọn Sơn Tinh; thiết kế mở rộng Thủy Tinh |
| D-02 | Sơn Tinh cầm giáo hay rìu trong vai trò nào? | Phân biệt vũ khí playable và vũ khí deity/boss |
| D-03 | Render approach cuối cùng? | URP 2D + layered depth; prototype kiểm tra trước |
| D-04 | Môi trường có cần 3D? | Bắt đầu 2D; thêm 3D props khi có giá trị |
| D-05 | Nền tảng phát hành? | PC trước; Steam là ứng viên |
| D-06 | Quy mô cuối cùng? | Indie thương mại có phạm vi kiểm soát |
| D-07 | Quy tắc tài nguyên khi chết? | Ghi rõ trong GDD trước Meta Progression |
| D-08 | DSH MCP client compatibility? | Test remote HTTP/Streamable HTTP, OAuth, tool refresh và file access |
| D-09 | Higgsfield Starter entitlement | Xác nhận chính xác FLUX.2 Pro, Unlimited, resolution và giới hạn trên account |
| D-10 | Model catalog theo từng bề mặt | Kiểm tra riêng website, Blender plugin, MCP và API; không suy diễn chéo |
| D-11 | Audio workflow | Xác minh voice/standalone audio endpoint; tách voice khỏi SFX/music nếu cần |
| D-12 | 10 ảnh reference ở đâu? | Đưa vào repo và lập manifest |
| D-13 | Mức sử dụng ComfyUI | Chỉ bật nếu Higgsfield không đáp ứng workflow/chi phí/chất lượng cần thiết |
| D-14 | Quy chuẩn asset runtime | Chốt canvas/PPU, texture size, poly budget, rig convention sau PoC |

## Quyết định đã chốt ngày 27/11/2026

- Unity là engine chính thức.
- Higgsfield là nền tảng Design & Creative Production chính.
- Coding models trong DSH chịu trách nhiệm code game và engineering.
- Blender là nơi hoàn thiện asset 3D, bao gồm UV/texture/material/rig/animation khi phù hợp.
- Unity là nơi tích hợp, thiết lập runtime material/prefab/Animator/VFX, kiểm thử và build.
- Higgsfield MCP và Higgsfield Blender Bridge là hai endpoint khác nhau.
- ComfyUI là lựa chọn bổ sung, không phải thành phần bắt buộc của pipeline ban đầu.

# 16. Tiêu chí “Done” cấp dự án

Một milestone chỉ được đánh dấu hoàn thành khi có đủ:

1. Code/asset nằm đúng vị trí và có version control.
2. Unity compile sạch hoặc có danh sách warning đã chấp thuận.
3. Scene chạy và luồng người chơi có thể kiểm thử.
4. Unit/PlayMode tests tương ứng đã chạy; có kết quả.
5. Build hoặc bằng chứng runtime phù hợp milestone.
6. Không phá chức năng đã nghiệm thu trước đó.
7. Tài liệu, README/backlog và trạng thái công việc được cập nhật.
8. Master Agent nghiệm thu; không chỉ dựa vào báo cáo tự đánh giá của Worker.

# 17. Tài liệu và nguồn tham khảo

Nguồn được tham chiếu để lập bản v1.1; đường dẫn, model catalog, giá và quyền truy cập có thể thay đổi. Kiểm tra lại trước khi cài hoặc mua dịch vụ.

## Unity

- Unity 6 support: https://unity.com/releases/unity-6/support
- Unity Manual: https://docs.unity3d.com/Manual/index.html

## Higgsfield — Platform, MCP, API, Blender Plugin

- Higgsfield for Blender: https://higgsfield.ai/plugins/blender
- Blender integration guide: https://higgsfield.ai/creator-hub/help-center/integrations/external-integrations-higgsfield
- Blender plugin article/Bridge setup: https://higgsfield.ai/blog/higgsfield-blender-plugin
- Higgsfield MCP overview: https://higgsfield.ai/creator-hub/help-center/integrations/what-is-higgsfield-mcp
- Higgsfield MCP endpoint: https://mcp.higgsfield.ai/mcp
- Higgsfield Blender Bridge endpoint: https://bridge.higgsfield.ai/mcp
- Higgsfield API overview: https://higgsfield.ai/creator-hub/help-center/integrations/what-is-the-higgsfield-api
- API console: https://open.higgsfield.ai/
- API docs: https://docs.higgsfield.ai/
- Changelog: https://higgsfield.ai/creator-hub/changelog
- Genjutsu: https://higgsfield.ai/genjutsu
- Genjutsu usage guide: https://higgsfield.ai/creator-hub/help-center/tools/how-do-i-use-genjutsu
- Pricing: https://higgsfield.ai/pricing

## MCP for Unity — CoplayDev

- GitHub: https://github.com/CoplayDev/unity-mcp
- Documentation: https://coplaydev.github.io/unity-mcp/
- Tool reference: https://coplaydev.github.io/unity-mcp/reference/tools

## ComfyUI — optional workflow engine

- ComfyUI: https://github.com/Comfy-Org/ComfyUI
- Comfy MCP: https://github.com/Comfy-Org/comfy-mcp
- Comfy MCP docs: https://docs.comfy.org/agent-tools/mcp

## Blender

- Blender Manual: https://docs.blender.org/manual/en/latest/
- Blender glTF: https://docs.blender.org/manual/en/latest/addons/import_export/scene_gltf2.html

## 3D Generation alternatives

- Tripo API: https://developers.tripo3d.ai/en/docs/introduction
- Tripo pricing: https://developers.tripo3d.ai/en/pricing
- Meshy: https://www.meshy.ai/
- Meshy API docs: https://docs.meshy.ai/

---

## Ghi chú tính chính xác của bản v1.1

- Những gì được xác nhận trực tiếp từ tài liệu thiết kế gốc vẫn được giữ ở Chương 2.
- Quyết định tách Higgsfield creative production khỏi coding models được người dùng chốt ngày 27/11/2026.
- Model catalog và tính năng Blender được mô tả theo trang Higgsfield for Blender tại thời điểm cập nhật; nhà cung cấp có thể thay model.
- FLUX.2 Pro Starter entitlement được ghi nhận theo thông tin người dùng cung cấp; quyền lợi cần kiểm tra trong account và không suy ra quyền có mặt trong Blender plugin/API.
- Chưa có repository audit đầy đủ ở cấp code/scene/prefab/build; không khẳng định các tích hợp đã được cài hoặc kiểm thử.
- Các MCP/Bridge chỉ được xem là hoạt động khi DSH thực sự kết nối, discover tools và hoàn thành PoC có bằng chứng.

## Kết luận

SƠN THỦY sẽ vận hành theo mô hình **Hybrid Creative + Coding**:

- **Higgsfield:** Design & Creative Production — tạo hình ảnh, video, voice/audio được hỗ trợ, 3D scene/model và creative work trong Blender.
- **Coding Models:** Software Engineering — code Unity/C#, gameplay, systems, AI, tools, test, debugging và build.
- **Blender:** hoàn thiện 3D asset — mesh, UV, texture, materials, baking, rigging, animation và export.
- **Unity:** tích hợp và vận hành game — runtime, URP materials, prefabs, Animator, VFX, test và build.
- **DSH Master:** điều phối, quản lý backlog, kết nối, chi phí, versioning và nghiệm thu.

Thứ tự phát triển vẫn là **audit repository → Unity foundation → creative stack PoC → combat prototype → roguelite core → meta progression → vertical slice → content production → release preparation**.

Higgsfield và các model AI làm tăng tốc creative production nhưng không bảo đảm asset tự động game-ready. Mọi asset phải qua Blender/Unity validation; mọi feature code phải chạy/test được. Ưu tiên hoàn thành một lát cắt nhỏ nhưng chơi tốt trước khi mở rộng quy mô.
