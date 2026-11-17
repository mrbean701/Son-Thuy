# Sơn Thủy — trạng thái cài đặt (DSH Desktop)

Cập nhật: 2026-11-15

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
2. **Chưa có Unity Editor**: `mcp__unity__*` sẽ báo lỗi cho tới khi cài Unity 6 LTS + mở project có package MCP for Unity.
3. Chưa tạo project Unity, chưa bật Git LFS.

## Đang chờ: cài Unity (cần quyền admin)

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
