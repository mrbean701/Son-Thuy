#!/usr/bin/env python3
"""Vilao image-generation MCP server (stdio, newline-delimited JSON-RPC).

Exposes:
  - vilao_list_image_models  : liệt kê model ảnh + giá (không tốn tiền)
  - vilao_generate_image     : tạo ảnh từ prompt (text2img)
  - vilao_edit_image         : sửa/biến thể ảnh có sẵn (img2img, multipart)

API: https://api.vilao.ai/v1  (OpenAI-compatible)
Key: C:\\Users\\thang\\.dsh\\secrets\\vilao-api-key.txt hoặc env VILAO_API_KEY

Chỉ dùng stdlib của Python 3.9+, không cần cài thêm gì.
"""
from __future__ import annotations

import base64
import json
import mimetypes
import os
import re
import sys
import time
import urllib.error
import urllib.request
import uuid

API_BASE = os.environ.get("VILAO_API_BASE", "https://api.vilao.ai/v1")
MARKETPLACE = "https://vilao.ai/api/v1/llm/marketplace/models?page=1&limit=100&type=image&with_svg=true"
KEY_FILE = r"C:\Users\thang\.dsh\secrets\vilao-api-key.txt"
DEFAULT_OUT = r"E:\Project\Son Thuy\Art\Concepts\raw"
UA = ("Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 "
      "(KHTML, like Gecko) Chrome/131.0.0.0 Safari/537.36")
TIMEOUT = 300

SERVER_INFO = {"name": "vilao-image", "version": "1.0.0"}
PROTOCOL = "2024-11-05"


# --------------------------------------------------------------------------- helpers
def api_key() -> str:
    env = os.environ.get("VILAO_API_KEY", "").strip()
    if env:
        return env
    if os.path.exists(KEY_FILE):
        with open(KEY_FILE, encoding="utf-8") as fh:
            key = fh.read().strip()
        if key:
            return key
    raise RuntimeError("Khong tim thay Vilao API key (env VILAO_API_KEY hoac %s)" % KEY_FILE)


def _req(url: str, data: bytes | None = None, headers: dict | None = None, method: str | None = None):
    hdrs = {"User-Agent": UA, "Accept": "application/json"}
    hdrs.update(headers or {})
    req = urllib.request.Request(url, data=data, headers=hdrs, method=method)
    try:
        with urllib.request.urlopen(req, timeout=TIMEOUT) as resp:
            return resp.status, resp.read()
    except urllib.error.HTTPError as exc:
        body = exc.read().decode("utf-8", "replace")
        if exc.code == 402:
            raise RuntimeError("Het balance Vilao (402). " + body[:300])
        if exc.code == 403:
            raise RuntimeError("Model chua subscribe tren key nay (403). " + body[:300])
        if exc.code == 401:
            raise RuntimeError("API key Vilao sai/thieu (401). " + body[:300])
        raise RuntimeError("Vilao HTTP %s: %s" % (exc.code, body[:500]))


def _post_json(path: str, payload: dict) -> dict:
    body = json.dumps(payload).encode("utf-8")
    status, raw = _req(API_BASE + path, body, {
        "Authorization": "Bearer " + api_key(),
        "Content-Type": "application/json",
    })
    return json.loads(raw.decode("utf-8"))


def _slug(text: str, limit: int = 40) -> str:
    text = re.sub(r"[^A-Za-z0-9]+", "-", text).strip("-").lower()
    return (text[:limit] or "image").strip("-")


def _ext_of(blob: bytes) -> str:
    if blob[:8] == b"\x89PNG\r\n\x1a\n":
        return ".png"
    if blob[:3] == b"\xff\xd8\xff":
        return ".jpg"
    if blob[:4] == b"RIFF" and blob[8:12] == b"WEBP":
        return ".webp"
    if blob[:6] in (b"GIF87a", b"GIF89a"):
        return ".gif"
    return ".png"


def _save_images(items: list, out_dir: str, stem: str, meta: dict) -> list:
    os.makedirs(out_dir, exist_ok=True)
    saved = []
    for idx, item in enumerate(items, 1):
        if item.get("b64_json"):
            blob = base64.b64decode(item["b64_json"])
        elif item.get("url"):
            status, blob = _req(item["url"])
            if status != 200:
                raise RuntimeError("Tai anh tu URL that bai: HTTP %s" % status)
        else:
            continue
        suffix = "" if len(items) == 1 else "-%d" % idx
        path = os.path.join(out_dir, "%s%s%s" % (stem, suffix, _ext_of(blob)))
        with open(path, "wb") as fh:
            fh.write(blob)
        saved.append(path)
    side = os.path.join(out_dir, stem + ".json")
    with open(side, "w", encoding="utf-8") as fh:
        json.dump(meta, fh, ensure_ascii=False, indent=2)
    return saved


def _stem(prompt: str, name: str | None) -> str:
    base = _slug(name or prompt, 36)
    return "%s-%s" % (time.strftime("%Y%m%d-%H%M%S"), base)


# --------------------------------------------------------------------------- tools
MODEL_CACHE = os.path.join(os.path.dirname(os.path.abspath(__file__)), ".vilao-models.json")


def _marketplace_rows(key: str) -> list:
    """Marketplace công khai hay bị Cloudflare ngắt kết nối -> retry + cache đĩa."""
    headers = {"User-Agent": UA, "Accept": "application/json", "Referer": "https://vilao.ai/"}
    if key:
        headers["Authorization"] = "Bearer " + key
    last = None
    for attempt in range(3):
        try:
            _, raw = _req(MARKETPLACE, headers=headers)
            rows = json.loads(raw.decode("utf-8")).get("data", [])
            if rows:
                try:
                    with open(MODEL_CACHE, "w", encoding="utf-8") as fh:
                        json.dump({"saved_at": time.time(), "data": rows}, fh, ensure_ascii=False)
                except OSError:
                    pass
                return rows
        except Exception as exc:  # noqa: BLE001
            last = exc
            time.sleep(1.5 * (attempt + 1))
    if os.path.exists(MODEL_CACHE):
        with open(MODEL_CACHE, encoding="utf-8") as fh:
            return json.load(fh).get("data", [])
    raise RuntimeError("Khong tai duoc danh sach model Vilao: %s" % last)


def list_models(args: dict) -> str:
    key = ""
    try:
        key = api_key()
    except RuntimeError:
        pass
    rows = _marketplace_rows(key)
    subscribed = set()
    if key:
        try:
            _, mraw = _req(API_BASE + "/models", headers={"Authorization": "Bearer " + key})
            subscribed = {m.get("id") for m in json.loads(mraw.decode("utf-8")).get("data", [])}
        except Exception:
            subscribed = set()
    want_edit = args.get("supports_edit")
    max_price = args.get("max_price")
    limit = int(args.get("limit") or 25)
    picked = []
    seen = set()
    for row in sorted(rows, key=lambda r: (r.get("price_per_request") or 0, -(r.get("success_rate") or 0))):
        opts = row.get("model_options") or {}
        if want_edit is not None and bool(opts.get("supports_edit")) != bool(want_edit):
            continue
        if max_price is not None and (row.get("price_per_request") or 0) > float(max_price):
            continue
        tag = "%s/%s" % (row.get("provider_prefix"), row.get("model_id"))
        if tag in seen:
            continue
        seen.add(tag)
        picked.append(row)
        if len(picked) >= limit:
            break
    lines = ["| model | gia | success | latency | edit | req | subscribed |", "|---|---:|---:|---:|---|---:|---|"]
    for row in picked:
        opts = row.get("model_options") or {}
        mid = row.get("model_id")
        lines.append("| `%s/%s` | %sđ | %.1f%% | %.0fs | %s | %s | %s |" % (
            row.get("provider_prefix"), mid,
            row.get("price_per_request"), row.get("success_rate") or 0,
            (row.get("avg_latency_ms") or 0) / 1000.0,
            "yes" if opts.get("supports_edit") else "no",
            row.get("total_requests") or 0,
            "yes" if mid in subscribed else "-",
        ))
    return "\n".join(lines)


def generate_image(args: dict) -> str:
    prompt = (args.get("prompt") or "").strip()
    if not prompt:
        raise RuntimeError("prompt rong")
    model = args.get("model") or "qsh/gemini-3.1-flash-lite-image"
    size = args.get("size")  # None = để API tự chọn theo model
    n = int(args.get("n") or 1)
    payload = {"model": model, "prompt": prompt, "n": n}
    if size:
        payload["size"] = size
    if args.get("quality"):
        payload["quality"] = args["quality"]
    if args.get("negative_prompt"):
        payload["negative_prompt"] = args["negative_prompt"]
    started = time.time()
    data = _post_json("/images/generations", payload)
    elapsed = time.time() - started
    items = data.get("data") or []
    if not items:
        raise RuntimeError("API khong tra anh: " + json.dumps(data)[:400])
    out_dir = args.get("out_dir") or DEFAULT_OUT
    stem = _stem(prompt, args.get("name"))
    meta = {"model": model, "prompt": prompt, "size": size or "auto", "n": n,
            "elapsed_s": round(elapsed, 1), "usage": data.get("usage"),
            "created": data.get("created"), "tool": "vilao_generate_image"}
    paths = _save_images(items, out_dir, stem, meta)
    return "Đã tạo %d ảnh bằng `%s` trong %.1fs:\n%s" % (
        len(paths), model, elapsed, "\n".join("- " + p for p in paths))


def edit_image(args: dict) -> str:
    prompt = (args.get("prompt") or "").strip()
    images = args.get("images") or []
    if not prompt:
        raise RuntimeError("prompt rong")
    if not images:
        raise RuntimeError("can it nhat 1 duong dan anh trong 'images'")
    model = args.get("model") or "qsh/gemini-3.1-flash-lite-image"
    size = args.get("size")
    boundary = "----vilao" + uuid.uuid4().hex
    chunks = []

    def field(name, value):
        chunks.append(("--%s\r\nContent-Disposition: form-data; name=\"%s\"\r\n\r\n%s\r\n"
                       % (boundary, name, value)).encode("utf-8"))

    field("model", model)
    field("prompt", prompt)
    if size:
        field("size", size)
    if args.get("n"):
        field("n", str(int(args["n"])))
    for path in images:
        if not os.path.exists(path):
            raise RuntimeError("khong thay file: " + path)
        ctype = mimetypes.guess_type(path)[0] or "image/png"
        with open(path, "rb") as fh:
            blob = fh.read()
        head = ("--%s\r\nContent-Disposition: form-data; name=\"image[]\"; filename=\"%s\"\r\n"
                "Content-Type: %s\r\n\r\n" % (boundary, os.path.basename(path), ctype)).encode("utf-8")
        chunks.append(head + blob + b"\r\n")
    chunks.append(("--%s--\r\n" % boundary).encode("utf-8"))
    body = b"".join(chunks)
    started = time.time()
    status, raw = _req(API_BASE + "/images/edits", body, {
        "Authorization": "Bearer " + api_key(),
        "Content-Type": "multipart/form-data; boundary=" + boundary,
    })
    elapsed = time.time() - started
    data = json.loads(raw.decode("utf-8"))
    items = data.get("data") or []
    if not items:
        raise RuntimeError("API khong tra anh: " + json.dumps(data)[:400])
    out_dir = args.get("out_dir") or DEFAULT_OUT
    stem = _stem(prompt, args.get("name"))
    meta = {"model": model, "prompt": prompt, "size": size, "edit_from": images,
            "elapsed_s": round(elapsed, 1), "usage": data.get("usage"), "tool": "vilao_edit_image"}
    paths = _save_images(items, out_dir, stem, meta)
    return "Đã sửa %d ảnh bằng `%s` trong %.1fs:\n%s" % (
        len(paths), model, elapsed, "\n".join("- " + p for p in paths))


TOOLS = [
    {
        "name": "vilao_list_image_models",
        "description": "Liệt kê model tạo ảnh trên Vilao kèm giá VND, success rate, latency, khả năng edit. "
                       "Dùng trước khi chọn model để tránh tốn tiền oan.",
        "inputSchema": {
            "type": "object",
            "properties": {
                "supports_edit": {"type": "boolean", "description": "Chỉ lấy model sửa ảnh được"},
                "max_price": {"type": "number", "description": "Giá tối đa (VND/ảnh)"},
                "limit": {"type": "integer", "description": "Số dòng tối đa (default 25)"},
            },
        },
    },
    {
        "name": "vilao_generate_image",
        "description": "Tạo ảnh concept từ prompt bằng Vilao API (text2img). Trả về đường dẫn file PNG đã lưu.",
        "inputSchema": {
            "type": "object",
            "properties": {
                "prompt": {"type": "string", "description": "Prompt tạo ảnh (tiếng Anh cho chất lượng tốt nhất)"},
                "model": {"type": "string", "description": "vd qsh/gemini-3.1-flash-lite-image (mặc định)"},
                "size": {"type": "string", "description": "vd 1024x1024, 1376x768, 768x1376"},
                "n": {"type": "integer", "description": "Số ảnh (1-4)"},
                "quality": {"type": "string", "description": "auto | high"},
                "negative_prompt": {"type": "string"},
                "name": {"type": "string", "description": "Tên file gợi nhớ"},
                "out_dir": {"type": "string", "description": "Thư mục lưu (mặc định Art/Concepts/raw)"},
            },
            "required": ["prompt"],
        },
    },
    {
        "name": "vilao_edit_image",
        "description": "Sửa / tạo biến thể từ ảnh có sẵn (img2img, multipart). Dùng để giữ nhất quán nhân vật.",
        "inputSchema": {
            "type": "object",
            "properties": {
                "prompt": {"type": "string"},
                "images": {"type": "array", "items": {"type": "string"},
                           "description": "Đường dẫn tuyệt đối tới ảnh nguồn"},
                "model": {"type": "string"},
                "size": {"type": "string"},
                "n": {"type": "integer"},
                "name": {"type": "string"},
                "out_dir": {"type": "string"},
            },
            "required": ["prompt", "images"],
        },
    },
]

HANDLERS = {
    "vilao_list_image_models": list_models,
    "vilao_generate_image": generate_image,
    "vilao_edit_image": edit_image,
}


# --------------------------------------------------------------------------- rpc
def send(msg: dict) -> None:
    sys.stdout.write(json.dumps(msg, ensure_ascii=False) + "\n")
    sys.stdout.flush()


def result(req_id, value):
    send({"jsonrpc": "2.0", "id": req_id, "result": value})


def error(req_id, code, message):
    send({"jsonrpc": "2.0", "id": req_id, "error": {"code": code, "message": message}})


def handle(msg: dict) -> None:
    method = msg.get("method")
    req_id = msg.get("id")
    if method == "initialize":
        result(req_id, {
            "protocolVersion": (msg.get("params") or {}).get("protocolVersion") or PROTOCOL,
            "capabilities": {"tools": {"listChanged": False}},
            "serverInfo": SERVER_INFO,
        })
        return
    if method in ("notifications/initialized", "initialized"):
        return
    if method == "ping":
        result(req_id, {})
        return
    if method == "tools/list":
        result(req_id, {"tools": TOOLS})
        return
    if method == "tools/call":
        params = msg.get("params") or {}
        name = params.get("name")
        args = params.get("arguments") or {}
        handler = HANDLERS.get(name)
        if not handler:
            error(req_id, -32602, "unknown tool: %s" % name)
            return
        try:
            text = handler(args)
            result(req_id, {"content": [{"type": "text", "text": text}], "isError": False})
        except Exception as exc:  # noqa: BLE001 - trả lỗi về cho host
            result(req_id, {"content": [{"type": "text", "text": "%s: %s" % (type(exc).__name__, exc)}],
                            "isError": True})
        return
    if req_id is not None:
        error(req_id, -32601, "method not found: %s" % method)


def main() -> None:
    for line in sys.stdin:
        line = line.strip()
        if not line:
            continue
        try:
            msg = json.loads(line)
        except json.JSONDecodeError:
            continue
        handle(msg)


if __name__ == "__main__":
    main()
