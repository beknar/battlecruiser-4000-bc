/* bctts.c - minimal C ABI wrapper around CMU Flite, with more than one voice.
 *
 *   int  bctts_init(const char *voice);   the voice's number (1 or more), 0 = fail
 *   int  bctts_speak(int voice, const char *utf8, float pitch, float pace,
 *                    short **out, int *rate);   sample count, 0 = fail
 *   void bctts_free(short *p);
 *   int  bctts_version(void);             2 (this interface)
 *
 * The voices:
 *   1  cmu_us_kal16 (male diphone, compiled in): bctts_init(NULL), "" or "kal16"
 *   2  cmu_us_slt   (female clustergen, compiled in): bctts_init("slt")
 *   3+ a .flitevox file (a clustergen voice, loaded at run time): bctts_init(path);
 *      the same path again gives the same number.
 * pitch multiplies the voice's own pitch (Flite's f0_shift; 1 = as it is) and pace its speed
 * (1 = as it is, 1.1 a tenth quicker: Flite's duration_stretch is divided by it). 0 or less is 1.
 *
 * Output is mono signed 16-bit PCM at *rate Hz (16000 for all of these voices).
 * Not re-entrant: call from one thread at a time (Flite keeps some global state, e.g. the error
 * jump buffer, and the pitch and pace are set on the voice for each call).
 */
#include <stdlib.h>
#include <string.h>
#include <setjmp.h>
#include "flite.h"

#if defined(_WIN32)
#  define BCTTS_API __declspec(dllexport)
/* Flite's cst_file.h defines c99_snprintf/c99_vsnprintf as plain __inline
   functions on _WIN32 (an MSVC idiom). Under C99 inline rules clang/gcc emit
   no out-of-line copy, so provide the one external definition here. */
extern int c99_vsnprintf(char *str, size_t size, const char *format, va_list ap);
extern int c99_snprintf(char *str, size_t size, const char *format, ...);
#else
#  define BCTTS_API __attribute__((visibility("default")))
#endif

cst_voice *register_cmu_us_kal16(const char *voxdir);
cst_voice *register_cmu_us_slt(const char *voxdir);
void usenglish_init(cst_voice *v);
cst_lexicon *cmulex_init(void);

#define MAX_VOICES 16
static cst_voice *g_voice[MAX_VOICES];
static float g_stretch[MAX_VOICES];   /* each voice's own duration_stretch */
static char *g_path[MAX_VOICES];      /* a loaded voice's file (NULL: compiled in) */
static int g_count = 0;
static int g_started = 0;

static int add_voice(cst_voice *v, const char *path)
{
    if (!v || g_count >= MAX_VOICES) return 0;
    g_voice[g_count] = v;
    g_stretch[g_count] = flite_get_param_float(v->features, "duration_stretch", 1.0f);
    g_path[g_count] = path ? strdup(path) : NULL;
    return ++g_count;
}

static int start(void)
{
    if (g_started) return g_count >= 2;
    g_started = 1;
    flite_init();
    /* (a .flitevox voice names its language: these are the front end and lexicon there are) */
    flite_add_lang("eng", usenglish_init, cmulex_init);
    flite_add_lang("usenglish", usenglish_init, cmulex_init);
    add_voice(register_cmu_us_kal16(NULL), NULL);   /* 1 */
    add_voice(register_cmu_us_slt(NULL), NULL);     /* 2 */
    return g_count >= 2;
}

BCTTS_API int bctts_init(const char *voice)
{
    jmp_buf jb;
    cst_voice *volatile v = NULL;
    int i;

    if (!start()) return 0;
    if (!voice || !*voice || !strcmp(voice, "kal16") || !strcmp(voice, "cmu_us_kal16")) return 1;
    if (!strcmp(voice, "slt") || !strcmp(voice, "cmu_us_slt")) return 2;
    for (i = 2; i < g_count; i++)
        if (g_path[i] && !strcmp(g_path[i], voice)) return i + 1;
    if (g_count >= MAX_VOICES) return 0;

    /* (a file that isn't a voice, or is cut short, mustn't take the game down: see bctts_speak) */
    cst_errjmp = &jb;
    if (setjmp(jb) != 0) {
        cst_errjmp = NULL;
        return 0;
    }
    v = flite_voice_load(voice);
    cst_errjmp = NULL;
    return v ? add_voice(v, voice) : 0;
}

BCTTS_API int bctts_speak(int voice, const char *utf8, float pitch, float pace,
                          short **out_samples, int *out_rate)
{
    jmp_buf jb;
    cst_wave *volatile w = NULL;
    cst_voice *v;
    short *buf;
    int n;

    if (out_samples) *out_samples = NULL;
    if (out_rate) *out_rate = 0;
    if (!utf8 || !out_samples || !*utf8 || !start()) return 0;
    if (voice < 1 || voice > g_count) return 0;
    v = g_voice[voice - 1];
    if (pitch <= 0.0f) pitch = 1.0f;
    if (pace <= 0.0f) pace = 1.0f;
    flite_feat_set_float(v->features, "f0_shift", pitch);
    flite_feat_set_float(v->features, "duration_stretch", g_stretch[voice - 1] / pace);

    /* Flite's cst_error() calls exit() unless cst_errjmp is set; never let
       it take the host process down. (On error some memory may leak.) */
    cst_errjmp = &jb;
    if (setjmp(jb) != 0) {
        cst_errjmp = NULL;
        return 0;
    }
    w = flite_text_to_wave(utf8, v);
    cst_errjmp = NULL;

    if (!w) return 0;
    n = cst_wave_num_samples(w);
    if (n <= 0 || cst_wave_num_channels(w) != 1 || !w->samples) {
        delete_wave(w);
        return 0;
    }
    buf = (short *)malloc((size_t)n * sizeof(short));
    if (!buf) { delete_wave(w); return 0; }
    memcpy(buf, w->samples, (size_t)n * sizeof(short));
    *out_samples = buf;
    if (out_rate) *out_rate = cst_wave_sample_rate(w);
    delete_wave(w);
    return n;
}

BCTTS_API void bctts_free(short *p)
{
    free(p);
}

/* 2: this interface (voices by number, pitch and pace). The first library had no bctts_version,
   and its bctts_init and bctts_speak took other arguments: the game asks first, so an old
   library still loaded (the editor keeps a plugin until it restarts) is never called wrongly. */
BCTTS_API int bctts_version(void)
{
    return 2;
}
