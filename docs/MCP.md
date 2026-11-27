# MCP — trạng thái và cách nối

Cập nhật: 2026-11-27. Số liệu trong tài liệu này đều đo trực tiếp từ máy dev, không suy đoán.

## 1. Connector đang chạy (6)

| key | kind | transport | endpoint | auth |
|---|---|---|---|---|
| context7-context7 | manual | streamable-http | https://mcp.context7.com/mcp | none |
| chrome-devtools-chrome-devtools | manual | stdio | npx.cmd | none |
| playwright-playwright | manual | stdio | npx.cmd | none |
| open-computer-use-open-computer-use | manual | stdio | C:\Windows\System32\cmd.exe | none |
| memory-memory | manual | stdio | npx.cmd | none |
| custom-vilao | manual | stdio | Python312 python.exe | none |

Cả 6 đều `healthy`, `injectionMode=always`. Server MCP for Unity thì KHÔNG đi qua connector: nó là row `mcp-unity` trong `cordis.patch.yml` (stdio `mcp-for-unity.exe`), expose 49 tool `mcp__unity__*`.

## 2. Market của DSH: gần như trống

`mcp_connector_catalog` trả **7** connector published: 企查查 ×4 (oauth2-pkce), 北大法宝 (bearer), Wind (bearer), và Higgsfield (do ta tự thêm). Không có connector nào cho Unity / Blender / ComfyUI / art pipeline. `mcp_connector_refresh_catalog` chỉ làm mới catalog remote, vẫn 6 mục gốc.

⇒ "Cài thêm từ market" = không có gì dùng được cho dự án này. Đường đúng là thêm bằng **descriptor**.

## 3. Thêm MCP không có trong market (đường descriptor)

`mcp_connector_configure` **không** dùng được cho OAuth: schema chỉ nhận `authMode` ∈ {none, bearer, api-key}. Muốn OAuth2-PKCE phải cài qua descriptor.

Descriptor hợp lệ theo `C:\Users\thang\.dsh\profiles\desktop\node_modules\dsh-mcp-connector\lib\schema.js` (connectorDescriptorSchema dòng 80-117, serverRefSchema dòng 25-38):

1. Viết descriptor JSON — xem mẫu thật [`Tools/mcp/higgsfield.connector.json`](../Tools/mcp/higgsfield.connector.json).
2. Phục vụ qua loopback (tool chỉ nhận https hoặc http loopback):
   ```
   cd Tools/mcp && python -m http.server 8765 --bind 127.0.0.1
   ```
3. `mcp_connector_install_from_url({ url: "http://127.0.0.1:8765/higgsfield.connector.json" })` — tự fetch, validate, ghi vào catalog. Nếu descriptor đơn lẻ và `auth.mode` = none | oauth2-pkce thì tool **tự gọi connect()**, tức mở browser OAuth ngay trong lệnh này.
4. Nếu bước 3 timeout (nó chờ người bấm Authorize, timeout ~300 s): descriptor **vẫn đã được cài**; chạy lại uỷ quyền bằng `mcp_connector_connect({ connectorId })`, rồi `mcp_connector_health_check({ connectorId })` và `mcp_connector_tools_list({ connectorId })`.

Thứ tự merge catalog: local override > `config.connectors` > remote registry > `catalog/catalog.json` bundled.

## 4. Higgsfield

- Endpoint `https://mcp.higgsfield.ai/mcp`; POST không token → 401 với `resource_metadata=https://mcp.higgsfield.ai/.well-known/oauth-protected-resource/mcp`, `scope="openid email offline_access"`; authorization server `https://higgsfield.ai/_clerk`; DCR tại `/oauth2/register`; PKCE S256.
- Trạng thái: descriptor **đã** nằm trong catalog; connection **chưa** có (chưa ai bấm Authorize).
- Giới hạn dự án: mỗi lần gọi trừ credit; chỉ dùng idea art ở bước 1 của **D-019**, không sinh sprite gameplay cuối (**D-016**).

## 5. Chi phí ngữ cảnh của MCP

`mcp__*` bị paged (tối đa 3 namespace resident, LRU). Mỗi lần tool surface đổi, request kế tiếp **re-bill toàn prefix**: đo 2026-11-27 lúc activate namespace unity = 46,3K và 73,5K token cho 2 request liền sau.

⇒ Quy tắc: activate 1 lần mỗi session rồi giữ; không xoay vòng namespace; đừng cài/gỡ connector giữa lúc đang làm việc.

## 6. Còn thiếu

- **Higgsfield**: chờ uỷ quyền OAuth. Gọi `mcp_connector_connect` từ tool **không dùng được**: bị trần 180 s của tool call, đo 2 lần đều `ToolCallError: tool call timed out after 180000ms` và không lưu connection nào. Phải bấm Connect trong panel connector của app DSH (luồng UI không có trần đó) rồi đăng nhập Higgsfield.
- **ComfyUI MCP**: hoãn theo D-016 (ControlNet 196-233 s/ảnh, canon pauldron 0/8).

## 7. Blender bridge — ĐÃ KIỂM CHỨNG 2026-11-27

Không phải connector MCP riêng: nó là action `blender_bridge` bên trong `mcp__unity__*`. Unity làm proxy sang addon Blender ở `127.0.0.1:9876`, nên điều kiện là **cả hai** app cùng mở.

Bật phía Blender (một lệnh, đã chạy thật):
```
"D:/App/Blender/blender.exe" --python "C:/Users/thang/.dsh/runtimes/blender-mcp/start_bridge.py"
```
Script này enable addon module `addon`, bật `blendermcp_auto_start_server` rồi gọi `bpy.ops.blendermcp.start_server()`. Log phải ra đúng 4 dòng: `BlenderMCP addon registered` → `ADDON_ENABLED` → `Server thread started` → `BlenderMCP server started on localhost:9876`.

Bật phía Unity: mở Editor với `-projectpath SonThuy`; bridge MCP tự lên ở `127.0.0.1:6400` (đo được 40-100 s sau khi mở).

Kết quả đo `mcp__unity__blender_bridge({action:"status"})`:
```json
{"success":true,"message":"Blender reachable. Scene 'Scene' with 3 objects.","data":{"blender_reachable":true,"blender_installed":false,"endpoint":"127.0.0.1:9876","error":null,"scene_name":"Scene","object_count":3,"fork_configured":true,"fork_path":"C:/Users/thang/.dsh/runtimes/blender-mcp","fork_addon_found":true,"installed_addon_path":"C:/Users/thang/AppData/Roaming/Blender Foundation/Blender/5.3/scripts/addons/addon.py","installed_addon_found":true,"addon_in_sync":true}}
```
`scene_info`: Cube MESH · Light LIGHT · Camera CAMERA — 3 object, 2 material. `screenshot`: PNG 1000x564, phương thức `offscreen`, ghi vào `SonThuy/Library/BlenderBridge/` (bản copy ở `logs/blender-bridge/`).

Ba điều phải biết:
1. `screenshot` **từ chối** `output_folder` ngoài `Assets/` — `"'output_folder' must resolve under the project's Assets folder."` Muốn ảnh đi chỗ khác thì copy sau.
2. `check_updates`: checkout local `b6a2ce3` (2026-11-15), **behind 9 commit**, `local_ahead 0`, `uncommitted_changes 6`, addon **khớp** checkout (`addon_in_sync: true`, md5 `e0563caf169f29de32261c02bcfa0bf6`). **Chưa** chạy `sync_addon` — nó ghi đè addon đang cài và phải restart Blender, để dành cho một quyết định riêng.
3. `blender_installed: false` là bình thường: tool dùng checkout fork chứ không dò bản Blender trong PATH; điều kiện chạy là `blender_reachable: true`.

Bài học vận hành: app GUI dài hạn phải mở bằng background job **của session captain**. Job của subagent chết theo subagent — Unity mở từ child đã biến mất sau khi child kết thúc. Sau khi một child xong, kiểm lại: `tasklist | grep -iE "unity|blender"` và `netstat -ano | grep -E ":(6400|9876)"`.
