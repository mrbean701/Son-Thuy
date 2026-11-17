# Sửa lỗi `unknown tool` của MCP Unity (race admission ↔ re-registration)

Ngày: 2026-11-16. Người sửa: captain.

## Triệu chứng

`mcp__unity__*` thỉnh thoảng trả `unknown tool "mcp__unity__execute_code"`; gọi lại lần sau thì chạy. Trong một message có nhiều tool Unity, thường chỉ 1–2 tool chạy được, còn lại lỗi.

## Nguyên nhân

1. `dsh-tools` chốt danh sách tool được phép ở **đầu mỗi step** (`admitted`), lúc dispatch kiểm tra lại bằng **identity object**:
   ```js
   if (current.visible.get(name) === definition &&
       current.registrations.get(name) === view.registrations.get(name)) visible.set(name, definition);
   ```
2. `dsh-mcp-client` nhận `notifications/tools/list_changed` → `refreshTools()` → `syncTools()`: **dispose toàn bộ registration rồi register lại** → object tool đổi identity.
3. Server MCP Unity (`plugin_hub.py:545` → `_notify_mcp_tool_list_changed`) gửi notification mỗi lần plugin đăng ký lại tool.

⇒ Re-register rơi vào giữa step ⇒ **mọi** tool `mcp__unity__*` mất hiệu lực tới step sau. Không phải server hỏng, không phải trùng namespace.

## Bản sửa đang dùng (trong app bundle)

App desktop chạy harness từ **`C:\Users\thang\AppData\Local\Programs\DeepSeek Harness\resources\app.asar`**, không phải npm global — nên phải vá trong asar.

Đã vá **một chỗ duy nhất**, file `/dsh/node_modules/@deepseek-ai/dsh-tools/lib/index.js` (27559 byte, offset 121521011), hàm `toolSet.view(scope)`:

```js
for (const [name, definition] of admitted) {
  const live = current.registrations.get(name);
  if (current.visible.get(name) === definition && live === view.registrations.get(name)
      || live !== void 0 && live.when === void 0)
    visible.set(name, current.visible.get(name));
}
```

Ý nghĩa: nếu identity đổi giữa chừng nhưng tool vẫn còn đăng ký (và không phải loại có điều kiện `when`) thì vẫn cho gọi, dùng definition hiện tại. Kích thước file giữ **đúng 27559 byte** (cắt bớt 81 ký tự trong một block comment) nên offset của các file khác trong asar không đổi; hash integrity trong header asar đã cập nhật theo nội dung mới.

Ngoài ra đã vá (không bắt buộc, chỉ giảm tần suất re-register) trong **npm global** `C:\Users\thang\AppData\Roaming\npm\node_modules\@deepseek-ai\dsh\node_modules\@deepseek-ai\`:

- `dsh-mcp-client/lib/index.js`: fingerprint theo `[name, description, inputSchema, outputSchema]`, nếu tool set không đổi thì không dispose/register lại (metadata lưu trong `WeakMap`, **không** nhét vào map disposer).
- `dsh-mcp-client/lib/types/connection.js` + `lib/index.js`: `debounceMs: 0` → `300`.

Các patch npm global **không ảnh hưởng app desktop** (app không load từ đó).

## Backup / rollback

| Thứ | Đường dẫn backup |
|---|---|
| Toàn bộ app.asar | `C:\Users\thang\AppData\Local\Programs\DeepSeek Harness\resources\app.asar.bak-racefix` |
| dsh-tools gốc (trích từ asar) | `C:\Users\thang\dsh-tools-asar-original.js` |
| npm global: mcp-client | `...\dsh-mcp-client\lib\index.js.bak-racefix` |
| npm global: connection.js | `...\dsh-mcp-client\lib\types\connection.js.bak-racefix` |
| npm global: dsh-tools | `...\dsh-tools\lib\index.js.bak-racefix` |

Rollback nhanh (đóng app trước):

```powershell
copy /Y "C:\Users\thang\AppData\Local\Programs\DeepSeek Harness\resources\app.asar.bak-racefix" `
        "C:\Users\thang\AppData\Local\Programs\DeepSeek Harness\resources\app.asar"
```

## Xác minh (đã chạy 2026-11-16 23:51–23:52, sau khi restart app lúc 23:46:40)

1. **5 tool Unity trong cùng một message** (`execute_code`, `manage_scene`, `find_gameobjects`, `manage_asset`, `manage_tools`): 5/5 thành công, 0 lỗi `unknown tool`. Trước bản vá, cùng kiểu test cho 3 lỗi.
2. **10 lần `manage_scene get_active` trong cùng một message**: 10/10 thành công.
3. **Trigger tường minh**: gọi `manage_tools activate docs` (buộc server đăng ký lại tool → `tools/list_changed`) rồi **ngay trong cùng message** gọi `execute_code` + `find_gameobjects` + `manage_asset`: cả 3 thành công.
4. Đã `deactivate docs` để trả tool group về như cũ.

Kết luận: race đã được chặn. Nếu gặp lại (sau khi cập nhật DSH ghi đè asar): rollback rồi báo lại.

## Ghi chú

- Cập nhật DSH sẽ ghi đè `app.asar` → mất patch, phải vá lại (hoặc báo upstream).
- Patch hiện tại chỉ chạm phần comment + 1 dòng logic, không đổi size hay offset.
