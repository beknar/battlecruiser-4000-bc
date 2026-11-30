#!/usr/bin/env python3
"""The recorded orders the offline voice commands are tested with (VoskTests, EditMode).

Each order is spoken by Piper and kept as a small 16 kHz mono 16-bit WAV in Tools/Voice/testdata,
as the game's Microphone records it for Vosk. The test feeds each one to Vosk and checks what
comes of it:
  - the wingman's orders (order_<name>.wav), in the stock lines' male voice (en_US-norman-medium,
    public domain; see render_stock.py): the message each should send;
  - the bridge crew's orders (crew_<name>_male.wav and crew_<name>_female.wav), in that male voice
    and a female one (--female: en_US-kristin-medium, public domain, is the one they were made
    with): the station each should go to, and the order it is.

Piper's voice varies a little from one run to the next, and the shortest orders are the likeliest
to be misheard (of six runs, "Wingman, dock" was heard as "wingman dock" in two, and as "wingman
stop" or "wingman start" in the others): run VoskTests after making them again.

    python Tools/Voice/render_test_orders.py --piper <piper.exe> --voice <en_US-norman-medium.onnx> --female <en_US-kristin-medium.onnx> [--only crew] [--ffmpeg ffmpeg]

--only wingman or --only crew makes just those again (the others are left as they are).
"""
import argparse
import json
import os
import subprocess
import sys
import tempfile

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
OUT = os.path.join(ROOT, "Tools", "Voice", "testdata")

# (the file's name, what's said; VoskTests has what each should send)
ORDERS = {
    "follow_me": "Wingman, follow me.",
    "mine_inner_belt": "Mine at the Inner Belt.",
    "all_ships_regroup": "All ships, regroup.",
    "dock": "Wingman, dock.",
    "warp_thalassa": "Warp to Thalassa.",
    "sell_ore": "Sell the ore.",
    "give_credits": "Give me two thousand credits.",
    # (a place the small model doesn't know: heard as "warp to [unk]")
    "warp_gilgal": "Warp to Gilgal.",
}

# the bridge crew's (VoskTests has the station and the order each should be): each station by its
# word and each officer by her name, or her rank and name; "Bridge"; a chain; belay
CREW = {
    "helm_warp_thalassa": "Helm, warp to Thalassa.",
    "helm_dock": "Helm, dock.",
    "reyes_full_stop": "Reyes, full stop.",
    "navigation_undock": "Navigation, undock.",
    "helm_chain": "Helm, warp to Thalassa, then dock.",
    "tactical_target_nearest": "Tactical, target the nearest.",
    "haddad_fire_missiles": "Commander Haddad, fire missiles.",
    "weapons_guns_free": "Weapons, guns free.",
    "flight_launch_fighters": "Flight, launch fighters.",
    "zhao_recall_wing": "Lieutenant Zhao, recall the wing.",
    "ops_mineral_scan": "Ops, mineral scan.",
    "volkova_mine_platinum": "Volkova, mine platinum.",
    "comms_status_report": "Comms, status report.",
    "kahale_tell_wingman": "Kahale, tell the wingman to mine.",
    "bridge_belay": "Bridge, belay that.",
    "i_have_the_helm": "I have the helm.",
}


def speak(piper, voice, lines, work):
    """Each (name, text) spoken into work/<name>.wav."""
    feed = "\n".join(json.dumps({"text": t, "output_file": os.path.join(work, k + ".wav")}) for k, t in lines) + "\n"
    r = subprocess.run([piper, "-m", voice, "--json-input", "--length_scale", "0.95", "--sentence_silence", "0.1"],
                       input=feed.encode("utf-8"), capture_output=True)
    if r.returncode != 0:
        sys.exit("piper failed: " + r.stderr.decode(errors="replace")[-800:])


def keep(ffmpeg, src, dst):
    """A recording as the game's Microphone gives it to Vosk: 16 kHz mono 16-bit, nothing else in the file."""
    r = subprocess.run([ffmpeg, "-v", "error", "-y", "-i", src, "-ar", "16000", "-ac", "1",
                        "-c:a", "pcm_s16le", "-map_metadata", "-1", "-fflags", "+bitexact", "-flags:a", "+bitexact", dst],
                       capture_output=True)
    if r.returncode != 0:
        sys.exit(f"ffmpeg failed on {src}: " + r.stderr.decode(errors="replace")[-600:])


def main():
    ap = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    ap.add_argument("--piper", required=True)
    ap.add_argument("--voice", required=True, help="the male voice (en_US-norman-medium.onnx)")
    ap.add_argument("--female", help="the female voice (en_US-kristin-medium.onnx): needed for the crew's")
    ap.add_argument("--only", choices=["wingman", "crew"], help="just the wingman's orders, or just the crew's")
    ap.add_argument("--ffmpeg", default="ffmpeg")
    a = ap.parse_args()
    os.makedirs(OUT, exist_ok=True)
    work = tempfile.mkdtemp(prefix="voskorders_")
    jobs = []
    if a.only != "crew":
        jobs.append((a.voice, [(k, t) for k, t in ORDERS.items()], lambda k: "order_" + k))
    if a.only != "wingman":
        if not a.female:
            sys.exit("--female <en_US-kristin-medium.onnx> is needed for the crew's orders")
        jobs.append((a.voice, [(k, t) for k, t in CREW.items()], lambda k: f"crew_{k}_male"))
        jobs.append((a.female, [(k + "_f", t) for k, t in CREW.items()], lambda k: f"crew_{k[:-2]}_female"))
    n = 0
    for voice, lines, name in jobs:
        speak(a.piper, voice, lines, work)
        for k, _ in lines:
            keep(a.ffmpeg, os.path.join(work, k + ".wav"), os.path.join(OUT, name(k) + ".wav"))
            n += 1
    print(f"{n} orders in {OUT}")


if __name__ == "__main__":
    main()
