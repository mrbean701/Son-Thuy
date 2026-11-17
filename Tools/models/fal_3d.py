#!/usr/bin/env python3
"""fal.ai image-to-3D client for Son Thuy (stdlib only).

Verified endpoints (OpenAPI read 2026-11-17):
  fal-ai/trellis           image_url, texture_size 512|1024|2048, mesh_simplify 0.9-0.98
  fal-ai/hunyuan3d/v2      input_image_url, textured_mesh (3x price), octree_resolution

Key: C:\\Users\\thang\\.dsh\\secrets\\fal-api-key.txt or env FAL_KEY
"""
from __future__ import annotations

import argparse
import base64
import json
import os
import sys
import ssl
import time
import urllib.error
import urllib.request

try:
    import certifi
    SSL_CTX = ssl.create_default_context(cafile=certifi.where())
except Exception:  # no certifi -> fall back to the interpreter default
    SSL_CTX = ssl.create_default_context()

QUEUE = "https://queue.fal.run"
UA = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/131.0.0.0 Safari/537.36"
KEY_FILE = os.path.join(os.environ.get("USERPROFILE", os.path.expanduser("~")), ".dsh", "secrets", "fal-api-key.txt")
REPO = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
OUT = os.path.join(REPO, "Art", "3D", "raw")


def load_key(path: str | None) -> str:
    for candidate in (path, os.environ.get("FAL_KEY"), KEY_FILE):
        if candidate and os.path.isfile(candidate):
            return open(candidate, encoding="utf-8").read().strip()
        if candidate and not os.path.isfile(str(candidate)) and str(candidate).startswith("fal_"):
            return str(candidate)
    sys.exit("No fal key (file, --key-file or FAL_KEY).")


def data_uri(path: str) -> str:
    ext = os.path.splitext(path)[1].lower().lstrip(".")
    mime = "image/jpeg" if ext in ("jpg", "jpeg") else f"image/{ext}"
    with open(path, "rb") as fh:
        return f"data:{mime};base64," + base64.b64encode(fh.read()).decode()


def request_json(url: str, key: str, payload: dict | None = None, method: str = "POST") -> dict:
    body = json.dumps(payload).encode() if payload is not None else None
    req = urllib.request.Request(url, data=body, method=method, headers={
        "Authorization": f"Key {key}", "Content-Type": "application/json", "User-Agent": UA})
    try:
        with urllib.request.urlopen(req, timeout=180, context=SSL_CTX) as resp:
            return json.loads(resp.read().decode("utf-8", "replace"))
    except urllib.error.HTTPError as exc:
        detail = exc.read().decode("utf-8", "replace")
        sys.exit(f"HTTP {exc.code} {url}: {detail[:600]}")


def submit(model: str, payload: dict, key: str) -> dict:
    return request_json(f"{QUEUE}/{model}", key, payload)


def wait(status_url: str, response_url: str, key: str, timeout_s: int = 900) -> dict:
    started = time.time()
    last = None
    while time.time() - started < timeout_s:
        st = request_json(status_url + "?logs=1", key, method="GET")
        status = st.get("status")
        note = f"{status} q={st.get('queue_position')}"
        if note != last:
            print(f"  {note}", flush=True)
            last = note
        if status == "COMPLETED":
            return request_json(response_url, key, method="GET")
        if status in ("FAILED", "CANCELLED"):
            sys.exit(f"job {status}: {json.dumps(st, ensure_ascii=False)[:800]}")
        time.sleep(3)
    sys.exit(f"timeout after {timeout_s}s")


def download(url: str, path: str) -> str:
    os.makedirs(os.path.dirname(path), exist_ok=True)
    req = urllib.request.Request(url, headers={"User-Agent": UA})
    with urllib.request.urlopen(req, timeout=600, context=SSL_CTX) as resp, open(path, "wb") as fh:
        fh.write(resp.read())
    return path


def main() -> None:
    ap = argparse.ArgumentParser(description="fal.ai image-to-3D")
    ap.add_argument("--image", required=True)
    ap.add_argument("--model", default="fal-ai/trellis")
    ap.add_argument("--tag")
    ap.add_argument("--out", default=OUT)
    ap.add_argument("--texture-size", type=int, default=1024)
    ap.add_argument("--mesh-simplify", type=float, default=0.95)
    ap.add_argument("--textured", action="store_true", help="hunyuan3d v2: textured mesh (3x price)")
    ap.add_argument("--key-file")
    args = ap.parse_args()

    key = load_key(args.key_file)
    uri = data_uri(args.image)
    print(f"image {os.path.basename(args.image)} -> data URI {len(uri)//1024} KB", flush=True)

    if args.model.startswith("fal-ai/hunyuan3d"):
        payload = {"input_image_url": uri, "textured_mesh": bool(args.textured), "num_inference_steps": 50}
    else:
        payload = {"image_url": uri, "texture_size": args.texture_size, "mesh_simplify": args.mesh_simplify}

    print(f"submitting {args.model}", flush=True)
    job = submit(args.model, payload, key)
    print(f"  request_id={job['request_id']}", flush=True)
    result = wait(job["status_url"], job["response_url"], key)

    mesh = result.get("model_mesh") or {}
    url = mesh.get("url")
    if not url:
        sys.exit(f"No model_mesh in result: {json.dumps(result, ensure_ascii=False)[:800]}")
    stamp = time.strftime("%Y%m%d-%H%M%S")
    tag = args.tag or os.path.splitext(os.path.basename(args.image))[0]
    ext = os.path.splitext(url.split("?")[0])[1] or ".glb"
    path = download(url, os.path.join(args.out, f"{stamp}-{tag}{ext}"))
    print(f"  mesh -> {path}  ({os.path.getsize(path)//1024} KB)")
    if result.get("timings"):
        print("  timings:", json.dumps(result["timings"]))
    print(json.dumps({"file": path, "request_id": job["request_id"]}, indent=2))


if __name__ == "__main__":
    main()
