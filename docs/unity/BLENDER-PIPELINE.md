# Pipeline Blender → Unity (đã test 17/11/2026)

## Trạng thái: CHẠY ĐƯỢC
Blockout Sơn Tinh dựng bằng script Python trong Blender, export FBX, import vào Unity, gán lại material, render preview.

- Blender: 5.3.0 — `D:\App\Blender\blender.exe`
- Fork BlenderMCP: `C:\Users\thang\.dsh\runtimes\blender-mcp` (addon.py khớp bản cài trong `%APPDATA%\Blender Foundation\Blender\5.3\scripts\addons`)
- Bridge: socket `127.0.0.1:9876`, bật bằng `start_bridge.py` (enable addon + `blender_mcp.start_server`)
- Script dựng nhân vật: `C:\Users\thang\.dsh\runtimes\blender-mcp\build_sontinh.py` → object `ST_Blockout`, 2.736 vert / 2.486 face, lưu `sontinh_blockout.blend`

## Đường đi của asset
1. Blender `run_python` → dựng primitive, gán material màu palette CANON, join thành 1 object, origin ở (0,0,0) dưới chân.
2. `blender_bridge import_model` → `format: fbx` (project KHÔNG có glTFast), `object_names`, `target_size` (m), `save_prefab: true`.
   Kết quả: `Assets/Generated/Imported/SonTinh_Blockout.fbx` + `Assets/Generated/Imported/Prefabs/SonTinh_Blockout.prefab`, scale chuẩn hoá 0.01, bounds 0.68×2.00×0.44 m.
3. Unity: import tự gán shader `Universal Render Pipeline/2D/Sprite-Lit-Default` (vì project là URP 2D) + GIỮ tên material gốc (`ST_Skin.001`, `ST_Scale.001`, `ST_Bronze.001`, `ST_Teal.001`, `ST_Hair.001`, `ST_Cloth.001`).
4. Gán lại material bằng `execute_code` (map tên → màu palette + metallic) — script mẫu trong `Assets/Editor/` nếu cần chạy lại.

## Vấn đề đã gặp và cách xử lý
| Vấn đề | Nguyên nhân | Xử lý |
|---|---|---|
| Model nhìn phẳng, không đổ bóng | URP **2D Renderer** bỏ qua đèn 3D | Tạo `Assets/Settings/Preview3D_URP.asset` (UniversalRendererData) + gán tạm vào `QualitySettings.renderPipeline`, chụp xong trả lại `Assets/Settings/UniversalRP.asset` |
| Model quay lưng vào camera | Blender −Y (mặt) → Unity +Z | Xoay object 180° quanh Y sau khi import, hoặc đặt camera ở +Z |
| Material mất màu/không metallic | FBX không mang theo màu node của Blender | Map theo tên material → tạo `Universal Render Pipeline/Lit` mới |
| Chân/tay rời rạc | Blockout primitive | Chấp nhận ở giai đoạn blockout; bước sau là retopo/skin |

## Việc còn lại để thành asset game
1. Dựng lại hình khối sát concept (tỷ lệ 7,5 đầu, pauldron, bracers, tua rua) + bề mặt vảy.
2. Rig (armature) + skin weight → AnimationClip idle/walk/attack.
3. Chọn hướng render: nếu game vẫn 2D sprite thì dùng Blender để **render sprite sheet** thay vì đưa mesh vào Unity runtime.
4. Nếu chuyển 3D thật: thêm URP 3D renderer riêng, đổi pipeline của project, dựng lighting.

## Ghi chú
- Blender phải đang chạy + addon server bật thì bridge mới gọi được.
- `blender_bridge import_model` tự tạo prefab và đặt vào scene đang mở.
- Scene test: `Assets/Scenes/SonTinh3D_Test.unity` (camera `PreviewCamera`, `KeyLight`, `FillLight`, `Floor`).
