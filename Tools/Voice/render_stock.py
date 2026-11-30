#!/usr/bin/env python3
"""The stock voices: every line the AI wingman or a bridge officer always says the same way,
recorded ahead of time, each speaker in her own Piper voice.

The speakers and their voices are in Resources/Data/speakers.json (the game's SpeechQueue reads it
too): the wingman (en_US-norman-medium, over the radio) and the five bridge officers (each a
female voice of her own, over the intercom). Only voices free to ship are used: public domain,
or CC BY with the credit in Tools/Voice/THIRD_PARTY_PIPER.txt (never en_US-lessac, which is
non-commercial); each one's model card is kept beside this tool (piper_<voice>_MODEL_CARD.md).

Reads the lines from the game's own data:
  - the wingman:
    - Resources/Data/wingman_dialogue.json: the personality's lines with no blanks, or whose only
      blank is {me} (recorded as "Wingman", the bot's usual name);
    - Resources/Data/wingman_replies.json: the replies to orders with no blanks, and those whose
      only blanks are {place} or {field}, once for each place or asteroid field in the star
      systems (Data/star_system.json, Data/nine_hells.json);
  - each officer: Resources/Data/bridge_replies.json, when there is one: every line under her
    station's name or her own (a key "helm" or "reyes", or an object whose "station" or
    "officer" is one of them), with no blanks, or only {place} or {field} (as above). A line
    under a "key" (bridge_replies.json's) has its {place} filled only with the names it can
    really take (PLACE_FOR: a warp's with every place, a landing's with the planets and moons,
    a mining run's with the asteroid fields), and one whose key isn't there (a station docked
    at, a point of interest flown to: names the data hasn't got) is the live voice's. Until that
    file exists the officers have no clips (their every line is the live voice's).
Each is spoken by Piper, given its speaker's sound (the wingman's radio: band-limited, a little
compressed, a squelch of static at each end; an officer's intercom: a light chime, a wider band;
put into the file, since the web player has no audio filters) and kept as a small Ogg in its
speaker's folder (Resources/WingmanVoice, Resources/BridgeVoice/<slug>), with index.json from each
line as the game matches it (normalised: StockVoice.Key in C#, key() here) to its clip. The game
plays a clip when a line matches one, and speaks any other line with the live voice.

    python Tools/Voice/render_stock.py --piper <piper.exe> --voices <folder of .onnx> [--piper-python <python>] [--only reyes] [--ffmpeg ffmpeg]
    python Tools/Voice/render_stock.py --piper <piper.exe> --voice <en_US-norman-medium.onnx> --only wingman
    python Tools/Voice/render_stock.py --check      # every line has a clip, and nothing else
    python Tools/Voice/render_stock.py --sample <dir> --piper ... --voices ...   # a line from each, to listen to

--piper is Piper's own program (1.2, as the wingman's clips were recorded with). Voices made for
Piper 1.5 or later (their .onnx.json has "vowel_clusters": en_GB-alba-medium and
en_US-kathleen-medium) need --piper-python: a Python with the piper-tts package (1.5 or later:
pip install piper-tts) installed. Run on the CPU, with no Unity and no game: about a minute.
"""
import argparse
import hashlib
import json
import os
import re
import shutil
import subprocess
import sys
import tempfile
import unicodedata
import uuid

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
RES = os.path.join(ROOT, "Assets", "Carrier", "Resources")
SPEAKERS = os.path.join(RES, "Data", "speakers.json")
BRIDGE_REPLIES = os.path.join(RES, "Data", "bridge_replies.json")
SYSTEMS = [os.path.join(ROOT, "Assets", "Carrier", "Data", f) for f in ("star_system.json", "nine_hells.json")]
BLANK = re.compile(r"\{(\w+)\}")
BOT_NAME = "Wingman"
NEVER = ("lessac",)   # (voices whose licence doesn't let them ship)


# a clip's import settings: mono, not normalised (the level is the radio's, set here), compressed
# at about half quality (plenty for a 16 kHz radio voice), loaded with the clip
META = """fileFormatVersion: 2
guid: {guid}
AudioImporter:
  externalObjects: {{}}
  serializedVersion: 8
  defaultSettings:
    serializedVersion: 2
    loadType: 0
    sampleRateSetting: 0
    sampleRateOverride: 44100
    compressionFormat: 1
    quality: 0.5
    conversionMode: 0
    preloadAudioData: 1
  platformSettingOverrides: {{}}
  forceToMono: 1
  normalize: 0
  loadInBackground: 0
  ambisonic: 0
  3D: 0
  userData:
  assetBundleName:
  assetBundleVariant:
"""

# the radio: a squelch of static, the voice band-limited and compressed, a squelch again (16 kHz)
RADIO = ("anoisesrc=d=0.07:c=white:a=0.06[n1];anoisesrc=d=0.05:c=white:a=0.05[n2];"
         "[0:a]aresample=16000,highpass=f=320,lowpass=f=3300,acompressor=threshold=-20dB:ratio=4:attack=5:release=80,volume=2.6[v];"
         "[n1]aresample=16000,highpass=f=800,lowpass=f=4000[s1];[n2]aresample=16000,highpass=f=800,lowpass=f=4000[s2];"
         "[s1][v][s2]concat=n=3:v=0:a=1,aformat=sample_rates=16000:channel_layouts=mono[out]")
# the intercom (as SpeechQueue.Intercom does it for the live voice): a light two-note chime (C6,
# E6; 50 ms each), 30 ms of quiet, the voice band-limited to 200-5000 Hz and lightly compressed,
# 40 ms of quiet after (22.05 kHz: clearer than the radio, since she's on the bridge)
_FMT = "aformat=sample_fmts=fltp:sample_rates=22050:channel_layouts=mono"
INTERCOM = (f"sine=f=1046.5:d=0.05:r=22050,afade=t=in:d=0.02,afade=t=out:st=0.03:d=0.02,volume=1.28,{_FMT}[c1];"
            f"sine=f=1318.5:d=0.05:r=22050,afade=t=in:d=0.02,afade=t=out:st=0.03:d=0.02,volume=1.28,{_FMT}[c2];"
            f"anullsrc=r=22050:cl=mono,atrim=duration=0.03,{_FMT}[g];"
            f"[0:a]aresample=22050,highpass=f=200,lowpass=f=5000,acompressor=threshold=-18dB:ratio=3:attack=5:release=80,"
            f"volume=2.0,alimiter=limit=0.85:level=false,apad=pad_dur=0.04,{_FMT}[v];"
            "[c1][c2][g][v]concat=n=4:v=0:a=1[out]")

# Piper 1.5 and later, through its Python package (for voices made with vowel clusters)
PIPER15 = r"""
import json, sys, wave
from piper import PiperVoice, SynthesisConfig
job = json.loads(sys.stdin.buffer.read().decode("utf-8"))
voice = PiperVoice.load(job["model"])
cfg = SynthesisConfig(length_scale=job["length"])
for line in job["lines"]:
    with wave.open(line["output_file"], "wb") as w:
        voice.synthesize_wav(line["text"], w, syn_config=cfg)
"""

SAMPLES = {
    "wingman": "Wingman here. Holding position off the Outer Drift.",
    "reyes": "Aye. Laying in a course for Gilgal. We'll be there in four minutes.",
    "haddad": "Target locked. Missiles away.",
    "zhao": "Fighters launching now. The wing is on its way.",
    "volkova": "Scan complete. Helium three in the second field, rich seam.",
    "kahale": "Message passed to the wingman. They say they're on their way.",
}


def key(text):
    """A line as it is matched: lower case, apostrophes dropped, anything but letters and digits a
    space, spaces single (WingmanPersonality.Normalize, StockVoice.Key)."""
    out, space = [], True
    for ch in (text or "").lower():
        if ch in "'’":
            continue
        if unicodedata.category(ch) in ("Lu", "Ll", "Lt", "Lm", "Lo", "Nd"):
            out.append(ch)
            space = False
        elif not space:
            out.append(" ")
            space = True
    return "".join(out).strip()


def speakers():
    """Every speaker (speakers.json), in its order: the wingman first, then the officers."""
    with open(SPEAKERS, encoding="utf-8") as fh:
        return json.load(fh)["speakers"]


def folder(sp):
    return os.path.join(RES, *sp["folder"].split("/"))


def places():
    """Every place and asteroid field named in the star systems' data."""
    names, fields = set(), set()

    def walk(o):
        if isinstance(o, dict):
            n = o.get("name") or o.get("displayName")
            if isinstance(n, str) and n.strip():
                names.add(n.strip())
            for v in o.values():
                walk(v)
        elif isinstance(o, list):
            for v in o:
                walk(v)

    for f in SYSTEMS:
        with open(f, encoding="utf-8") as fh:
            d = json.load(fh)
        walk(d)
        for field in d.get("fields", []):
            if isinstance(field, dict) and field.get("name"):
                fields.add(field["name"].strip())
    return sorted(names), sorted(fields)


def expand(line, out, names, fields):
    """A line to record as it is (no blanks), or once for each place or field (its only blank
    {place} or {field}); one with any other blank is the live voice's."""
    blanks = set(BLANK.findall(line))
    if not blanks:
        out.append(line)
    elif blanks == {"place"}:
        out += [line.replace("{place}", p) for p in names]
    elif blanks == {"field"}:
        out += [line.replace("{field}", p) for p in fields]


def unique(lines):
    seen, o = set(), []
    for line in lines:
        k = key(line)
        if k and k not in seen:
            seen.add(k)
            o.append(line)
    return o


def wingman_lines():
    """Every line the wingman says the same way: the text as it says it (after its "Name: ")."""
    out = []
    with open(os.path.join(RES, "Data", "wingman_dialogue.json"), encoding="utf-8") as fh:
        d = json.load(fh)
    said = list(d.get("reprompt", [])) + list(d.get("paused", []))
    for node in d.get("nodes", []):
        for say in node.get("say", []):
            said += say.get("lines", [])
    for line in said:
        blanks = set(BLANK.findall(line))
        if blanks <= {"me"}:
            out.append(line.replace("{me}", BOT_NAME))
    with open(os.path.join(RES, "Data", "wingman_replies.json"), encoding="utf-8") as fh:
        replies = json.load(fh)["replies"]
    names, fields = places()
    for r in replies:
        if r["key"] == "help":
            continue    # (a list of orders with <these>: read, not heard)
        expand(r["line"], out, names, fields)
    return unique(out)


def officer_lines(sp, data=None):
    """Every line an officer says the same way (bridge_replies.json: under her station's name or
    hers; none until that file exists)."""
    if data is None:
        if not os.path.exists(BRIDGE_REPLIES):
            return []
        with open(BRIDGE_REPLIES, encoding="utf-8") as fh:
            data = json.load(fh)
    who = {s["station"].lower() for s in speakers() if s.get("station")} | {s["id"].lower() for s in speakers()}
    mine = {sp["id"].lower(), (sp.get("station") or "").lower()} - {""}
    found = []
    skip = {"note", "notes", "title", "station", "officer", "id", "key", "name", "rank", "manner"}

    def walk(o, ours, line_key):
        if isinstance(o, dict):
            named = str(o.get("station") or o.get("officer") or "").lower()
            if named:
                ours = named in mine
            if isinstance(o.get("key"), str):
                line_key = o["key"]
            for k, v in o.items():
                kl = str(k).lower()
                if kl in skip:
                    continue
                walk(v, (kl in mine) if kl in who else ours, line_key)
        elif isinstance(o, list):
            for v in o:
                walk(v, ours, line_key)
        elif isinstance(o, str) and ours and o.strip():
            found.append((o.strip(), line_key))

    walk(data, False, None)
    names, fields = places() if any(BLANK.search(l) for l, _ in found) else ([], [])
    out = []
    for line, line_key in found:
        if line_key is None or "{place}" not in line:
            expand(line, out, names, fields)
        elif line_key in PLACE_FOR:
            expand(line, out, PLACE_FOR[line_key](names, fields), fields)
        # (a {place} the data doesn't name, a station or a point of interest: the live voice's)
    return unique(out)


def bodies():
    """The planets and moons of the star systems a ship can land on (not the gas and ice giants)."""
    out = set()
    for f in SYSTEMS:
        with open(f, encoding="utf-8") as fh:
            d = json.load(fh)
        for kind in ("planets", "moons"):
            for b in d.get(kind, []):
                if isinstance(b, dict) and b.get("name") and b.get("surface") not in ("GasGiant", "IceGiant"):
                    out.add(b["name"].strip())
    return sorted(out)


def mining_places(fields):
    """What a mining run's {place} is (BridgeCrew.Mine): a field, or the nearest one, and either
    for the most valuable ore."""
    plain = list(fields) + ["the nearest asteroid field"]
    return plain + [p + " for the most valuable ore" for p in plain]


# For a bridge_replies.json line with {place}, by its key: the names the game fills it with
# (BridgeCrew). A warp is to any place, a landing on a planet or a moon, a mining run at a field.
# Any other key's {place} (a station docked at, a point of interest flown to: not in the data)
# is the live voice's, and so is "already_there" (rarely said: 123 clips the officers can spare).
PLACE_FOR = {
    "ack_goto": lambda names, fields: names,
    "done_goto": lambda names, fields: names,
    "ack_land": lambda names, fields: bodies(),
    "done_land": lambda names, fields: bodies(),
    "ack_mine": lambda names, fields: mining_places(fields),
}


def lines_for(sp):
    return wingman_lines() if sp["id"] == "wingman" else officer_lines(sp)


def clip_name(k):
    return "v" + hashlib.sha1(k.encode("utf-8")).hexdigest()[:10]


def spoken(line):
    """The words as Piper should say them (the page's punctuation tidied for speech)."""
    t = line.replace(";", ",").replace("(", "").replace(")", "")
    t = re.sub(r'"', "", t)
    return t[0].upper() + t[1:] if t else t


def model_for(sp, args):
    """A speaker's Piper model: --voice if it's the one, else <voice>.onnx in a --voices folder."""
    name = sp["piper"]
    if any(n in name for n in NEVER):
        sys.exit(f"{sp['id']}: {name} isn't free to ship")
    cands = []
    if args.voice and os.path.splitext(os.path.basename(args.voice))[0] == name:
        cands.append(args.voice)
    for d in args.voices or []:
        cands.append(os.path.join(d, name + ".onnx"))
    for c in cands:
        if os.path.exists(c) and os.path.exists(c + ".json"):
            return c
    sys.exit(f"{sp['id']}: no {name}.onnx (with its .onnx.json) in --voices or --voice")


def needs_15(model):
    """A voice made for Piper 1.5 or later (its phonemes' vowel clusters), which Piper 1.2 says wrongly."""
    with open(model + ".json", encoding="utf-8") as fh:
        cfg = json.load(fh)
    v = [int(x) for x in re.findall(r"\d+", str(cfg.get("piper_version", "0")))[:2]] + [0, 0]
    return bool(cfg.get("vowel_clusters")) or (v[0], v[1]) >= (1, 5)


def synthesise(sp, jobs, args):
    """Each job's text into its output_file (a WAV), in the speaker's voice."""
    model = model_for(sp, args)
    length = float(sp.get("length") or 1.0)
    if needs_15(model):
        if not args.piper_python:
            sys.exit(f"{sp['id']}: {sp['piper']} needs Piper 1.5 or later: --piper-python <a python with piper-tts>")
        feed = json.dumps({"model": model, "length": length,
                           "lines": [{"text": j["text"], "output_file": j["output_file"]} for j in jobs]}, ensure_ascii=False)
        r = subprocess.run([args.piper_python, "-c", PIPER15], input=feed.encode("utf-8"), capture_output=True)
    else:
        if not args.piper:
            sys.exit("--piper <piper.exe> is needed to record")
        feed = "\n".join(json.dumps({"text": j["text"], "output_file": j["output_file"]}) for j in jobs) + "\n"
        r = subprocess.run([args.piper, "-m", model, "--json-input", "--length_scale", str(length), "--sentence_silence", "0.1"],
                           input=feed.encode("utf-8"), capture_output=True)
    if r.returncode != 0 or not all(os.path.exists(j["output_file"]) for j in jobs):
        sys.exit(f"piper failed for {sp['id']}: " + r.stderr.decode(errors="replace")[-800:])


def sound(sp, src, dst, args):
    """The speaker's sound (radio or intercom) put on a WAV, into an Ogg (or a WAV, for --sample)."""
    graph = INTERCOM if sp.get("sound") == "intercom" else RADIO
    codec = ["-c:a", "libvorbis", "-q:a", "0"] if dst.endswith(".ogg") else ["-c:a", "pcm_s16le"]
    r = subprocess.run([args.ffmpeg, "-v", "error", "-y", "-i", src, "-filter_complex", graph, "-map", "[out]"] + codec + [dst],
                       capture_output=True)
    if r.returncode != 0 or not os.path.exists(dst):
        sys.exit(f"ffmpeg failed on {src!r}: " + r.stderr.decode(errors="replace")[-600:])


def clear(out):
    """A folder's clips and index gone (its speaker has no lines to record)."""
    if not os.path.isdir(out):
        return
    for old in os.listdir(out):
        if old.endswith((".ogg", ".ogg.meta")) or old in ("index.json", "index.json.meta"):
            os.remove(os.path.join(out, old))


def render_speaker(sp, args):
    todo = lines_for(sp)
    out = folder(sp)
    if not todo:
        print(f"{sp['id']}: no lines to record" + (" (no Resources/Data/bridge_replies.json yet)" if sp["id"] != "wingman" and not os.path.exists(BRIDGE_REPLIES) else ""))
        clear(out)
        return
    os.makedirs(out, exist_ok=True)
    work = tempfile.mkdtemp(prefix="stockvoice_")
    try:
        jobs = []
        for line in todo:
            k = key(line)
            name = clip_name(k)
            jobs.append({"text": spoken(line), "output_file": os.path.join(work, name + ".wav"), "name": name, "key": k})
        synthesise(sp, jobs, args)
        # (a clip no longer wanted goes, with its .meta; the others keep theirs, so Unity's ids for
        # them don't change from one recording to the next)
        wanted = {j["name"] for j in jobs}
        for old in os.listdir(out):
            stem = old.split(".")[0]
            if (old.endswith(".ogg") or old.endswith(".ogg.meta")) and stem not in wanted:
                os.remove(os.path.join(out, old))
        for j in jobs:
            sound(sp, j["output_file"], os.path.join(out, j["name"] + ".ogg"), args)
        for j in jobs:
            meta = os.path.join(out, j["name"] + ".ogg.meta")
            if os.path.exists(meta):
                text = open(meta, encoding="utf-8").read()
                guid = text.split("guid:")[1].split()[0]
            else:
                guid = uuid.uuid4().hex
            with open(meta, "w", encoding="utf-8", newline="\n") as fh:
                fh.write(META.format(guid=guid))
        who = "The wingman's" if sp["id"] == "wingman" else f"{sp['name']}'s"
        index = {"note": f"{who} stock voice (Tools/Voice/render_stock.py, Piper {sp['piper']}: Tools/Voice/THIRD_PARTY_PIPER.txt): "
                         "each line as the game matches it (StockVoice.Key) and its clip here.",
                 "voice": sp["piper"],
                 "clips": [{"key": j["key"], "clip": j["name"], "text": j["text"]} for j in jobs]}
        if sp["id"] == "wingman":
            # (as it has always been)
            index["note"] = (f"The wingman's stock voice (Tools/Voice/render_stock.py, Piper {sp['piper']}, public domain): "
                             "each line as the game matches it (WingmanVoice.Key) and its clip here.")
        with open(os.path.join(out, "index.json"), "w", encoding="utf-8", newline="\n") as fh:
            json.dump(index, fh, indent=1, ensure_ascii=False)
            fh.write("\n")
        size = sum(os.path.getsize(os.path.join(out, f)) for f in os.listdir(out) if f.endswith(".ogg"))
        print(f"{sp['id']}: {len(jobs)} clips, {size / 1e6:.1f} MB, in {out}")
    finally:
        shutil.rmtree(work, ignore_errors=True)


def chosen(args):
    sps = speakers()
    if args.only:
        sps = [s for s in sps if s["id"] in args.only]
        if not sps:
            sys.exit(f"no such speaker: {', '.join(args.only)}")
    return sps


def render(args):
    for sp in chosen(args):
        render_speaker(sp, args)


def sample(args):
    """A line from each speaker, with its sound, into a folder (to listen to the voices)."""
    os.makedirs(args.sample, exist_ok=True)
    work = tempfile.mkdtemp(prefix="stockvoice_")
    try:
        for sp in chosen(args):
            raw = os.path.join(work, sp["id"] + ".wav")
            synthesise(sp, [{"text": SAMPLES.get(sp["id"], "Aye."), "output_file": raw}], args)
            dst = os.path.join(args.sample, sp["id"] + ".wav")
            sound(sp, raw, dst, args)
            print(f"{sp['id']}: {sp['piper']} -> {dst}")
    finally:
        shutil.rmtree(work, ignore_errors=True)


def check_speaker(sp):
    out = folder(sp)
    want = lines_for(sp)
    path = os.path.join(out, "index.json")
    bad = 0
    if any(n in sp["piper"] for n in NEVER):
        print(f"{sp['id']}: {sp['piper']} isn't free to ship")
        bad += 1
    if not os.path.exists(os.path.join(os.path.dirname(__file__), f"piper_{sp['piper']}_MODEL_CARD.md")):
        print(f"{sp['id']}: no model card kept for {sp['piper']}")
        bad += 1
    if not want:
        stray = [f for f in os.listdir(out) if f.endswith(".ogg")] if os.path.isdir(out) else []
        if stray or os.path.exists(path):
            print(f"{sp['id']}: clips for no lines in {out}")
            bad += 1
        else:
            print(f"ok: {sp['id']}: no lines to record, no clips")
        return bad, 0
    if not os.path.exists(path):
        print(f"{sp['id']}: no index.json in {out}")
        return bad + 1, 0
    with open(path, encoding="utf-8") as fh:
        index = json.load(fh)
    have = {c["key"]: c["clip"] for c in index["clips"]}
    for line in want:
        k = key(line)
        if k not in have:
            print(f"{sp['id']}: no clip:", line)
            bad += 1
        elif not os.path.exists(os.path.join(out, have[k] + ".ogg")):
            print(f"{sp['id']}: clip missing:", have[k], line)
            bad += 1
    for line in want:
        if any(ord(ch) > 127 for ch in line):
            print(f"{sp['id']}: not plain text (the game and this tool might key it differently):", line)
            bad += 1
    extra = set(have) - {key(l) for l in want}
    for k in sorted(extra):
        print(f"{sp['id']}: clip for no line:", k)
    if not bad and not extra:
        print(f"ok: {sp['id']}: {len(have)} clips, one for every line")
    return bad, len(extra)


def check(args):
    bad = extra = 0
    for sp in chosen(args):
        b, e = check_speaker(sp)
        bad += b
        extra += e
    if bad or extra:
        sys.exit(1)


if __name__ == "__main__":
    ap = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    ap.add_argument("--piper", help="Piper's program (1.2: piper.exe)")
    ap.add_argument("--piper-python", help="a Python with piper-tts 1.5 or later, for the voices that need it")
    ap.add_argument("--voice", help="one voice's .onnx (the wingman's, as before)")
    ap.add_argument("--voices", action="append", help="a folder of voices (<voice>.onnx and .onnx.json); more than one may be given")
    ap.add_argument("--only", action="append", help="just this speaker (wingman, reyes, ...); more than one may be given")
    ap.add_argument("--ffmpeg", default="ffmpeg")
    ap.add_argument("--check", action="store_true")
    ap.add_argument("--list", action="store_true", help="print the lines, record nothing")
    ap.add_argument("--sample", help="a line from each speaker into this folder, to listen to")
    a = ap.parse_args()
    if a.list:
        for sp in chosen(a):
            for l in lines_for(sp):
                print(l if sp["id"] == "wingman" else f"{sp['id']}: {l}")
    elif a.check:
        check(a)
    elif a.sample:
        sample(a)
    else:
        if not a.piper and not a.piper_python:
            ap.error("--piper (and, for the voices that need it, --piper-python) are needed to record")
        render(a)
