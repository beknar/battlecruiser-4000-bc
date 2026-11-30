# bctts: CMU Flite TTS as a small native library, with more than one voice

## Sources and tools
- Flite: https://github.com/festvox/flite, tag `v2.2` (the only release tag), commit
  `e9e2e37c329dbe98bfeb27a1828ef9a71fa84f88` (2020-08-12). Flite source files are unmodified.
- Voices compiled in: `cmu_us_kal16` (male diphone, 16 kHz: the wingman's) and `cmu_us_slt`
  (female clustergen, 16 kHz: an officer's). Front end `lang/usenglish`, lexicon `lang/cmulex`.
- Voices loaded at run time: four female CMU ARCTIC clustergen voices, `.flitevox` files in
  `voices/` (Git LFS), beside the players as `flite-voices` (see **The voice files**).
- zig 0.14.1 for Windows x86_64:
  https://ziglang.org/download/0.14.1/zig-x86_64-windows-0.14.1.zip
  sha256 `554f5378228923ffd558eac35e21af020c73789d87afeabf4bfd16f2e6feed2c` (matches ziglang.org/download/index.json).
  Unpacked into `scratchpad\flite\tools\zig2\` (see Problems, 5). Nothing was installed system-wide.
- Linux: gcc 13.3.0 (Ubuntu 24.04), in WSL on the laptop.

## Files
| file | purpose |
|---|---|
| bctts.c | the wrapper (4 exported functions) |
| sources.sh | Flite source list, include dirs and defines, used by both build scripts |
| build_win.sh | Windows DLL build with `zig cc -target x86_64-windows-gnu` |
| build_linux.sh | Linux .so build with gcc (set `CC=...` to use another compiler) |
| glibc_compat.h | included first in every file of the Linux build: pins `exp`, `log` and `pow` to their old glibc symbol versions |
| test_tts.py | ctypes test that works with either library. It speaks a line in every voice, writes a WAV of each and prints its length, RMS, pitch and timing. |
| voices/ | the `.flitevox` voices and their licence (`LICENSE.txt`) |

Neither build uses autoconf or a config header. Both compile the same 103 Flite .c files plus bctts.c in one pass:
- `src/{audio,cg,hrg,lexicon,regex,speech,stats,synth,utils,wavesynth}`
- `lang/usenglish`, `lang/cmulex`, `lang/cmu_us_kal16` and `lang/cmu_us_slt`

The build uses `-DCST_AUDIO_NONE -DCST_NO_SOCKETS`, `au_none.c`, `cst_mmap_none.c` and `cst_file_stdio.c`. So there is no audio device code, no sockets and no mmap.

## Build commands
The scripts split their object list on spaces, so no path may have one (copy bctts.c and the
scripts out of `My project` first). Windows, run in Git Bash on the laptop from `scratchpad/flite`:
```
sh out10/build_win.sh "$PWD/tools/zig2/zig-x86_64-windows-0.14.1/zig.exe" src/flite out10/bctts.c build10
```
This runs, for each source file:
`zig cc -target x86_64-windows-gnu -O2 -ffunction-sections -fdata-sections -w -DCST_AUDIO_NONE -DCST_NO_SOCKETS -Iinclude -Isrc/audio -Isrc/regex -Ilang/usenglish -Ilang/cmulex -Ilang/cmu_us_kal16 -Ilang/cmu_us_slt -c X.c -o X.o`

The link step is:
`zig cc -target x86_64-windows-gnu -shared -o bctts.dll *.o -Wl,--gc-sections -s`

zig caches are kept in `build10/zig-cache-*` through ZIG_GLOBAL_CACHE_DIR and ZIG_LOCAL_CACHE_DIR. A build takes about 45 s.

Linux, run in WSL from the same folder (`/mnt/c/.../scratchpad/flite`):
```
sh out10/build_linux.sh src/flite out10/bctts.c build10_linux
```
This runs, for each source file:
`gcc -O2 -fPIC -fvisibility=hidden -ffunction-sections -fdata-sections -w -DCST_AUDIO_NONE -DCST_NO_SOCKETS -include glibc_compat.h <same -I> -c`

The link step is:
`gcc -shared -o libbctts.so *.o -Wl,--gc-sections -Wl,-soname,libbctts.so -s -lm`

A build takes about 25 s with 4 jobs.

Tests:
```
python -u -I out10/test_tts.py build10/bctts.dll test10_win <worktree>/Tools/Voice/flite/voices         # Windows
python3 -u -I out10/test_tts.py /tmp/bc10/libbctts.so /tmp/bc10/out /tmp/bc10                          # WSL (voices copied to /tmp)
```

## API (C ABI)
```c
int  bctts_init(const char *voice);           // the voice's number (1 or more), 0 = fail
int  bctts_speak(int voice, const char *utf8, float pitch, float pace,
                 short **out_samples, int *out_rate);   // n samples, 0 = fail
void bctts_free(short *p);                    // free the buffer from bctts_speak
int  bctts_version(void);                     // 2 (this interface)
```
- The voices: 1 is `kal16` (`bctts_init(NULL)`, `""` or `"kal16"`), 2 is `slt`
  (`bctts_init("slt")`), and 3 and up are `.flitevox` files (`bctts_init(path)`, loaded the first
  time; the same path again gives the same number; up to 16 voices in all).
- `pitch` multiplies the voice's own pitch (Flite's `f0_shift`), and `pace` its speed (Flite's
  `duration_stretch` is divided by it); 1 is the voice as it is, and 0 or less counts as 1. They
  are set for each call, so one call's pitch isn't left on the voice for the next.
- The output is mono 16-bit PCM. `*out_rate` is 16000 for all these voices.
- `bctts_speak` starts the library itself if needed. It returns 0 for NULL or empty text, or a
  voice number that isn't one.
- Flite's `cst_error()` normally calls `exit()`. The wrapper sets `cst_errjmp` and uses `setjmp`, so an internal Flite error makes the call return 0 and does not kill the game. A little memory may leak in that case.
- **Flite's voice loader trusts the file.** A missing file returns 0, but a file that isn't a
  voice (or is cut short) may hang it or crash it: in testing, a header followed by rubbish
  hung. So the game hands it only a whole file with the voice's header
  (`Speakers.IsVoiceFile`: over 1 MB, starting `CMU_FLITE_CG_VOXDATA`, so not Git LFS's pointer).
- `bctts_version` is new. The first library (kal16 only) had `int bctts_init(void)` and
  `bctts_speak(utf8, out, rate)`: calling it with the new arguments would crash. The game asks
  `bctts_version` first and doesn't use a library without it. That matters in the editor,
  which keeps a native plugin loaded until it restarts: after pulling this, restart Unity.
- The library is not re-entrant, because Flite uses globals. Calls from one worker thread are fine. The test runs 20 calls, through all the voices, on a Python worker thread. Do not call it from two threads at the same time.
- C# binding (SpeechQueue.Live.cs): `[DllImport("bctts")] static extern int bctts_speak(int voice, byte[] utf8z, float pitch, float pace, out IntPtr samples, out int rate);`. Pass the NUL-terminated UTF-8 bytes, copy the samples with `Marshal.Copy` into a `short[]`, then call `bctts_free`.
- On Windows a voice's path goes to `fopen` as it is, so a path with letters outside the
  system's code page won't open (the voice is then slt). Players kept in such a folder would
  hear slt for every officer.

## The voice files
From http://www.festvox.org/flite/packed/flite-2.1/voices/ (Flite's loadable voices, its
`make get_voices`), unmodified:

| voice | speaker (festvox.org/cmu_arctic) | bytes | sha256 | median pitch |
|---|---|---|---|---|
| cmu_us_slt (compiled in) | US female | (in the library) | | 163 Hz |
| cmu_us_ljm | US female | 5,688,553 | `90b1c8b507912db357084e33ba8f83f015ae0268bb59fdd0a6298d1110fe23d2` | 200 Hz |
| cmu_us_eey | US female | 6,092,398 | `875a9a6f7f3a746549138d5817bb49419ac1290a7023b014114f88bc68f0cab9` | 195 Hz |
| cmu_us_axb | Indian English female | 7,260,569 | `6d96bbf4e8ec686ee57d8cf6311ae6269d73c0a9e4fe52180468cfa1892b17ce` | 222 Hz |
| cmu_us_slp | Indian English, listed as male | 7,280,743 | `d5022f507d513b3dd78705f8e747015a4c933fdbd872f1c3057a5a9915b145d3` | 211 Hz |

For comparison the male kal16 measures 95 Hz. The pitch is test_tts.py's estimate
(autocorrelation over the loudest voiced frames); a man's voice is about 85–155 Hz, a woman's
165–255 Hz.
- **Why these four:** the female ARCTIC voices are clb, slt, ljm, lnh, eey and axb (festvox's
  list), and the plan named slp as one too. clb (12.5 MB) and lnh (11.9 MB) are twice the size
  of the others: any four of the six that are listed as female come to 31–34 MB, over the
  30 MB budget before slt is counted. slp is listed as male on festvox.org, but its voice
  measures 211 Hz, plainly a woman's, so it was taken instead of lnh. If it sounds wrong in the
  game, `cmu_us_lnh.flitevox` (sha256 `d3fb6b1c4f781fc5c9b1ea5efdc8c46c1ce5e74cf349cd78c1fae3c0e19d7c9f`,
  measured 178 Hz) swaps in for it: Kahale's `flite` in `Resources/Data/speakers.json`.
- All six candidates were spoken through test_tts.py: every one gave speech of the right length
  and level (clb 178 Hz, lnh 178 Hz).
- **Licence:** `voices/LICENSE.txt` (the CMU ARCTIC databases' licence, BSD-style, free for any
  use). The additional databases (ljm, eey, axb, slp) ship no licence file of their own (their
  archives on festvox.org hold only the recordings and prompts); their voices are distributed by
  CMU with Flite, under Flite's licence. `ThirdPartyNotices` puts Flite's licence and this one
  together beside the Windows and Linux players as `THIRD_PARTY_FLITE.txt`, and the voices in
  `flite-voices`.
- Loading a voice takes 20–45 ms (a few MB read), on the worker thread, the first time its
  officer speaks. With all four loaded the process grew by about 50 MB (maxrss, WSL).

## Exports and dependencies
**bctts.dll** (PE32+, x86-64, checked with pe_info.py):
- Exports: `bctts_free`, `bctts_init`, `bctts_speak` and `bctts_version`. There are also three harmless Flite data symbols: `flite_lang_list`, `flite_lang_list_length` and `flite_voice_list`. `flite.h` marks them `__declspec(dllexport)` under `WIN32`, which windows.h always defines (see Problems).
- Imports: `KERNEL32.dll` and the Universal CRT API sets `api-ms-win-crt-{convert,heap,math,private,runtime,stdio,string,utility}-l1-1-0.dll` (math is new: the clustergen voices' `exp`, `log` and `pow`). The UCRT is part of Windows 10 and 11, and Windows 7/8.1 get it through Windows Update KB2999226.
- No mingw runtime DLL is needed (no libgcc_s, libwinpthread or msvcrt). zig links the mingw-w64 startup code and compiler-rt statically.

**libbctts.so** (ELF x86-64, stripped):
- Dynamic exports: only `bctts_free`, `bctts_init`, `bctts_speak` and `bctts_version`, because of `-fvisibility=hidden` (checked with `nm -D --defined-only`).
- NEEDED: `libm.so.6` and `libc.so.6`. The newest symbol version it requires is GLIBC_2.14 (`glibc_compat.h`: without it, 2.29), so it works on any reasonably modern distro.

## Sizes
| file | bytes | before (kal16 only) | sha256 |
|---|---|---|---|
| bctts.dll | 7,831,040 (7.5 MiB) | 4,729,856 | `e8e581e4dce975f0329ebce533a28ec36edf4d8d730c6e0715ba3d9762323813` |
| libbctts.so | 9,009,768 (8.6 MiB) | 4,848,104 | `22e38c3693bb7082f1d55d779a56c013cbf5553360bef13c6b2283f66b02b8e7` |
| the four .flitevox | 26,322,263 (25.1 MiB) | | |

- **Added to a Windows player:** 3,101,184 + 26,322,263 = 29,423,447 bytes (29.4 MB, 28.1 MiB).
- **Added to a Linux player:** 4,161,664 + 26,322,263 = 30,483,927 bytes (30.5 MB, 29.1 MiB). The
  .so is bigger than the DLL mostly by its relocations (`.rela.dyn`, 1.1 MB, for the voices'
  pointer tables); packing them (`-z pack-relative-relocs`) would need glibc 2.36.
- The web build has none of it.
- slt adds 3.1 MB (Windows) and 4.2 MB (Linux): its parameter tables (the `.flitevox` of the
  same voice is 11 MB). Most of the rest is kal16's LPC/residual tables and the cmulex lexicon.

## Test results
Text: "Wingman here. Mining the Outer Drift, thirty four tonnes aboard." for kal16, and
"Aye. Laying in a course for Gilgal. Drive charging, ninety seconds." for the others. Windows
(laptop, bctts.dll) and Linux (WSL, libbctts.so) gave the same lengths:

| voice | samples @ 16 kHz | length | RMS / peak | pitch | synth (Windows) |
|---|---|---|---|---|---|
| kal16 | 66,431 | 4.15 s | 1160 / 9661 | 95 Hz | 1–2 ms |
| slt | 72,640 | 4.54 s | 4795 / 17625 | 163 Hz | 36–42 ms (RTF 0.009) |
| cmu_us_axb | 77,920 | 4.87 s | 2587 / 14855 | 222 Hz | 52–58 ms (RTF 0.012) |
| cmu_us_eey | 69,840 | 4.37 s | 4557 / 16865 | 195 Hz | 46–55 ms |
| cmu_us_ljm | 66,000 | 4.12 s | 4026 / 15496 | 200 Hz | 43–67 ms |
| cmu_us_slp | 86,400 | 5.40 s | 4405 / 20656 | 211 Hz | 57–70 ms |

- kal16's WAV is byte-identical to the first library's (sha256 14f9ef4c…7772): the wingman sounds
  as before. The clustergen voices differ by a few RMS between runs (their excitation has noise in
  it) and between Windows and Linux.
- Pitch and pace: slt at pitch 1.3 measures 216 Hz (163 at 1.0); at pace 1.25, 0.8 and 1.0 it
  is 3.63 s, 5.67 s and 4.54 s long; and a call after those is 4.54 s again.
- The test also covered:
  - empty and NULL text, voice 0 and voice 99, which return 0;
  - a missing voice file, which returns 0;
  - a UTF-8 string with accents, an em dash and numbers, which gave 55,360 samples (slt);
  - 20 calls on a worker thread, through all six voices.
- Loading the four voices took 20–45 ms each from a local disk; from `/mnt/e` in WSL (9P) it
  took about 2 s each, which is WSL's file sharing, not the library.

## Problems hit
1. **`c99_snprintf` undefined (Windows link).** Under `_WIN32`, `include/cst_file.h` defines `c99_snprintf` and `c99_vsnprintf` as plain `__inline` functions, which is an MSVC idiom. Under C99 inline rules clang emits no out-of-line copy, so the link failed. The fix is in bctts.c, inside `#ifdef _WIN32`: two `extern` declarations make that file emit the single external definition. Flite itself was not modified.
2. **Extra DLL exports.** `flite.h` defines `GLOBALVARDEF __declspec(dllexport)` under `WIN32`. `-UWIN32` does not help, because mingw's `minwindef.h` (pulled in through windows.h) defines it again. A .def file only adds exports, and zig's linker rejects `--exclude-symbols`. These three exports are data symbols and do no harm. Removing them would mean patching flite.h.
3. zig has no objdump, so the PE exports and imports were checked with the small `pe_info.py` parser instead.
4. Neither library was loaded in Unity, as instructed. Only Python ctypes tests were run.
5. **zig's own library had lost files.** The `tools/zig` unpacked for the first build was missing
   zig's `lib/std/**/*test*.zig` files (something cleaned them), so compiler_rt and libubsan
   wouldn't build ("sub-compilation of compiler_rt failed"). The same zip (sha256 checked)
   unpacked again into `tools/zig2` works.
6. **glibc 2.29.** The clustergen code calls `exp`, `log` and `pow`, which glibc versioned anew
   in 2.29, so the first Linux build needed 2.29. `glibc_compat.h` (`.symver` to the
   GLIBC_2.2.5 versions) brings it back to 2.14.
7. **Flite's loader and a bad file** (above): a test that fed it rubbish hung, so the test
   doesn't, and the game checks a file before handing it over.

The built libraries are in `Assets/Carrier/Plugins/x86_64` (bctts.dll, libbctts.so), with Flite's licence beside them as FLITE_LICENSE.txt; a build step (Editor/ThirdPartyNotices.cs) puts it, with `voices/LICENSE.txt`, beside the Windows and Linux players as THIRD_PARTY_FLITE.txt, and the voices in `flite-voices`.
