#!/usr/bin/env python3
"""Tripo3D API client for Son Thuy 3D asset pipeline (stdlib only).

Docs: https://developers.tripo3d.ai/en/docs/generation-image-to-model/standard
Base: https://openapi.tripo3d.ai/v3   1 credit = $0.01

Commands
  --upload IMAGE                 -> upload image, print file_token
  --status TASK_ID               -> print task state
  --image-to-3d INPUT [opts]     -> create task, poll, download GLB (+preview png)
      INPUT = local image path or file_token or https URL
      --model v3.1-20260211 | v3.0-20250812 | v2.5-20250123
      --face-limit 60000          (game-ready: 50k-100k)
      --quality standard|detailed|extreme
      --no-texture --no-pbr
      --seed 123                 (model_seed)
      --out DIR                  (default: <repo>/Art/3D/raw)
  --convert TASK_ID --format FBX -> convert the task's model, download it
  --text-to-3d "PROMPT" [opts]   -> same flow from text

Key lookup: --key-file -> env TRIPO_API_KEY -> C:\\Users\\thang\\.dsh\\secrets\\tripo-api-key.txt
"""
from __future__ import annotations

import argparse
import json
import mimetypes
import os
import sys
import time
import urllib.error
import urllib.request
import uuid

BASE = "https://openapi.tripo3d.ai/v3"
DEFAULT_KEY_FILE = os.path.join(os.environ.get("USERPROFILE", os.path.expanduser("~")),
                                ".dsh", "secrets", "tripo-api-key.txt")
DEFAULT_OUT = os.path.join(os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__)))),
                           "Art", "3D", "raw")
UA = ("Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 "
      "(KHTML, like Gecko) Chrome/131.0.0.0 Safari/537.36")


def load_key(path: str | None) -> str:
    if path and os.path.isfile(path):
        return open(path, encoding="utf-8").read().strip()
    env = os.environ.get("TRIPO_API_KEY", "").strip()
    if env:
        return env
    if os.path.isfile(DEFAULT_KEY_FILE):
        return open(DEFAULT_KEY_FILE, encoding="utf-8").read().strip()
    sys.exit(f"No Tripo API key. Put it in {DEFAULT_KEY_FILE} or pass --key-file / set TRIPO_API_KEY.")


def api(path: str, key: str, payload: dict | None = None, method: str | None = None,
        timeout: int = 120) -> dict:
    url = f"{BASE}{path}"
    data = None
    headers = {"Authorization": f"Bearer {key}", "User-Agent": UA, "Accept": "application/json"}
    if payload is not None:
        data = json.dumps(payload).encode("utf-8")
        headers["Content-Type"] = "application/json"
    req = urllib.request.Request(url, data=data, headers=headers, method=method or ("POST" if data else "GET"))
    try:
        with urllib.request.urlopen(req, timeout=timeout) as resp:
            body = resp.read().decode("utf-8", "replace")
    except urllib.error.HTTPError as exc:
        body = exc.read().decode("utf-8", "replace")
        sys.exit(f"HTTP {exc.code} on {path}: {body[:800]}")
    except urllib.error.URLError as exc:
        sys.exit(f"Network error on {path}: {exc}")
    try:
        parsed = json.loads(body)
    except json.JSONDecodeError:
        sys.exit(f"Non-JSON response on {path}: {body[:400]}")
    if parsed.get("code") not in (0, None):
        sys.exit(f"API error on {path}: code={parsed.get('code')} message={parsed.get('message')}")
    return parsed.get("data", parsed)


def upload(path: str, key: str) -> str:
    boundary = "----tripo" + uuid.uuid4().hex
    mime = mimetypes.guess_type(path)[0] or "application/octet-stream"
    with open(path, "rb") as fh:
        raw = fh.read()
    parts = [
        f"--{boundary}".encode(),
        f'Content-Disposition: form-data; name="file"; filename="{os.path.basename(path)}"'.encode(),
        f"Content-Type: {mime}".encode(),
        b"",
        raw,
        f"--{boundary}--".encode(),
        b"",
    ]
    body = b"\r\n".join(parts)
    req = urllib.request.Request(f"{BASE}/files", data=body, method="POST", headers={
        "Authorization": f"Bearer {key}",
        "Content-Type": f"multipart/form-data; boundary={boundary}",
        "User-Agent": UA,
    })
    try:
        with urllib.request.urlopen(req, timeout=180) as resp:
            parsed = json.loads(resp.read().decode("utf-8", "replace"))
    except urllib.error.HTTPError as exc:
        sys.exit(f"Upload failed HTTP {exc.code}: {exc.read().decode('utf-8', 'replace')[:600]}")
    if parsed.get("code") not in (0, None):
        sys.exit(f"Upload rejected: {parsed}")
    return parsed["data"]["file_token"]


def poll(task_id: str, key: str, timeout_s: int = 900, label: str = "task") -> dict:
    started = time.time()
    last = None
    while time.time() - started < timeout_s:
        data = api(f"/tasks/{task_id}", key)
        status = data.get("status")
        progress = data.get("progress")
        note = f"{status} {progress}%"
        if note != last:
            print(f"  {label}: {note}", flush=True)
            last = note
        if status == "success":
            return data
        if status in ("failed", "cancelled", "banned", "expired", "unknown"):
            sys.exit(f"{label} ended {status}: {json.dumps(data, ensure_ascii=False)[:800]}")
        time.sleep(4)
    sys.exit(f"{label} timed out after {timeout_s}s")


def download(url: str, out_path: str) -> str:
    os.makedirs(os.path.dirname(out_path), exist_ok=True)
    req = urllib.request.Request(url, headers={"User-Agent": UA})
    with urllib.request.urlopen(req, timeout=300) as resp, open(out_path, "wb") as fh:
        fh.write(resp.read())
    return out_path


def resolve_input(value: str, key: str) -> str:
    if value.startswith(("http://", "https://", "file_", "task_")):
        return value
    if os.path.isfile(value):
        print(f"  uploading {os.path.basename(value)} ({os.path.getsize(value)//1024} KB)...", flush=True)
        token = upload(value, key)
        print(f"  file_token={token}", flush=True)
        return token
    sys.exit(f"Input not found: {value}")


def run_generation(kind: str, payload: dict, key: str, out_dir: str, tag: str) -> dict:
    data = api(f"/generation/{kind}", key, payload)
    task_id = data["task_id"]
    print(f"  task_id={task_id}", flush=True)
    result = poll(task_id, key, label=tag)
    output = result.get("output") or {}
    model_url = output.get("model_url") or output.get("pbr_model") or output.get("base_model")
    preview_url = output.get("rendered_image_url")
    if not model_url:
        sys.exit(f"No model_url in result: {json.dumps(result, ensure_ascii=False)[:800]}")
    ext = os.path.splitext(model_url.split("?")[0])[1] or ".glb"
    stamp = time.strftime("%Y%m%d-%H%M%S")
    model_path = download(model_url, os.path.join(out_dir, f"{stamp}-{tag}{ext}"))
    print(f"  model -> {model_path}", flush=True)
    preview_path = None
    if preview_url:
        preview_path = download(preview_url, os.path.join(out_dir, f"{stamp}-{tag}-preview.png"))
        print(f"  preview -> {preview_path}", flush=True)
    return {"task_id": task_id, "model": model_path, "preview": preview_path, "raw": result}


def main() -> None:
    ap = argparse.ArgumentParser(description="Tripo3D API client (image/text -> 3D)")
    ap.add_argument("--key-file")
    ap.add_argument("--out", default=DEFAULT_OUT)
    ap.add_argument("--upload")
    ap.add_argument("--status")
    ap.add_argument("--image-to-3d")
    ap.add_argument("--text-to-3d")
    ap.add_argument("--convert")
    ap.add_argument("--format", default="FBX", choices=["FBX", "GLB", "USDZ", "OBJ", "STL"])
    ap.add_argument("--model", default="v3.1-20260211")
    ap.add_argument("--face-limit", type=int, default=60000)
    ap.add_argument("--quality", default="standard", choices=["standard", "detailed", "extreme"])
    ap.add_argument("--no-texture", action="store_true")
    ap.add_argument("--no-pbr", action="store_true")
    ap.add_argument("--seed", type=int)
    ap.add_argument("--tag", default="tripo")
    args = ap.parse_args()

    key = load_key(args.key_file)

    if args.upload:
        print(upload(args.upload, key))
        return

    if args.status:
        print(json.dumps(api(f"/tasks/{args.status}", key), indent=2, ensure_ascii=False))
        return

    if args.image_to_3d:
        src = resolve_input(args.image_to_3d, key)
        payload = {
            "input": src,
            "model": args.model,
            "texture": not args.no_texture,
            "pbr": not (args.no_pbr or args.no_texture),
            "texture_quality": args.quality,
            "face_limit": args.face_limit,
            "auto_size": True,
            "enable_image_autofix": True,
        }
        if args.seed is not None:
            payload["model_seed"] = args.seed
        print(f"creating image_to_model (model={args.model}, faces<={args.face_limit}, quality={args.quality})")
        out = run_generation("image-to-model", payload, key, args.out, args.tag)
        print(json.dumps({k: v for k, v in out.items() if k != "raw"}, indent=2, ensure_ascii=False))
        return

    if args.text_to_3d:
        payload = {
            "prompt": args.text_to_3d,
            "model": args.model,
            "texture": not args.no_texture,
            "pbr": not (args.no_pbr or args.no_texture),
            "texture_quality": args.quality,
            "face_limit": args.face_limit,
            "auto_size": True,
        }
        print(f"creating text_to_model (model={args.model})")
        out = run_generation("text-to-model", payload, key, args.out, args.tag)
        print(json.dumps({k: v for k, v in out.items() if k != "raw"}, indent=2, ensure_ascii=False))
        return

    if args.convert:
        payload = {"format": args.format, "task_id": args.convert}
        if args.face_limit:
            payload["face_limit"] = args.face_limit
        data = api("/models/convert", key, payload)
        task_id = data["task_id"]
        print(f"  convert task_id={task_id} -> {args.format}", flush=True)
        result = poll(task_id, key, label="convert")
        output = result.get("output") or {}
        url = output.get("model_url") or output.get("url")
        if not url:
            sys.exit(f"No converted url: {json.dumps(result, ensure_ascii=False)[:600]}")
        stamp = time.strftime("%Y%m%d-%H%M%S")
        path = download(url, os.path.join(args.out, f"{stamp}-{args.tag}.{args.format.lower()}"))
        print(path)
        return

    ap.print_help()


if __name__ == "__main__":
    main()
