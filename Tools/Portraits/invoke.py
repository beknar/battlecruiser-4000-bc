"""A small client for an InvokeAI server (made against 6.9.0): SDXL text-to-image, and FLUX.1 Kontext
edits of a picture already on the server.

The models are found by name on whichever server is used (set_host), so the same scripts work on
any InvokeAI server that has them installed:
  - Juggernaut XL v9 (SDXL) for the base portraits;
  - FLUX.1 Kontext dev (the quantized one is fine), with the T5 encoder, CLIP-L and the FLUX VAE,
    for the edits.

The generation runs on the server's own GPU; this machine only queues the work and downloads the
results.
"""
import json
import os
import time
import urllib.parse
import urllib.request

DEFAULT_HOST = "http://192.168.1.35:9090"
HOST = DEFAULT_HOST
_models = {}
_listing = None

# the models wanted, by name (the first match is used; "~" means "the name contains this")
SDXL_MODEL = ["Juggernaut XL v9"]
KONTEXT_MODEL = ["FLUX.1 Kontext dev (quantized)", "FLUX.1 Kontext dev", "~Kontext"]
T5_MODEL = ["t5_bnb_int8_quantized_encoder", "~t5"]
CLIP_MODEL = ["clip-vit-large-patch14"]
FLUX_VAE_MODEL = ["FLUX.1-schnell_ae", "~FLUX"]


def set_host(host):
    """Point the client at another server (for example http://192.168.1.35:9090)."""
    global HOST, _listing
    HOST = host.rstrip("/")
    _models.clear()
    _listing = None


def _req(path, data=None, method=None):
    body = json.dumps(data).encode() if data is not None else None
    r = urllib.request.Request(HOST + path, data=body, method=method or ("POST" if body else "GET"),
                               headers={"Content-Type": "application/json"} if body else {})
    with urllib.request.urlopen(r, timeout=120) as f:
        raw = f.read()
    return json.loads(raw) if raw else None


def version():
    return _req("/api/v1/app/version")["version"]


def find_model(names, mtype, base=None):
    """The model's identifier (key, hash, name, base, type) from the server's list, by name."""
    global _listing
    cache = (tuple(names), mtype, base)
    if cache in _models:
        return _models[cache]
    if _listing is None:
        _listing = _req("/api/v2/models/")["models"]
    pool = [m for m in _listing if m["type"] == mtype and (base is None or m["base"] == base)]
    for want in names:
        for m in pool:
            if (want[1:].lower() in m["name"].lower()) if want.startswith("~") else m["name"] == want:
                _models[cache] = {k: m[k] for k in ("key", "hash", "name", "base", "type")}
                return _models[cache]
    raise RuntimeError(f"no {mtype} model named {names} on {HOST}")


def E(a, af, b, bf):
    return {"source": {"node_id": a, "field": af}, "destination": {"node_id": b, "field": bf}}


def run(nodes, edges, out="out", label=""):
    """Queue a graph, wait for it, return the output image's name."""
    graph = {"id": "g", "nodes": {k: dict(v, id=k) for k, v in nodes.items()}, "edges": edges}
    batch = {"batch": {"graph": graph, "runs": 1}, "prepend": False}
    res = _req("/api/v1/queue/default/enqueue_batch", batch)
    item_id = res["item_ids"][0]
    t0 = time.time()
    while True:
        it = _req(f"/api/v1/queue/default/i/{item_id}")
        st = it["status"]
        if st in ("completed", "failed", "canceled"):
            break
        time.sleep(2)
    if st != "completed":
        raise RuntimeError(f"{label}: {st}: {it.get('error_type')} {str(it.get('error_message'))[:300]}")
    sess = it["session"]
    # the output node's result (prepared node ids map back to the source node ids)
    for prepared, src in sess["prepared_source_mapping"].items():
        if src == out and prepared in sess["results"]:
            name = sess["results"][prepared]["image"]["image_name"]
            print(f"  {label}: {name} in {time.time() - t0:.0f} s", flush=True)
            return name
    raise RuntimeError(f"{label}: no output image")


def download(name, path):
    """Save a picture from the server's gallery to a local file."""
    os.makedirs(os.path.dirname(os.path.abspath(path)), exist_ok=True)
    with urllib.request.urlopen(f"{HOST}/api/v1/images/i/{urllib.parse.quote(name)}/full", timeout=120) as f:
        open(path, "wb").write(f.read())


def sdxl(prompt, negative, seed, w=896, h=1152, steps=32, cfg=5.5, label=""):
    """A picture from text (Juggernaut XL v9, DPM++ 2M Karras)."""
    nodes = {
        "m": {"type": "sdxl_model_loader", "model": find_model(SDXL_MODEL, "main", "sdxl")},
        "pos": {"type": "sdxl_compel_prompt", "prompt": prompt, "style": prompt,
                "original_width": w, "original_height": h, "target_width": w, "target_height": h},
        "neg": {"type": "sdxl_compel_prompt", "prompt": negative, "style": negative,
                "original_width": w, "original_height": h, "target_width": w, "target_height": h},
        "noise": {"type": "noise", "seed": seed, "width": w, "height": h, "use_cpu": True},
        "den": {"type": "denoise_latents", "steps": steps, "cfg_scale": cfg, "scheduler": "dpmpp_2m_k",
                "denoising_start": 0.0, "denoising_end": 1.0},
        "out": {"type": "l2i", "fp32": False, "is_intermediate": False},
    }
    edges = [E("m", "clip", "pos", "clip"), E("m", "clip2", "pos", "clip2"),
             E("m", "clip", "neg", "clip"), E("m", "clip2", "neg", "clip2"),
             E("m", "unet", "den", "unet"), E("pos", "conditioning", "den", "positive_conditioning"),
             E("neg", "conditioning", "den", "negative_conditioning"), E("noise", "noise", "den", "noise"),
             E("den", "latents", "out", "latents"), E("m", "vae", "out", "vae")]
    return run(nodes, edges, label=label)


def kontext(image_name, prompt, seed, w=896, h=1152, steps=28, guidance=2.5, label=""):
    """An edit of a picture on the server (FLUX.1 Kontext dev), told in words what to change."""
    nodes = {
        "m": {"type": "flux_model_loader", "model": find_model(KONTEXT_MODEL, "main", "flux"),
              "t5_encoder_model": find_model(T5_MODEL, "t5_encoder"),
              "clip_embed_model": find_model(CLIP_MODEL, "clip_embed"),
              "vae_model": find_model(FLUX_VAE_MODEL, "vae", "flux")},
        "txt": {"type": "flux_text_encoder", "prompt": prompt},
        "ref": {"type": "flux_kontext", "image": {"image_name": image_name}},
        "den": {"type": "flux_denoise", "width": w, "height": h, "num_steps": steps, "guidance": guidance,
                "seed": seed, "denoising_start": 0.0, "denoising_end": 1.0},
        "out": {"type": "flux_vae_decode", "is_intermediate": False},
    }
    edges = [E("m", "clip", "txt", "clip"), E("m", "t5_encoder", "txt", "t5_encoder"),
             E("m", "max_seq_len", "txt", "t5_max_seq_len"),
             E("m", "transformer", "den", "transformer"), E("txt", "conditioning", "den", "positive_text_conditioning"),
             E("ref", "kontext_cond", "den", "kontext_conditioning"), E("m", "vae", "den", "controlnet_vae"),
             E("den", "latents", "out", "latents"), E("m", "vae", "out", "vae")]
    return run(nodes, edges, label=label)


def upload(path):
    """Put a local picture on the server (to edit it), returning its name there."""
    import uuid
    boundary = uuid.uuid4().hex
    data = open(path, "rb").read()
    body = (f"--{boundary}\r\nContent-Disposition: form-data; name=\"file\"; filename=\"{os.path.basename(path)}\"\r\n"
            f"Content-Type: image/png\r\n\r\n").encode() + data + f"\r\n--{boundary}--\r\n".encode()
    r = urllib.request.Request(HOST + "/api/v1/images/upload?image_category=user&is_intermediate=false",
                               data=body, method="POST",
                               headers={"Content-Type": f"multipart/form-data; boundary={boundary}"})
    with urllib.request.urlopen(r, timeout=120) as f:
        return json.loads(f.read())["image_name"]
