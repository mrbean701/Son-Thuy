# 11 — DỮ LIỆU, LƯU TRỮ VÀ TIẾT KIỆM

> Phiên bản 1.0 · 2026-11-17 · Nhãn: 🟨 ĐỀ XUẤT
> File này là **hợp đồng dữ liệu**. Nếu code khác file này, code sai.

---

## 1. Ba loại dữ liệu — không được trộn

| Loại | Ở đâu | Sửa khi nào | Ai sửa |
|---|---|---|---|
| **Định nghĩa** (definition) | `ScriptableObject` | Lúc thiết kế | Designer |
| **Cấu hình** (tuning) | `ScriptableObject` hoặc JSON | Lúc cân bằng | Designer |
| **Trạng thái** (state) | POCO trong bộ nhớ + save file | Lúc chơi | Người chơi (gián tiếp) |

### 1.1 Luật cứng

1. `ScriptableObject` **không bao giờ** bị sửa lúc chạy.
2. `ScriptableObject` **không bao giờ** được serialize vào save.
3. State **không bao giờ** giữ tham chiếu tới `GameObject`, `Transform`, `ScriptableObject`.
4. State **luôn** serialize được sang JSON thuần.

> Vi phạm một trong bốn luật này sẽ dẫn tới save hỏng, mất dữ liệu, hoặc không test được.

---

## 2. Định nghĩa — ScriptableObject

### 2.1 Khuôn mẫu

```csharp
public abstract class DefinitionBase : ScriptableObject {
    [SerializeField] string _id;
    [SerializeField] string _displayKey;   // khoá localization, không phải text

    public string Id => _id;
    public string DisplayKey => _displayKey;

#if UNITY_EDITOR
    protected virtual void OnValidate() {
        if (string.IsNullOrWhiteSpace(_id))
            Debug.LogError($"{name}: ID rỗng", this);
        if (_id != _id.Trim().ToUpperInvariant())
            Debug.LogError($"{name}: ID phải là chữ HOA, không khoảng trắng", this);
    }
#endif
}
```

### 2.2 Quy ước ID

```
<PREFIX>-<PHE>-<SỐ 2 CHỮ SỐ>[-<HẬU TỐ>]
```

| Prefix | Định nghĩa | Ví dụ |
|---|---|---|
| `WPN` | Vũ khí | `WPN-S-01` |
| `SKL` | Kỹ năng | `SKL-W-03` |
| `ENM` | Địch | `ENM-W-E1` |
| `BOS` | Boss | `BOS-N-01` |
| `BLS` | Ban phước | `BLS-GIONG-C1` |
| `CUR` | Nguyền rủa | `CUR-THE-02` |
| `DEI` | Thần | `DEI-SON` |
| `ITM` | Vật phẩm | `ITM-BAN-01` |
| `ROOM` | Phòng | `ROOM-CH1-04` |
| `QST` | Nhiệm vụ | `QST-M-1.2` |
| `GEN` | Thế hệ | `GEN-03` |

**Luật:**
- Chỉ chữ HOA, số, gạch nối. Không dấu, không khoảng trắng.
- ID **không bao giờ đổi** sau khi đã ship.
- Nếu phải đổi, tạo alias trong `IdRegistry` và giữ ID cũ hoạt động tối thiểu **2 phiên bản**.

### 2.3 `IdRegistry` — chống trùng

```csharp
[CreateAssetMenu(menuName = "SonThuy/IdRegistry")]
public sealed class IdRegistry : ScriptableObject {
    [SerializeField] List<DefinitionBase> _all;

    public IReadOnlyList<DefinitionBase> All => _all;

    public ValidationResult Validate() {
        var seen = new Dictionary<string, DefinitionBase>();
        var errors = new List<string>();
        foreach (var d in _all) {
            if (d == null) { errors.Add("Registry có phần tử null"); continue; }
            if (seen.TryGetValue(d.Id, out var other)) {
                errors.Add($"ID trùng '{d.Id}': {d.name} và {other.name}");
            } else seen[d.Id] = d;
        }
        return new ValidationResult(errors);
    }
}
```

> **Test bắt buộc:** `IdRegistry.Validate()` phải rỗng. Chạy trong EditMode và trong CI trước build.

---

## 3. Cấu hình cân bằng — tách khỏi code

Mọi con số cân bằng nằm trong **một** asset:

```csharp
[CreateAssetMenu(menuName = "SonThuy/Tuning")]
public sealed class TuningConfig : ScriptableObject {
    [Header("Player")]
    public float PlayerBaseHp = 100f;
    public float PlayerBaseSpeed = 4.5f;
    public float DashDistance = 3.5f;
    public float DashDuration = 0.18f;
    public float DashIframeStart = 0.02f;
    public float DashIframeEnd = 0.16f;

    [Header("Combat")]
    public float KnockbackCapNormal = 2.0f;
    public float KnockbackCapElite = 1.2f;
    public float StaggerDurationNormal = 1.2f;
    public float StaggerDurationElite = 0.8f;
    public float StaggerDamageBonus = 0.25f;

    [Header("Economy")]
    public int GoldPerNormalEnemy = 5;
    public int SoulPerElite = 3;

    [Header("Difficulty")]
    public float HpPerChapter = 0.25f;
    public float HpPerCrack = 0.03f;
    public float MaxHpMultiplier = 1.8f;
}
```

**Luật:**
- Không có `const float` cân bằng rải rác trong code.
- Mọi hệ thống đọc `TuningConfig` từ `ICatalog`, không truy cập static.
- Cho phép nạp `TuningConfig` từ file JSON **chỉ trong build dev** để test nhanh.

---

## 4. Save file

### 4.1 Vị trí và tên

| Nền tảng | Đường dẫn |
|---|---|
| Windows | `%USERPROFILE%\AppData\LocalLow\<Company>\<Product>\` |
| macOS | `~/Library/Application Support/<Company>/<Product>/` |

Tên file: `save.json`, `save.bak1`, `save.bak2`.

> Dùng `Application.persistentDataPath` để tương thích **Steam Auto-Cloud** (xem [13 §6](13-DOI-MAY-CONG-CU.md)).

### 4.2 Schema — phiên bản 1

```json
{
  "version": 1,
  "saveId": "a3f1c9e2",
  "lastPlayedUtc": "2026-11-17T19:30:00Z",
  "checksum": "sha256:...",
  "meta": {
    "gold": 1240,
    "soulEssence": 31,
    "crackLevel": 4,
    "deaths": 17,
    "statLevels": { "hp": 4, "dmg": 1, "speed": 0, "cdr": 0, "poise": 2, "luck": 0, "soulGain": 0 },
    "affinity": { "DEI-SON": 68, "DEI-W": 22, "DEI-GIONG": 41 },
    "unlockedWeapons": ["WPN-S-01", "WPN-S-04"],
    "equipped": { "head": "ITM-042", "chest": null, "hands": null, "feet": null, "ring1": null, "ring2": null },
    "inventory": ["ITM-002", "ITM-017"],
    "stash": ["ITM-BAN-01"],
    "memories": ["MEM-001", "MEM-004"],
    "completedQuests": ["QST-S-1.1", "QST-M-1.1"],
    "chaptersUnlocked": [1, 2],
    "campaignsCompleted": ["S"]
  },
  "pendingRun": null
}
```

### 4.3 `pendingRun` — khi đang trong run

```json
"pendingRun": {
  "runId": "run-20261117-1930",
  "chapterId": 2,
  "generationId": "GEN-03",
  "weaponId": "WPN-S-05",
  "patronDeityId": "DEI-SON",
  "currentRoomIndex": 6,
  "currentHp": 74.5,
  "gold": 210,
  "soulEssence": 3,
  "blessings": ["BLS-SON-C1", "BLS-GIONG-C1"],
  "curses": ["CUR-THE-03"],
  "roomSeed": 918273,
  "elapsedSeconds": 812.4
}
```

**Luật:** `pendingRun` **chỉ** được ghi khi người chơi thoát giữa run **ở phòng nghỉ**. Ngoài phòng nghỉ, thoát = huỷ run (xem [04 §7.3](04-GAMEPLAY-LOOP-VA-CAU-TRUC-RUN.md)).

### 4.4 Ghi nguyên tử

```
1. Serialize → chuỗi JSON
2. Tính checksum (SHA-256 của phần "data", không gồm trường checksum)
3. Ghi vào save.json.tmp
4. Flush + đóng file
5. Nếu save.json tồn tại → đổi tên thành save.bak1
6. Nếu save.bak1 tồn tại → đổi tên thành save.bak2
7. Đổi tên save.json.tmp → save.json
```

> **Không bao giờ** ghi trực tiếp lên `save.json`. Nếu mất điện giữa chừng, người chơi mất save.

### 4.5 Đọc và phục hồi

```
1. Thử save.json
   ├─ đọc được + checksum đúng → dùng
   └─ lỗi → sang bước 2
2. Thử save.bak1 (như trên)
3. Thử save.bak2
4. Tạo save mới (mất tiến trình) + thông báo rõ cho người chơi
```

**Luật:** **không bao giờ** im lặng tạo save mới khi save cũ hỏng. Phải hiện thông báo: *"Tệp lưu bị hỏng. Đã thử khôi phục từ bản sao lưu. Nếu không được, tiến trình sẽ bắt đầu lại."*

### 4.6 Checksum

```csharp
static string ComputeChecksum(string jsonWithoutChecksum) {
    using var sha = SHA256.Create();
    var bytes = Encoding.UTF8.GetBytes(jsonWithoutChecksum);
    return "sha256:" + Convert.ToHexString(sha.ComputeHash(bytes)).ToLowerInvariant();
}
```

> Checksum chỉ để **phát hiện hỏng**, không phải chống gian lận. Đừng quảng cáo nó như anti-cheat.

---

## 5. Migration

### 5.1 Khuôn mẫu

```csharp
public static class SaveMigrator {
    public static SaveData Migrate(SaveData data) {
        while (data.Version < SaveData.CurrentVersion) {
            data = data.Version switch {
                1 => V1ToV2(data),
                2 => V2ToV3(data),
                _ => throw new InvalidOperationException($"Không có migrator cho v{data.Version}")
            };
        }
        return data;
    }

    static SaveData V1ToV2(SaveData d) {
        // ví dụ: thêm trường mới
        d.Meta.CrackLevel = 0;
        d.Version = 2;
        return d;
    }
}
```

### 5.2 Luật migration

| Luật | Lý do |
|---|---|
| Mỗi phiên bản có **một** hàm migrate | Truy vết được |
| Migrate **chỉ thêm**, không xoá dữ liệu người chơi | Tôn trọng thời gian của họ |
| Nếu buộc phải xoá → ghi log + thông báo | |
| Test migrate từ **mọi** phiên bản cũ | Có save mẫu trong repo |
| Không bao giờ sửa hàm migrate cũ | Người chơi có thể nhảy từ v3 lên v7 |

### 5.3 Lịch sử phiên bản dự kiến

| Version | Thay đổi | Khi nào |
|---|---|---|
| 1 | Bản đầu | Trước Early Access |
| 2 | Thêm `affinity` | Khi hệ thiên ân vào |
| 3 | Thêm `campaignsCompleted` | Khi chap III vào |

---

## 6. Determinism — tái lập được

### 6.1 Vì sao cần

- Bug report: *"tôi bị kẹt ở phòng 7, seed 918273"* → tái lập được.
- Test tự động: cùng seed → cùng kết quả.
- Speedrun: công bằng.

### 6.2 Cách làm

```csharp
public sealed class RunRandom {
    readonly System.Random _rng;
    public RunRandom(int seed) => _rng = new System.Random(seed);
    public int Next(int max) => _rng.Next(max);
    public float NextFloat() => (float)_rng.NextDouble();
}
```

**Luật:**
- **Không** dùng `UnityEngine.Random` trong logic run — nó là global state.
- **Không** dùng `Guid.NewGuid()` trong logic run.
- Mọi ngẫu nhiên đi qua **một** `RunRandom` có seed.
- Seed được ghi vào `pendingRun` và hiện trong menu debug.

### 6.3 Ngoại lệ được phép ngẫu nhiên

| Hệ thống | Cho phép? | Lý do |
|---|---|---|
| Chọn phòng | ✅ Qua seed | |
| Chọn ban phước | ✅ Qua seed | |
| Chọn thân xác kế tiếp | ✅ Qua seed | |
| Rơi đồ | ✅ Qua seed | |
| VFX hạt | ❌ Không cần | Dùng `UnityEngine.Random` |
| Âm thanh biến thể | ❌ Không cần | |

---

## 7. Localization

### 7.1 Không hard-code text

```csharp
// SAI
label.text = "Giáo Rồng";

// ĐÚNG
label.text = _loc.Get(def.DisplayKey);
```

### 7.2 Khoá

```
item.weapon.wpn-s-01.name
item.weapon.wpn-s-01.desc
deity.dei-son.line.042.tone3
```

> Hội thoại có **7 biến thể** theo tone → mỗi dòng cần 7 khoá. Đây là **khối lượng dịch lớn**, phải tính vào kế hoạch.

### 7.3 Ước lượng khối lượng

| Loại | Số câu | ×7 tone | Tổng |
|---|---|---|---|
| Thoại thần (15 thần × ~40 câu) | 600 | 7 | **4.200** |
| Mô tả ban phước | 36 | 1 | 36 |
| Mô tả vũ khí | 12 | 1 | 12 |
| UI | ~150 | 1 | 150 |
| Ký ức | 30 | 1 | 30 |
| **Tổng** | | | **~4.430** |

> 4.430 câu cho **một** ngôn ngữ. Dịch sang tiếng Anh = 4.430 câu nữa. Đây là chi phí thật, không nhỏ.

**Giảm nhẹ:** không phải mọi câu cần 7 tone. Chỉ thoại **phản ứng** cần. Thoại mô tả (ban phước, vũ khí) chỉ cần 1.

Ước lượng thực tế hơn: **~2.000 câu thoại thần** (600 gốc × ~3,3 tone dùng thật) + 230 câu khác = **~2.230 câu/ngôn ngữ**.

---

## 8. Telemetry (tuỳ chọn)

Nếu muốn đo cân bằng thật, cần log **cục bộ** (không gửi đi):

| Sự kiện | Trường |
|---|---|
| `run_start` | seed, gen, weapon, patron |
| `room_clear` | roomId, time, hp, gold |
| `death` | roomId, cause, wave, build |
| `run_end` | outcome, time, roomsCleared |
| `blessing_pick` | blessingId, offeredIds, room |

Ghi ra `telemetry.jsonl` (mỗi dòng một JSON). Người chơi có thể tự đọc.

> **Không** gửi telemetry lên server ở v1.0. Không cần, và là rủi ro pháp lý.

---

## 9. Chống gian lận (mức nhẹ)

Đây là game single-player. **Không** cần chống gian lận nặng.

| Biện pháp | Có nên? |
|---|---|
| Checksum save | ✅ (chống hỏng, không chống sửa) |
| Mã hoá save | ❌ Không cần |
| Server validation | ❌ Không có server |
| Phát hiện sửa save | ❌ Không cần |

> Chấp nhận: người chơi tự sửa save là quyền của họ. Đừng phí công.

---

## 10. Kiểm tra bắt buộc

| # | Kiểm tra | Tầng |
|---|---|---|
| 1 | Mọi ID duy nhất | EditMode |
| 2 | Mọi `DialogueLine.TextByTone.Length == 7` | EditMode |
| 3 | Save round-trip giữ nguyên dữ liệu | EditMode |
| 4 | Save hỏng → phục hồi từ backup | EditMode |
| 5 | Migrate từ mọi phiên bản cũ | EditMode |
| 6 | Cùng seed → cùng kết quả | EditMode |
| 7 | Không có `UnityEngine.Random` trong `SonThuy.Run` | grep CI |
| 8 | Không có chuỗi tiếng Việt trong `.cs` (phải qua localization) | grep CI |
| 9 | Không có `ScriptableObject` trong `SaveData` | grep CI |
| 10 | `Application.persistentDataPath` không bị hard-code | grep CI |

---

## 11. Những sai lầm phải tránh

| ❌ | Hậu quả |
|---|---|
| Serialize `ScriptableObject` vào save | Save phụ thuộc asset, hỏng khi đổi asset |
| Lưu tên hiển thị thay vì ID | Đổi tên → mất dữ liệu |
| Ghi trực tiếp lên `save.json` | Mất save khi crash |
| Im lặng tạo save mới | Người chơi mất tiến trình, không biết vì sao |
| Dùng `UnityEngine.Random` cho logic | Không tái lập được bug |
| Hard-code text tiếng Việt | Không dịch được, không sửa được |
| Số cân bằng nằm trong code | Designer không sửa được |
| Không có version trong save | Không migrate được |

---

## Lịch sử phiên bản

| 1.0 | 2026-11-17 | Tạo mới: 3 loại dữ liệu, save schema v1, migration, determinism | DeepSeek Harness |
