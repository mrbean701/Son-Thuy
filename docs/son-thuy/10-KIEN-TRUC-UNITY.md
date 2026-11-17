# 10 — KIẾN TRÚC UNITY

> Phiên bản 1.0 · 2026-11-17 · Nhãn: 🟨 ĐỀ XUẤT
> 🟩 = ràng buộc đã chốt trong `docs/DECISIONS.md` (D-009…D-018)
> **Lưu ý:** tài liệu này mô tả **sản phẩm**, không mô tả harness `Arena_03`. Harness là bằng chứng kỹ thuật, không phải nền móng sản phẩm.

---

## 1. Mười nguyên tắc kiến trúc

| # | Nguyên tắc | Lý do |
|---|---|---|
| 1 | **Định nghĩa là `ScriptableObject`, trạng thái là POCO** | SO không bị sửa lúc chạy, không bị save |
| 2 | **ID ổn định, độc lập tên hiển thị** | Save an toàn khi đổi tên |
| 3 | **Save là dữ liệu thuần, có version** | Không serialize SO trực tiếp |
| 4 | **Ranh giới assembly rõ ràng** | Biên dịch nhanh, chặn phụ thuộc vòng |
| 5 | **Composition root ở một chỗ** | Không singleton rải rác |
| 6 | **Không `FindObjectOfType` trong gameplay** | Chậm, giòn |
| 7 | **Không logic trong `Update()` của MonoBehaviour** | Khó test; dùng system tick |
| 8 | **Mọi thứ có thể test được không cần scene** | EditMode test cho logic thuần |
| 9 | **Một nguồn sự thật cho thời gian** | Không dùng `Time.timeScale` rải rác |
| 10 | **Chương III không được làm hỏng chương I–II** | Tách `IMotor`, không fork code |

---

## 2. Sơ đồ module

```
┌──────────────────────────────────────────────────────────┐
│                    SonThuy.App                            │
│  (Composition Root — scene bootstrap, DI thủ công)        │
└───────────────┬──────────────────────────────────────────┘
                │
   ┌────────────┼──────────────┬──────────────┬────────────┐
   ▼            ▼              ▼              ▼            ▼
┌──────┐  ┌──────────┐  ┌──────────┐  ┌──────────┐  ┌──────────┐
│ Meta │  │   Run    │  │  Actor   │  │  Combat  │  │Presentation│
└──┬───┘  └────┬─────┘  └────┬─────┘  └────┬─────┘  └────┬─────┘
   │           │             │             │             │
   └───────────┴─────────────┴─────────────┴─────────────┘
                             │
                    ┌────────┴────────┐
                    ▼                 ▼
              ┌──────────┐      ┌──────────┐
              │   Data   │      │   Core   │
              └──────────┘      └──────────┘
```

### 2.1 Trách nhiệm từng assembly

| Assembly | Chứa gì | Được phụ thuộc |
|---|---|---|
| `SonThuy.Core` | Interface, struct, enum, tiện ích thuần | **Không gì** |
| `SonThuy.Data` | `ScriptableObject` định nghĩa, catalog, ID registry | Core |
| `SonThuy.Combat` | `ArcHitbox`, `DamageInfo`, poise, hitstop | Core, Data |
| `SonThuy.Actor` | Motor, brain, state machine, spawn | Core, Data, Combat |
| `SonThuy.Run` | Điều khiển run, phòng, phần thưởng | Core, Data, Actor, Combat |
| `SonThuy.Meta` | Save, tiến trình, cửa hàng, thiên ân | Core, Data |
| `SonThuy.Presentation` | Camera, VFX, audio, UI, animation | Tất cả trên |
| `SonThuy.App` | Bootstrap, scene wiring | Tất cả |
| `SonThuy.Tests.EditMode` | Test logic thuần | Core…Meta |
| `SonThuy.Tests.PlayMode` | Test tích hợp có scene | App |

> **Luật:** `Core` không được tham chiếu `UnityEngine` ngoài `UnityEngine.CoreModule` (Mathf, Vector3). Mọi logic trong Core phải test được bằng NUnit thuần.

---

## 3. Core — hợp đồng

### 3.1 Thời gian

```csharp
public interface IClock {
    float DeltaTime { get; }
    float UnscaledDeltaTime { get; }
    double Now { get; }
}
```

Không ai gọi `Time.deltaTime` trực tiếp. Mọi hệ thống nhận `IClock`. Điều này cho phép test với thời gian giả.

### 3.2 Motor

🟩 D-009, D-012

```csharp
public enum MotorChannel { Input, Impulse, Scripted }

public interface IMotor {
    Vector3 Position { get; }
    Vector3 Facing { get; }

    void SetInput(Vector2 direction, float speed);       // Input
    void AddImpulse(Vector3 velocity, float decay);      // Impulse
    void RunScripted(Vector3 delta, float duration);     // Scripted
    void CancelScripted();

    bool IsScripted { get; }
    event Action<Vector3> Moved;
}
```

**Ba kênh, theo thứ tự ưu tiên:**

| Kênh | Dùng cho | Ghi đè kênh dưới? |
|---|---|---|
| `Scripted` | Dash, kỹ năng lao, knockback của boss | ✅ Tất cả |
| `Impulse` | Knockback, đẩy lùi | ✅ Input |
| `Input` | Di chuyển thường | ❌ |

**Ngân sách quãng đường (D-012):** `RunScripted` tiêu một ngân sách mét. Dù va chạm, tổng quãng đường **luôn** đúng. Đây là điều làm dash 3,5 m luôn 3,5 m.

### 3.3 Sát thương

🟩 D-011, D-013, D-014

```csharp
public readonly struct DamageInfo {
    public readonly float Amount;
    public readonly float PoiseDamage;
    public readonly Vector3 Origin;
    public readonly Vector3 Direction;
    public readonly float KnockbackSpeed;   // m/s — D-014
    public readonly DamageElement Element;
    public readonly EntityId Attacker;
}

public interface IDamageable {
    EntityId Id { get; }
    bool IsAlive { get; }
    void Apply(in DamageInfo info);
}
```

**`ArcHitbox.Query`** (D-011):

```csharp
public static int Query(
    Vector3 origin, Vector3 forward,
    float radius, float angleDeg, float range,
    LayerMask mask, Span<IDamageable> results,
    EntityId exclude);
```

- Trả về **số lượng** trúng.
- Ghi vào `Span` — **không cấp phát**.
- Luôn loại trừ `exclude` (người tấn công).
- **Không** trả về trùng lặp.

> **Luật:** mọi đòn đánh phải dùng hàm này. Không có `Physics.OverlapSphere` rải rác.

### 3.4 Trạng thái

```csharp
public interface IActorState {
    ActorState Id { get; }
    void Enter();
    void Tick(float dt);
    void Exit();
    bool CanTransitionTo(ActorState next);
}
```

Bảy trạng thái người chơi (xem [05 §2](05-CHIEN-DAU-VA-VU-KHI.md)):
`Idle`, `Move`, `Attack`, `Recover`, `Dash`, `Hurt`, `Death`.

---

## 4. Data — ScriptableObject

### 4.1 Định nghĩa

```csharp
[CreateAssetMenu(menuName = "SonThuy/Weapon")]
public sealed class WeaponDefinition : ScriptableObject {
    [SerializeField] string _id;              // "WPN-S-01"
    [SerializeField] string _displayName;
    [SerializeField] WeaponStats _stats;      // reach, combo, damage
    [SerializeField] SkillDefinition _skill;
    [SerializeField] Sprite[] _icons;
}
```

**Luật:**
- Mọi SO có `_id` **duy nhất**, không đổi.
- Không có `public` field — chỉ `[SerializeField] private` + property.
- Không có logic trong SO. SO chỉ **chứa dữ liệu**.
- `OnValidate` chỉ kiểm tra, không sửa.

### 4.2 Danh mục SO

| Loại | Số lượng | Ghi chú |
|---|---|---|
| `WeaponDefinition` | 12 | |
| `SkillDefinition` | 22 | 12 vũ khí + 10 thần |
| `EnemyDefinition` | 21 | |
| `BossDefinition` | 4 | |
| `BlessingDefinition` | 36 | |
| `CurseDefinition` | 12 | |
| `DeityDefinition` | 15 | |
| `ItemDefinition` | ~40 | |
| `RoomDefinition` | ~30 | 2 biến thể × 11 + 8 |
| `RoomVariant` | ~22 | Theo phe |
| `GenerationDefinition` | 6 | |
| `QuestDefinition` | ~20 | |

### 4.3 Catalog

Một `GameCatalog` SO giữ **mọi** `id → definition`. Nạp một lần lúc boot. Không có `Resources.Load` rải rác.

```csharp
public interface ICatalog {
    T Get<T>(string id) where T : ScriptableObject;
    bool TryGet<T>(string id, out T def) where T : ScriptableObject;
    IReadOnlyList<string> Ids<T>();
}
```

> **Kiểm tra khi build:** mọi ID trong catalog phải duy nhất; nếu trùng → build fail. Đây là test EditMode đầu tiên.

---

## 5. Combat

### 5.1 Luồng một đòn đánh

```
ATTACK state Enter
   │
   ├─ đọc WeaponDefinition
   ├─ đặt hitbox theo frame dữ liệu (activeFrom, activeTo)
   │
   ▼
mỗi frame trong cửa sổ active:
   │
   ├─ ArcHitbox.Query(...)
   ├─ với mỗi target: dựng DamageInfo
   ├─ target.Apply(info)
   │     ├─ trừ máu
   │     ├─ trừ poise
   │     ├─ nếu poise ≤ 0 → Stagger
   │     └─ AddImpulse(knockback × direction)
   │
   ├─ hitstop (dừng IClock của actor, không dừng global)
   ├─ camera shake
   └─ spawn VFX
```

### 5.2 Knockback

🟩 D-013, D-014

```
knockback_mps = min(KnockbackSpeed.FromMetres(info.KnockbackMetres), cap)
```

- Địch thường: cap **2,0 m** quãng đường.
- Elite: cap 1,2 m.
- Boss: không knockback (trừ khi "gãy").

> Đơn vị là **m/s** (D-014). Người gửi chuyển từ mét bằng `KnockbackSpeed.FromMetres`. Điều này tránh nhầm lẫn giữa "mét" và "mét/giây".

### 5.3 Poise

```
poise_current -= poise_damage
nếu poise_current ≤ 0:
    → Stagger (1,2 s / elite 0,8 s)
    → nhận +25% sát thương
    → hồi poise sau khi hết stagger
```

### 5.4 Hitstop

Hitstop **không** dùng `Time.timeScale`. Nó dừng `IClock` của **actor bị đánh và actor đánh**, không dừng thế giới.

```csharp
public interface IHitstop {
    void Freeze(float seconds, EntityId owner);
    bool IsFrozen(EntityId owner);
}
```

> Lý do: `timeScale` toàn cục làm VFX/UI khựng theo, trông rẻ tiền.

---

## 6. Actor

### 6.1 `EnemyBrain` 🟩 D-015

Chín trạng thái, 13 hook. **Không** viết lại cho từng địch — kế thừa.

```
Idle → Patrol → Chase → Telegraph → Attack → Recover
                    ↘ Stagger → Flee → Dead
```

| Hook | Mục đích |
|---|---|
| `OnSpawn` | Khởi tạo |
| `OnTickIdle` | |
| `OnTickPatrol` | |
| `OnTickChase` | 🟩 D-017: né vật cản **không** dùng NavMesh |
| `OnEnterTelegraph` | |
| `OnTickTelegraph` | |
| `OnEnterAttack` | |
| `OnTickAttack` | |
| `OnExitAttack` | |
| `OnStagger` | |
| `OnFlee` | |
| `OnDeath` | |
| `SelectNextAction` | Quyết định hành vi |

### 6.2 Né vật cản không NavMesh

🟩 D-017. Dùng **steering + raycast**:

```
desired = normalize(target - position)
nếu raycast(desired, 0.6 m) trúng vật cản:
    thử xoay ±30°, ±60°, ±90°
    chọn hướng đầu tiên không trúng
nếu tất cả trúng → dừng, chờ 0,3 s, thử lại
```

> Đơn giản, đủ tốt cho phòng kín. Không cần bake NavMesh → build nhanh, không có lỗi "NavMesh chưa bake".

### 6.3 Spawn

`EnemySpawner` nhận `EnemyDefinition` + `Vector3`. Không dùng `Instantiate` trực tiếp trong gameplay — đi qua `IEntityFactory` để test được.

---

## 7. Run systems

### 7.1 `RunController`

```
StartRun(GenerationDefinition gen, WeaponDefinition weapon, DeityDefinition patron)
   │
   ├─ tạo RunState (POCO)
   ├─ nạp RoomSequence từ ChapterDefinition
   ├─ vòng: EnterRoom → CompleteRoom → chọn thưởng
   └─ EndRun(RunOutcome)
```

### 7.2 `RunState` — POCO, không MonoBehaviour

```csharp
public sealed class RunState {
    public string RunId;
    public string ChapterId;
    public GenerationId Generation;
    public string WeaponId;
    public string PatronDeityId;
    public int CrackLevel;
    public float CurrentHp;
    public List<string> BlessingIds;
    public List<string> CurseIds;
    public int Gold;
    public int SoulEssence;
    public int CurrentRoomIndex;
}
```

> **Luật:** `RunState` **không** tham chiếu `GameObject`, `Transform`, hay `ScriptableObject`. Nó phải serialize được sang JSON.

### 7.3 Thưởng

`IRewardRoller` quyết định 3 lựa chọn. Có seed → tái lập được (quan trọng cho bug report).

```csharp
public interface IRewardRoller {
    IReadOnlyList<string> RollBlessings(RunState run, RewardTier tier, int seed);
}
```

### 7.4 Phòng

`RoomDefinition` + `RoomVariant`. Variant chọn theo phe người chơi.

```csharp
public sealed class RoomDefinition : ScriptableObject {
    public string Id;                 // "ROOM-CH1-04"
    public RoomKind Kind;
    public RoomVariant[] Variants;    // [0] = Sơn, [1] = Thủy
    public int EnemyBudget;
}
```

> Đây là cách thực thi quyết định "dùng chung map" ở [02 §4.2](02-COT-TRUYEN-VA-BA-CHUONG.md).

---

## 8. Ability và thiên ân

### 8.1 Ban phước là **modifier**, không phải script riêng

```csharp
public interface ICombatModifier {
    void OnEquip(ModifierContext ctx);
    void OnUnequip(ModifierContext ctx);
    void ModifyDamage(ref DamageInfo info);
    void ModifyStat(ref ActorStats stats);
}
```

Mỗi ban phước là một `class` nhỏ implement interface này, được tạo từ `BlessingDefinition` qua factory. **Không** dùng `if (blessingId == "BLS-...")` rải rác.

### 8.2 Thiên ân

```csharp
public sealed class AffinityState {
    readonly Dictionary<string, int> _values;   // deityId → 0..100
    
    public int Get(string deityId);             // KHÔNG expose ra UI
    public void Apply(string deityId, int delta);
    public AffinityTier Tier(string deityId);   // enum nội bộ
}
```

**Quy tắc bảo mật UI:** `AffinityState` nằm trong `SonThuy.Meta`, **không** được tham chiếu từ `SonThuy.Presentation`. Presentation chỉ nhận `DeityTone` (enum) đã được "dịch" từ tier.

```csharp
// Meta → Presentation, qua ranh giới
public enum DeityTone { Silent, Cold, Distant, Neutral, Close, Trusted, Bound }
```

> Nếu lập trình viên muốn debug, dùng `[Conditional("UNITY_EDITOR")]` log ra file, **không** ra UI.

### 8.3 Hội thoại

Hội thoại là **dữ liệu**, không phải code. Mỗi dòng có một **biến thể theo tone**:

```csharp
[Serializable] public struct DialogueLine {
    public string SpeakerId;
    [TextArea] public string[] TextByTone;   // 7 phần tử, index = DeityTone
    public DialogueChoice[] Choices;
}
```

`TextByTone.Length` **phải** bằng 7. Test EditMode kiểm tra điều này cho mọi asset.

---

## 9. Meta và save

### 9.1 Save schema

```csharp
[Serializable] public sealed class SaveData {
    public int Version = 1;
    public string SaveId;
    public double LastPlayedUtc;
    public MetaState Meta;
    public RunState PendingRun;      // null nếu đang ở hub
}

[Serializable] public sealed class MetaState {
    public int Gold;
    public int SoulEssence;
    public Dictionary<string, int> StatLevels;
    public Dictionary<string, int> Affinity;
    public List<string> UnlockedWeapons;
    public List<string> Inventory;
    public List<string> Stash;
    public List<string> Memories;
    public List<string> CompletedQuests;
    public int CrackLevel;
    public int Deaths;
}
```

### 9.2 Luật save

| Luật | Lý do |
|---|---|
| Chỉ lưu ở hub và sau khi kết thúc run | Roguelite không save-scum |
| Ghi nguyên tử: file tạm → đổi tên | Tránh hỏng file |
| Giữ 2 bản backup (`save.bak1`, `.bak2`) | |
| Có `Version`, có hàm migrate | |
| Checksum | Phát hiện hỏng |
| Không serialize `ScriptableObject` | |

### 9.3 Vị trí file

`Application.persistentDataPath` — **tương thích Steam Auto-Cloud** (xem [13](13-DOI-MAY-CONG-CU.md)).

```
%USERPROFILE%/AppData/LocalLow/<Company>/<Product>/save.json
~/Library/Application Support/<Company>/<Product>/save.json
```

---

## 10. Presentation

### 10.1 Camera

🟩 D-001, D-008

| Trường | Chương I–II | Chương III |
|---|---|---|
| Loại | **Orthographic** | **Perspective** |
| Góc | 3/4 (pitch 0 trên mặt phẳng XY) | Over-the-shoulder |
| Size / FOV | `orthographicSize = 7` | FOV 55 |
| Follow | SmoothDamp, không bao giờ giật | Spring arm |
| Look-ahead | 0,8 m theo hướng di chuyển | — |
| Rung | Theo bảng juice | |

> 🟩 D-008: "cảm giác 3/4 đến từ **art**, không từ camera". Vì vậy camera gameplay là orthographic phẳng — nếu xoay camera, sprite sẽ sai.

### 10.2 Chương III — cách thêm mà không fork code

Đây là rủi ro kiến trúc lớn nhất. Cách giải:

```
IMotor
 ├─ PlanarMotor      (dùng CharacterController, ch1–2)
 └─ FreeMotor        (dùng CharacterController + trọng lực giả, ch3)
```

- Cùng `IMotor` interface → combat, AI, animation không đổi.
- `FreeMotor` thêm trục Y và xoay theo camera.
- **Không** có `if (chapter == 3)` trong gameplay code.

**Sprite trong 3D:** dùng **billboard** (luôn quay về camera) cho nhân vật; môi trường dùng mesh 3D thật. Đây là cách duy nhất để giữ D-002 (gameplay 2D sprite) mà vẫn có third-person.

| Vấn đề | Giải pháp |
|---|---|
| Sprite phẳng trông lạc trong 3D | Billboard + đổ bóng blob |
| 8 hướng không đủ trong 3D | Dùng hướng gần nhất trong 8, hoặc blend 2 sprite |
| Va chạm 3D | `CharacterController` capsule thay vì footprint phẳng |
| Camera xoay → sprite sai hướng | Tính góc từ camera tới nhân vật mỗi frame |

> **Cảnh báo:** đây là **rủi ro kỹ thuật cao nhất** của dự án. Phải làm prototype riêng (§13) trước khi cam kết.

### 10.3 UI

🟩 D-018: HUD dựng bằng uGUI lúc chạy, `ScreenSpaceCamera`, để RenderTexture capture được.

```
HUD (Canvas, ScreenSpaceCamera)
 ├─ Thanh máu (vành cung)
 ├─ Thanh tài nguyên phe (Thạch Lực / Triều Lực)
 ├─ Ô vũ khí + 3 ô ban phước
 ├─ Kỹ năng thần (Q)
 └─ Bản đồ nhỏ
```

**Luật UI:**
- Không dùng `Text` (legacy) — dùng `TextMeshPro`.
- Không cập nhật UI mỗi frame nếu giá trị không đổi (dirty flag).
- Không `Instantiate` trong `Update`.

---

## 11. Vòng đời scene

### 11.1 Boot

```
Boot.unity
  ├─ nạp GameCatalog
  ├─ nạp SaveData (hoặc tạo mới)
  ├─ khởi tạo services
  └─ load Hub.unity
```

### 11.2 Scene

| Scene | Chứa gì |
|---|---|
| `Boot` | Khởi tạo, không có art |
| `Hub` | Bến Đá |
| `Run_Chapter1` | 11 phòng (additive, mỗi phòng 1 scene) |
| `Run_Chapter2` | |
| `Run_Chapter3` | |
| `Boss_*` | 4 scene boss riêng |

> **Luật:** mỗi phòng là **một scene additive**. Cho phép load/unload, giảm bộ nhớ, và cho phép artist làm việc độc lập.

### 11.3 Chuyển phòng

```
unload phòng cũ → load phòng mới additive → đặt player ở spawn point → fade in
```

Không bao giờ có 2 phòng cùng active quá 1 frame.

---

## 12. Testing

### 12.1 Ba tầng test

| Tầng | Chạy | Kiểm tra gì | Số lượng mục tiêu |
|---|---|---|---|
| **EditMode thuần** | Nhanh (<5 s) | Math, catalog, save, affinity, reward | 150+ |
| **EditMode Unity** | Vừa (<30 s) | SO hợp lệ, prefab wiring | 60+ |
| **PlayMode** | Chậm (<3 phút) | Motor, combat, brain, room flow | 50+ |

> Con số tham khảo từ harness (`docs/HANDOFF.md` ghi 107 EditMode + 47 PlayMode **trước** khi arena đổi kích thước mà chưa chạy lại). Không dùng số đó làm chuẩn sản phẩm.

### 12.2 Test bắt buộc

| # | Test | Loại |
|---|---|---|
| 1 | Mọi ID trong catalog là duy nhất | EditMode |
| 2 | Mọi `DialogueLine.TextByTone` có đúng 7 phần tử | EditMode |
| 3 | Dash luôn đúng 3,5 m trên mặt phẳng | PlayMode |
| 4 | `ArcHitbox.Query` không trả về người tấn công | PlayMode |
| 5 | Knockback không vượt 2,0 m | PlayMode |
| 6 | Save round-trip giữ nguyên mọi trường | EditMode |
| 7 | Save hỏng → phục hồi từ backup | EditMode |
| 8 | `EnemyBrain` chuyển trạng thái hợp lệ | PlayMode |
| 9 | Thiên ân không rò rỉ ra Presentation | **Kiểm tra bằng grep trong CI** |
| 10 | Không `FindObjectOfType` trong `Assets/Scripts` | **Kiểm tra bằng grep** |

> Test 9 và 10 là **test kiến trúc**, chạy bằng script grep trong CI. Chúng bảo vệ những ràng buộc mà unit test không bảo vệ được.

---

## 13. Prototype cần làm trước khi cam kết

Trước khi viết sản phẩm, cần **ba** prototype riêng, mỗi cái 1–3 ngày:

| # | Prototype | Câu hỏi cần trả lời | Điều kiện đạt |
|---|---|---|---|
| **P1** | Motor + dash + knockback | Dash có cảm giác đúng không? Knockback có đọc được không? | Chơi 3 phút thấy thích |
| **P2** | ArcHitbox + poise + hitstop | Đánh có "nặng" không? | 5/5 người thử nói "đã tay" |
| **P3** | Billboard sprite trong third-person | Trông có chấp nhận được không? | 3/5 người thử không thấy lạ |

> **Luật:** không prototype nào được nâng cấp thành sản phẩm. Chúng là thí nghiệm, xong thì bỏ.

---

## 14. Ngân sách hiệu năng

| Chỉ số | Mục tiêu | Đo bằng |
|---|---|---|
| FPS | **60** trên GTX 1050 / M1 | Profiler |
| Draw call | ≤ 120 | Frame Debugger |
| Số hạt đồng thời | ≤ 150 | |
| Số địch đồng thời | ≤ 7 | |
| Bộ nhớ | ≤ 2 GB | |
| Thời gian load phòng | ≤ 2 s | |
| Thời gian build | ≤ 5 phút (incremental) | |

### 14.1 Kỹ thuật bắt buộc

- **SRP Batcher** bật.
- **Sprite Atlas** theo chương (không có atlas > 2048²).
- **Object pooling** cho đạn, VFX, damage number.
- **Không** `Instantiate`/`Destroy` trong gameplay loop.
- **Không** `GetComponent` trong `Update`.

---

## 15. Rủi ro kiến trúc

| Rủi ro | Mức | Giảm thiểu |
|---|---|---|
| Chương III phá vỡ kiến trúc 2D | **Cao** | `IMotor` tách biệt; prototype P3 trước |
| Puppet animation không đạt chất lượng | Trung bình | Pilot 1 actor trước khi scale |
| Thiên ân rò rỉ ra UI | Trung bình | Ranh giới assembly + grep CI |
| Catalog phình to, load chậm | Thấp | Addressables nếu > 5.000 asset |
| Save hỏng giữa chừng | Trung bình | Ghi nguyên tử + backup |
| Harness `Arena_03` bị "nâng cấp" thành sản phẩm | **Cao** | Không sửa harness; viết mới |

> Rủi ro cuối đã được ghi trong `AGENTS.md`. Tài liệu này **nhắc lại** vì nó là cám dỗ lớn nhất của dự án.

---

## Lịch sử phiên bản

| 1.0 | 2026-11-17 | Tạo mới: 10 assembly, IMotor 3 kênh, ArcHitbox, save schema, kế hoạch test | DeepSeek Harness |
