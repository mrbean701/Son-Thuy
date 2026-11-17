# Sơn Thủy — bản chơi thử (Windows)

> **Đây KHÔNG phải game Sơn Thủy.** Đây là prototype kỹ thuật (greybox): capsule + hộp màu, không dùng sprite nào.
> Nó chỉ tồn tại để kiểm va chạm, camera, input, HUD, test và pipeline build. Đã bị user bác vì trông như hộp di chuyển.
> Đừng dùng nó để đánh giá dự án. Bối cảnh đầy đủ: `docs/NEXT-SESSION-BRIEF.md`.

**Chạy:** nhấn đôi `C:/Users/thang/AppData/Local/Temp/sonthuy-play/SonThuy.exe` — cửa sổ 1280×720 (kéo giãn được).
Thoát: nút X của cửa sổ. Chưa có pause. Đây là **Development Build** (góc dưới-phải có chữ "Development Build").

- Scene trong bản build: **Assets/Scenes/Arena_03.unity** (scene duy nhất).
- Unity 6000.6.9f1 · build 15:17 17/11/2026 · 2 quái + HUD.

## Phím điều khiển — đọc từ code, không đoán

| Việc | Phím | Nguồn |
|---|---|---|
| Di chuyển 8 hướng | **W A S D** hoặc **↑ ← ↓ →** | `Assets/Scripts/Player/PlayerMotor8Way.cs:299-325` |
| Tốc độ chạy | 4.5 m/s | `PlayerMotor8Way.cs:22` (`speed = 4.5f`) |
| Đánh thường | **Chuột trái** hoặc **J** | `Assets/Scripts/Game/PlayerInputBridge.cs` (GDD §2.3) |
| Dash | **Space** hoặc **Shift** | `PlayerInputBridge.cs` — 2 lượt, hồi 1 lượt 1.2 s |
| Skill (giáo) | **Chuột phải** hoặc **K** | `PlayerInputBridge.cs` — hồi 8 s |
| Pause | **Esc** | `PlayerInputBridge.cs` — treo đồng hồ, bấm lại để chạy tiếp |
| Tương tác | **E** | **chưa nối** — chưa có đối tượng nào để tương tác |

Bảng phím lấy đúng GDD §2.3 (`docs/GDD-v0.1.md:121-129`): J/chuột trái · Space/Shift · K/chuột phải · Esc.
Mỗi lần bấm đều ghi một dòng `[InputBridge] INPUT_*` vào `Player.log` (thư mục `%USERPROFILE%\AppData\LocalLow\DefaultCompany\2D_URP`).

## Bản này đã có gì

- **8 hướng** facing + **combo 3 đòn**: 12 / 12 / 20 sát thương, khung 300 / 300 / 540 ms (`PlayerAttack.cs:71-73`).
- **HP 100**, i-frame 600 ms sau khi trúng đòn, choáng 250 ms, knockback (`PlayerHealth.cs`).
- **Dash**: 3.5 m trong 0.18 s, 2 lượt, hồi 1 lượt 1.2 s, i-frame 20–140 ms (`PlayerDash.cs:30-42`).
- **Skill giáo**: 35 sát thương (mục tiêu sau 26.25 rồi 19.6875), hồi 8 s, tầm 6 m, cast 250 ms
  (đi chậm ×0.20 trong lúc cast) (`PlayerSkill.cs:34-59`).
- **2 quái**: Thủy Binh (HP 40, đánh 8, telegraph 0.50 s, 2.2 m/s, đi vòng được vật cản) và
  Thủy Xạ (HP 26, đạn 6, telegraph 0.70 s, giữ 5–7 m, bắn 2 phát rồi nghỉ 2.4 s, có vạch ngắm).
- **HUD** góc trên-trái: thanh HP (xanh >60% / vàng 30–60% / đỏ <30%), 2 chấm dash, thanh hồi skill.

Màu để nhận diện (đều là capsule/khối placeholder, chưa có sprite): player vàng · dummy tím ·
Thủy Binh cyan · Thủy Xạ trắng · khối cam = vật cản.

## Bản này chưa có

- Chưa có **Thủy Xà, Thủy Tướng, Giao Long**; **chưa có sprite thật** (toàn bộ là capsule màu).
- **Chưa có âm thanh**, chưa có phòng/door, chưa có lưu game, chưa có màn hình chết + chơi lại.
- Khi HP về 0: nhân vật khoá input 1.5 s rồi đứng yên (chưa có màn hình chết).

## Nếu ai build lại

`BuildScript.BuildWindows` đóng gói **đúng một scene** lấy từ hằng `BuildScript.PlayableScenePath`
(`Assets/Scenes/Arena_03.unity`). **Đừng** quay lại lấy `EditorBuildSettings.scenes`: Build Settings đang để
`Encounter01` ở index 0 nên player sẽ mở sai scene (đúng lỗi đã xảy ra ở t50 — cửa sổ mở cảnh đền vẽ tay).

```
SONTHUY_BUILD_PATH="C:/Users/thang/AppData/Local/Temp/sonthuy-play/SonThuy.exe" \
  Unity.exe -batchmode -quit -projectPath "E:/Project/Son Thuy/SonThuy" -executeMethod BuildScript.BuildWindows
```

## 3 câu hỏi cần bạn trả lời sau khi chơi

1. Tốc độ chạy **4.5 m/s** và dash **3.5 m** có quá nhanh hay quá chậm không?
2. Telegraph **0.50 s** của Thủy Binh có đủ thời gian để bạn đọc và né không?
3. Skill hồi **8 s** có quá lâu không?

(Ghi chú thẳng: hiện chưa bấm được đánh/dash/cast nên 3 câu trên chỉ trả lời được sau khi có lớp input —
xem mục phím điều khiển.)
