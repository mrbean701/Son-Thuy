# 12 — PIPELINE ASSET VÀ AI

> Phiên bản 1.0 · 2026-11-17 · Nhãn: 🟨 ĐỀ XUẤT
> 🟩 Ràng buộc: **D-016** — đã dừng sinh sprite gameplay bằng AI cho v0.1.

---

## 1. Nguyên tắc

### ① AI không làm asset cuối

🟩 **D-016.** AI đã thử và thất bại: pauldron đúng bên 0/8, giáo đúng bên 3/8, hướng mặt đúng 4/8, phong cách không khớp. Đó là **bằng chứng kỹ thuật**, không phải ý kiến.

**AI được dùng cho:**

| Được | Không được |
|---|---|
| Moodboard, ý tưởng | Sprite gameplay cuối |
| Reference cho hoạ sĩ | Atlas chính thức |
| Texture nền, nhiễu giấy | UI cuối chưa qua tay người |
| Mockup UI | Ảnh quảng cáo không ghi nguồn |
| Nháp hội thoại | Text cuối chưa biên tập |
| Sinh code mẫu | Code production chưa review |

### ② Mọi asset có nguồn gốc

Không có asset "không biết từ đâu". Mỗi file có một bản ghi provenance.

### ③ Không ghi đè asset đã duyệt

Asset `APPROVED` là **bất biến**. Muốn sửa → tạo phiên bản mới.

---

## 2. Vòng đời asset

```
REQUESTED
   ↓
REFERENCE_APPROVED
   ↓
DRAFTED (vẽ hoặc sinh)
   ↓
POST_PROCESSED (cắt, cân màu, dọn nền)
   ↓
STAGED (import vào Unity, chưa dùng)
   ↓
TECH_REVIEW ──✗──→ REWORK / REJECTED
   ↓ ✓
ART_REVIEW  ──✗──→ REWORK / REJECTED
   ↓ ✓
APPROVED
   ↓
IN_PRODUCTION
```

**Luật:**
- Không asset nào nhảy cóc quá **2** bước.
- `REJECTED` phải có lý do ghi lại.
- `REWORK` quay về `DRAFTED`, không quay về `REQUESTED`.

---

## 3. Cấu trúc thư mục

```
Assets/
├── Art/
│   ├── Characters/
│   │   ├── Generations/
│   │   │   ├── GEN-01/          ← sprite sheet, puppet parts
│   │   │   └── ...
│   │   ├── Enemies/
│   │   │   ├── ENM-W-01/
│   │   │   └── ...
│   │   └── Bosses/
│   ├── Environment/
│   │   ├── Kit/                 ← modular kit dùng chung
│   │   ├── Chapter1/
│   │   ├── Chapter2/
│   │   └── Chapter3/
│   ├── VFX/
│   ├── UI/
│   │   ├── Hud/
│   │   ├── Icons/
│   │   └── Fonts/
│   └── _Source/                 ← file gốc .aseprite, .psd (KHÔNG import)
├── Audio/
│   ├── Music/
│   ├── Sfx/
│   └── Voice/
├── Data/
│   ├── Definitions/
│   │   ├── Weapons/
│   │   ├── Enemies/
│   │   ├── Blessings/
│   │   └── ...
│   ├── Tuning/
│   └── Registry/
├── Prefabs/
│   ├── Actors/
│   ├── Rooms/
│   └── UI/
├── Scenes/
│   ├── Boot.unity
│   ├── Hub.unity
│   └── Runs/
└── Scripts/
    ├── Core/
    ├── Data/
    ├── Combat/
    ├── Actor/
    ├── Run/
    ├── Meta/
    ├── Presentation/
    └── App/
```

> **Luật:** `_Source/` nằm trong `.gitignore` hoặc LFS riêng. Không bao giờ để file `.aseprite` trong `Art/Characters/` — Unity sẽ import và làm chậm.

---

## 4. Quy ước đặt tên

| Loại | Mẫu | Ví dụ |
|---|---|---|
| Sprite đơn | `<ID>_<hướng>_<frame>` | `ENM-W-01_S_00.png` |
| Sprite sheet | `<ID>_<loại>.png` | `GEN-03_walk.png` |
| Puppet part | `<ID>_<bộ phận>.png` | `GEN-03_arm_upper_L.png` |
| Icon | `icon_<ID>.png` | `icon_WPN-S-01.png` |
| UI element | `ui_<khu>_<tên>.png` | `ui_hud_hp_ring.png` |
| VFX | `vfx_<tên>_<số>.png` | `vfx_stone_burst_03.png` |
| Định nghĩa | `<ID>.asset` | `WPN-S-01.asset` |
| Âm thanh | `sfx_<nhóm>_<tên>.wav` | `sfx_hit_stone_heavy.wav` |

**Hướng:** `S`, `SE`, `E`, `NE`, `N`, `NW`, `W`, `SW` (8 hướng, viết tắt 1–2 ký tự).

> 🟩 Theo `AGENTS.md`: tên file trong `Son_Thuy_Final/` là **tên kiến trúc cũ**, không mô tả nội dung. Không dùng chúng làm tên asset mới.

---

## 5. Import settings

### 5.1 Sprite nhân vật

| Trường | Giá trị | Lý do |
|---|---|---|
| Texture Type | `Sprite (2D and UI)` | |
| Sprite Mode | `Multiple` (sheet) hoặc `Single` | |
| Pixels Per Unit | **154,5** | 🟩 D-007 |
| Pivot | **Bottom Center** | 🟩 D-007 |
| Filter Mode | **Bilinear** | Xem §5.3 |
| Compression | **None** (staging) → `High Quality` (build) | |
| Max Size | 2048 | |
| Mesh Type | `Tight` | |
| Generate Mip Maps | ❌ | 2D orthographic |
| Alpha Is Transparency | ✅ | |
| Read/Write | ❌ | Tiết kiệm bộ nhớ |

### 5.2 Vì sao 340 px?

Tính toán — đây là **kiểm tra tính nhất quán** của D-007 và D-008:

```
Orthographic size = 7  →  chiều cao nhìn thấy = 14 đơn vị (mét)
Nhân vật cao 2,20 m  →  chiếm 2,20 / 14 = 15,7% chiều cao màn hình

Ở 1080p:  1080 × 0,157 = 169 px
Ở 1440p:  1440 × 0,157 = 226 px
Ở 4K:     2160 × 0,157 = 339 px  ← đúng bằng 340
```

> **Kết luận:** 340 px là độ phân giải **cho 4K**. Ở 1080p sprite được thu nhỏ 2×, nên **bilinear** là đúng (point sẽ răng cưa). Điều này cũng có nghĩa: vẽ ở 340 px là **đủ**, không cần vẽ 680 px.

### 5.3 Filter Mode

| Trường hợp | Filter |
|---|---|
| Sprite vẽ tay (mặc định) | **Bilinear** |
| Pixel art thuần | Point |
| UI icon nhỏ | Bilinear |

> Vì game **không** phải pixel art (D-005: flat cel, nét đậm), bilinear là lựa chọn đúng.

### 5.4 9-slice cho UI

Mọi khung UI dùng `Sprite Mode: Single` + `Border` để 9-slice. Không kéo giãn ảnh.

---

## 6. Git LFS

### 6.1 `.gitattributes`

```gitattributes
*.png filter=lfs diff=lfs merge=lfs -text
*.psd filter=lfs diff=lfs merge=lfs -text
*.aseprite filter=lfs diff=lfs merge=lfs -text
*.wav filter=lfs diff=lfs merge=lfs -text
*.mp3 filter=lfs diff=lfs merge=lfs -text
*.fbx filter=lfs diff=lfs merge=lfs -text
*.asset filter=lfs diff=lfs merge=lfs -text
*.unity filter=lfs diff=lfs merge=lfs -text
*.prefab filter=lfs diff=lfs merge=lfs -text
```

> ⚠️ **Hiện trạng:** theo `docs/PROJECT-BRIEF.md`, LFS **chưa được commit hiệu quả**. Đây là việc phải làm **trước** khi thêm art.

### 6.2 Quy trình

```
git lfs install
git lfs track "*.png"
git add .gitattributes
git commit -m "chore: enable LFS"
```

---

## 7. Chuyển đổi webp

🟩 Theo `AGENTS.md`: **mọi file `.webp` phải convert sang `.png` trước khi import**.

### 7.1 Script

```powershell
# Chạy từ thư mục gốc
Get-ChildItem -Recurse -Filter *.webp | ForEach-Object {
    $out = [System.IO.Path]::ChangeExtension($_.FullName, ".png")
    magick $_.FullName $out
    Write-Host "converted: $($_.Name)"
}
```

### 7.2 Luật

- Không bao giờ import `.webp` trực tiếp.
- Giữ file `.webp` gốc trong `_Source/` nếu cần đối chiếu.
- Kiểm tra alpha sau khi convert (webp có thể mất alpha).

---

## 8. Provenance

### 8.1 Bản ghi

Mỗi asset có một dòng trong `docs/art/ASSET-LOG.csv`:

```csv
asset_id,file,source_type,source_detail,author,date,license,status,notes
WPN-S-01,icon_WPN-S-01.png,hand_drawn,Nguyen A,2026-12-01,project_owned,approved,"
ENM-W-01,ENM-W-01_walk.png,hand_drawn,Nguyen A,2026-12-03,project_owned,approved,
CONCEPT-07,concept_dragon_v3.png,ai_generated,vilao:qsh/gemini-3.1-flash-lite-image,2026-11-20,generated,reference,"seed=12345; ref=01_Mat_Tien.webp"
```

### 8.2 Trường bắt buộc

| Trường | Ghi chú |
|---|---|
| `asset_id` | ID chuẩn |
| `file` | Đường dẫn tương đối |
| `source_type` | `hand_drawn`, `ai_generated`, `purchased`, `cc_licensed` |
| `source_detail` | Model/provider, hoặc tên nghệ sĩ |
| `date` | ISO 8601 |
| `license` | `project_owned`, `cc_by_4`, … |
| `status` | Theo vòng đời §2 |
| `notes` | Prompt, seed, ghi chú |

> **Luật:** asset không có dòng trong log **không được** vào build. Thêm một test build kiểm tra điều này.

---

## 9. Chính sách AI — chi tiết

### 9.1 Bảng quyết định

| Công việc | AI được làm | Người phải làm |
|---|---|---|
| Moodboard ý tưởng | ✅ 100% | Chọn lọc |
| Concept nhân vật | ✅ 90% | Duyệt + sửa |
| Reference cho hoạ sĩ | ✅ 100% | Duyệt |
| Sprite gameplay | ❌ | **100%** |
| Animation | ❌ | **100%** |
| UI cuối | ⚠️ mockup | **Vẽ lại** |
| Icon | ⚠️ nháp | **Vẽ lại** |
| Texture nền | ✅ | Kiểm tra |
| Nhạc/SFX | ⚠️ nháp | **Thu âm hoặc mua** |
| Hội thoại nháp | ✅ | **Biên tập** |
| Mô tả item | ✅ | **Biên tập** |
| Code | ✅ | **Review + test** |

### 9.2 Lý do D-016 vẫn đúng

AI sinh ảnh hiện tại **không giữ được**:

| Yêu cầu | AI làm được? |
|---|---|
| Pauldron bên trái nhất quán 8 hướng | ❌ (0/8) |
| Giáo bên phải nhất quán | ❌ (3/8) |
| Hướng mặt đúng | ❌ (4/8) |
| Nét đậm đều, không răng cưa | ❌ |
| Đúng palette 8 màu | ❌ |
| Pivot đáy–giữa chính xác | ❌ |
| Nhất quán giữa các frame animation | ❌ |

> AI có thể tiến bộ. **Đánh giá lại mỗi 6 tháng.** Nhưng tiêu chuẩn không đổi: phải đạt **10/10** kiểm tra ở [09 §12](09-NGHE-THUAT-VA-NHAN-DIEN.md) trước khi dùng làm sprite.

### 9.3 Nếu đánh giá lại

Khi thử lại AI, dùng **cùng** bài kiểm tra đã dùng cho D-016:

| Test | Ngưỡng đạt |
|---|---|
| Pauldron bên trái | 8/8 |
| Giáo bên phải | 8/8 |
| Hướng mặt | 8/8 |
| Silhouette 64 px | 8/8 đọc được |
| Palette | 8/8 trong bảng màu |
| Phong cách | 5/5 người duyệt nói "khớp" |

> Ngưỡng là **tuyệt đối**, không phải "tốt hơn trước".

---

## 10. Ngân sách asset

| Hạng mục | Số lượng | Ghi chú |
|---|---|---|
| Sprite nhân vật (puppet parts) | 84 | 6 GEN × 14 |
| Sprite vũ khí (parts) | 72 | 12 × 6 |
| Sprite địch (parts) | 168 | 21 × 8 |
| Sprite boss (frame-by-frame) | ~800 | 4 boss |
| Môi trường (kit + prop + decal) | 131 | |
| UI | ~60 | |
| Icon | ~50 | |
| VFX | ~40 atlas | |
| Âm thanh | ~200 file | |
| **Tổng file** | **~1.600** | |

> Con số này giả định **phương án puppet** ở [09 §7](09-NGHE-THUAT-VA-NHAN-DIEN.md). Frame-by-frame sẽ là ~11.000 file.

---

## 11. Kiểm tra trước khi commit asset

| # | Kiểm tra |
|---|---|
| 1 | File là `.png`, không phải `.webp` |
| 2 | Có dòng trong `ASSET-LOG.csv` |
| 3 | PPU đúng 154,5 (sprite nhân vật) |
| 4 | Pivot đáy–giữa |
| 5 | Không có trong `_Source/` bị import |
| 6 | Đã qua `git lfs track` |
| 7 | Kích thước file < 2 MB (trừ boss) |
| 8 | Tên theo quy ước §4 |

---

## 12. Những sai lầm phải tránh

| ❌ | Hậu quả |
|---|---|
| Import `.webp` | Unity xử lý sai alpha |
| Để `.aseprite` trong `Assets/Art` | Import chậm, dung lượng lớn |
| Không dùng LFS | Repo phình, clone chậm |
| Ghi đè asset đã duyệt | Mất lịch sử, không truy vết |
| Asset không có provenance | Rủi ro pháp lý |
| Dùng AI làm sprite vì "nhanh" | Vi phạm D-016, sai canon |
| Đặt tên theo tên cũ trong `Son_Thuy_Final/` | Vô nghĩa |

---

## Lịch sử phiên bản

| 1.0 | 2026-11-17 | Tạo mới: vòng đời 9 bước, import settings, provenance, chính sách AI | DeepSeek Harness |
