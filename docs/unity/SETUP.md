# SONTHUY — Unity project setup

## Vị trí

| Thứ | Đường dẫn |
|---|---|
| Project Unity | `E:\Project\Son Thuy\SonThuy` |
| Editor | `D:\App\Unity\6000.6.9f1\Editor\Unity.exe` |
| Log | `E:\Project\Son Thuy\logs\unity-editor-sonthuy.log` |
| MCP package | `C:\Users\thang\.dsh\runtimes\unity-mcp\MCPForUnity` (file: dependency) |

## Mở project

```cmd
"D:\App\Unity\6000.6.9f1\Editor\Unity.exe" -projectPath "E:\Project\Son Thuy\SonThuy"
```

Bridge MCP tự bật ở `127.0.0.1:6400` (EditorPrefs `MCPForUnity.UseHttpTransport = false`).
Nếu không thấy instance: `Window → MCP for Unity → Connect`, hoặc chạy kèm
`-executeMethod MCPForUnity.Editor.McpCiBoot.StartStdioForCi`.

## Cấu hình đã áp

- Template **Universal 2D** (URP 17.6.0 + 2D packages) — lấy từ
  `com.unity.template.2d-cross-platform-2d-7.0.0.tgz` vì `-createProject -template` không áp template.
- 55 dependency trong `Packages/manifest.json` (URP, 2D animation/sprite/tilemap/aseprite, Input System, MCP).
- Scripts: `Assets/Scripts/Greybox/` (`PlayerMover.cs`, `BackdropFit.cs`).
- Scene chính: **`Assets/Scenes/Encounter01.unity`** (đã đặt trong Build Settings).

> ⚠️ Theo **D-001** (`docs/DECISIONS.md`), camera đích là **3/4 top-down như Hades**.
> Scene này là side-scroller nên **chỉ còn là scaffold** để kiểm tra tỉ lệ/bố cục — không phải hình dạng đích.


## Encounter01 — nội dung

Camera: orthographic, **size 4.2**, vị trí `(0.6, 2.0, -10)`, nền `#0B1114`.

| Object | Sprite | Cao (unit) | x |
|---|---|---|---|
| `Backdrop_Shrine` | `Env_Shrine_SonTinh` (auto-fit) | phủ camera | 0 |
| `Player_SonTinh` | `Char_SonTinh_Front` + `PlayerMover` | 2.2 | −5.2 |
| `Enemy_ThuyBinh` | `Enemy_ThuyBinh` | 2.6 | −1.6 |
| `Enemy_ThuyXa` | `Enemy_ThuyXa` | 1.9 | 2.0 |
| `Boss_GiaoLong` | `Boss_GiaoLong` | 4.4 | 5.6 |

- `PlayerMover`: A/D hoặc ←/→, speed 4, clamp ±8.2.
- `BackdropFit`: co giãn sprite nền phủ kín camera mọi aspect (`[ExecuteAlways]`).
- `Ground`, `Bound_Left/Right` đã ẩn (giữ lại làm mốc, chưa cần collider).

## Sprite đang dùng

`Assets/Sprites/` — PNG nền trong suốt, cắt từ ảnh concept (flood-fill nền trắng,
PPU 100, không mipmap, alphaIsTransparency):

`Char_SonTinh_Front.png`, `Enemy_ThuyBinh.png`, `Enemy_ThuyXa.png`, `Boss_GiaoLong.png`

Ảnh gốc (chưa cắt) nằm ở `Assets/Art/Refs/`, dùng làm tham chiếu.

## Việc chưa làm

- Chưa có gameplay thật: chưa có collider, hitbox, AI, animation.
- Art hiện là **concept** — chỉ để chốt tỉ lệ/bố cục, chưa phải sprite production.
- Chưa setup sorting layer chuẩn, chưa có đèn 2D, chưa có scene Thủy cung.
