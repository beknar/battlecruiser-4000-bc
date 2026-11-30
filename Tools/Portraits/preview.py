#!/usr/bin/env python3
"""A contact sheet of portraits, to look over every picture at once.

    python Tools/Portraits/preview.py --out sheet.jpg
        the officers' pictures in the game (Assets/Carrier/Resources/Bridge): a row for each
        officer, a column for each picture (neutral, then each mood's steps)
    python Tools/Portraits/preview.py --out sheet.jpg --dir <folder> [--only reyes,zhao]
        the same from officers.py's full-size pictures (<slug>_neutral.png, <slug>_<mood>_<step>.png)
    python Tools/Portraits/preview.py --out sheet.jpg --dir <folder> --glob "*_seed*.png" --cols 3
        any pictures, in rows of --cols, each labelled with its file name

Needs OpenCV (pip install "opencv-python-headless<5" numpy).
"""
import argparse
import glob
import os
import sys

import cv2
import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import officers  # noqa: E402

GAME = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "..", "Assets", "Carrier", "Resources", "Bridge")


def tile(path, size, label):
    img = cv2.imread(path)
    if img is None:
        img = np.zeros((size, size, 3), np.uint8)
        label += " (missing)"
    else:
        h, w = img.shape[:2]
        k = size / max(h, w)
        img = cv2.resize(img, (max(1, int(w * k)), max(1, int(h * k))), interpolation=cv2.INTER_AREA)
        pad = np.zeros((size, size, 3), np.uint8)
        y, x = (size - img.shape[0]) // 2, (size - img.shape[1]) // 2
        pad[y:y + img.shape[0], x:x + img.shape[1]] = img
        img = pad
    out = np.zeros((size + 26, size, 3), np.uint8)
    out[:size] = img
    cv2.putText(out, label, (4, size + 18), cv2.FONT_HERSHEY_SIMPLEX, 0.45, (200, 220, 255), 1, cv2.LINE_AA)
    return out


def grid(tiles, cols):
    blank = np.zeros_like(tiles[0])
    rows = [tiles[i:i + cols] + [blank] * (cols - len(tiles[i:i + cols])) for i in range(0, len(tiles), cols)]
    return np.vstack([np.hstack(r) for r in rows])


def main():
    ap = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    ap.add_argument("--out", required=True)
    ap.add_argument("--dir", default=None, help="the folder (default: the game's Resources/Bridge)")
    ap.add_argument("--glob", default=None, help="any pictures matching this, instead of the roster's")
    ap.add_argument("--only", default="", help="comma-separated slugs")
    ap.add_argument("--cols", type=int, default=0)
    ap.add_argument("--tile", type=int, default=192)
    a = ap.parse_args()
    folder = a.dir or GAME
    tiles = []
    if a.glob:
        for p in sorted(glob.glob(os.path.join(folder, a.glob))):
            tiles.append(tile(p, a.tile, os.path.splitext(os.path.basename(p))[0]))
        cols = a.cols or 4
    else:
        ext = ".jpg" if a.dir is None else ".png"
        only = [s for s in a.only.split(",") if s]
        for slug, *_ in officers.OFFICERS:
            if only and slug not in only:
                continue
            for key in officers.PICTURES:
                tiles.append(tile(os.path.join(folder, f"{slug}_{key}{ext}"), a.tile, f"{slug} {key}"))
        cols = a.cols or len(officers.PICTURES)
    if not tiles:
        sys.exit("no pictures")
    cv2.imwrite(a.out, grid(tiles, cols), [cv2.IMWRITE_JPEG_QUALITY, 88])
    print(a.out, len(tiles), "pictures")


if __name__ == "__main__":
    main()
