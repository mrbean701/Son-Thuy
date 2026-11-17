# 13 — ĐỘI MÁY CÔNG CỤ

> Phiên bản 1.0 · 2026-11-17
> ⚠️ **Giá và tên model thay đổi liên tục.** Mọi con số giá trong file này là **đo lường lịch sử** từ tài liệu của dự án, không phải giá hiện tại. **Kiểm tra lại** trước khi mua.

---

## 1. Bản đồ công cụ theo giai đoạn

```
Ý TƯỞNG          SẢN XUẤT           LẮP RÁP            PHÁT HÀNH
─────────        ──────────         ─────────          ─────────
AI sinh ảnh  →   Aseprite/Krita  →  Unity 2D Anim  →  Steam
Blender      →   Photoshop       →  Unity URP      →  Cloud Build
Text AI      →   Spine (tuỳ)     →  Blender (3D)   →  CI
```

---

## 2. Công cụ đã có trong workspace

Theo `docs/HANDOFF.md` và `AGENTS.md`:

| Công cụ | Vị trí | Trạng thái |
|---|---|---|
| Unity Editor | `D:\App\Unity\6000.6.9f1\Editor\Unity.exe` | ✅ Đã cài, license Personal |
| Unity project | `E:\Project\Son Thuy\SonThuy` | ✅ URP 2D |
| MCP for Unity | port 6400 (stdio) | ✅ 49 tool `mcp__unity__*` |
| Blender | `D:\App\Blender\blender.exe` (5.3) | ✅ Đã cài |
| BlenderMCP bridge | port 9876 | ✅ (phải mở Blender trước) |
| Skills | `C:\Users\thang\.dsh\skills` | ✅ Đã cài |
| Git | — | ⚠️ Chỉ 1 commit, LFS chưa hiệu quả |

### 2.1 Skill nào gọi khi nào

| Việc | Skill |
|---|---|
| Cài/mở/quản lý Unity, build, test | `unity-cli` |
| Tạo project Unity mới | `new-unity-project` |
| Gọi 49 tool `mcp__unity__*` | `unity-mcp-orchestrator` |
| Pixel-perfect, sprite, tilemap | `2d-pixel-perfect`, `sprite-editor`, `manage-sprite-atlas`, `create-tile-palette-or-rule-tiles` |
| URP, post-processing, shader | `urp-postprocessing`, `shader-graph-create-custom-node`, `migrate-birp-to-urp` |
| UI | `ui-ugui`, `ui-uitk`, `ui-imgui` |
| Âm thanh | `audio-setup-mixers`, `optimize-audio` |
| Đóng gói | `manage-cloud-build`, `optimize-web` |

> **Luật:** gọi `skill(name="...")` **trước** khi làm việc Unity. Danh sách này không tự hiện trong session.

---

## 3. Model sinh ảnh — dùng cho gì

### 3.1 Đo lường lịch sử (từ tài liệu dự án)

Bảng dưới đây là kết quả test **trước đây** của dự án, ghi trong `Art/Concepts/STYLE-LOCK.md`:

| Model | Dùng cho | Chi phí đo được | Ghi chú |
|---|---|---|---|
| `vux2/gemini-nano-banana-2.1` | Sửa ảnh tham chiếu (giữ nhân vật) | 55 credits | Tốt nhất cho "giữ nhất quán" |
| `qsh/gemini-3.1-flash-lite-image` | Nháp nhanh | 20 credits | Rẻ, dùng để thử ý tưởng |
| `skm/gpt-image-2.6-flare` | Prop/địch nét sắc | 148 credits | Đắt, dùng có chọn lọc |

> 🟥 **Chưa kiểm chứng lại** trong phiên này. Model có thể đã đổi tên, đổi giá, hoặc ngừng. Phải chạy `list_models` (nếu có) hoặc thử 1 ảnh trước khi cam kết.

### 3.2 Ba công cụ sinh ảnh sẵn có

| Công cụ | Khi nào dùng | Hạn chế |
|---|---|---|
| **Vilao AI** (`vilao_generate_image`, `vilao_edit_image`) | Concept, moodboard, sửa ảnh giữ nhân vật | Cần API key; giá theo ảnh |
| **Command Goat** (`command_generate_image`) | Ảnh nhanh, không cần ref | Chỉ text→ảnh |
| **ComfyUI local** (`generate_image`) | Khi cần kiểm soát (ControlNet, inpaint, upscale) | Cần GPU; phải bật ComfyUI |

> 🟩 Theo `docs/art/DIRECTIONS.md`: ControlNet **chạy được** nhưng chậm (196–233 s/ảnh với `--backend diffusion=cpu`). Đây là lý do nó bị bỏ.

### 3.3 Quy tắc dùng model sinh ảnh

| ✅ Nên | ❌ Không nên |
|---|---|
| Thử 3–5 ý tưởng concept/ngày | Sinh 100 ảnh rồi chọn 1 |
| Dùng `edit` để giữ nhân vật nhất quán | Sinh lại từ đầu mỗi lần |
| Ghi lại prompt + seed + model | Không ghi gì |
| Dùng ảnh làm **reference** cho hoạ sĩ | Dùng ảnh làm **sprite** |

> **Nhắc lại D-016:** AI **không** làm sprite gameplay. Không có ngoại lệ cho tới khi đạt 10/10 kiểm tra.

---

## 4. Công cụ sản xuất sprite

### 4.1 So sánh

| Công cụ | Giá | Ưu | Nhược | Khuyến nghị |
|---|---|---|---|---|
| **Aseprite** | ~$20 | Chuẩn ngành pixel/sprite, animation timeline, xuất sheet | Trả phí | ✅ **Mua** |
| **Krita** | Miễn phí | Vẽ tốt, có animation timeline cơ bản | Không chuyên sprite | ✅ Dùng được |
| **Photoshop** | ~$23/tháng | Mạnh nhất | Đắt, nặng | Chỉ nếu đã có |
| **GIMP** | Miễn phí | Đủ dùng | UI kém | Phương án cuối |
| **LibreSprite** | Miễn phí | Fork Aseprite cũ | Không cập nhật | Không khuyến nghị |

> **Khuyến nghị:** Aseprite cho sprite + Krita cho concept lớn.

### 4.2 Cấu hình Aseprite cho dự án

| Cài đặt | Giá trị |
|---|---|
| Canvas | 340 × 340 px (nhân vật) |
| Color mode | RGB |
| Palette | Nạp `palette-son.gpl` / `palette-thuy.gpl` |
| Grid | 8×8 |
| Onion skin | 2 frame trước/sau |
| Xuất | PNG sequence, `%id%_%dir%_%frame%` |

### 4.3 Puppet rigging

| Công cụ | Giá | Ghi chú |
|---|---|---|
| **Unity 2D Animation** | **Miễn phí, đã cài** (`com.unity.2d.animation` 16.0.0) | ✅ Khuyến nghị chính |
| **Spine** | $69–$349 | Mạnh hơn, nhưng thêm license |
| **DragonBones** | Miễn phí | Ít hỗ trợ hơn |

> **Khuyến nghị:** Unity 2D Animation. Đã có sẵn, không thêm chi phí, tích hợp trực tiếp.

---

## 5. Công cụ 3D và blockout

| Công cụ | Vai trò | Trạng thái |
|---|---|---|
| **Blender 5.3** | Blockout, reference render, hero shot | ✅ Đã cài |
| BlenderMCP | Điều khiển Blender từ agent | ✅ Có (phải mở Blender trước) |
| **Unity ProBuilder** | Blockout trong Editor | ⚠️ Chưa cài (`com.unity.probuilder`) |

### 5.1 Dùng Blender cho gì

🟩 D-002 cho phép 3D cho **hero shot, boss intro, blockout** — không cho gameplay.

| Việc | Blender? |
|---|---|
| Blockout phòng để test tỷ lệ | ✅ |
| Render reference 8 hướng cho hoạ sĩ | ✅ (theo D-006: pitch 30°, ortho 2,930766, 1024²) |
| Hero shot cho store page | ✅ |
| Boss intro cinematic | ✅ |
| Sprite gameplay | ❌ |

> ⚠️ Theo `docs/art/DIRECTIONS.md`: **không bao giờ** dùng render 3D thô làm sprite cuối (vi phạm D-005).

---

## 6. Steam

### 6.1 Tính năng cần dùng

| Tính năng | Khi nào | Ghi chú |
|---|---|---|
| **Steam Cloud (Auto-Cloud)** | Trước Early Access | Dùng `Application.persistentDataPath` |
| **Achievements** | Trước Early Access | ~20 thành tựu |
| **Steam Input** | Khi có tay cầm | Hỗ trợ 300+ thiết bị |
| Leaderboards | ❌ Không cần | Game single-player |
| Workshop | ❌ v1.0 | Cân nhắc hậu phát hành |
| Remote Play | Tự động | Không cần làm gì |

### 6.2 Auto-Cloud — cấu hình

Theo [tài liệu Steam](https://partner.steamgames.com/doc/features/cloud?language=english):

| Root | Dùng cho |
|---|---|
| `WinAppDataLocalLow` | Windows (đúng với `persistentDataPath`) |
| `MacAppSupport` | macOS |

**Subdirectory:** `<Company>/<Product>` — chứa `save.json`.

> **Luật:** dùng `Application.persistentDataPath`, **không** hard-code đường dẫn. Như vậy Auto-Cloud hoạt động mà không cần code riêng.

### 6.3 Yêu cầu build

| Nền tảng | Yêu cầu |
|---|---|
| Windows 10/11 | x64, DirectX 11+ |
| macOS | Universal (Intel + Apple Silicon), ký số |
| Steam | Steamworks SDK, `steam_appid.txt` chỉ trong dev |

> ⚠️ Dự án **chưa có** `com.rlabrecque.steamworks.net`. Phải thêm trước khi tích hợp.

---

## 7. Âm thanh

| Công cụ | Vai trò | Chi phí |
|---|---|---|
| **Reaper** | Biên tập, mix | $60 (license cá nhân) |
| **Audacity** | Cắt, chuẩn hoá | Miễn phí |
| **FMOD / Wwise** | Middleware | Miễn phí (bản indie) / đắt |
| **Unity Audio Mixer** | Đủ cho dự án | Miễn phí |

### 7.1 Khuyến nghị

- **Không** dùng middleware ở v1.0. Unity Audio Mixer đủ.
- Thu âm nhạc cụ thật nếu có thể (trống đồng, chiêng, đàn đá).
- Nếu không thu được → mua pack hoặc sinh bằng AI rồi **biên tập lại**.

### 7.2 Kênh mix

| Kênh | Nội dung |
|---|---|
| `Master` | |
| `Music` | Nhạc nền |
| `SFX` | Hiệu ứng |
| `Voice` | Thoại (nếu có) |
| `Ambience` | Môi trường |

> Skill `audio-setup-mixers` có sẵn để dựng cấu trúc này.

---

## 8. Công cụ code

### 8.1 Trong stack của chủ dự án

| Công cụ | Vai trò | Trạng thái |
|---|---|---|
| **DeepSeek Harness** | Agent viết code + tài liệu | ✅ Session hiện tại |
| **Command Goat** | Agent sinh ảnh + code | ✅ Có tool `command_generate_image` |
| **OpenCode Go** | Agent code | 🟨 Có trong stack, chưa dùng trong phiên này |
| **Vilao.ai** | Sinh/sửa ảnh concept | ✅ `vilao_generate_image`, `vilao_edit_image` (cần API key) |
| **fal.ai** | Backend sinh ảnh/audio/model 3D | ✅ Đã nối trong Unity MCP (`generate_image`, `generate_audio`, `generate_model`) |
| **VNAIPRO** | Ứng viên cho **giọng nói tiếng Việt** (TTS/voice) | 🟥 **Chưa xác minh** chức năng và giá — kiểm tra trước khi cam kết |
| **Blender** | Blockout, reference render, hero shot | ✅ 5.3 đã cài |
| **ComfyUI** | Sinh ảnh local (ControlNet, inpaint) | ⚠️ Cần GPU + bật server |
| **Unity MCP** | Điều khiển Editor từ agent | ✅ 49 tool `mcp__unity__*` |

> **Ghi chú về VNAIPRO:** nếu nó làm được TTS tiếng Việt chất lượng tốt, nó giải quyết một vấn đề lớn — 890 câu thoại × 7 tone (xem [16 §10](16-PHU-LUC-A-THAO-LUAN-THIEN-AN.md)) là **không thể thu âm thủ công** với một người. Nhưng phải nghe thử trước: giọng TTS sai sẽ phá toàn bộ không khí của [16](16-PHU-LUC-A-THAO-LUAN-THIEN-AN.md).
>
> Nếu TTS không đủ tốt → chuyển sang **chỉ chữ** (không có voice), và bù bằng nhạc + ambience. Đây là phương án hợp lệ.

### 8.2 Nguyên tắc dùng AI viết code

| ✅ | ❌ |
|---|---|
| Sinh code mẫu, hiểu API | Merge không review |
| Viết test | Tin test mà không chạy |
| Refactor có test bọc | Refactor không test |
| Giải thích lỗi | Sửa mù |

> **Luật:** mọi code AI sinh phải qua **review + test**. Không có ngoại lệ.

---

## 9. Bảng quyết định: dùng gì cho việc gì

| Việc | Công cụ | Chi phí |
|---|---|---|
| Ý tưởng concept | Vilao (`qsh/gemini-3.1-flash-lite-image`) | Rẻ |
| Concept chi tiết | Vilao (`vux2/...`) + sửa tay | Trung bình |
| Blockout phòng | Unity ProBuilder hoặc Blender | Miễn phí |
| Reference 8 hướng | Blender render | Miễn phí |
| Sprite nhân vật | **Aseprite (tay)** | $20 + **thời gian** |
| Puppet rig | **Unity 2D Animation** | Miễn phí |
| Animation | **Unity 2D Animation** | Miễn phí |
| Boss animation | Aseprite frame-by-frame | $20 + thời gian |
| VFX | Unity Particle System | Miễn phí |
| UI | Unity uGUI + Aseprite | Miễn phí |
| Nhạc | Thu âm / mua pack | $0–500 |
| SFX | Mua pack / sinh AI | $0–200 |
| Code | Agent + review | Theo usage |
| Build | Unity Cloud Build hoặc local | Miễn phí / $ |
| Phát hành | Steam Direct | **$100** |

---

## 10. Chi phí ước tính tối thiểu

| Hạng mục | Chi phí |
|---|---|
| Aseprite | $20 |
| Steam Direct | $100 |
| Asset pack (nếu mua) | $0–300 |
| Nhạc/SFX pack | $0–500 |
| AI credits (concept) | $20–100/tháng |
| **Tổng tối thiểu** | **~$140** |
| **Tổng thoải mái** | **~$1.000** |

> Chưa tính **thời gian người**. Nếu thuê hoạ sĩ: $2.000–8.000 cho vertical slice (xem [09 §7](09-NGHE-THUAT-VA-NHAN-DIEN.md)).

---

## 11. Cạm bẫy công cụ đã gặp

Đây là bài học thật từ phiên làm việc này. Ghi lại để không lặp.

| Cạm bẫy | Triệu chứng | Cách tránh |
|---|---|---|
| `bash` tool hỏng | `WSL (11 - Relay) ERROR: execvpe(/bin/bash) failed` | Dùng `win_bash` |
| `research` tool trả rác | Kết quả về VPN, YouTube không liên quan | Dùng `web_search` + `web_fetch` |
| Subagent fail không kết quả | "failed before it finished" | Chia việc nhỏ; không dựa hoàn toàn |
| MCP dependency tuyệt đối | `file:C:/Users/thang/.dsh/...` chặn clone sạch | Chuyển sang git URL hoặc vendor |
| Blender bridge không lên | Tool báo không kết nối | **Mở Blender trước** |
| Unity bridge không lên | 49 tool không có | **Mở Editor trước**, port 6400 |
| LFS chưa hiệu quả | File lớn vào repo thường | `git lfs install` + commit `.gitattributes` **trước** |

---

## 12. Những gì **không** mua/không dùng

| ❌ | Lý do |
|---|---|
| Spine (nếu đã có Unity 2D Animation) | Trùng chức năng, thêm license |
| FMOD/Wwise | Không cần cho quy mô này |
| Photon/netcode | Không có multiplayer |
| Asset Store sprite pack | Không khớp phong cách |
| AI sprite generator | D-016 |
| Tilemap cho môi trường | Đã chọn vẽ tay + modular kit |

---

## Lịch sử phiên bản

| 1.0 | 2026-11-17 | Tạo mới: bản đồ công cụ, chi phí, cạm bẫy | DeepSeek Harness |
