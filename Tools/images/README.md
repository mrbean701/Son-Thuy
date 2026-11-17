# Vilao Image — cách dùng trong workspace này

Sinh ảnh concept qua Vilao API (`https://api.vilao.ai/v1`). Key lưu ở
`C:\Users\thang\.dsh\secrets\vilao-api-key.txt` (đã ignore git).

Model đang subscribe trên key: chạy `--list` để xem (hiện có `qsh/gemini-3.1-flash-lite-image` 20đ
và `vux2/gemini-nano-banana-2.1` 55đ). Model **chưa subscribe** sẽ trả **403** dù gọi đúng tên.

---

## Cách 1 — nhờ agent trong chat (dùng ngay, không cần restart)

Nói thẳng việc cần làm, agent sẽ gọi tool hộ:

> tạo 3 biến thể quái "Thủy Xà" style Sơn Thủy, nền trắng, 1024
> edit ảnh 03_Goc_Nghiem_Thu.webp thành sprite mặt trước, 128px đọc được

## Cách 2 — CLI (không phụ thuộc DSH)

```powershell
cd "E:\Project\Son Thuy"

# xem model + giá
python Tools\images\vilao_image.py --list

# tạo ảnh
python Tools\images\vilao_image.py `
  --model vux2/gemini-nano-banana-2.1 `
  --prompt "Flat 2D game sprite illustration, comic ink line art: bold clean dark outlines, flat cel color fills, single soft shadow tone, pure white background. SON TINH, ..." `
  --size 1024x1024 --n 1 --name son-tinh-front `
  --out "Art\Concepts\raw"
```

Ảnh lưu thành `<timestamp>-<name>.jpg` (API trả JPEG) + sidecar `.json` chứa prompt/model/thời gian.
Muốn PNG để import Unity: `magick mogrify -format png Art\Concepts\raw\*.jpg` hoặc script PIL.

## Cách 3 — MCP tool trong DSH (sau khi restart)

Server đã đăng ký: connector **`custom-vilao`** ("Vilao Image", stdio, always injected).
Hiện Host báo `host-tools-pending` → **khởi động lại DSH** thì 3 tool sau mới xuất hiện:

| Tool | Việc |
|---|---|
| `mcp__vilao__vilao_list_image_models` | liệt kê model + giá + success + edit (miễn phí) |
| `mcp__vilao__vilao_generate_image` | text2img → lưu PNG/JPEG, trả đường dẫn |
| `mcp__vilao__vilao_edit_image` | img2img từ 1–n ảnh nguồn (giữ nhất quán nhân vật) |

Sau restart kiểm tra ở Settings → MCP connectors, hoặc hỏi agent "liệt kê model vilao".

> **Vì sao không thấy model Vilao trong dropdown chọn model?**
> Dropdown đó chỉ liệt kê **LLM provider** (chat/vision). Model Vilao đang dùng là **image model**,
> không phải chat model, nên không thuộc danh sách đó. Muốn Vilao thành provider LLM thì phải thêm
> một block vào `~/.dsh/profiles/desktop/cordis.patch.yml`:
>
> ```yaml
> - id: llm-pi-ai
>   config:
>     providers:
>       vilao:
>         displayName: Vilao
>         apiKeyEnv: VILAO_API_KEY
>         api: openai-completions
>         baseURL: https://api.vilao.ai/v1
>         models:
>           - id: <model-chat-da-subscribe>
>             input: [text, image]
> ```
>
> Chỉ có ý nghĩa khi key subscribe **model chat**; hiện key mới có 2 model ảnh nên thêm vào cũng rỗng.

## Quy trình chuẩn

1. `STYLE-LOCK.md` — dán style block vào mọi prompt.
2. Nhân vật có canon → `vilao_edit_image` với ảnh turnaround làm ref.
3. Quái/prop → `vilao_generate_image` với style block.
4. Luôn resize **128px** để kiểm tra silhouette trước khi chấp nhận.
5. Ghi chi phí + quyết định vào `CONCEPT-TEST-0x.md`.

## Lỗi thường gặp

| Mã | Nghĩa | Xử lý |
|---|---|---|
| 401 | key sai/thiếu | kiểm tra file secrets |
| 402 | hết balance | nạp thêm trên Console |
| 403 | model chưa subscribe | subscribe đúng seller (prefix quyết định seller) |
| 404 | model không tồn tại | dùng `--list` lấy tên đúng |
| SSL EOF / 1010 | Cloudflare chặn UA lạ | script đã set UA Chrome; nếu vẫn lỗi, retry |
