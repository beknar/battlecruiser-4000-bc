#!/usr/bin/env python3
"""The bridge officers' portraits: a base portrait each (Juggernaut XL v9), then every step of every
expression as a FLUX.1 Kontext edit of that one picture, so the face stays hers throughout. Made the
way the captains' were (see README, The captain), with the same uniform, lighting and framing; each
officer's piping is her station's colour instead of the captains' orange.

    python Tools/Portraits/officers.py --work <folder> candidates [--only zhao] [--count 4]
        a few base portraits each from different seeds, to choose from (<slug>_seed<seed>.png);
        put the chosen seed in OFFICERS below
    python Tools/Portraits/officers.py --work <folder> calm [--only zhao]
        just the base portrait and her calm face in her colour (to look at before the rest)
    python Tools/Portraits/officers.py --work <folder> all [--only zhao]
        the base portrait (<slug>_base.png), given her station's colour (<slug>_neutral.png), and
        the 13 expressions as edits of that (<slug>_<mood>_<step>.png)
    python Tools/Portraits/officers.py --work <folder> redo zhao_smile_2 [haddad_blink_1 ...]
        an edit again with a new seed (after looking at it and not liking it)

Then Tools/Portraits/align.py lines them up and writes them into the game. Everything made is
recorded in <folder>/index.json, so a run that stops can be started again and carries on. The
pictures are made on the server's GPU (--host, default http://192.168.1.35:9090), never here.

Every picture must be looked at (preview.py makes a contact sheet; align.py calls out a step whose
head has moved): an edit now and then changes her pose, the size of her head or barely changes her
face, and is made again with `redo`. made.json, beside this script, records the seed each picture
in the game was made with, after the redos (with EXPRESSIONS_FOR, SEEDS_FOR and SWAPPED below).
"""
import argparse
import json
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import invoke as iv  # noqa: E402

# The captains' uniform, with the piping's colour left for each station.
UNIFORM = ("a starship bridge officer, wearing a high-collared dark navy military uniform jacket with {piping} piping and silver rank insignia, "
           "fully clothed, facing the camera, calm confident expression, on the bridge of a starship with soft blue console lights "
           "blurred behind her, cinematic lighting, 85mm lens, sharp focus, photorealistic, detailed skin")
NEG = ("nsfw, nude, cleavage, revealing clothes, old, wrinkles, middle-aged, child, teenager, girl, childlike, youthful, schoolgirl, "
       "cartoon, anime, illustration, painting, deformed face, blurry, text, watermark, helmet, hands, hat, cap, beret, orange")

# slug, name, station, the piping's colour (as the prompt says it), her look, the base portrait's seed
# (chosen from the candidates; the prompt is left as it was when she was chosen, so the same seed
# makes the same picture: Kahale's "crown" made tiaras on other seeds, not on hers).
# Chosen to look clearly unlike each other and unlike the five captains (a Latina with dark hair tied
# back, a Black woman with short curls, a Japanese woman with a black bob, a Scandinavian with a
# blonde braid, an Indian woman with a dark low bun).
OFFICERS = [
    ("reyes", "Sofia Reyes", "Helm", "emerald green",
     "a beautiful Filipina woman in her late twenties, 29 years old, a grown adult officer, with shoulder-length straight "
     "light brown hair with honey highlights, worn loose with a side parting, and warm brown eyes", 8101),
    ("haddad", "Zara Haddad", "Tactical", "crimson red",
     "a beautiful Lebanese woman in her early thirties, 33 years old, a grown adult officer, with olive skin, strong dark "
     "eyebrows, thick dark curly hair pulled back into a tight high bun, and green eyes", 8208),
    ("zhao", "Mei Zhao", "Flight", "bright yellow",
     "a beautiful Chinese woman in her late twenties, 28 years old, a grown adult officer, with a short black pixie cut "
     "swept to one side, and dark brown eyes", 8315),
    ("volkova", "Nadia Volkova", "Ops", "violet purple",
     "a beautiful Russian woman in her early thirties, 31 years old, a grown adult officer, with pale skin, light freckles, "
     "copper red hair pinned up in a neat French twist, and grey eyes", 8420),
    ("kahale", "Leilani Kahale", "Comms", "white",
     "a beautiful Native Hawaiian woman in her late twenties, 27 years old, a grown adult officer, with warm brown skin, "
     "a round face, long black hair in a thick braid wrapped around her head like a crown, and dark brown eyes", 8532),
]

# Juggernaut paints the piping's colour only faintly, if at all, so the base portrait is first given
# her station's colour by an edit; that edit is her calm face, and every expression is made from it.
PIPING = ("Change the colour of the piping, trim and edging on her uniform jacket's collar, lapels and shoulders to {piping}."
          " Keep her face, identity, age, hair, expression, the rest of the uniform, head position, pose, framing, lighting"
          " and background exactly the same.")
# (where the general words leave white piping white, the words that worked for her)
PIPING_FOR = {
    "zhao": ("Make the white piping along the edge of her collar and down the front of her jacket {piping}, the same yellow as her"
             " shoulder boards. Keep her face, identity, age, hair, expression, the rest of the uniform, head position, pose,"
             " framing, lighting and background exactly the same."),
}

KEEP = (" Keep her face, identity, age, hair, uniform, head position, pose, framing, lighting and background exactly the same;"
        " change only her facial expression.")
# each mood in steps: 1 = a hint of it, 2 = clearly it, 3 = all of it (the captains' wording)
EXPRESSIONS = {
    "blink": ["Make her eyelids half closed, as in the middle of a blink, with a relaxed calm face.",
              "Close her eyes completely, as in the middle of a blink, with a relaxed calm face."],
    "talk": ["Part her lips slightly, as if starting to speak, with a calm face.",
             "Make her speak, her mouth open mid-word as if giving a report, with a calm face."],
    "smile": ["Give her the faintest hint of a smile, lips closed.",
              "Give her a gentle closed-lip smile.",
              "Make her smile warmly and confidently, showing her teeth."],
    "determined": ["Give her a slightly firmer, resolute look.",
                   "Give her a resolute look, brows slightly lowered, jaw set.",
                   "Give her a fierce, determined expression, jaw set and eyes narrowed, as if reporting the guns firing."],
    "alarmed": ["Make her look slightly surprised, eyebrows a little raised.",
                "Make her look startled, eyes widening and eyebrows raised.",
                "Give her a shocked, alarmed expression, eyebrows raised high, eyes wide and mouth open."],
}
# (where the usual words or seed moved her or barely changed her face, the ones that worked: an
# officer's own words for a step, and the seed of a picture kept)
STERN = "Give her a stern, resolute look: brows drawn down into a frown, eyes a little narrowed, lips pressed firmly together."
EXPRESSIONS_FOR = {
    "reyes": {"determined_3": STERN},
    "volkova": {
        "determined_2": STERN,
        "determined_3": ("Give her a fierce, determined scowl: brows drawn hard down and together, eyes narrowed, jaw clenched,"
                         " lips pressed tight."),
    },
}
SEEDS_FOR = {("volkova", "determined_3"): 8461}
# (and steps made in each other's place, kept the other way round: the stronger last, so the
# mood grows through them)
SWAPPED = [("zhao", "alarmed_2", "alarmed_3"), ("haddad", "alarmed_2", "alarmed_3")]

# the picture names, without the officer: neutral, then <mood>_<step>
PICTURES = ["neutral"] + [f"{m}_{k}" for m, steps in EXPRESSIONS.items() for k in range(1, len(steps) + 1)]


def base_prompt(desc, piping):
    return f"professional photograph, close-up head and shoulders portrait of {desc}, {UNIFORM.format(piping=piping)}"


def load(work):
    path = os.path.join(work, "index.json")
    return json.load(open(path)) if os.path.exists(path) else {}


def save(work, index):
    json.dump(index, open(os.path.join(work, "index.json"), "w"), indent=1)


def candidates(work, only, count):
    for slug, name, station, piping, desc, seed in OFFICERS:
        if only and slug not in only:
            continue
        for s in range(seed, seed + count):
            path = os.path.join(work, f"{slug}_seed{s}.png")
            if not os.path.exists(path):
                iv.download(iv.sdxl(base_prompt(desc, piping), NEG, seed=s, label=f"{slug} seed {s}"), path)


def officer(slug):
    return next(o for o in OFFICERS if o[0] == slug)


def edit(work, index, slug, key):
    """Make one picture: "neutral" (the base given her colour) or <mood>_<step> (an edit of neutral).
    A picture made again (redo) gets a new seed, 1000 on for each time."""
    rec = index[slug]
    attempt = rec.get("attempts", {}).get(key, 0)
    if key == "neutral":
        piping = officer(slug)[3]
        seed = rec["seed"] + attempt * 1000
        rec[key] = iv.kontext(rec["base"], PIPING_FOR.get(slug, PIPING).format(piping=piping), seed=seed, steps=24, label=f"{slug} neutral ({piping}, seed {seed})")
    else:
        mood, k = key.rsplit("_", 1)
        text = EXPRESSIONS_FOR.get(slug, {}).get(key, EXPRESSIONS[mood][int(k) - 1])
        seed = rec["seed"] + list(EXPRESSIONS).index(mood) * 10 + int(k) + attempt * 1000
        if attempt == 0 and (slug, key) in SEEDS_FOR:
            seed = SEEDS_FOR[(slug, key)]
        rec[key] = iv.kontext(rec["neutral"], text + KEEP, seed=seed, steps=24, label=f"{slug} {key} (seed {seed})")
    rec.setdefault("seeds", {})[key] = seed
    iv.download(rec[key], os.path.join(work, f"{slug}_{key}.png"))
    save(work, index)


def make_all(work, only, calm_only=False):
    index = load(work)
    for slug, name, station, piping, desc, seed in OFFICERS:
        if only and slug not in only:
            continue
        rec = index.setdefault(slug, {"name": name, "station": station})
        if rec.get("seed") != seed:  # a new base seed starts her again
            index[slug] = rec = {"name": name, "station": station, "seed": seed}
        if "base" not in rec:
            rec["base"] = iv.sdxl(base_prompt(desc, piping), NEG, seed=seed, label=f"{slug} base")
            iv.download(rec["base"], os.path.join(work, f"{slug}_base.png"))
            save(work, index)
        for key in PICTURES[:1] if calm_only else PICTURES:
            if key not in rec:
                edit(work, index, slug, key)
        for who, a, b in SWAPPED:
            if who == slug and not calm_only and [a, b] not in rec.get("swapped", []):
                swap(work, index, slug, a, b)


def swap(work, index, slug, a, b):
    """Put two of her pictures in each other's place (SWAPPED)."""
    rec = index[slug]
    fa, fb = os.path.join(work, f"{slug}_{a}.png"), os.path.join(work, f"{slug}_{b}.png")
    os.replace(fa, fa + ".swap")
    os.replace(fb, fa)
    os.replace(fa + ".swap", fb)
    rec[a], rec[b] = rec[b], rec[a]
    seeds = rec.setdefault("seeds", {})
    seeds[a], seeds[b] = seeds.get(b), seeds.get(a)
    rec.setdefault("swapped", []).append([a, b])
    save(work, index)


def redo(work, keys):
    """Make pictures again with new seeds. A new calm face (neutral) means new expressions too: run
    `all` after it."""
    index = load(work)
    for full in keys:
        slug, key = full.split("_", 1)
        rec = index[slug]
        rec.setdefault("attempts", {})[key] = rec.get("attempts", {}).get(key, 0) + 1
        if key == "neutral":
            for k in PICTURES[1:]:
                rec.pop(k, None)
        edit(work, index, slug, key)


def main():
    ap = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    ap.add_argument("stage", choices=["candidates", "calm", "all", "redo"])
    ap.add_argument("keys", nargs="*", help="for redo: <slug>_<mood>_<step>")
    ap.add_argument("--work", required=True, help="the folder for the full-size pictures and index.json")
    ap.add_argument("--host", default=iv.DEFAULT_HOST, help="the InvokeAI server")
    ap.add_argument("--only", default="", help="comma-separated slugs")
    ap.add_argument("--count", type=int, default=4, help="candidates: how many seeds each")
    a = ap.parse_args()
    iv.set_host(a.host)
    os.makedirs(a.work, exist_ok=True)
    print(f"InvokeAI {iv.version()} at {iv.HOST}", flush=True)
    only = [s for s in a.only.split(",") if s]
    if a.stage == "candidates":
        candidates(a.work, only, a.count)
    elif a.stage in ("calm", "all"):
        make_all(a.work, only, a.stage == "calm")
    else:
        redo(a.work, a.keys)


if __name__ == "__main__":
    main()
