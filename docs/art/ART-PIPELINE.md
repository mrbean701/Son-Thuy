# Pipeline asset 3D (image → mesh) — Sơn Thủy

Cập nhật: 2026-11-17. Trạng thái: **đã chạy thật 1 vòng**, kết quả dùng được ở mức blockout/nền tảng.

## Chuỗi công cụ

| Bước | Công cụ | Ghi chú |
|---|---|---|
| 1. Ảnh nguồn | Vilao API (model `vux2/gemini-nano-banana-2.1`) hoặc sprite đã cắt nền | Ảnh phải **1 nhân vật, nền trơn, toàn thân** |
| 2. Vuông hoá | `Tools/models/fal_3d.py` dựng canvas 1024² nền `#EBEBEB`, padding 880px | PNG trong suốt phải đặt lên nền sáng, không để alpha |
| 3. Sinh mesh | `fal-ai/trellis` (fal.ai queue) | ~15–20 s/asset, GLB, texture 1024 |
| 4. Import Unity | `com.unity.cloud.gltfast` + `import_model_file` | Project đã cài glTFast; shader `Shader Graphs/glTF-pbrMetallicRoughness` |
| 5. Kiểm tra | `manage_camera screenshot` với `Preview3D_URP.asset` | Project mặc định **2D Renderer** nên đèn 3D bị bỏ qua → phải đổi pipeline tạm, xong trả lại `UniversalRP.asset` |

## Kết quả thử nghiệm — `Thủy Binh`

- Input: `SonThuy/Assets/Sprites/Enemy_ThuyBinh.png` (944×1274, đã cắt nền) → `Art/3D/input/thuybin-square.png`
- Output: `Art/3D/raw/20261117-003638-thuybin-trellis.glb` (1.829.192 B), request `01a1e56e-1f1f-71d2-9bcc-33c7296c6022`
- Thời gian: generation 3,1 s + export 14,9 s ≈ **18 s**
- Trong Unity: `Assets/Generated/AI3D/ThuyBinh_AI_Trellis.glb`, 1 mesh, **12.512 vert / 15.600 tri**, 1 material, texture **1024×1024**, scale chuẩn 2,3 m
- Ảnh: `Assets/Screenshots/trellis_thuybin_front.png` (render), `trellis_thuybin_trial.png` (so với blockout)

### Đánh giá

Đạt:
- Giữ đúng thiết kế concept: mũ đầu cá 2 hốc mắt cyan, giáp vai nhiều lớp, đinh ba gai, choàng rêu rách, chân màng.
- Silhouette đọc tốt ở khoảng cách gameplay; tỷ lệ người 2,3 m hợp lý.
- Texture tự sinh khớp màu concept (navy/teal/rêu), không cần gán tay.

Chưa đạt:
- Chi tiết "nhão" ở vùng tay–đinh ba (mesh dính), mép áo/rêu lởm chởm.
- Chưa có UV sạch để vẽ lại texture, chưa rig/skinning, không có LOD.
- Nếu dùng cho gameplay thật vẫn cần: retopo tay (hoặc giảm poly + smooth), bố cục lại tay cầm vũ khí, rig bằng Mixamo/Blender.

## Quy ước dùng

- **Nhân vật/quái có silhouette phức tạp** → AI 3D làm base, retopo + rig thủ công.
- **Prop cứng** (giáo, đinh ba, khiên) → dựng tay trong Blender nhanh và sạch hơn.
- **Art cuối cùng của game vẫn là sprite 2D** (Hades style); mesh 3D dùng để: blockout tỷ lệ, reference pose, và render sprite sheet nếu cần nhiều góc.
- Chi phí: Trellis ~$0,02–0,03/asset. 60 asset ≈ $1,5–2.

## Kết quả thử nghiệm — `Sơn Tinh` (2 phiên bản)

### V1 — giữ nguyên giáo trong ảnh nguồn (loại)
- Input `Art/3D/input/sontinh-square.png` (từ `Char_SonTinh_Front.png`) → `Art/3D/raw/20261117-005054-sontinh-trellis.glb` (1.568 KB, 17 s), request `01a1e57b-6604-7791-b91a-d0dbf71dc9fa`
- Unity: 8.905 vert / 11.238 tri, bounds 1.19×2.30×1.88 (depth lớn bất thường), shader glTF PBR
- **Lỗi**: cây giáo (vật mảnh, chéo người) bị tái tạo sai — cán gãy, lưỡi rời nằm ngang hông. Thân người đạt.
- Kết luận: **không nên đưa vũ khí mảnh vào ảnh nguồn 3D**; tách vũ khí thành asset riêng (cũng đúng thiết kế hệ ban phước đổi vũ khí).

### V2 — tách vũ khí khỏi thân (dùng)
- Sửa ảnh bằng Vilao `vilao_edit_image` (nano 55đ, 38,4 s):
  `Art/Concepts/raw/20261117-005438-sontinh-nospear.jpg` — xoá giáo + dây đeo, giữ nguyên mặt/tóc/giáp/khăn teal/quần/chân đất.
- Vuông hoá → `Art/3D/input/sontinh-body-square.png`
- `fal-ai/trellis` → `Art/3D/raw/20261117-005643-sontinh-body-trellis.glb` (1.551 KB, 14,6 s), request `01a1e57f-e2fc-7331-8d20-8c741e7cce0f`
- **Blender**: `Art/3D/blend/sontinh_ai3d.blend`, scene `SontinhAI3D`, object `SonTinh_Body` — **7.646 vert / 9.430 poly**, dims 0,90×0,69×**2,20 m**, 3 material
- **Unity**: `Assets/Generated/AI3D/SonTinh_Body_AI3D.glb`, đặt trong `Assets/Scenes/SonTinh3D_Test.unity`, scale 2,202, bounds 0,90×2,20×0,69; ảnh `Assets/Screenshots/sonTinh_body_unity.png`
- Chất lượng: tỷ lệ chuẩn, pauldron đúng vai TRÁI (khớp CANON), khăn teal/váy vảy/bracer rõ; **mặt còn mờ, chi tiết mắt chưa sắc** — cần texture 2K hoặc sculpt lại đầu nếu dùng cận cảnh.

### Bài học vận hành
- `blender_bridge` chạy script trên **main thread** của Blender → mọi lệnh render/`read_factory_settings` dài sẽ chặn socket và có thể làm Blender thoát. Chỉ nên gửi script ngắn, không render nặng qua bridge.
- Render EEVEE trên máy này (RX 580) làm Blender crash 2 lần → dùng viewport Material Preview hoặc render trong Unity để đánh giá.
- Muốn xem lại nhân vật trong Blender: mở trực tiếp `Art/3D/blend/sontinh_ai3d.blend` (đã lưu sẵn camera/lights/khung hình).

## Việc còn lại

1. ~~Thử nhân vật chính Sơn Tinh~~ ✔ (V1/V2 ở trên) — còn: làm sắc mặt (texture 2K hoặc dựng lại đầu).
2. Tạo **giáo riêng** bằng Trellis từ `Art/Concepts/raw/20261116-220714-prop-spear-teal-dragon.png` rồi gắn vào tay phải trong Blender.
3. So sánh `fal-ai/hunyuan3d/v2` (textured) với Trellis trên cùng input.
4. Thử retopo/rig: Blender + Mixamo, đo thời gian thực tế cho 1 nhân vật.
5. Quyết định: sprite 2D thuần (rẻ, đúng Hades) hay 3D→render sprite (đắt hơn nhưng xoay góc được).
