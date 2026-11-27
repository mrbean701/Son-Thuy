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

- **Higgsfield**: chờ uỷ quyền OAuth (browser) → xem mục 4.
- **Blender bridge**: không phải MCP riêng, nó là action `blender_bridge` trong `mcp__unity__*` (Unity nói chuyện với addon Blender ở cổng 9876). Cần Blender đang mở + addon BlenderMCP; máy đã có Blender 5.3 tại `D:/App/Blender/blender.exe`.
- **ComfyUI MCP**: hoãn theo D-016 (ControlNet 196-233 s/ảnh, canon pauldron 0/8).
