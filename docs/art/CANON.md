# SƠN THỦY — CANON & STYLE LOCK (bản nháp để chốt ý tưởng)

Mục đích: chốt các quyết định **không thể để AI tự chọn**, để mọi ảnh concept sau đó
cùng một thế giới hình ảnh. Đây là bản nháp — sửa được, nhưng sửa thì phải sinh lại ảnh.

## 1. Style block (dán nguyên văn vào mọi prompt)

```
Flat 2D game sprite illustration, comic ink line art: bold clean dark outlines (3-5px at 1024),
flat cel color fills with ONE soft shadow tone only, no gradients, no airbrush, no texture noise.
Full body, centered, feet visible, pure white background, game-ready readable silhouette at 128px.
No text, no border, no frame, no aura, no watermark, no multiple characters.
```

Negative:
```
text, watermark, signature, border, frame, scenery, background, gradient, airbrush, photorealistic,
3d render, blur, noise, extra limbs, deformed, cropped feet, turnaround sheet, split panels
```

## 2. Tỷ lệ & khung hình

| Loại | Tỷ lệ | Chiều cao khung | Ghi chú |
|---|---|---|---|
| Nhân vật người | 7 đầu | 1024×1024, nhân vật chiếm ~85% | chân luôn trong khung |
| Quái nhỏ | 3–4 đầu | 1024×1024 | |
| Quái lớn | 5–6 đầu | 1024×1024 | có thể tràn ngang |
| Prop / vũ khí | — | 1024×1024, 1 vật thể | nền trắng, không tay cầm |
| Bối cảnh | 16:9 | 1536×864 | riêng block style, không dùng negative "scenery" |

## 3. Canon Sơn Tinh — CHỐT

- **Pauldron (giáp vai) ở vai TRÁI** — đúng ở **5/6 pose** của sheet (3/4 pose hướng + 2 pose combat).
- **Giáo cầm tay PHẢI**, vắt chéo qua vai phải, mũi giáo hướng lên-trái.
- Tóc: búi cao, 1 trâm ngang, ruy băng teal buông sau gáy.
- Trang phục: mình trần, quấn teal quanh hông (nút thắt giữa, 2 dải buông trước), váy vảy đồng, quần túi nâu, chân đất.
- Bracer: cả hai tay, bản tay phải kim loại vàng, tay trái da nâu.

> Nguồn gốc mâu thuẫn (đã kiểm lại ảnh 2026-11-17): sheet `03` vẽ pauldron **đúng vai TRÁI ở pose front, back, side-phải và 2 pose combat**; chỉ pose **side nhìn sang trái** (ô dưới-trái) vẽ lệch sang vai phải. Bản thật sự bị **lật ngang** là sprite V1 `SonThuy/Assets/Sprites/Char_SonTinh_Front.png` (pauldron vai phải + giáo tay TRÁI) — xem D-003.
> Canon trên lấy theo **đa số (5/6 pose)**. Muốn đổi thì đổi ở đây, đừng sửa từng ảnh.

## 4. Canon Thủy Tinh — CHỐT

- **Pauldron san hô ở vai PHẢI**, tay trái cầm đinh ba (đối xứng gương với Sơn Tinh).
- Tóc: dài buông, kẹp vỏ sò, màu xanh đen ánh lục.
- Trang phục: giáp vảy cá xanh thẫm, choàng lưới rêu, chân trần ướt.
- Luôn có nước nhỏ giọt / vệt ẩm trên người.

## 5. Palette (hex)

| Vùng | Màu | Hex |
|---|---|---|
| Da Sơn Tinh | nâu ấm | `#C98B62` / sáng `#E0A87C` / tối `#8E5A3A` |
| Tóc | đen ánh lục | `#1B1A22` |
| Teal (khăn, ruy băng) | xanh ngọc | `#2F8F86` / sáng `#46B3A4` |
| Đồng (giáp, giáo) | vàng đồng | `#B98A4B` / sáng `#D9AE6A` |
| Vải nâu (quần) | nâu xám | `#6B5A48` |
| Nước / Thủy Tinh | teal thẫm | `#0E3B4A` |
| Phát sáng cyan | lõi nước | `#3FE0E0` |
| Vực / bóng | navy | `#081B24` |

## 6. Ngôn ngữ thiết kế hai phe

- **Sơn Tinh**: ấm — đồng, đá, gỗ, lông thú; góc cạnh, khối nặng; viền dày.
- **Thủy Tinh**: lạnh — san hô, vỏ, vây, xúc tu; mềm, cong, ướt; viền mảnh hơn + 1 điểm cyan phát sáng.
- Quy tắc đọc silhouette: mỗi quái phải nhận ra phe chỉ bằng **hình bóng đen** ở 64px.

## 7. Quy trình sinh ảnh concept

1. Chọn model theo vai trò: `nano` (nhân vật có ref), `flare` (quái/prop nét sắc), `lite` (nháp).
2. Prompt = style block + mô tả + negative.
3. Kiểm tra ở 1024 và 128px; loại nếu silhouette không đọc được.
4. 3–4 biến thể mỗi asset, chọn 1, ghi vào `CONCEPT-TEST-0x.md`.
5. Ảnh chốt → `Art/Concepts/approved/` → mới đưa sang Unity.

## 8. Đã chốt 2026-11-17 (trước đây là "chưa chốt")

Chi tiết + lý do + hệ quả: `docs/DECISIONS.md`.

- **Camera: 3/4 top-down (Hades)** — CHỐT (D-001). Đúng `Son_Thuy_Tong_Hop.md` §1.
  Scene `Encounter01` side-scroller chỉ còn là scaffold; sprite gameplay vẽ hướng 3/4.
- **Hình thức art: 2D cho gameplay, 3D cho hero shot / boss intro** — CHỐT (D-002).
- **Pauldron Sơn Tinh: vai TRÁI** — CHỐT (D-003, giữ nguyên §3). Sprite V1 vẽ sai vai, vẽ lại.

- **Số hướng sprite: 8 hướng** — CHỐT (D-004). Lật ngang không còn là cơ chế tiết kiệm hướng;
  sheet `03_Goc_Nghiem_Thu.webp` mới có 4 hướng, còn thiếu 4 hướng chéo.
- **Kỹ thuật shade: flat cel, 1 lớp shadow, viền đậm** — CHỐT (D-005), đúng như style block §1.
  "Hades style" trong `Tong_Hop.md` §1 hiểu là bố cục · góc máy · màu rực, **không** phải tô bóng nhiều lớp.
- **Ref 8 hướng chụp ở 30°** — CHỐT (D-006): 30° là góc nâng khi render ref từ mesh 3D, không phải camera trong game.
- **Sprite H = 340 px · PPU 154,5 · 17 frame/hướng** — CHỐT (D-007), suy từ camera ortho 7 (khung dọc 14 m) ở 1080p.
- **Camera trong game PHẲNG: pitch 0, mặt phẳng XY** — CHỐT (D-008); cảm giác 3/4 do nét vẽ, không do camera nghiêng.
- **Va chạm di chuyển dùng `CharacterController`, không ghi `transform.position`** — CHỐT (D-009): motor gọi
  `Move(velocity * dt)` mỗi frame (không gravity, z = 0 — D-008), giữ API `Velocity` · `Facing` cho test/animation;
  knockback = impulse vào vận tốc, không `AddForce`; quái xô đẩy nhau phải mở D mới. (+ `ApplyImpulse`/`impulseDamping` 40 — bổ sung 2026-11-17; ba kênh vận tốc: input · impulse · scripted — D-012)
- **Khối va chạm là đường tròn 0,35 m ở CHÂN, không phải thân cao 2 m** — CHỐT (D-010): `CharacterController`
  radius 0.35 · height 0.70 · center (0,0,0) · minMoveDistance 0; `transform.position` là **điểm chân**, mesh
  placeholder là child lệch **+1 m** theo y; tốc độ theo GDD §2.2 (4.5 m/s · 40 m/s² · 55 m/s²).
- **Hitbox đòn đánh là cung quét bằng số, không phải trigger 2D** — CHỐT (D-011): mỗi đòn một lần
  `ArcHitbox.Query(origin, direction, reach, arcDegrees, mask)` = `Physics.OverlapSphere` trên mặt phẳng XY, lọc góc ≤ arc/2,
  dedupe theo `IDamageable` (một mục tiêu nhiều collider vẫn trúng **1 lần**); cần hitbox bật/tắt theo frame thì **mở D mới**. (+ phải loại trừ attacker — đính chính 2026-11-17)
- **Motor có kênh vận tốc thứ ba “scripted” cho chuyển động có ngân sách** — CHỐT (D-012): `DriveScripted(velocity, seconds, distance)` ·
  `ClearScriptedVelocity()` · `IsScripted`/`ScriptedVelocity`; ngân sách tiêu theo **quãng** nên dash đúng 3,5 m bất kể frame time.

Bảng phân loại asset: `docs/art/REFERENCE-MANIFEST.md`.
