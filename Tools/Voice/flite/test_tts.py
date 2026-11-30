"""Load bctts (DLL or .so) via ctypes and speak a test line in every voice: the two compiled in
(kal16, slt) and each .flitevox in a folder. Writes a WAV for each and prints its length, RMS and
timing; checks that pitch and pace change the speech, and that bad input fails cleanly.
Usage: python -u -I test_tts.py <path-to-library> <out_dir> [<voices_dir>]"""
import array, ctypes, glob, math, os, sys, threading, time, wave

TEXT = "Wingman here. Mining the Outer Drift, thirty four tonnes aboard."
OFFICER = "Aye. Laying in a course for Gilgal. Drive charging, ninety seconds."


def load(lib_path):
    lib = ctypes.CDLL(os.path.abspath(lib_path))
    lib.bctts_init.restype = ctypes.c_int
    lib.bctts_init.argtypes = [ctypes.c_char_p]
    lib.bctts_speak.restype = ctypes.c_int
    lib.bctts_speak.argtypes = [ctypes.c_int, ctypes.c_char_p, ctypes.c_float, ctypes.c_float,
                                ctypes.POINTER(ctypes.POINTER(ctypes.c_short)), ctypes.POINTER(ctypes.c_int)]
    lib.bctts_free.restype = None
    lib.bctts_free.argtypes = [ctypes.POINTER(ctypes.c_short)]
    lib.bctts_version.restype = ctypes.c_int
    lib.bctts_version.argtypes = []
    return lib


def speak(lib, voice, text, pitch=1.0, pace=1.0):
    buf = ctypes.POINTER(ctypes.c_short)()
    rate = ctypes.c_int(0)
    t0 = time.perf_counter()
    n = lib.bctts_speak(voice, text.encode("utf-8") if text is not None else None, pitch, pace,
                        ctypes.byref(buf), ctypes.byref(rate))
    dt = time.perf_counter() - t0
    if n <= 0:
        return None, rate.value, dt
    samples = array.array("h", ctypes.string_at(buf, n * 2))
    lib.bctts_free(buf)
    return samples, rate.value, dt


def measure(samples, rate):
    rms = math.sqrt(sum(s * s for s in samples) / len(samples))
    return len(samples) / rate, rms, max(abs(s) for s in samples)


def pitch(samples, rate):
    """The voice's median pitch in Hz (autocorrelation over the loudest, voiced frames, at 8 kHz):
    about 85 to 155 for a man's voice, 165 to 255 for a woman's."""
    step = max(1, rate // 8000)
    dr = rate / step   # (about 8 kHz)
    x = [sum(samples[i:i + step]) / step for i in range(0, len(samples) - step, step)]
    n, hop = int(dr * 0.04), int(dr * 0.02)
    frames = []
    for i in range(0, len(x) - n, hop):
        f = x[i:i + n]
        frames.append((sum(v * v for v in f), f))
    frames.sort(key=lambda t: -t[0])
    found = []
    for e, f in frames[:max(1, len(frames) * 2 // 5)]:
        best, lag = 0.0, 0
        for l in range(int(dr / 400), int(dr / 70) + 1):   # (70 to 400 Hz)
            a, b = f[:n - l], f[l:]
            num = sum(p * q for p, q in zip(a, b))
            den = math.sqrt(sum(p * p for p in a) * sum(q * q for q in b)) or 1.0
            if num / den > best:
                best, lag = num / den, l
        if best > 0.6:
            found.append(dr / lag)
    found.sort()
    return found[len(found) // 2] if found else 0.0


def write(path, samples, rate):
    with wave.open(path, "wb") as w:
        w.setnchannels(1); w.setsampwidth(2); w.setframerate(rate)
        w.writeframes(samples.tobytes())


def main():
    lib_path, out_dir = sys.argv[1], sys.argv[2]
    voices_dir = sys.argv[3] if len(sys.argv) > 3 else None
    os.makedirs(out_dir, exist_ok=True)
    lib = load(lib_path)
    print(f"library : {lib_path} ({os.path.getsize(lib_path)} bytes)")

    assert lib.bctts_version() == 2, "this interface"
    t0 = time.perf_counter()
    assert lib.bctts_init(None) == 1, "kal16 is voice 1"
    print(f"init    : {(time.perf_counter() - t0) * 1000:.1f} ms")
    assert lib.bctts_init(b"") == 1 and lib.bctts_init(b"kal16") == 1
    assert lib.bctts_init(b"slt") == 2, "slt is voice 2"
    voices = [("kal16", 1, TEXT), ("slt", 2, OFFICER)]
    for path in sorted(glob.glob(os.path.join(voices_dir, "*.flitevox"))) if voices_dir else []:
        t0 = time.perf_counter()
        v = lib.bctts_init(path.encode("utf-8"))
        dt = time.perf_counter() - t0
        assert v >= 3, f"{path} didn't load"
        assert lib.bctts_init(path.encode("utf-8")) == v, "the same file twice is the same voice"
        name = os.path.basename(path)[:-len(".flitevox")]
        print(f"load    : {name} as voice {v} in {dt * 1000:.0f} ms ({os.path.getsize(path)} bytes)")
        voices.append((name, v, OFFICER))

    ok = True
    for name, v, text in voices:
        best = None
        for _ in range(3):
            samples, rate, dt = speak(lib, v, text)
            assert samples is not None, f"{name} said nothing"
            best = dt if best is None else min(best, dt)
        dur, rms, peak = measure(samples, rate)
        f0 = pitch(samples, rate)
        write(os.path.join(out_dir, f"voice_{name}.wav"), samples, rate)
        good = rate == 16000 and 2.0 < dur < 9.0 and rms > 300
        ok &= good
        print(f"{name:7} : {len(samples)} @ {rate} Hz = {dur:.2f} s, rms {rms:.0f}, peak {peak}, "
              f"pitch {f0:.0f} Hz, synth {best * 1000:.0f} ms (RTF {best / dur:.3f}) {'ok' if good else 'LOOKS WRONG'}")

    # pitch and pace: a higher pitch is higher, a quicker pace is shorter
    s1, rate, _ = speak(lib, 2, OFFICER)
    hi, _, _ = speak(lib, 2, OFFICER, pitch=1.3)
    quick, _, _ = speak(lib, 2, OFFICER, pace=1.25)
    slow, _, _ = speak(lib, 2, OFFICER, pace=0.8)
    z1, zhi = pitch(s1, rate), pitch(hi, rate)
    print(f"pitch   : slt x1.0 {z1:.0f} Hz, x1.3 {zhi:.0f} Hz; pace x1.25 {len(quick) / rate:.2f} s, "
          f"x1.0 {len(s1) / rate:.2f} s, x0.8 {len(slow) / rate:.2f} s")
    assert zhi > z1 * 1.15, "a higher pitch"
    assert len(quick) < len(s1) < len(slow), "pace changes the length"
    again, _, _ = speak(lib, 2, OFFICER)
    assert len(again) == len(s1), "the pitch and pace are each call's own (not left on the voice)"

    # error/edge cases must not crash
    assert speak(lib, 1, "")[0] is None
    assert speak(lib, 1, None)[0] is None
    assert speak(lib, 0, TEXT)[0] is None and speak(lib, 99, TEXT)[0] is None, "no such voice"
    assert lib.bctts_init(b"no/such/voice.flitevox") == 0, "a missing file"
    # (a file that isn't a voice is another matter: Flite's loader trusts the file, and may hang
    # or crash on rubbish. The game checks a file's header and size before loading it; NOTES.md.)
    extra, _, _ = speak(lib, 2, "Café naïve — 123 km/h!")
    print(f"utf8    : {len(extra) if extra else 0} samples")

    # speak from a (single) worker thread, as the game will, in turn through the voices
    res = {}
    def worker():
        for i in range(20):
            name, v, text = voices[i % len(voices)]
            s, _, _ = speak(lib, v, text)
            res[name] = len(s) if s else 0
    th = threading.Thread(target=worker); th.start(); th.join()
    print("thread  : 20 calls,", ", ".join(f"{k} {v}" for k, v in res.items()))
    assert all(n > 0 for n in res.values())
    assert ok, "a voice looks wrong"
    print("OK", out_dir)


if __name__ == "__main__":
    main()
