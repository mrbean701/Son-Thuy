# Sơn Thủy — hướng dẫn cho agent

Game **2.5D roguelike** kiểu Hades, bối cảnh Sơn Tinh / Thủy Tinh, engine **Unity**.
Tài liệu gốc: `Son_Thuy_Final/Son_Thuy_Tong_Hop.md` (nguồn sự thật duy nhất về nội dung).
**Trạng thái dự án + việc tiếp theo: `docs/HANDOFF.md` — đọc file này trước khi bắt đầu.**
**Hiện trạng + risk register + backlog: `docs/PROJECT-BRIEF.md`. Quyết định đã chốt: `docs/DECISIONS.md`.**
**Bàn giao phiên Discovery 2026-11-17: `docs/NEXT-SESSION-BRIEF.md` — đọc trước khi tin bất kỳ con số nào về repo.**
**MCP đang nối gì + cách thêm MCP mới: `docs/MCP.md`.**
**Định hướng dài hạn: `docs/MASTER-v1.1.md` — đọc khối ERRATA ở đầu file trước; nó ghi rõ chỗ nào của tài liệu gốc đã lỗi thời so với repo.**

**Trạng thái: Phase 0 / Discovery.** Chưa có sản phẩm. `SonThuy/Assets/Scenes/Arena_03.unity` + build trong `%TEMP%` là
**harness kỹ thuật** (capsule, hộp màu, 0 sprite) — không phải game, không nâng cấp thành sản phẩm.

## Skill phải gọi trước khi làm việc Unity

Dùng tool `skill(name="...")` với đúng tên dưới đây — danh sách này không tự hiện trong session:

| Việc | Skill |
|---|---|
| Cài/mở/quản lý Unity Editor, build, test | `unity-cli` |
| Tạo project Unity mới | `new-unity-project` |
| Gọi 49 tool `mcp__unity__*` (scene, script, asset, test) | `unity-mcp-orchestrator` |
| Pixel-perfect, sprite, tilemap, atlas | `2d-pixel-perfect`, `sprite-editor`, `manage-sprite-atlas`, `create-tile-palette-or-rule-tiles` |
| URP, post-processing, shader | `urp-postprocessing`, `shader-graph-create-custom-node`, `migrate-birp-to-urp` |
| UI | `ui-ugui`, `ui-uitk`, `ui-imgui` |
| Âm thanh | `audio-setup-mixers`, `optimize-audio` |
| Đóng gói | `manage-cloud-build`, `optimize-web` |

## Quy ước dự án

- **Art**: gameplay 2D **flat cel 1 lớp shadow** (D-005), camera **3/4** (D-001), sprite **8 hướng** (D-004). Ảnh semi-realistic (09, 10) chỉ là moodboard, không phải chuẩn để dựng sprite.
- **Tra asset**: tên file trong `Son_Thuy_Final/` là tên kiến trúc cũ, **không mô tả nội dung** — tra `docs/art/REFERENCE-MANIFEST.md` trước khi dùng.
- **Không bịa** fact ngoài `Son_Thuy_Tong_Hop.md`.
- **Asset**: convert `.webp` → `.png` trước khi import; đặt tên theo nội dung, không theo tên file kiến trúc cũ.
- **Scene/prefab**: thay đổi qua MCP (`mcp__unity__manage_scene`, `manage_gameobject`, `manage_prefab`), không sửa YAML bằng tay. Nếu MCP không mounted thì YAML là đường duy nhất — khi đó grep theo **GUID** trong `.meta` (grep theo tên script ra 0 hit) và chạy lại test suite.
- **Git**: bật LFS cho `Assets/**` trước khi thêm art.

## Trạng thái môi trường

- Unity Editor: **đã cài** `D:\App\Unity\6000.6.9f1` (6000.6.9f1, license Personal). Project: `SonThuy/` (URP 2D, có MCP for Unity + glTFast).
- MCP bridge: đã nối (49 tool `mcp__unity__*`), stdio port 6400. Mở Editor là bridge tự lên (`MCPForUnity.UseHttpTransport=false` đã set).
- Blender 5.3: `D:\App\Blender\blender.exe`, cầu BlenderMCP ở `C:\Users\thang\.dsh\runtimes\blender-mcp` (port 9876) — phải mở Blender trước.
- Skills: đã cài trong `C:\Users\thang\.dsh\skills`.
- Chi tiết đầy đủ (đường dẫn, key, pipeline, bài học, chi phí): `docs/HANDOFF.md`.
