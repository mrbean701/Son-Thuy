# SƠN THỦY — PROJECT PROPOSAL, TECHNICAL PLAN & ROADMAP

**Phiên bản:** 1.0  
**Ngày tổng hợp:** 15/11/2026  
**Nền tảng engine đã chọn:** Unity  
**Định hướng:** Action Roguelike/Roguelite 2.5D lấy cảm hứng từ Hades, dựa trên truyền thuyết Sơn Tinh – Thủy Tinh  
**Repository:** https://github.com/mrbean701/Son-Thuy  
**Tài liệu đầu vào:** `Son_Thuy_Tong_Hop.md` (chốt ngày 12/11/2026) và các trao đổi về Unity, DSH Agent Teams, MCP, AI asset generation.

> **Trạng thái tài liệu:** Đây là bản tổng hợp định hướng và đề xuất. Chưa phải GDD cuối cùng, cũng chưa phải báo cáo audit source code. Nội dung repository chưa được kiểm tra đầy đủ đến cấp scene, prefab, script, package và build; vì vậy không giả định những hệ thống được đề xuất dưới đây đã tồn tại.

---

## 0. Cách đọc tài liệu

Các nội dung được đánh dấu theo ba trạng thái:

- **ĐÃ CHỐT:** Có trong tài liệu thiết kế gốc hoặc được người dùng xác nhận trực tiếp.
- **ĐỀ XUẤT:** Phương án kỹ thuật/sản xuất được khuyến nghị để phát triển dự án.
- **CẦN XÁC NHẬN:** Quyết định chưa được chốt hoặc cần kiểm tra bằng source, thử nghiệm, báo giá hay điều khoản cấp phép.

Không coi các model, MCP, giá API hoặc package bên ngoài là thành phần đã cài đặt chỉ vì chúng được nêu trong tài liệu này.

# 1. Tóm tắt điều hành

## 1.1. Tầm nhìn sản phẩm

**SƠN THỦY** là game hành động góc nhìn top-down/isometric 2.5D, mỹ thuật vẽ tay, lấy cảm hứng từ Hades nhưng xây dựng bản sắc riêng từ thần thoại Việt Nam. Người chơi bước vào các khu vực chiến đấu, đánh bại quái vật, lựa chọn Ban Phước và chấp nhận Nguyền Rủa, đối đầu Boss, sau đó quay về bản doanh để dùng Hồn Tinh nâng cấp vĩnh viễn.

## 1.2. Quyết định chiến lược

1. **Unity là engine chính thức.** Không phát triển song song Godot và Unity.
2. **Ưu tiên PC trước.** Steam là kênh thương mại có thể xem xét; chưa chốt phát hành độc quyền Steam hay nhiều cửa hàng.
3. **Đề xuất kỹ thuật đồ họa:** sprite 2D vẽ tay kết hợp phân lớp chiều sâu 2.5D bằng URP 2D. Chỉ bổ sung 3D cho một số đạo cụ/môi trường khi có lợi ích rõ ràng.
4. **DSH là môi trường điều phối phát triển:** Master quản lý GDD, kiến trúc, backlog, model routing, tích hợp và nghiệm thu; Worker làm theo module có ranh giới.
5. **ComfyUI là lớp workflow tạo nội dung AI; MCP for Unity là cầu nối thao tác Unity Editor; Blender là công cụ xử lý 3D.**
6. **FLUX 3 là một lựa chọn chủ lực cho hình ảnh và cinematic**, nhưng phải dùng đúng sản phẩm (FLUX 3 Image, FLUX 3 Image Klein, FLUX 3 Video) và kiểm tra riêng giấy phép khi dùng weights tự host.
7. **Không mở rộng nội dung trước khi có combat prototype và vertical slice chơi được.**

## 1.3. Mục tiêu sản phẩm đầu tiên

Tạo một **Playable Vertical Slice v0.1**: một nhân vật/phe, một vũ khí chính, một khu vực, một chuỗi phòng, một Boss, hệ thống Ban Phước/Nguyền Rủa cơ bản, vòng lặp chết–về bản doanh–nâng cấp–chơi lại. Chất lượng của vertical slice là cơ sở để quyết định mở rộng nội dung và ngân sách.

# 2. Thiết kế gốc đã chốt

Nguồn: `Son_Thuy_Tong_Hop.md`, ngày 12/11/2026.

## 2.1. Tổng quan

| Thuộc tính | Nội dung gốc |
|---|---|
| Tên tạm | SƠN THỦY |
| Thể loại | Roguelike hành động 2.5D |
| Góc nhìn | Từ trên xéo xuống, tham chiếu Hades |
| Art direction | Vẽ tay 2D, viền đậm, màu rực, biểu cảm mạnh |
| Bối cảnh | Sơn Tinh và Thủy Tinh là các biểu tượng thiên nhiên khổng lồ |
| Core loop | Vào ngục → đánh phòng → Ban Phước + Nguyền Rủa → Boss → chết → về bản doanh → nâng Hồn Tinh vĩnh viễn |

## 2.2. Nhân vật chính và hai phe

**Một nhân vật chính, hai phe — đã chốt trong tài liệu gốc.**

- Dáng/mặt chuẩn lấy từ ảnh tham chiếu phe Sơn Tinh: cao, ngực trần cơ bắp, vai rộng, tóc đen búi cao, trâm vàng.
- **Phe Sơn Tinh:** giáo một mũi duy nhất; cán gỗ dài thẳng; lưỡi hình lá đồng, khắc zigzag và vòng tròn đồng tâm; linh khí rồng màu teal.
- **Phe Thủy Tinh:** đinh ba lính nhỏ, đơn giản; ba mũi ngắn thẳng; cán gỗ, đồng thau.

## 2.3. Thiết kế hai vị thần

- **Sơn Tinh:** ngực trần sáu múi, giáp vai phẳng không nhô, họa tiết zigzag và dải nổi, rìu có mép trơn bạc.
- **Thủy Tinh:** khuôn mặt trẻ, ranh mãnh; tóc ướt tím đen; giáp lamellar xanh đen viền đồng.

## 2.4. Vũ khí và Ban Phước

- Giáo đồng có linh khí rồng.
- Bộ vũ khí dự kiến: Rìu dung nham, Kiếm ngọc, Búa sấm, Giáo rồng, Dao lửa, Khiên núi.
- Ban Phước lấy cảm hứng từ truyện cổ tích Việt Nam, sử dụng họa tiết trống đồng.

## 2.5. Asset tham chiếu

Tài liệu gốc ghi nhận **10 file ảnh đã chốt**. Tuy nhiên, 10 file ảnh không được đính kèm trực tiếp trong bản Markdown nguồn mà tôi đã đọc. Cần đưa chúng vào repository hoặc thư mục reference có versioning để Agent có thể truy cập.

## 2.6. Next steps ban đầu

- Vẽ sprite.
- Tạo vũ khí.
- Tạo tileset.
- Viết GDD chi tiết.
- Xây dựng prototype Unity.

# 3. Những điểm thiết kế cần làm rõ trước khi khóa GDD

Đây là các điểm chưa đủ thông tin trong tài liệu gốc; không tự ý xem là đã quyết định.

| Vấn đề | Vì sao cần làm rõ | Đề xuất xử lý |
|---|---|---|
| Roguelike hay Roguelite | Có Hồn Tinh nâng cấp vĩnh viễn sau khi chết, thường gần với cấu trúc Roguelite hơn | Tạm gọi Action Roguelite; xác nhận quy tắc mất/giữ tài nguyên và tiến trình |
| Cách dùng hai phe | Chưa rõ đổi phe trong lượt, chọn phe đầu lượt hay hai tuyến chơi riêng | Bản v0.1 chỉ triển khai Sơn Tinh; thiết kế interface để thêm Thủy Tinh sau |
| Nhân vật chính và hai vị thần | Thiết kế Sơn Tinh có rìu, nhưng vũ khí chính phe Sơn Tinh của nhân vật là giáo | Tách rõ nhân vật chơi được, boss/thần và vũ khí của từng thực thể |
| Quy mô cốt truyện | Chưa có tuyến truyện, vai trò của Sơn Tinh/Thủy Tinh và lý do nhân vật vào ngục | Viết narrative outline ngắn trước, không mở rộng thoại/cutscene ở prototype |
| Cấu trúc ngục | Chưa có số biome, loại phòng, nhánh đường, cửa hàng và event | Dùng phòng thiết kế thủ công và room template trước khi làm procedural generation lớn |
| Hệ thống Ban Phước/Nguyền Rủa | Mới có ý tưởng, chưa có chỉ số, điều kiện, độ hiếm và synergy | Data-driven bằng ScriptableObject; bắt đầu với một pool nhỏ |
| 10 ảnh chốt | Chưa audit được độ đồng nhất và khả năng chuyển thành sprite/animation | Tạo Reference Library và Art Bible, kiểm tra từng ảnh |
| Phát hành | Chưa chốt nền tảng, mô hình thương mại và quốc gia phát hành | Lấy PC làm mục tiêu kỹ thuật trước; rà soát pháp lý theo thị trường trước khi bán |

# 4. Định hướng sản phẩm và phạm vi phát triển

## 4.1. Định vị

- Game hành động single-player, ưu tiên phản hồi chiến đấu và khả năng chơi lại.
- Bản sắc mỹ thuật Việt Nam phải thể hiện qua hình dáng nhân vật, trang bị, hoa văn, kiến trúc, sinh vật, âm thanh và cách diễn giải thần thoại; không chỉ dán họa tiết trống đồng lên asset fantasy thông thường.
- Hades là tham chiếu về nhịp độ, góc nhìn, cách bố trí phòng, combat feedback và cấu trúc run; không sao chép nhân vật, asset, UI, cốt truyện hoặc nhận diện của game khác.

## 4.2. Vertical Slice v0.1 — phạm vi đề xuất

| Thành phần | Phạm vi v0.1 |
|---|---:|
| Nhân vật chơi được | 1 — Sơn Tinh |
| Phe chơi được | 1 |
| Vũ khí | 1 — Giáo |
| Hành động cốt lõi | Di chuyển, đánh thường/combo, dash, một kỹ năng đặc biệt |
| Quái thường | 3 loại |
| Quái tinh anh | 1 loại |
| Boss | 1 |
| Khu vực/biome | 1 |
| Phòng chiến đấu | 5 phòng hoặc 5 biến thể phòng |
| Ban Phước | 8–10 lựa chọn |
| Nguyền Rủa | 3–5 lựa chọn |
| Nâng cấp Hồn Tinh | 3–5 nâng cấp |
| Bản doanh | 1 không gian cơ bản |
| Kết quả lượt chơi | Victory, Death, quay về Hub, bắt đầu lượt mới |

**Không đưa vào v0.1:** tất cả vũ khí, hai phe hoàn chỉnh, nhiều biome, nhiều Boss, cốt truyện dài, multiplayer, live service, hệ thống crafting lớn.

## 4.3. Tiêu chí nghiệm thu Vertical Slice

- Mở game, bắt đầu run, vào phòng và hoàn thành chuỗi phòng.
- Nhân vật có movement, facing, attack, hit reaction, dash và death.
- Đòn đánh có hitbox/hurtbox, sát thương, knockback hoặc phản hồi tương đương.
- Quái có state/AI và có thể gây sát thương.
- Boss có telegraph và ít nhất một chu kỳ/tổ hợp đòn có thể học và né.
- Sau phòng có reward selection; Ban Phước và Nguyền Rủa thay đổi gameplay thực sự.
- Khi chết, run state được kết thúc đúng; Hồn Tinh và tiến trình vĩnh viễn được giữ theo quy tắc.
- Người chơi quay về Hub, nâng cấp và bắt đầu run mới.
- Không có lỗi blocker/crash đã biết trong luồng chơi chuẩn.
- Có build Windows chạy trên môi trường sạch và có hướng dẫn khởi chạy.

# 5. Công nghệ và Unity Technical Direction

## 5.1. Engine

**Đã chốt:** Unity.

**Đề xuất baseline:** Unity 6.3 LTS, khóa ở một patch cụ thể đã kiểm thử; không tự động nâng phiên bản giữa sprint. Theo trang Unity Support, Unity 6.3 LTS được hỗ trợ đến tháng 12/2027; cần kiểm tra release notes và package compatibility trước khi nâng patch.

Tham khảo: https://unity.com/releases/unity-6/support

## 5.2. Render approach

**Đề xuất ưu tiên:** URP 2D Renderer, orthographic camera, nhân vật/đối thủ/vũ khí chủ yếu là sprite 2D, môi trường chia lớp để tạo chiều sâu 2.5D.

Thành phần:

- SpriteRenderer, SortingGroup và Transparency Sort Axis để xử lý thứ tự trước/sau.
- Tilemap hoặc các lớp environment sprite cho mặt sàn và vật thể kiến trúc.
- URP 2D Lights nếu hiệu quả hình ảnh thực tế phù hợp với art direction.
- Animator/AnimationClip cho animation nhân vật và quái.
- Particle System, TrailRenderer và Shader Graph cho VFX.
- Có thể bổ sung mesh/prop 3D riêng lẻ nếu giúp tăng chiều sâu hoặc tiết kiệm thời gian; không bắt buộc chuyển toàn bộ game thành 3D.

**Cần xác nhận bằng prototype đồ họa:** độ nghiêng camera, cách xử lý chiều sâu, tỷ lệ sprite, độ phân giải thiết kế và mức dùng 3D trong môi trường.

## 5.3. Package/technology baseline

| Thành phần | Đề xuất | Ghi chú |
|---|---|---|
| Engine | Unity 6.3 LTS | Khóa patch sau audit |
| Render | URP 2D Renderer | Thử nghiệm ánh sáng và sorting |
| Language | C# | Coding convention thống nhất |
| Input | Input System | Keyboard/controller-ready |
| Camera | Cinemachine 3 hoặc camera controller riêng | Chỉ dùng nếu thực sự cần tính năng của package |
| 2D animation | Animator; Unity 2D Animation khi cần rig | Không nhất thiết mọi nhân vật đều rig |
| Data | ScriptableObject | Dữ liệu định nghĩa nội dung |
| Runtime state | Plain C# data/state | Không sửa asset definition khi đang chạy game |
| UI | uGUI + TextMeshPro hoặc UI Toolkit có kiểm chứng | Chọn một hướng chính cho gameplay UI |
| Testing | Unity Test Framework | EditMode và PlayMode tests |
| Version control | Git + LFS khi cần | Bảo toàn `.meta` và GUID |

## 5.4. Kiến trúc module

```text
Game Core
├── Game Flow / State
├── Input / Camera
├── Audio / Save / Scene Flow
│
├── Player
│   ├── Movement
│   ├── State Machine
│   ├── Animation Adapter
│   └── Equipment
│
├── Combat
│   ├── Attack / Hitbox / Hurtbox
│   ├── Damage / Knockback
│   ├── Status Effects
│   └── Combat Events
│
├── Actors
│   ├── Enemy AI
│   ├── Elite AI
│   └── Boss State Machines
│
├── Run Systems
│   ├── Room / Encounter Manager
│   ├── Run Manager
│   ├── Reward Selection
│   └── Seed / Run History
│
├── Ability Systems
│   ├── Weapons
│   ├── Blessings
│   ├── Curses
│   └── Synergies
│
├── Meta Progression
│   ├── Hub
│   ├── Hồn Tinh
│   └── Permanent Upgrades
│
└── Presentation
    ├── Sprite / Animation
    ├── VFX / Shader
    ├── UI
    └── Audio
```

## 5.5. Quy tắc dữ liệu

- Dùng ScriptableObject để định nghĩa vũ khí, quái, Ban Phước, Nguyền Rủa, nâng cấp và cấu hình phòng.
- Runtime state (máu, hiệu ứng đang có, lựa chọn trong lượt, tài nguyên run) phải tách khỏi asset định nghĩa.
- Save system dùng schema có version; có cơ chế kiểm tra dữ liệu hỏng và backup.
- Lưu ID ổn định cho content, không phụ thuộc tên hiển thị hoặc đường dẫn file.
- Không dùng ScriptableObject asset làm save file của người chơi.

Ví dụ cấu hình định nghĩa vũ khí:

```csharp
[CreateAssetMenu(menuName = "SonThuy/Weapon Definition")]
public class WeaponDefinition : ScriptableObject
{
    public string weaponId;
    public string displayName;
    public float baseDamage;
    public float attackCooldown;
    public float attackRange;
    public GameObject weaponPrefab;
}
```

Đây là ví dụ kiến trúc, chưa phải mã nguồn đã được tích hợp vào repository.

## 5.6. Cấu trúc thư mục Unity đề xuất

```text
Son-Thuy/
├── Assets/
│   └── _Project/
│       ├── Art/
│       │   ├── Characters/
│       │   ├── Enemies/
│       │   ├── Bosses/
│       │   ├── Weapons/
│       │   ├── Environment/
│       │   └── UI/
│       ├── Animations/
│       ├── Audio/
│       ├── Materials/
│       ├── VFX/
│       ├── Prefabs/
│       ├── Scenes/
│       ├── Scripts/
│       │   ├── Core/
│       │   ├── Player/
│       │   ├── Combat/
│       │   ├── Enemies/
│       │   ├── Bosses/
│       │   ├── Weapons/
│       │   ├── Abilities/
│       │   ├── Roguelite/
│       │   ├── Progression/
│       │   └── Save/
│       ├── Data/
│       │   ├── Weapons/
│       │   ├── Blessings/
│       │   ├── Curses/
│       │   ├── Enemies/
│       │   └── Upgrades/
│       └── Settings/
├── Packages/
├── ProjectSettings/
├── Tests/
└── Documentation/
```

Đây là cấu trúc mục tiêu; không đổi toàn bộ repository sang cấu trúc này trước khi audit những gì đang có.

# 6. AI Asset Generation — Model Strategy

## 6.1. Nguyên tắc

- Phân biệt **concept art**, **production asset** và **marketing/cinematic asset**.
- Model tạo ảnh không mặc nhiên tạo được sprite sheet sạch, animation frame-consistent hoặc texture game-ready.
- Dùng reference có kiểm soát; một nhân vật phải có Character Bible/Reference Sheet trước khi tạo nhiều tư thế.
- Tất cả đầu ra cần đi qua staging, kiểm tra, duyệt và mới được chuyển sang thư mục production.
- Lưu model ID/phiên bản, provider, prompt, seed (nếu có), reference, ngày tạo, license và trạng thái duyệt.

## 6.2. FLUX 3 — vai trò đề xuất

Tên dòng sản phẩm cần phân biệt rõ:

| Sản phẩm | Vai trò trong SƠN THỦY | Cách dùng đề xuất |
|---|---|---|
| FLUX 3 Image | Tạo/chỉnh sửa ảnh chất lượng cao qua API | Key art, concept chính, hình quan trọng cần fidelity cao |
| FLUX 3 Image Klein | Model open weights 5.6B, text-to-image, editing, tối đa 10 reference và bố cục bounding box | Tạo biến thể, chỉnh sửa, thử nghiệm pipeline local/ComfyUI hoặc API |
| FLUX 3 Video | Tạo video từ prompt/ảnh/keyframe, nhiều shot và audio tùy lựa chọn | Trailer, teaser, cinematic, video marketing; không dùng thay thế animation gameplay |

Tài liệu chính thức:
- Model family: https://bfl.ai/models/flux-3
- FLUX 3 Image Klein: https://bfl.ai/models/flux-3-image-klein
- Reference inference: https://github.com/black-forest-labs/flux-3-image-klein
- API pricing: https://bfl.ai/pricing

### Giá tham khảo FLUX 3 Image API

Theo bảng giá BFL được tra cứu ngày 15/11/2026:

| Mức ảnh | FLUX 3 Image | FLUX 3 Image Klein API |
|---|---:|---:|
| 768 × 768 | $0.041/ảnh | $0.008/ảnh |
| 1K | $0.048/ảnh | $0.009/ảnh |
| 1.5K | $0.070/ảnh | $0.011/ảnh |
| 2K | $0.100/ảnh | $0.014/ảnh |
| 4K | $0.607/ảnh | $0.036/ảnh |

Giá có thể thay đổi; xác minh trước khi mua credit hoặc chạy batch. Bảng giá per-image áp dụng cho các tác vụ image generation/editing theo tier được chọn.

### Giá tham khảo FLUX 3 Video API

| Chế độ Text/Image → Video | Giá mỗi giây |
|---|---:|
| Draft HD | $0.06/s |
| HD | $0.15/s |
| FHD | $0.24/s |
| QHD 2K | $0.28/s |
| UHD 4K | $0.41/s |

Ví dụ: 10 giây HD full render khoảng $1.50; 10 giây FHD khoảng $2.40; 10 giây Draft HD khoảng $0.60. Đây là phép tính từ đơn giá công bố, chưa tính thuế/phí trung gian nếu có.

### Giấy phép FLUX 3 Klein — điểm cần chú ý

- Code tham chiếu có thể có license riêng với model weights.
- FLUX 3 Image Klein weights được công bố dưới FLUX Kommunity License.
- Trang model BFL nói việc chạy Klein trong một sản phẩm cần license thương mại; cần liên hệ BFL để làm rõ điều kiện tự host khi game được thương mại hóa.
- BFL nêu API là con đường thương mại đơn giản hơn và việc sử dụng API bao gồm quyền thương mại theo điều khoản dịch vụ áp dụng. Vẫn phải lưu/đọc API Service Terms và chính sách nội dung hiện hành.
- Không suy luận rằng “open weights” đồng nghĩa miễn phí và không giới hạn cho game thương mại.

Trang cấp phép: https://bfl.ai/licensing  
Trang model Klein: https://bfl.ai/models/flux-3-image-klein  
API Terms: https://bfl.ai/terms-of-service/flux-api

## 6.3. Model dự phòng/đối chứng

| Nhóm | Ứng viên | Cách dùng |
|---|---|---|
| Image generation/editing | Qwen Image / Qwen Image Edit | Benchmark cho chỉnh sửa vùng, sửa chi tiết, xử lý ảnh |
| Image generation | Seedream (phiên bản hiện có trên provider) | Benchmark concept/environment; xác minh model ID, API và quyền sử dụng trước khi tích hợp |
| Video | Seedance (phiên bản/API hiện có) | Đối chứng FLUX 3 Video cho multi-shot/cinematic; xác minh tính sẵn có và điều khoản |
| Video open/local | Wan (phiên bản tương thích workflow) | Chỉ thử khi có workflow/node và GPU phù hợp |

Không khóa kiến trúc vào các ứng viên này. Master phải truy vấn catalog thật của provider/ComfyUI trước khi gọi; không tự tạo model slug.

## 6.4. 3D asset

**Đề xuất:** Tripo làm ứng viên ưu tiên; Meshy là lựa chọn đối chứng. AI 3D tạo model từ text/image, nhưng output phải qua Blender để kiểm tra topology, mesh density, UV, material, scale, pivot, rig và polygon budget.

Tripo Developer Docs: https://developers.tripo3d.ai/en/docs/introduction  
Tripo API Pricing: https://developers.tripo3d.ai/en/pricing  
Meshy: https://www.meshy.ai/  
Meshy API docs: https://docs.meshy.ai/

Không đưa model AI thẳng vào game chỉ vì nó import được vào Unity.

## 6.5. Animation gameplay

Không dùng video AI làm nguồn animation gameplay mặc định. Video AI thường không bảo đảm silhouette, frame timing, pivot, hướng nhìn, hit timing, alpha và tính lặp ổn định.

Pipeline đề xuất:

1. Tạo reference/model sheet bằng FLUX 3 Image/Klein.
2. Xác định tỷ lệ nhân vật, màu, vũ khí và các tư thế chuẩn.
3. Tạo sprite/rig/animation bằng công cụ phù hợp (Unity 2D Animation, Blender hoặc quy trình sprite sheet đã được kiểm tra).
4. Cắt frame, thiết lập pivot, frame rate, AnimationClip và Animator Controller.
5. Kiểm tra trong Unity ở tốc độ gameplay thật.

FLUX 3 Video chủ yếu phục vụ trailer, cutscene thử nghiệm và nội dung marketing.

## 6.6. Âm thanh

Để sang giai đoạn sau combat prototype. Có thể thử các workflow text-to-audio/audio generation trong ComfyUI hoặc API chuyên dụng cho:

- SFX vũ khí, va chạm, dash và kỹ năng.
- Tiếng quái/Boss.
- Ambience của từng biome.
- Nhạc nền và nhạc combat.

Nhạc và SFX cho bản thương mại phải có hồ sơ nguồn, phiên bản model, terms và quyền sử dụng phù hợp.

# 7. MCP và công cụ kết nối DSH – Unity – ComfyUI – Blender

## 7.1. MCP for Unity — CoplayDev

Repository: https://github.com/CoplayDev/unity-mcp  
Docs: https://coplaydev.github.io/unity-mcp/

Đề xuất làm MCP chính để AI thao tác Unity Editor: scene/GameObject, script, asset, prefab, animation, VFX, testing, profiling và build.

Tại thời điểm tra cứu, repository công bố release v10.3.0 (04/10/2026), 50 tool entrypoints và hỗ trợ Unity 2021.3 LTS đến Unity 6.x. Kiểm tra release hiện tại trước khi cài; pin phiên bản đã test thay vì trỏ tùy tiện vào nhánh phát triển.

Nhóm công cụ quan trọng:

- `core`: thao tác Editor cơ bản.
- `animation`: Animator, AnimationClip và sprite-sheet animation.
- `asset_gen`: image/model/audio generation và import.
- `vfx`: shader và hiệu ứng.
- `testing`: chạy test.
- `profiling`: profiling.

**Giới hạn cần biết:**

- `asset_gen` không bật mặc định, phải bật rõ ràng.
- `generate_image` tích hợp provider fal.ai và OpenRouter; không mặc định có kết nối native trực tiếp tới BFL API.
- `generate_model` dùng các provider như Tripo, Meshy và fal.
- Provider key do người dùng cung cấp và lưu trong secure store của Unity Editor; MCP không bao gồm credit tạo asset.
- `transparent=true` chỉ đặt import flag alpha; không tự xóa nền ảnh.
- Các tác vụ tạo nội dung bất đồng bộ; phải lấy job status trước khi dùng output.

**Tích hợp FLUX 3:** truy vấn `list_models` trên fal/OpenRouter để xác nhận slug và khả năng image-to-image hiện có. Nếu không có model/endpoint đúng, gọi BFL API qua adapter riêng hoặc chạy workflow ComfyUI phù hợp. Không giả định CoplayDev Unity MCP tự động hỗ trợ mọi model FLUX.

## 7.2. Comfy MCP — Comfy-Org

Repository: https://github.com/Comfy-Org/comfy-mcp  
Docs: https://docs.comfy.org/agent-tools/mcp

Vai trò: cho DSH chạy workflow ComfyUI, gửi prompt, theo dõi job, lấy ảnh/video/audio đầu ra, kiểm tra node/model/template đang cài và tạo biến thể workflow.

- **Local Comfy MCP:** phù hợp khi DSH chạy cùng máy hoặc môi trường có thể gọi process/stdio và ComfyUI được host riêng.
- **Comfy Cloud MCP:** lựa chọn khi cần GPU cloud hoặc không muốn cài model nặng local.
- Chạy FLUX Klein local đòi hỏi tải weights, prompt upsampler, custom nodes tương thích và cấu hình VRAM/quantization.
- FLUX 3 Video có thể yêu cầu cloud/API/partner node; không giả định model video đầy đủ có thể chạy trên GPU local hiện tại.

## 7.3. Blender Bridge

MCP for Unity có `blender_bridge` để giao tiếp với Blender đang chạy, có BlenderMCP addon kết nối. Unity MCP có thể yêu cầu thông tin scene/object, chụp viewport, chạy Python trong Blender, export GLB/FBX và import vào Unity.

Docs: https://coplaydev.github.io/unity-mcp/reference/tools/asset_gen/blender_bridge

Đây là cầu nối/hand-off giữa Unity và Blender, không đồng nghĩa mọi tác vụ modeling được thực hiện tự động chỉ bằng Unity MCP.

## 7.4. Kiến trúc tích hợp mục tiêu

```text
DSH MASTER
  ├── Game Design Worker
  ├── Unity/Gameplay Worker
  ├── Art Worker
  ├── 3D/Technical Art Worker
  └── QA Worker
        │
        ├── Comfy MCP ──> ComfyUI Local / Comfy Cloud
        │                  ├── FLUX 3 Image Klein workflow
        │                  ├── Qwen/Seedream workflows (nếu có)
        │                  ├── Video workflows/API nodes
        │                  └── Audio workflows
        │
        ├── BFL API adapter ──> FLUX 3 Image / FLUX 3 Video
        │
        ├── 3D provider API ──> Tripo / Meshy
        │
        ├── Blender Bridge ──> Blender modeling/cleanup/rig/export
        │
        └── MCP for Unity ──> Import / Sprite / Prefab / Scene / Animation / VFX / Test

Unity Project
  └── Generated Staging → Reviewed → Approved → Production
```

## 7.5. Điều kiện trước khi kết luận DSH đã tích hợp thành công

- Xác minh DSH MCP client hỗ trợ transport nào (stdio, HTTP/SSE hoặc Streamable HTTP) và schema cấu hình cụ thể.
- Kiểm tra kết nối local loopback/port, quyền file system và cơ chế khởi động server.
- Kiểm tra nhiều Worker có dùng chung một Unity Editor instance hay không.
- Chạy một tool read-only trước, sau đó một thao tác an toàn tạo GameObject test.
- Chỉ bật nhóm `asset_gen` khi đã kiểm tra API key và ngân sách.
- Xác nhận tool discovery sau khi MCP reconnect; một số client cache danh sách tool.
- Không để API key trong prompt, repository, file config được commit hoặc asset Unity.

# 8. DSH Agent Teams và quy tắc điều phối

## 8.1. Vai trò

| Agent | Trách nhiệm | Phạm vi chính |
|---|---|---|
| Master / Game Director | Phân tích GDD, kiến trúc, backlog, model routing, merge và nghiệm thu | Quyết định cuối cùng, không giao trùng quyền sở hữu |
| Game Design Worker | Combat design, enemy design, balance, room/reward design | GDD, balance tables |
| Unity Architecture Worker | Project setup, module boundaries, shared interfaces | Core architecture, assembly definitions |
| Gameplay Worker | Player, combat, enemy AI, Boss | Gameplay modules |
| Roguelite Systems Worker | Run, rooms, blessings, curses, meta progression, save | Systems modules |
| Art/Technical Art Worker | Art Bible, sprite, animation, import settings, VFX | Art pipeline và asset staging |
| QA Worker | EditMode/PlayMode tests, regression, reproduction steps | Tests và test reports |
| Build/Documentation Worker | Build, CI, changelog, technical docs | Build scripts/docs |

Không cần bật toàn bộ Worker cho mọi task. Master chỉ gọi những vai trò có phụ thuộc thực tế.

## 8.2. Quy tắc parallel

- Mỗi task có mục tiêu, input, output, interface, file ownership, tiêu chí nghiệm thu.
- Worker làm branch riêng hoặc workspace cô lập.
- Không cho nhiều Worker sửa cùng Scene, Prefab hoặc ScriptableObject trong một thời điểm.
- Unity `.meta` files phải được version control; không xóa `.meta` khi không hiểu tác động GUID.
- Master là nơi tích hợp cuối cùng; chạy compile, test và build sau merge.
- Mọi task tạo asset phải lưu prompt, model/provider, nguồn reference, license và trạng thái duyệt.
- Không đánh dấu complete chỉ vì code đã sinh. Phải có kết quả chạy/test trong Unity.

## 8.3. Mẫu task cho Worker

```text
TASK ID:
OBJECTIVE:
CONTEXT / GDD REFERENCE:
INPUTS:
FILES/AREAS ALLOWED TO CHANGE:
FILES/AREAS OUT OF SCOPE:
REQUIRED INTERFACES:
ACCEPTANCE CRITERIA:
TESTS TO RUN:
EXPECTED OUTPUTS:
RISKS / DEPENDENCIES:
REPORT FORMAT:
```

# 9. Asset Production Pipeline

## 9.1. Các trạng thái asset

```text
REQUESTED
  → PROMPT / REFERENCE APPROVED
  → GENERATED
  → POST-PROCESSING
  → IMPORTED TO STAGING
  → TECHNICAL REVIEW
  → ART REVIEW
  → APPROVED
  → PRODUCTION
```

Asset lỗi/không đạt đưa về `REWORK` hoặc `REJECTED`; không ghi đè bản approved.

## 9.2. Quy chuẩn Art Bible cần tạo

- Bảng màu và chất liệu chủ đạo.
- Tỷ lệ cơ thể, chiều cao, đầu/vai và scale nhân vật.
- Silhouette của Sơn Tinh, Thủy Tinh, quái và Boss.
- Góc nhìn, camera angle và hướng sáng.
- Quy chuẩn line weight, outline, shading và mức chi tiết.
- Pivot, canvas size, pixels-per-unit, frame rate và animation timing.
- Quy chuẩn vũ khí, icon, UI và VFX.
- Negative prompts và các lỗi không chấp nhận.

## 9.3. Quy tắc đặt tên

Ví dụ:

```text
ST_Player_SonTinh_Concept_v001.png
ST_Player_SonTinh_Idle_Down_v001.png
ST_Weapon_Spear_SonTinh_v001.png
ST_Enemy_WaterMinion_Concept_v001.png
ST_VFX_Spear_TealDragon_v001.png
ST_Blessing_ThunderDragon_Icon_v001.png
```

## 9.4. Import và kiểm tra

- Sprite: kiểm tra alpha thực, sprite mode, pivot, PPU, compression, filter mode và sorting layer.
- Sprite sheet: kiểm tra frame count, frame order, frame timing và vùng cắt.
- Texture: kiểm tra kích thước, mipmap/filter/compression theo cách sử dụng.
- Model: kiểm tra format, scale, pivot, topology, UV, materials, normals, skeleton và polygon budget.
- Audio: kiểm tra sample rate, peak/clipping, loop points, mono/stereo và compression.
- VFX: kiểm tra chi phí overdraw, particle count và hiệu năng khi nhiều đòn cùng xuất hiện.

# 10. Roadmap phát triển

Các thời lượng dưới đây là **ước lượng lập kế hoạch ban đầu**, giả định có một người điều phối/phát triển chính và AI Agent hỗ trợ đều đặn. Chúng cần điều chỉnh sau repository audit và không phải cam kết tiến độ.

## Giai đoạn 0 — Repository Audit & Baseline

**Ưu tiên P0.**

Công việc:
- Clone và lập inventory repository.
- Xác định engine/Editor version, Packages, ProjectSettings, scenes, prefabs, scripts và assets.
- Mở project trên môi trường sạch.
- Chạy compile, main scene và build hiện có.
- Liệt kê chức năng thực sự đã chạy, placeholder, TODO và lỗi.
- Kiểm tra `.meta`, Git history, branch, license và asset provenance.
- Tạo architecture overview, risk register và backlog.

**Nghiệm thu:** có baseline mở/chạy được hoặc báo cáo lỗi cụ thể; có danh sách hiện trạng; không viết lại project trước khi biết phần nào cần giữ.

Ước lượng: 2–5 ngày sau khi truy cập đầy đủ source và môi trường Unity.

## Giai đoạn 1 — Unity Foundation

Công việc:
- Khóa Unity Editor version và package versions.
- Thiết lập URP 2D, camera, sorting, input, audio và scene flow.
- Tạo module/assembly definitions.
- Player movement/facing và state machine cơ bản.
- Thiết lập CI hoặc build script tối thiểu.

**Nghiệm thu:** project sạch mở được; scene test chạy; nhân vật di chuyển/đổi hướng; không có compile error; có build nội bộ.

Ước lượng: 1–2 tuần.

## Giai đoạn 2 — Combat Prototype

Công việc:
- Giáo Sơn Tinh, attack/combo cơ bản.
- Dash và một special attack.
- Damage, hitbox/hurtbox, knockback, hit reaction.
- 3 loại quái có hành vi khác nhau.
- Một arena và một mini-boss hoặc boss prototype.
- VFX/audio phản hồi cơ bản.

**Nghiệm thu:** người chơi có thể chiến đấu trong một phòng; đòn đánh, né, sát thương và AI quái hoạt động; gameplay được người thật thử và điều chỉnh.

Ước lượng: 2–4 tuần.

## Giai đoạn 3 — Roguelite Core

Công việc:
- Run Manager.
- Room/Encounter Manager.
- Reward selection.
- Seed để tái hiện run/test.
- Blessing/Curses data-driven.
- Victory/Death flow.

**Nghiệm thu:** chơi được một run qua nhiều phòng; reward ảnh hưởng build; kết thúc run đúng.

Ước lượng: 2–4 tuần.

## Giai đoạn 4 — Hub & Meta Progression

Công việc:
- Hub/bản doanh.
- Hồn Tinh và nâng cấp vĩnh viễn.
- Mở khóa cơ bản.
- Save schema/versioning, load, backup và migration test.

**Nghiệm thu:** sau khi chết, tiến trình vĩnh viễn được giữ đúng; nâng cấp có tác dụng; có thể bắt đầu run mới.

Ước lượng: 2–3 tuần.

## Giai đoạn 5 — Art Pipeline & Vertical Slice

Công việc:
- Art Bible và character reference sheets.
- Hoàn thiện sprite, animation, vũ khí, environment, quái và Boss.
- VFX, UI, audio và game feel.
- Hoàn thiện một khu vực và chuỗi phòng.
- Cân bằng gameplay và UX.

**Nghiệm thu:** bản chơi thử có chất lượng gần mục tiêu mỹ thuật; người ngoài dự án có thể chơi mà không cần người phát triển hướng dẫn liên tục.

Ước lượng: 4–6 tuần sau khi combat và hệ thống cốt lõi ổn định.

## Giai đoạn 6 — Content Production & Release Preparation

Công việc:
- Mở rộng phe Thủy Tinh và bộ vũ khí.
- Thêm biome, quái, elite, Boss, blessing, curse.
- Cốt truyện, hội thoại, cutscene.
- Cân bằng, accessibility, performance, regression.
- Build, store page, trailer, localization và legal review.

**Nghiệm thu:** đạt phạm vi phát hành được khóa trong GDD; build ổn định; có quy trình cập nhật và hỗ trợ người chơi.

Ước lượng: 4–9 tháng hoặc hơn, phụ thuộc phạm vi nội dung và số lượng tài sản cần sản xuất.

# 11. Backlog ưu tiên

| Priority | Công việc | Đầu ra |
|---|---|---|
| P0 | Audit repository | Báo cáo hiện trạng và baseline |
| P0 | Xác nhận Unity version/render pipeline | Technical baseline |
| P0 | Thu gom 10 ảnh reference và tạo Art Bible | Reference library |
| P0 | Chốt định nghĩa hai phe và vai trò Sơn Tinh/Thủy Tinh | Character/gameplay design decisions |
| P1 | Player Controller | Movement/facing/animation prototype |
| P1 | Combat Framework | Attack/damage/hitbox/dash |
| P1 | Enemy AI | Ba archetype quái |
| P1 | Combat test room | Playable combat prototype |
| P1 | Tích hợp MCP for Unity | Editor automation được kiểm chứng |
| P2 | Comfy MCP + FLUX image workflow | Asset generation staging |
| P2 | Blessing/Curses data | Ability pool v0.1 |
| P2 | Room/Run Manager | Run loop |
| P2 | Save/Meta Progression | Hồn Tinh và Hub |
| P3 | Blender/Tripo pipeline | 3D props đã tối ưu |
| P3 | Boss/Vertical Slice art | Bản vertical slice hoàn chỉnh |
| P4 | FLUX 3 Video/marketing | Trailer/cinematic |

# 12. Ngân sách và kiểm soát chi phí AI

## 12.1. Quy tắc chi tiêu

- Tách ngân sách image, video, 3D và audio.
- Giới hạn số biến thể mỗi prompt; không batch lớn khi reference chưa được duyệt.
- Tạo draft/preview trước full render.
- Lưu chi phí theo asset và theo Worker.
- DSH phải kiểm tra giá/credit hiện tại trước batch; không hardcode giá vào routing logic.
- Có ngưỡng dừng nếu chi phí vượt budget task/sprint.

## 12.2. Ví dụ đơn giá FLUX 3 Image

- 100 ảnh 1K bằng FLUX 3 Image: khoảng $4.80.
- 100 ảnh 1K bằng FLUX 3 Image Klein API: khoảng $0.90.
- 100 ảnh 2K bằng FLUX 3 Image: khoảng $10.00.

## 12.3. Ví dụ đơn giá FLUX 3 Video

- 30 giây Draft HD: khoảng $1.80.
- 30 giây HD full render: khoảng $4.50.
- 30 giây FHD full render: khoảng $7.20.

Các phép tính trên chỉ dùng đơn giá công bố ngày 15/11/2026; chưa bao gồm retry, thuế/phí, giá trung gian hoặc chi phí hậu kỳ.

## 12.4. Phần cứng local

Không mặc định máy phát triển hiện tại chạy được toàn bộ model. FLUX 3 Image Klein có các bản quantized và tài liệu ComfyUI nêu int8 cho GPU RTX 8GB-class; tuy nhiên phải xác minh GPU cụ thể, backend CUDA, VRAM thực, RAM, driver và custom nodes.

Nếu máy chỉ có AMD RX 580 8GB, không được xem đó là tương đương một GPU NVIDIA RTX 8GB cho workflow CUDA/quantized được tài liệu nêu. Có thể sử dụng API/Comfy Cloud hoặc một máy NVIDIA tương thích cho tạo ảnh nặng.

# 13. Rủi ro và biện pháp kiểm soát

| Rủi ro | Tác động | Giải pháp |
|---|---|---|
| Asset AI không đồng nhất | Game thiếu bản sắc, nhân vật đổi diện mạo | Art Bible, reference sheets, approval gate |
| Sprite sheet sai frame/pivot | Animation lỗi trong game | Kiểm tra frame, pivot, timing trong Unity |
| AI 3D mesh không game-ready | Nặng, UV/rig lỗi | Blender cleanup, retopo, polygon budget |
| MCP thao tác sai asset/scene | Hỏng project hoặc ghi đè | Staging, branch, backup, tool group opt-in |
| Nhiều Agent sửa cùng file | Merge conflict, mất reference | File ownership, branch/workspace cô lập |
| Code sinh nhưng không chạy | Tiến độ giả | Build/test nghiệm thu bắt buộc |
| Quá nhiều hệ thống trước combat | Scope creep | Khóa vertical slice v0.1 |
| Video AI không phù hợp gameplay animation | Frame không ổn định | Chỉ dùng video AI cho cinematic/marketing |
| GPU không đáp ứng | Tốc độ thấp hoặc không chạy | Benchmark trước; fallback cloud/API |
| License model/asset không rõ | Rủi ro thương mại | Lưu license, model/provider, invoice và terms |
| Chi phí retry tăng | Vượt ngân sách | Draft, quota, cost cap và logging |

# 14. Phát hành và thương mại hóa

**Đề xuất chiến lược:** làm bản single-player PC trước, ưu tiên offline-first và local save trong v0.1 để tránh tạo backend không cần thiết. Có thể xem xét Steam là kênh phân phối quốc tế sau khi có vertical slice.

Trước khi phát hành tại Việt Nam hoặc thị trường khác, cần rà soát riêng:

- Phân loại game và thủ tục pháp lý tương ứng với cách game vận hành thực tế.
- Quyền sở hữu và quyền sử dụng code, hình ảnh, âm thanh, font, plugin và model output.
- License của Unity, asset store package, MCP và model weights/API.
- Phân loại độ tuổi và nội dung bạo lực.
- Điều khoản nền tảng phân phối, hoàn tiền, privacy và dữ liệu người chơi.

Không xem việc đăng game lên Steam là thay thế tự động cho nghĩa vụ pháp lý tại Việt Nam. Cần xác minh quy định có hiệu lực tại thời điểm phát hành và cấu trúc nhà phát hành.

# 15. Các quyết định còn chờ xác nhận

| ID | Quyết định | Khuyến nghị tạm thời |
|---|---|---|
| D-01 | Hai phe hoạt động thế nào? | v0.1 chọn Sơn Tinh; thiết kế mở rộng Thủy Tinh |
| D-02 | Sơn Tinh cầm giáo hay rìu trong vai trò nào? | Phân biệt vũ khí playable và vũ khí của deity/boss |
| D-03 | Render approach cuối cùng? | URP 2D + layered depth; prototype kiểm tra trước |
| D-04 | Môi trường có cần 3D? | Bắt đầu 2D; chỉ thêm 3D props khi có giá trị |
| D-05 | Nền tảng phát hành? | PC trước; Steam là ứng viên |
| D-06 | Quy mô cuối cùng? | Indie thương mại có phạm vi kiểm soát |
| D-07 | Quy tắc tài nguyên khi chết? | Viết rõ trong GDD trước Meta Progression |
| D-08 | Cấu hình DSH MCP client? | Kiểm tra transport/schema thực tế trên máy DSH |
| D-09 | FLUX 3 Klein local hay API? | Benchmark hardware; rà license self-host commercial |
| D-10 | 10 ảnh reference ở đâu? | Đưa vào repo và lập manifest |

# 16. Tiêu chí “Done” cấp dự án

Một milestone chỉ được đánh dấu hoàn thành khi có đủ:

1. Code/asset nằm đúng vị trí và có version control.
2. Unity compile sạch hoặc có danh sách warning đã chấp thuận.
3. Scene chạy và luồng người chơi có thể kiểm thử.
4. Unit/PlayMode tests tương ứng đã chạy; có kết quả.
5. Build hoặc bằng chứng runtime phù hợp milestone.
6. Không phá chức năng đã nghiệm thu trước đó.
7. Tài liệu, README/backlog và trạng thái công việc được cập nhật.
8. Master Agent nghiệm thu; không chỉ dựa vào báo cáo tự đánh giá của Worker.

# 17. Tài liệu và nguồn tham khảo

Các nguồn dưới đây dùng để xác minh tình trạng công nghệ/model tại thời điểm tổng hợp. Giá, phiên bản, license và API có thể thay đổi; cần kiểm tra lại ngay trước khi triển khai hoặc mua dịch vụ.

## Unity

- Unity 6 release/support: https://unity.com/releases/unity-6/support
- Unity Manual: https://docs.unity3d.com/Manual/index.html

## MCP for Unity — CoplayDev

- GitHub: https://github.com/CoplayDev/unity-mcp
- Documentation: https://coplaydev.github.io/unity-mcp/
- Tool reference: https://coplaydev.github.io/unity-mcp/reference/tools
- v10 release notes: https://github.com/CoplayDev/unity-mcp/blob/beta/docs/wiki/V10.md
- Image generation tool: https://coplaydev.github.io/unity-mcp/reference/tools/asset_gen/generate_image
- Model generation tool: https://coplaydev.github.io/unity-mcp/reference/tools/asset_gen/generate_model
- Blender bridge: https://coplaydev.github.io/unity-mcp/reference/tools/asset_gen/blender_bridge

## ComfyUI / Comfy MCP

- ComfyUI: https://github.com/Comfy-Org/ComfyUI
- Comfy MCP: https://github.com/Comfy-Org/comfy-mcp
- Comfy MCP docs: https://docs.comfy.org/agent-tools/mcp

## FLUX 3 — Black Forest Labs

- FLUX 3 family: https://bfl.ai/models/flux-3
- FLUX 3 Image Klein: https://bfl.ai/models/flux-3-image-klein
- FLUX 3 Image Klein GitHub: https://github.com/black-forest-labs/flux-3-image-klein
- Pricing: https://bfl.ai/pricing
- Licensing: https://bfl.ai/licensing
- API terms: https://bfl.ai/terms-of-service/flux-api

## 3D Generation

- Tripo API introduction: https://developers.tripo3d.ai/en/docs/introduction
- Tripo API pricing: https://developers.tripo3d.ai/en/pricing
- Meshy: https://www.meshy.ai/
- Meshy API docs: https://docs.meshy.ai/

---

## Kết luận

SƠN THỦY nên được phát triển theo thứ tự: **audit repository → khóa technical baseline Unity → combat prototype → roguelite core → meta progression → vertical slice → mở rộng content → phát hành**.

AI Agent, MCP và model tạo asset là công cụ tăng tốc sản xuất, không thay thế việc kiểm tra gameplay, kiểm soát mỹ thuật, tối ưu asset và nghiệm thu bằng build thật. Ưu tiên hoàn thành một lát cắt nhỏ nhưng chơi tốt trước khi mở rộng quy mô.
