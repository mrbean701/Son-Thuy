#!/usr/bin/env python3
"""Vilao AI image generator (OpenAI-compatible).

Base URL: https://api.vilao.ai/v1
Auth:     Authorization: Bearer sk-...

Key lookup order:
  1. --key-file <path>
  2. env VILAO_API_KEY
  3. %USERPROFILE%\\.dsh\\secrets\\vilao-api-key.txt

Examples:
  python Tools/images/vilao_image.py --list
  python Tools/images/vilao_image.py --prompt "Hades-style Son Tinh idle sprite, comic line art" \
      --model imx/gemini-3.1-flash-image --size 1024x1024 --out Art/Concepts/raw
"""

from __future__ import annotations

import argparse
import base64
import json
import os
import re
import sys
import time
import urllib.error
import urllib.request
from pathlib import Path

BASE = "https://api.vilao.ai/v1"
MARKET = "https://vilao.ai/api/v1/llm/marketplace/models"
DEFAULT_KEY_FILE = Path(os.environ.get("USERPROFILE", str(Path.home()))) / ".dsh" / "secrets" / "vilao-api-key.txt"


def die(msg: str, code: int = 1) -> None:
    print(json.dumps({"ok": False, "error": msg}, ensure_ascii=False), file=sys.stderr)
    sys.exit(code)


def resolve_key(args) -> str:
    if args.key_file:
        p = Path(args.key_file)
        if not p.is_file():
            die(f"key file not found: {p}")
        return p.read_text(encoding="utf-8").strip()
    env = os.environ.get("VILAO_API_KEY", "").strip()
    if env:
        return env
    if DEFAULT_KEY_FILE.is_file():
        return DEFAULT_KEY_FILE.read_text(encoding="utf-8").strip()
    die(
        "no API key. Save your sk-... key to "
        f"{DEFAULT_KEY_FILE} (one line) or set VILAO_API_KEY."
    )
    return ""  # unreachable


def http_json(url: str, payload: dict | None, key: str | None, timeout: int = 180) -> dict:
    data = json.dumps(payload).encode("utf-8") if payload is not None else None
    req = urllib.request.Request(url, data=data, method="POST" if payload is not None else "GET")
    req.add_header("Content-Type", "application/json")
    # Cloudflare blocks the default python-urllib UA with "error code: 1010".
    req.add_header(
        "User-Agent",
        "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 "
        "(KHTML, like Gecko) Chrome/131.0.0.0 Safari/537.36",
    )
    req.add_header("Accept", "application/json")
    if key:
        req.add_header("Authorization", f"Bearer {key}")
    try:
        with urllib.request.urlopen(req, timeout=timeout) as resp:
            return json.loads(resp.read().decode("utf-8"))
    except urllib.error.HTTPError as e:
        body = e.read().decode("utf-8", "replace")
        try:
            parsed = json.loads(body)
        except Exception:
            parsed = {"raw": body[:500]}
        die(f"HTTP {e.code}: {json.dumps(parsed, ensure_ascii=False)[:800]}")
    except Exception as e:  # noqa: BLE001
        die(f"request failed: {e}")
    return {}


def cmd_list(args) -> None:
    url = f"{MARKET}?page=1&limit=100&type=image&with_svg=true"
    data = http_json(url, None, None, timeout=60)
    rows = data.get("data") or []
    out = []
    for m in rows:
        mid = m.get("model_id")
        prefix = m.get("provider_prefix")
        out.append(
            {
                "api_model": f"{prefix}/{mid}" if prefix and mid else mid,
                "model_id": mid,
                "seller": m.get("seller_name"),
                "price_vnd": m.get("price_per_request"),
                "success_rate": m.get("success_rate"),
                "latency_ms": m.get("avg_latency_ms"),
                "requests": m.get("total_requests"),
                "edit": bool((m.get("options") or {}).get("supports_edit")),
                "sizes": (m.get("options") or {}).get("sizes"),
            }
        )
    out.sort(key=lambda r: (r["price_vnd"] is None, r["price_vnd"] or 0))
    print(json.dumps({"ok": True, "count": len(out), "models": out}, ensure_ascii=False, indent=1))


def slugify(text: str, limit: int = 60) -> str:
    text = re.sub(r"[^a-zA-Z0-9]+", "-", text).strip("-").lower()
    return text[:limit] or "image"


def save_b64(b64: str, path: Path) -> None:
    path.parent.mkdir(parents=True, exist_ok=True)
    path.write_bytes(base64.b64decode(b64))


def download(url: str, path: Path) -> None:
    path.parent.mkdir(parents=True, exist_ok=True)
    with urllib.request.urlopen(url, timeout=300) as resp, open(path, "wb") as f:
        f.write(resp.read())


def cmd_generate(args) -> None:
    key = resolve_key(args)
    payload: dict = {"model": args.model, "prompt": args.prompt, "n": args.n}
    if args.size and args.size != "auto":
        payload["size"] = args.size
    if args.quality:
        payload["quality"] = args.quality
    # Ask for base64 when the provider supports it; fall back to URL otherwise.
    if not args.url_response:
        payload["response_format"] = "b64_json"

    started = time.time()
    resp = http_json(f"{BASE}/images/generations", payload, key, timeout=args.timeout)
    elapsed = round((time.time() - started) * 1000)

    items = resp.get("data") or []
    if not items:
        die(f"no image in response: {json.dumps(resp, ensure_ascii=False)[:600]}")

    out_dir = Path(args.out)
    stem = f"{args.prefix or 'ST'}_{slugify(args.name or args.prompt)}"
    files = []
    for i, item in enumerate(items):
        suffix = f"_{i + 1}" if len(items) > 1 else ""
        path = out_dir / f"{stem}{suffix}.png"
        if item.get("b64_json"):
            save_b64(item["b64_json"], path)
        elif item.get("url"):
            download(item["url"], path)
        else:
            die(f"item has neither b64_json nor url: {json.dumps(item, ensure_ascii=False)[:300]}")
        files.append(str(path))

    print(
        json.dumps(
            {
                "ok": True,
                "model": args.model,
                "files": files,
                "ms": elapsed,
                "revised_prompt": (items[0] or {}).get("revised_prompt"),
            },
            ensure_ascii=False,
        )
    )


def main() -> None:
    ap = argparse.ArgumentParser(description="Generate images with Vilao AI (OpenAI-compatible).")
    ap.add_argument("--list", action="store_true", help="list image models from the marketplace")
    ap.add_argument("--model", help="API model string, e.g. imx/gemini-3.1-flash-image")
    ap.add_argument("--prompt")
    ap.add_argument("--name", help="short slug for the output file")
    ap.add_argument("--prefix", default="ST", help="file prefix (default ST)")
    ap.add_argument("--n", type=int, default=1)
    ap.add_argument("--size", default="auto", help="e.g. 1024x1024, 1024x1536, auto")
    ap.add_argument("--quality", default=None, help="low | medium | high (provider dependent)")
    ap.add_argument("--out", default="Art/Concepts/raw")
    ap.add_argument("--key-file")
    ap.add_argument("--timeout", type=int, default=300)
    ap.add_argument("--url-response", action="store_true", help="ask for url instead of b64_json")
    args = ap.parse_args()

    if args.list:
        cmd_list(args)
        return
    if not args.model or not args.prompt:
        ap.error("--model and --prompt are required unless --list")
    cmd_generate(args)


if __name__ == "__main__":
    main()
