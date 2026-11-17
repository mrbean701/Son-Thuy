# SƠN THỦY — BỘ TÀI LIỆU THIẾT KẾ ĐẦY ĐỦ

> Phiên bản: **1.0** · Ngày: **2026-11-17** · Trạng thái dự án: **Phase 0 / Discovery**
> Người soạn: phiên làm việc DeepSeek Harness · Phạm vi: tài liệu thiết kế, **không phải mã nguồn**

---

## 0. Đọc mục này trước

Bộ tài liệu này **không thay thế** các tài liệu đã có trong `docs/`. Nó là lớp **thiết kế sản phẩm** nằm trên lớp **kỷ luật kỹ thuật** đã được chốt.

Thứ tự ưu tiên khi có xung đột — **cao hơn thắng**:

| # | Nguồn | Vai trò | Ghi chú |
|---|---|---|---|
| 1 | `docs/DECISIONS.md` (D-001…D-018) | Quyết định kỹ thuật đã chốt | **Bất khả xâm phạm** trong bộ tài liệu này |
| 2 | `docs/art/CANON.md` §1–§6 | Chuẩn thị giác | Màu, silhouette, outline |
| 3 | `Son_Thuy_Final/Son_Thuy_Tong_Hop.md` | Nguồn sự thật nội dung gốc | 30 dòng, do chủ dự án viết |
| 4 | **Bộ tài liệu này** (`docs/son-thuy/`) | Thiết kế chi tiết | Mọi thứ không có ở #1–#3 đều là **đề xuất** |
| 5 | `docs/GDD-v0.1.md` | Bản nháp prototype | Nhiều số liệu hữu ích, **chưa được duyệt** |
| 6 | `SON_THUY_Project_Proposal_and_Roadmap_v1.0.md` | Đề xuất cũ | Đã lạc hậu ở phần giá cả/model |

### Ba nhãn trạng thái — xuất hiện xuyên suốt

Mỗi tuyên bố thiết kế trong bộ tài liệu này mang một trong ba nhãn. **Không có nhãn thứ tư.**

- 🟩 **CHỐT** — đã có trong `DECISIONS.md`, `CANON.md` hoặc `Son_Thuy_Tong_Hop.md`. Không được đổi nếu không sửa nguồn.
- 🟨 **ĐỀ XUẤT** — do phiên này thiết kế, dựa trên ràng buộc của chủ dự án. **Cần chủ dự án duyệt** trước khi thành canon.
- 🟥 **GIẢ THUYẾT** — suy luận kỹ thuật chưa kiểm chứng bằng playtest. Phải đo trước khi tin.

> Nếu một con số không có nhãn, mặc định nó là 🟨 **ĐỀ XUẤT**.

---

## 1. Mục lục

| File | Nội dung | Ai đọc |
|---|---|---|
| [01-TAM-NHIN-VA-DINH-VI.md](01-TAM-NHIN-VA-DINH-VI.md) | Tầm nhìn, trụ cột thiết kế, định vị thể loại, USP, đối tượng | Tất cả |
| [02-COT-TRUYEN-VA-BA-CHUONG.md](02-COT-TRUYEN-VA-BA-CHUONG.md) | Cốt truyện, ba chương, tuyến nhiệm vụ, kết | Narrative, design |
| [03-THE-GIOI-VA-THUAN-THUYET.md](03-THE-GIOI-VA-THUAN-THUYET.md) | Thế giới, pantheon, **dẫn nguồn văn hóa** | Narrative, art |
| [04-GAMEPLAY-LOOP-VA-CAU-TRUC-RUN.md](04-GAMEPLAY-LOOP-VA-CAU-TRUC-RUN.md) | Vòng lặp, cấu trúc run, chết–tái sinh, thế hệ | Design, dev |
| [05-CHIEN-DAU-VA-VU-KHI.md](05-CHIEN-DAU-VA-VU-KHI.md) | Chiến đấu, 6 vũ khí mỗi phe, kỹ năng, hitstop | Design, dev |
| [06-DOI-THUONG-VA-BOSS.md](06-DOI-THUONG-VA-BOSS.md) | Kẻ địch thường/elite/leader, boss ba chương | Design, art |
| [07-HE-THONG-TANG-TIEN.md](07-HE-THONG-TANG-TIEN.md) | Nguyên hồn, ban phước/nguyền rủa, thiên ân ẩn, vàng, shop | Design, systems |
| [08-CAN-BANG-SO-LIEU.md](08-CAN-BANG-SO-LIEU.md) | Toàn bộ bảng số, công thức, đường cong | Design, balance |
| [09-NGHE-THUAT-VA-NHAN-DIEN.md](09-NGHE-THUAT-VA-NHAN-DIEN.md) | Định hướng thị giác, Đông Sơn, sprite spec | Art |
| [10-KIEN-TRUC-UNITY.md](10-KIEN-TRUC-UNITY.md) | Kiến trúc Unity đề xuất, assembly, module | Dev |
| [11-DU-LIEU-LUU-TRU-VA-TIET-KIEM.md](11-DU-LIEU-LUU-TRU-VA-TIET-KIEM.md) | ScriptableObject, save schema, versioning | Dev |
| [12-PIPELINE-ASSET-VA-AI.md](12-PIPELINE-ASSET-VA-AI.md) | Quy trình asset, trạng thái duyệt, provenance | Art, producer |
| [13-DOI-MAY-CONG-CU.md](13-DOI-MAY-CONG-CU.md) | Model/plugin/skill đề xuất + giá | Producer, tech |
| [14-LO-TRINH-PHAT-TRIEN.md](14-LO-TRINH-PHAT-TRIEN.md) | Lộ trình 7 giai đoạn, cổng kiểm soát | Producer, tất cả |
| [15-RUI-RO-VA-NGUON-THAM-KHAO.md](15-RUI-RO-VA-NGUON-THAM-KHAO.md) | Risk register, câu hỏi mở, thư mục nguồn | Tất cả |

Ngoài ra, ba tài liệu **phụ lục** sống cùng thư mục:

- `16-PHU-LUC-A-THAO-LUAN-THIEN-AN.md` — cây hội thoại mẫu cho hệ thiên ân ẩn.
- `17-PHU-LUC-B-BANG-TEN.md` — quy ước ID và bảng tên gọi (Việt/Anh) cho lập trình.
- `18-PHU-LUC-C-KICH-BAN-MO-DAU.md` — script mở đầu chương I (mẫu viết).

---

## 2. Quy ước ID

Mọi thực thể nội dung phải có ID ổn định, **không phụ thuộc tên hiển thị**. Đây là 🟩 CHỐT từ `SON_THUY_Project_Proposal_and_Roadmap_v1.0.md` và được giữ nguyên.

```
<PREFIX>-<PHẦN>[-<CHI TIẾT>]
```

| Prefix | Dạng đầy đủ | Ví dụ |
|---|---|---|
| `WPN` | `WPN-<phe>-<2 số>` | `WPN-S-01` = Giáo Rồng (Sơn) |
| `SKL` | `SKL-<phe>-<2 số>` hoặc `SKL-D-<2 số>` | `SKL-W-03`, `SKL-D-07` (kỹ năng thần) |
| `ENM` | `ENM-<phe>-<2 số>` + hậu tố `E` (elite), `L` (leader) | `ENM-W-02` Thủy Xạ, `ENM-W-E1` Thủy Tướng |
| `BOS` | `BOS-<phe>-<2 số>` | `BOS-W-01` Giao Long, `BOS-N-01` Lời Thề |
| `BLS` | `BLS-<nhà>-<bậc><số>` | `BLS-GIONG-L1` (nhà Gióng, bậc L, số 1) |
| `CUR` | `CUR-<2 số>` (không phe) | `CUR-04` Chậm Chạp |
| `DEI` | `DEI-<tên>` (không số) | `DEI-SON`, `DEI-LIEU2` |
| `ITM` | `ITM-<2 số>` hoặc `ITM-BAN-<2 số>` | `ITM-04`, `ITM-BAN-06` |
| `ROOM` | `ROOM-CH<chương>-<2 số>` | `ROOM-CH1-04` |
| `QST` | `QST-<M\|S\|H>-<số>.<số>` hoặc `QST-S-<2 số>` | `QST-M-1.1`, `QST-S-03` |
| `GEN` | `GEN-<2 số>` | `GEN-03` Người Rừng |
| `MOD` | `MOD-<TÊN>` | `MOD-SWIFT` |

**Phe:** `S` = Sơn, `W` = Thủy, `N` = trung lập.  
**Bậc ban phước:** `C` thường, `R` hiếm, `L` huyền, `B` đặc biệt.

> Bảng tra **đầy đủ** mọi ID và tên Việt/Anh: [17-PHU-LUC-B-BANG-TEN.md](17-PHU-LUC-B-BANG-TEN.md). Đây là nguồn duy nhất — nếu mâu thuẫn với bảng ở đây, file 17 thắng.

**Luật cứng:** ID không bao giờ đổi. Tên hiển thị đổi thoải mái. Save game lưu ID, không lưu tên.

---

## 3. Những gì đã CHỐT và bộ tài liệu này không được vi phạm

Trích từ `docs/DECISIONS.md`, tóm tắt phần ảnh hưởng thiết kế:

| ID | Nội dung | Ảnh hưởng tới thiết kế |
|---|---|---|
| D-001 | Camera 3/4 top-down kiểu Hades | Mọi thiết kế phòng, tầm nhìn, telegraph địch |
| D-002 | Gameplay = sprite 2D vẽ tay; 3D chỉ cho hero shot/boss intro | Không thiết kế gameplay phụ thuộc mesh 3D |
| D-003 | Pauldron Sơn Tinh bên **TRÁI**, giáo bên **PHẢI** | Mọi sprite/ref phải kiểm tra trước khi duyệt |
| D-004 | 8 hướng sprite, không lật gương | Chi phí art ×8 — ảnh hưởng số lượng kẻ địch |
| D-005 | Flat cel, **đúng 1 lớp shadow**, outline đậm | Cấm gradient/airbrush/noise trong sprite |
| D-006 | Ref render: pitch 30°, ortho 2,930766, 1024² | Pipeline Blender reference |
| D-007 | H=340px cho 2,20 m, PPU 154,5 | Mọi tỷ lệ phòng/vũ khí tính từ đây |
| D-008 | Orthographic size 7, pitch 0 | Kích thước phòng thực tế |
| D-009 | `CharacterController.Move`, không ghi transform | Chuyển động, knockback |
| D-010 | Collider chân: bán kính 0,35 m, cao 0,70 m | Bố cục phòng, khoảng cách địch |
| D-011 | `ArcHitbox.Query(...)` cho đòn đánh | Thiết kế hitbox dạng cung |
| D-012 | Dash = **ngân sách quãng đường** 3,5 m | Không dùng lerp thời gian |
| D-013 | Địch thường nhận knockback, cap 2,0 m | Cảm giác đánh |
| D-015 | `EnemyBrain` 9 trạng thái, 13 hook | Mọi AI địch kế thừa một base |
| D-016 | **Đã dừng** sinh sprite bằng AI cho v0.1 | Không đề xuất pipeline AI làm sprite chính |
| D-017 | Địch né vật cản **không** NavMesh | Steering đơn giản, không bake |
| D-018 | HUD uGUI dựng runtime, ScreenSpaceCamera | Chụp RenderTexture cho trailer |

> ⚠️ **D-016 là ràng buộc nặng nhất.** Bộ tài liệu này đề xuất AI cho **concept/reference/blockout/hậu kỳ**, không đề xuất AI sinh sprite gameplay.

---

## 4. Quan hệ với hiện trạng

Hiện trạng Phase 0 (theo `docs/HANDOFF.md` và `docs/PROJECT-BRIEF.md`):

- Có **harness kỹ thuật**: `SonThuy/Assets/Scenes/Arena_03.unity`, di chuyển/đánh/dash/skill/HUD, 2 archetype địch.
- **Không có sprite sản phẩm nào.** 0 frame.
- Không có nghệ sĩ được phân công. Đây là **nút cổ chai số một** của dự án.

Bộ tài liệu này **giả định** nút cổ chai đó sẽ được giải quyết (thuê nghệ sĩ, hoặc chủ dự án tự vẽ, hoặc mua asset pack vẽ tay). Chương [09](09-NGHE-THUAT-VA-NHAN-DIEN.md) và [14](14-LO-TRINH-PHAT-TRIEN.md) nói rõ ba kịch bản đó.

---

## 5. Cách dùng bộ tài liệu này

**Nếu bạn là chủ dự án:** đọc 01 → 02 → 04 → 07 → 14. Đó là tuyến quyết định. 15 là danh sách câu hỏi bạn phải trả lời.

**Nếu bạn là lập trình viên:** đọc 10 → 11 → 08, rồi 04/05/06 để hiểu hệ thống cần gì.

**Nếu bạn là hoạ sĩ:** đọc 09 → 03 → 06, rồi `docs/art/CANON.md`.

**Nếu bạn là producer:** đọc 14 → 12 → 13 → 15.

**Khi bạn sửa một tài liệu:** tăng số phiên bản ở đầu file, ghi một dòng vào bảng lịch sử cuối file, và **không** sửa tài liệu khác cùng lúc nếu chúng mâu thuẫn — ghi mâu thuẫn vào 15 trước.

---

## 6. Lịch sử phiên bản

| Phiên bản | Ngày | Thay đổi | Người |
|---|---|---|---|
| 1.0 | 2026-11-17 | Tạo bộ tài liệu **19 file** (16 chính + 3 phụ lục), sửa quy ước ID cho khớp thực tế | Phiên DeepSeek Harness |

---

## 7. Một câu tóm tắt

> **Sơn Thủy là một action-roguelike 2.5D góc nhìn 3/4, nơi người chơi chọn đứng về phía Núi hoặc Nước trong một lời thề đã gãy, chết đi và sống lại qua nhiều thế hệ thân xác, và dần nhận ra kẻ thù thật sự không phải phe bên kia — mà là chính lời thề đó.**
