# Sơn Thủy — trạng thái cài đặt (DSH Desktop)

Cập nhật: 2026-11-15

> **⚠️ FILE NÀY ĐÃ LỖI THỜI.** Nguồn sự thật về môi trường bây giờ là `AGENTS.md` §"Trạng thái môi trường" + `docs/HANDOFF.md`.
> Thực tế 2026-11-27: Unity **đã cài** ở `D:\App\Unity\6000.6.9f1` (6000.6.9f1, license Personal), project `SonThuy/` đã có MCP for Unity
> (**vendor** trong `SonThuy/Packages/com.coplaydev.unity-mcp`), Git LFS đã bật, bridge ở `127.0.0.1:6400` khi mở Editor.
> Giữ file này chỉ để tra lại đường đi và backup cũ.

## Đã cài

| Hạng mục | Nguồn | Vị trí | Trạng thái |
|---|---|---|---|
| 37 skill Unity chính thức | github.com/Unity-Technologies/skills | `C:\Users\thang\.dsh\skills\<tên-skill>` | Đã cài, hiển thị trong Skill Center |
| Skill điều phối MCP | github.com/CoplayDev/unity-mcp (`unity-mcp-skill`) | `C:\Users\thang\.dsh\skills\unity-mcp-orchestrator` | Đã cài |
| MCP server Unity | github.com/CoplayDev/unity-mcp | `C:\Users\thang\.dsh\runtimes\unity-mcp` | Đã cài, chạy qua `.venv` |
| DSH bridge row | `cordis.patch.yml` → `mcp-unity` | profile desktop | Đã bật, 49 tool `mcp__unity__*` |

Backup patch: `C:\Users\thang\.dsh\profiles\desktop\cordis.patch.yml.bak-before-unity-mcp-20261115`

## Kiểm chứng

- MCP: model đếm được **49 tool** `mcp__unity__*` (apply_text_edits, batch_execute, create_script, manage_scene, run_tests, ...).
- Skill: gọi `skill(name="unity-cli")` → **load thành công**, base `C:\Users\thang\.dsh\skills\unity-cli`.
- Skill Center: 81 user skill, các skill Unity hiện "Invokable: model / user".

## Hạn chế đã biết

1. **Model không tự thấy danh sách skill** trong session (skill catalog không được phát). Skill vẫn load được nếu gọi đúng tên. Nếu cần tự động gợi ý, thử đổi cách dispatch tool trong Settings → Agent loop.
2. ~~**Chưa có Unity Editor**~~ → **ĐÃ XONG**: Editor `D:\App\Unity\6000.6.9f1`, 49 tool `mcp__unity__*` chạy được (đã kiểm 2026-11-27: đọc scene, đọc console, tạo/xoá GameObject).
3. ~~Chưa tạo project Unity, chưa bật Git LFS~~ → **ĐÃ XONG**: project `SonThuy/` (URP 2D); LFS hiệu lực, `git lfs ls-files` = 165 file.

## ~~Đang chờ: cài Unity (cần quyền admin)~~ — đã xong, giữ lại để tra lỗi cũ

- Đã tải xong: `C:\Users\thang\Downloads\UnityHubSetup-x64.exe` (184 MB)
- Đã tải xong: `C:\Users\thang\Downloads\UnitySetup64-6000.0.64f1.exe` (3.8 GB)
- Cài silent bị **UAC chặn** (phiên shell không elevated, người dùng không ở máy để bấm Yes).
- Khi có mặt: chạy `Tools\install-unity.cmd` bằng **Run as administrator**, hoặc bảo agent chạy lại và bấm Yes.
- Sau khi cài: mở Unity Hub → đăng nhập tài khoản Unity → kích hoạt license Personal (miễn phí).
- Editor sẽ nằm ở `C:\Program Files\Unity\6000.0.64f1\Unity.exe`.

## Bước tiếp theo

1. Cài Unity Hub + Unity 6 LTS (xem mục trên).
2. Tạo project URP 2D trong repo `Son-Thuy`, bật LFS.
3. Cài package MCP for Unity vào project (Window → MCP for Unity → Install).
4. Convert 10 ảnh webp → png, đổi tên theo nội dung.
5. Prototype: 1 phòng + 1 enemy + 1 vũ khí + 1 ban phước.
