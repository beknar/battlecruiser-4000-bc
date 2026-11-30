#!/usr/bin/env python3
"""Line every expression step up with its officer's calm face (the edits can shift or zoom the
picture a little; only the expression should move), crop the same head-and-shoulders square from
each, and write them into the game as 384x384 JPEGs (quality 90), as the captains' are.

    python Tools/Portraits/align.py --src <officers.py's folder> [--dst <folder>] [--only zhao]

The game's folder is Assets/Carrier/Resources/Bridge (<slug>_neutral.jpg, <slug>_<mood>_<step>.jpg).
It also prints where each officer's eyes and mouth are in her pictures (0 to 1 from the top left,
found from what moves between the calm face and the closed eyes, and the open mouth), for
Officer.Roster: a blink or a word over a strong expression is drawn over just those.

Needs OpenCV 4 (pip install "opencv-python-headless<5" numpy: 5 has no face finder in it). Runs here, on the CPU, in a few seconds.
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
SIZE = 384
QUALITY = 90
# the face's width (as OpenCV's face finder sees it) as a share of the picture's: the captains'
# framing, measured on theirs in the game (0.43 to 0.56, most of them near 0.49)
FACE_SHARE = 0.485
# how far (mean grey levels, on the head's outline and nose) a step may differ from her calm face
# before it is called out: more, and her head or face has moved or changed shape in the edit
MISMATCH = 9.0


def face_box(img):
    gray = cv2.cvtColor(img, cv2.COLOR_BGR2GRAY)
    det = cv2.CascadeClassifier(cv2.data.haarcascades + "haarcascade_frontalface_default.xml")
    faces = det.detectMultiScale(gray, 1.1, 6, minSize=(150, 150))
    if len(faces) == 0:
        return None
    return max(faces, key=lambda f: f[2] * f[3])


def crop_square(img, box):
    H, W = img.shape[:2]
    if box is None:
        return 64, 20, 768
    fx, fy, fw, fh = box
    side = int(min(W, H, fw / FACE_SHARE))
    cx, cy = fx + fw / 2, fy + fh * 0.58
    x0 = int(np.clip(cx - side / 2, 0, W - side))
    y0 = int(np.clip(cy - side * 0.46, 0, H - side))
    return x0, y0, side


def align(base_small, mask, img, scale):
    """The affine warp that puts `img` over the base (worked out on small blurred copies, away from the face)."""
    small = cv2.GaussianBlur(cv2.cvtColor(cv2.resize(img, None, fx=scale, fy=scale), cv2.COLOR_BGR2GRAY), (5, 5), 0)
    warp = np.eye(2, 3, dtype=np.float32)
    try:
        _, warp = cv2.findTransformECC(base_small, small, warp, cv2.MOTION_AFFINE,
                                       (cv2.TERM_CRITERIA_EPS | cv2.TERM_CRITERIA_COUNT, 200, 1e-6), mask, 5)
    except cv2.error:
        return None
    full = warp.copy()
    full[:, 2] /= scale
    return full


def coarse(base_gray, mask, img):
    """A first, rough lining up, for an edit that has moved or zoomed the picture further than
    the fine one can find: features matched on the background and uniform (ORB), and the shift,
    turn and zoom that fit most of them (RANSAC). The warp from `img` to the base, or None."""
    orb = cv2.ORB_create(5000)
    k1, d1 = orb.detectAndCompute(base_gray, mask)
    k2, d2 = orb.detectAndCompute(cv2.cvtColor(img, cv2.COLOR_BGR2GRAY), mask)
    if d1 is None or d2 is None or len(k1) < 20 or len(k2) < 20:
        return None
    matches = sorted(cv2.BFMatcher(cv2.NORM_HAMMING, crossCheck=True).match(d2, d1), key=lambda m: m.distance)[:800]
    if len(matches) < 20:
        return None
    src = np.float32([k2[m.queryIdx].pt for m in matches])
    dst = np.float32([k1[m.trainIdx].pt for m in matches])
    M, inliers = cv2.estimateAffinePartial2D(src, dst, method=cv2.RANSAC, ransacReprojThreshold=3.0)
    if M is None or inliers is None or int(inliers.sum()) < 25:
        return None
    return M


def moved(a, b, face, top):
    """The box (0 to 1) round what changes between two cropped pictures, in the upper or lower half
    of the face: the eyes as they close, or the mouth as it opens."""
    fx, fy, fw, fh = face
    d = cv2.absdiff(cv2.GaussianBlur(cv2.cvtColor(a, cv2.COLOR_BGR2GRAY), (9, 9), 0),
                    cv2.GaussianBlur(cv2.cvtColor(b, cv2.COLOR_BGR2GRAY), (9, 9), 0)).astype(np.float32)
    region = np.zeros_like(d)
    y0, y1 = (fy + 0.15 * fh, fy + 0.58 * fh) if top else (fy + 0.55 * fh, fy + 1.1 * fh)
    region[int(y0):int(y1), int(fx + 0.05 * fw):int(fx + 0.95 * fw)] = 1
    d *= region
    if d.max() < 8:
        hit = None
    else:
        ys, xs = np.nonzero(d > max(8.0, 0.3 * float(d.max())))
        hit = (xs.min(), ys.min(), xs.max(), ys.max()) if len(xs) > 20 else None
    if hit is None:  # nothing moved enough to see: where they usually are on a face
        hit = (fx + 0.12 * fw, y0, fx + 0.88 * fw, y1) if top else (fx + 0.25 * fw, y0, fx + 0.75 * fw, y1)
    x0, y0, x1, y1 = hit
    # at least the size of the eyes or mouth on a face (a subtle change shows only part of it)
    cx, cy = (x0 + x1) / 2, (y0 + y1) / 2
    # (and at most a little more than that: other changes, a turn of the head, are not the eyes or mouth)
    hw = min(max((x1 - x0) / 2, (0.36 if top else 0.24) * fw), (0.46 if top else 0.32) * fw)
    hh = min(max((y1 - y0) / 2, (0.1 if top else 0.12) * fh), (0.16 if top else 0.2) * fh)
    x0, x1, y0, y1 = cx - hw, cx + hw, cy - hh, cy + hh
    padx, pady = 0.1 * fw, 0.12 * fh   # (room to blend in: about the captains' size)
    x0, y0 = max(0, x0 - padx), max(0, y0 - pady)
    x1, y1 = min(SIZE, x1 + padx), min(SIZE, y1 + pady)
    return x0 / SIZE, y0 / SIZE, (x1 - x0) / SIZE, (y1 - y0) / SIZE


def main():
    ap = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    ap.add_argument("--src", required=True, help="officers.py's folder of full-size pictures")
    ap.add_argument("--dst", default=GAME, help="where the game's pictures go")
    ap.add_argument("--only", default="", help="comma-separated slugs")
    a = ap.parse_args()
    only = [s for s in a.only.split(",") if s]
    os.makedirs(a.dst, exist_ok=True)
    scale = 0.25
    report, rects = [], []
    for slug, *_ in officers.OFFICERS:
        if only and slug not in only:
            continue
        for f in glob.glob(os.path.join(a.dst, f"{slug}_*.jpg")):
            os.remove(f)
        base = cv2.imread(os.path.join(a.src, f"{slug}_neutral.png"))
        if base is None:
            print("missing", slug, "neutral")
            continue
        box = face_box(base)
        x0, y0, side = crop_square(base, box)
        base_small = cv2.GaussianBlur(cv2.cvtColor(cv2.resize(base, None, fx=scale, fy=scale), cv2.COLOR_BGR2GRAY), (5, 5), 0)
        # Two ways of lining up, each tried, and the one that leaves her head stillest kept: on the
        # background and uniform (the captains' way), or on her head (hair, ears, jaw and neck: an
        # edit sometimes makes her head a little bigger than the rest). Never on her face's features,
        # which are what change.
        bg_mask = np.full(base_small.shape, 255, np.uint8)
        head_mask = np.full(base_small.shape, 255, np.uint8)
        score_mask = np.full(base_small.shape, 255, np.uint8)
        if box is not None:
            fx, fy, fw, fh = [v * scale for v in box]
            cv2.rectangle(bg_mask, (int(fx - fw * 0.25), int(fy - fh * 0.3)), (int(fx + fw * 1.25), int(fy + fh * 1.3)), 0, -1)
            head_mask[:] = 0
            cv2.rectangle(head_mask, (int(fx - fw * 0.35), int(fy - fh * 0.45)), (int(fx + fw * 1.35), int(fy + fh * 1.3)), 255, -1)
            cv2.rectangle(head_mask, (int(fx + fw * 0.15), int(fy + fh * 0.2)), (int(fx + fw * 0.85), int(fy + fh * 0.95)), 0, -1)
            # (judged on the head's outline and the nose, which no expression moves)
            score_mask[:] = head_mask
            cv2.rectangle(score_mask, (int(fx + fw * 0.38), int(fy + fh * 0.4)), (int(fx + fw * 0.62), int(fy + fh * 0.66)), 255, -1)
        base_gray = cv2.cvtColor(base, cv2.COLOR_BGR2GRAY)
        head_full = cv2.resize(head_mask, (base.shape[1], base.shape[0]), interpolation=cv2.INTER_NEAREST)
        bg_full = cv2.resize(bg_mask, (base.shape[1], base.shape[0]), interpolation=cv2.INTER_NEAREST)

        def small_of(img):
            return cv2.GaussianBlur(cv2.cvtColor(cv2.resize(img, None, fx=scale, fy=scale), cv2.COLOR_BGR2GRAY), (5, 5), 0)

        def score(img):
            d = cv2.absdiff(base_small, small_of(img)).astype(np.float32)
            return float(d[score_mask > 0].mean())

        def fine(img, mask):
            """`img` lined up by ECC on `mask`, or None if it failed or gave a wild answer."""
            w = align(base_small, mask, img, scale)
            if w is None:
                return None
            shift = float(np.hypot(w[0, 2], w[1, 2]))
            zoom = float(np.sqrt(abs(np.linalg.det(w[:, :2]))))
            if shift >= 80 or abs(zoom - 1) >= 0.08:
                return None
            return cv2.warpAffine(img, w, (img.shape[1], img.shape[0]), flags=cv2.INTER_LINEAR | cv2.WARP_INVERSE_MAP,
                                  borderMode=cv2.BORDER_REPLICATE)

        def rough(img, mask):
            """`img` roughly lined up by features on `mask` (for an edit that has moved it far), or None."""
            M = coarse(base_gray, mask, img)
            if M is None:
                return None
            shift = float(np.hypot(M[0, 2], M[1, 2]))
            zoom = float(np.sqrt(abs(np.linalg.det(M[:, :2]))))
            if shift >= 200 or abs(zoom - 1) >= 0.2:
                return None
            return cv2.warpAffine(img, M, (img.shape[1], img.shape[0]), flags=cv2.INTER_LINEAR, borderMode=cv2.BORDER_REPLICATE)

        crops = {}

        def out(img, key):
            c = cv2.resize(img[y0:y0 + side, x0:x0 + side], (SIZE, SIZE), interpolation=cv2.INTER_AREA)
            crops[key] = c
            cv2.imwrite(os.path.join(a.dst, f"{slug}_{key}.jpg"), c, [cv2.IMWRITE_JPEG_QUALITY, QUALITY])

        out(base, "neutral")
        worst = 0.0
        used = {}
        for key in officers.PICTURES[1:]:
            path = os.path.join(a.src, f"{slug}_{key}.png")
            img = cv2.imread(path) if os.path.exists(path) else None
            if img is None:
                print("missing", path)
                continue
            tries = {"as made": img}
            for name, mask, full in (("background", bg_mask, bg_full), ("head", head_mask, head_full)):
                tries[name] = fine(img, mask)
                r = rough(img, full)
                tries[name + ", from far"] = fine(r, mask) if r is not None else None
            scored = sorted((score(v), n) for n, v in tries.items() if v is not None)
            best = scored[0][1]
            img = tries[best]
            used[best] = used.get(best, 0) + 1
            worst = max(worst, scored[0][0])
            if scored[0][0] > MISMATCH:
                print(f"  {slug} {key}: her head moves {scored[0][0]:.1f} grey levels (lined up on the {best}): look at it, and"
                      f" make it again if it jumps")
            out(img, key)
        report.append(f"{slug}: face {tuple(int(v) for v in box) if box is not None else 'not found'}, crop {side} px at ({x0},{y0}), "
                      f"lined up {used}, the head's worst mismatch {worst:.1f} grey levels")
        # the eyes and mouth, in the cropped pictures
        k = SIZE / side
        cface = ((box[0] - x0) * k, (box[1] - y0) * k, box[2] * k, box[3] * k) if box is not None else (0.3 * SIZE, 0.25 * SIZE, 0.4 * SIZE, 0.45 * SIZE)
        if "blink_2" in crops and "talk_2" in crops:
            e = moved(crops["neutral"], crops["blink_2"], cface, True)
            m = moved(crops["neutral"], crops["talk_2"], cface, False)
            r = lambda v: "new Rect(" + ", ".join(f"{x:.3f}f" for x in v) + ")"
            rects.append(f"    {slug}: eyes {r(e)}, mouth {r(m)}")
    print("\n".join(report))
    if rects:
        print("where the eyes and mouth are (for Officer.Roster):")
        print("\n".join(rects))
    print(len(glob.glob(os.path.join(a.dst, "*.jpg"))), "pictures in", os.path.abspath(a.dst))


if __name__ == "__main__":
    main()
