using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading;
using CarrierGame.Demo;
using UnityEngine;

namespace CarrierGame.Voice
{
    /// <summary>
    /// The live voice, for lines with no stock clip (numbers, people's names, an LLM's own words),
    /// in each speaker's own voice (speakers.json):
    ///   - Windows and Linux: CMU Flite (BSD-style licence), built as a small native library
    ///     (Plugins/x86_64: bctts.dll, libbctts.so; Tools/Voice/flite) with two voices in it, the
    ///     wingman's kal16 and slt, and the other officers' loaded from their .flitevox files
    ///     (Speakers.FliteVoice; slt where one isn't there), each at the speaker's own pitch and
    ///     pace. It runs on a worker thread of its own, one line at a time, and the radio's sound
    ///     (the stock clips' band, a little grit, a squelch at each end) or the intercom's (a
    ///     chime, a wider band) is put on in C#: the samples are ready long before the line's
    ///     turn comes.
    ///   - The web: the browser's own speechSynthesis (CarrierSpeech.jslib), which adds nothing to
    ///     the download, with a voice for each speaker picked by name (WebVoices); it plays
    ///     outside the game's audio, so without the radio's or the intercom's sound.
    ///   - Anywhere else, or without the library: nothing (the line is shown, not said).
    /// </summary>
    public partial class SpeechQueue
    {
        enum Live { None, Waiting, Clip, Spoken }

#if UNITY_EDITOR_WIN || UNITY_EDITOR_LINUX || ((UNITY_STANDALONE_WIN || UNITY_STANDALONE_LINUX) && !UNITY_EDITOR)
        const string Lib = "bctts";
        [DllImport(Lib)] static extern int bctts_version();
        [DllImport(Lib)] static extern int bctts_init(byte[] voice);
        [DllImport(Lib)] static extern int bctts_speak(int voice, byte[] utf8, float pitch, float pace, out IntPtr samples, out int rate);
        [DllImport(Lib)] static extern void bctts_free(IntPtr p);

        /// <summary>The speech engine there to be used (false: no library, or it didn't start).</summary>
        public static bool LiveAvailable { get; private set; } = true;

        struct Job { public int ticket; public string text, flite; public float pitch, pace; public bool intercom; }

        // the worker: lines in, finished samples out
        static readonly BlockingCollection<Job> todo = new BlockingCollection<Job>();
        static readonly ConcurrentDictionary<int, (float[] samples, int rate)> made = new ConcurrentDictionary<int, (float[], int)>();
        static readonly ConcurrentDictionary<int, bool> failed = new ConcurrentDictionary<int, bool>();
        static Thread worker;
        static int nextTicket;
        // (Flite isn't re-entrant: the worker and SpeakNow take turns)
        static readonly object engine = new object();
        // tickets given up on (dropped or hushed) while being made: their samples aren't kept
        static readonly ConcurrentDictionary<int, bool> forgotten = new ConcurrentDictionary<int, bool>();
        // the library's number for each voice asked for (inside the engine's lock)
        static readonly Dictionary<string, int> numbers = new Dictionary<string, int>();
        static bool started;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetLive() { made.Clear(); failed.Clear(); forgotten.Clear(); }

        static byte[] Z(string s) => System.Text.Encoding.UTF8.GetBytes(s + "\0");

        /// <summary>The engine started (inside the engine's lock): false if the library isn't
        /// there or is the first one (whose calls were different), which is never called.</summary>
        static bool EngineStart()
        {
            if (started) return true;
            int version = bctts_version();   // (EntryPointNotFoundException: the first library, still loaded)
            if (version != 2) throw new EntryPointNotFoundException($"bctts_version is {version}, not 2");
            if (bctts_init(null) != 1) return false;
            started = true;
            return true;
        }

        /// <summary>The library's number for a voice (inside the engine's lock), loaded the first
        /// time: one that won't load is slt, and failing that kal16.</summary>
        static int VoiceNumber(string flite)
        {
            if (string.IsNullOrEmpty(flite)) return 1;
            if (numbers.TryGetValue(flite, out int n)) return n;
            n = bctts_init(Z(flite));
            if (n <= 0)
            {
                Debug.LogWarning($"[Voice] the voice {flite} didn't load: slt instead");
                n = bctts_init(Z("slt"));
            }
            if (n <= 0) n = 1;
            numbers[flite] = n;
            return n;
        }

        static short[] Synth(string flite, string text, float pitch, float pace, out int rate)
        {
            rate = 0;
            lock (engine)
            {
                if (!EngineStart()) return null;
                int n = bctts_speak(VoiceNumber(flite), Z(Speakable(text)), pitch, pace, out IntPtr p, out rate);
                if (n <= 0 || p == IntPtr.Zero) return null;
                var pcm = new short[n];
                Marshal.Copy(p, pcm, 0, n);
                bctts_free(p);
                return pcm;
            }
        }

        static void Work()
        {
            try { lock (engine) if (!EngineStart()) { LiveAvailable = false; return; } }
            catch (Exception e) { LiveAvailable = false; Debug.Log($"[Voice] no live voice: {e.GetType().Name} {e.Message}"); return; }
            foreach (var job in todo.GetConsumingEnumerable())
            {
                try
                {
                    if (forgotten.TryRemove(job.ticket, out _)) continue;
                    var pcm = Synth(job.flite, job.text, job.pitch, job.pace, out int rate);
                    if (pcm == null) { failed[job.ticket] = true; continue; }
                    var samples = job.intercom ? Intercom(pcm, rate) : Radio(pcm, rate, job.ticket);
                    if (forgotten.TryRemove(job.ticket, out _)) continue;
                    made[job.ticket] = (samples, rate);
                }
                catch (Exception) { failed[job.ticket] = true; }
            }
        }

        static int LiveSubmit(SpeakerVoice voice, string text)
        {
            if (!LiveAvailable || voice == null || string.IsNullOrWhiteSpace(text)) return -1;
            if (worker == null)
            {
                worker = new Thread(Work) { IsBackground = true, Name = "Speech queue voice" };
                worker.Start();
            }
            int ticket = Interlocked.Increment(ref nextTicket);
            // (which file: found here, on the main thread)
            todo.Add(new Job { ticket = ticket, text = text, flite = Speakers.FliteVoice(voice), pitch = voice.pitch, pace = voice.pace, intercom = voice.Intercom });
            return ticket;
        }

        Live LiveTake(Line w, out AudioClip clip)
        {
            clip = null;
            if (w.ticket < 0) return Live.None;
            if (made.TryRemove(w.ticket, out var m))
            {
                clip = AudioClip.Create(LiveClipName, m.samples.Length, 1, m.rate, false);
                clip.SetData(m.samples, 0);
                return Live.Clip;
            }
            if (failed.TryRemove(w.ticket, out _) || !LiveAvailable) return Live.None;
            return Live.Waiting;
        }

        static void LiveForget(int ticket)
        {
            if (ticket < 0) return;
            // (still being made: its samples dropped when they come)
            if (!made.TryRemove(ticket, out _) && !failed.TryRemove(ticket, out _)) forgotten[ticket] = true;
        }

        bool LiveBusy => false;
        void LiveStop() { }

        /// <summary>For the tests: a line spoken here and now in a speaker's voice ("wingman",
        /// "reyes"), with the radio's or the intercom's sound (null: no speech engine, or no such
        /// speaker). Not while the worker is speaking.</summary>
        public static float[] SpeakNow(string speaker, string text, out int rate)
        {
            rate = 0;
            var voice = Speakers.For(speaker);
            if (voice == null) { Debug.LogWarning($"[Voice] no voice for \"{speaker}\""); return null; }
            try
            {
                var pcm = Synth(Speakers.FliteVoice(voice), text, voice.pitch, voice.pace, out rate);
                if (pcm == null) { Debug.LogWarning("[Voice] the speech engine said nothing"); return null; }
                return voice.Intercom ? Intercom(pcm, rate) : Radio(pcm, rate);
            }
            catch (DllNotFoundException ex) { Debug.LogWarning($"[Voice] no speech engine: {ex.Message}"); return null; }
            catch (EntryPointNotFoundException ex) { Debug.LogWarning($"[Voice] the speech engine is the wrong one (an old one still loaded? restart Unity): {ex.Message}"); return null; }
        }

        /// <summary>For the tests: which voice the library uses for a speaker ("kal16", "slt", or a
        /// .flitevox file's path).</summary>
        public static string LiveVoiceOf(string speaker) => Speakers.FliteVoice(Speakers.For(speaker));
#elif UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")] static extern int CarrierSpeechSupported();
        [DllImport("__Internal")] static extern string CarrierSpeechVoices();
        [DllImport("__Internal")] static extern int CarrierSpeak(string text, float volume, string voice, float pitch, float rate);
        [DllImport("__Internal")] static extern int CarrierSpeaking();
        [DllImport("__Internal")] static extern void CarrierSpeakStop();

        public static bool LiveAvailable => CarrierSpeechSupported() == 1;

        static int LiveSubmit(SpeakerVoice voice, string text) => LiveAvailable && voice != null ? 0 : -1;

        Live LiveTake(Line w, out AudioClip clip)
        {
            clip = null;
            if (w.ticket < 0) return Live.None;
            // (the browser's list asked for each time: Chrome fills it in a little after the page opens)
            string name = WebVoices.Choose(WebVoices.Parse(CarrierSpeechVoices()), w.speaker);
            return CarrierSpeak(Speakable(w.text), SoundFX.Muted ? 0f : 0.9f, name ?? "", w.voice.webPitch, w.voice.webRate) == 1 ? Live.Spoken : Live.None;
        }

        static void LiveForget(int ticket) { }
        bool LiveBusy => CarrierSpeaking() == 1;
        void LiveStop() => CarrierSpeakStop();
        public static float[] SpeakNow(string speaker, string text, out int rate) { rate = 0; return null; }
        public static string LiveVoiceOf(string speaker) => null;
#else
        public static float[] SpeakNow(string speaker, string text, out int rate) { rate = 0; return null; }
        public static string LiveVoiceOf(string speaker) => null;
        public static bool LiveAvailable => false;
        static int LiveSubmit(SpeakerVoice voice, string text) => -1;
        Live LiveTake(Line w, out AudioClip clip) { clip = null; return Live.None; }
        static void LiveForget(int ticket) { }
        bool LiveBusy => false;
        void LiveStop() { }
#endif

        /// <summary>A line as the live voice should say it: what's written for reading made
        /// speakable ("34 t" is "34 tonnes", "1,200 cr" "1200 credits", "%" "percent").</summary>
        public static string Speakable(string text)
        {
            if (string.IsNullOrEmpty(text)) return "";
            string t = System.Text.RegularExpressions.Regex.Replace(text, @"(?<=\d),(?=\d{3}\b)", "");
            t = System.Text.RegularExpressions.Regex.Replace(t, @"(\d+(\.\d+)?)\s*t\b", "$1 tonnes");
            t = System.Text.RegularExpressions.Regex.Replace(t, @"(\d+(\.\d+)?)\s*cr\b", "$1 credits");
            t = System.Text.RegularExpressions.Regex.Replace(t, @"(\d+(\.\d+)?)\s*km\b", "$1 kilometres");
            t = t.Replace("%", " percent").Replace(";", ",").Replace("(", ", ").Replace(")", ", ").Replace("\"", "");
            t = System.Text.RegularExpressions.Regex.Replace(t, @"[<>\[\]|/*_#]", " ");
            return t;
        }

        /// <summary>The radio's sound on a line's samples, as the wingman's stock clips have it: a
        /// squelch of static, the voice band-limited (300 to 3300 Hz) and a little compressed, a
        /// squelch again.</summary>
        public static float[] Radio(short[] pcm, int rate, int seed = 0)
        {
            int pre = rate * 7 / 100, post = rate * 5 / 100;
            var o = new float[pre + pcm.Length + post];
            var rng = new System.Random(seed);
            for (int i = 0; i < pre; i++) o[i] = (float)(rng.NextDouble() * 2 - 1) * 0.06f;
            for (int i = 0; i < pcm.Length; i++) o[pre + i] = pcm[i] / 32768f;
            for (int i = 0; i < post; i++) o[pre + pcm.Length + i] = (float)(rng.NextDouble() * 2 - 1) * 0.05f;
            // band: two second-order high-passes at 300 Hz and two low-passes at 3300 Hz
            Biquad(o, rate, 300f, true);
            Biquad(o, rate, 300f, true);
            Biquad(o, rate, 3300f, false);
            Biquad(o, rate, 3300f, false);
            // a little compression, and the level the stock clips have
            float peak = 1e-4f;
            foreach (var v in o) peak = Mathf.Max(peak, Mathf.Abs(v));
            float gain = 2.2f / peak;
            for (int i = 0; i < o.Length; i++) o[i] = (float)Math.Tanh(o[i] * gain) * 0.9f;
            return o;
        }

        /// <summary>The intercom's sound on a line's samples, as the officers' stock clips have it:
        /// a light two-note chime (50 ms each, quiet), a moment's gap, the voice a little
        /// band-limited (200 to 5000 Hz: clearer than the radio, since she's on the bridge) and
        /// lightly compressed, and a moment's quiet after.</summary>
        public static float[] Intercom(short[] pcm, int rate)
        {
            int note = rate * 5 / 100, gap = rate * 3 / 100, pre = note * 2 + gap, post = rate * 4 / 100;
            var voice = new float[pcm.Length + post];
            for (int i = 0; i < pcm.Length; i++) voice[i] = pcm[i] / 32768f;
            Biquad(voice, rate, 200f, true);
            Biquad(voice, rate, 5000f, false);
            float peak = 1e-4f;
            foreach (var v in voice) peak = Mathf.Max(peak, Mathf.Abs(v));
            float gain = 1.4f / peak;
            var o = new float[pre + voice.Length];
            // the chime: C6 then E6, each with a raised-cosine envelope
            for (int k = 0; k < 2; k++)
            {
                double f = k == 0 ? 1046.5 : 1318.5;
                for (int i = 0; i < note; i++)
                {
                    double env = 0.5 - 0.5 * Math.Cos(2 * Math.PI * i / (note - 1));
                    o[k * note + i] = (float)(Math.Sin(2 * Math.PI * f * i / rate) * env * 0.16);
                }
            }
            for (int i = 0; i < voice.Length; i++) o[pre + i] = (float)Math.Tanh(voice[i] * gain) * 0.85f;
            return o;
        }

        static void Biquad(float[] x, int rate, float f, bool high)
        {
            // (RBJ's cookbook, Q = 0.707)
            double w = 2 * Math.PI * f / rate, cs = Math.Cos(w), a = Math.Sin(w) / (2 * 0.7071);
            double b0 = high ? (1 + cs) / 2 : (1 - cs) / 2, b1 = high ? -(1 + cs) : 1 - cs, b2 = b0;
            double a0 = 1 + a, a1 = -2 * cs, a2 = 1 - a;
            b0 /= a0; b1 /= a0; b2 /= a0; a1 /= a0; a2 /= a0;
            double x1 = 0, x2 = 0, y1 = 0, y2 = 0;
            for (int i = 0; i < x.Length; i++)
            {
                double y = b0 * x[i] + b1 * x1 + b2 * x2 - a1 * y1 - a2 * y2;
                x2 = x1; x1 = x[i]; y2 = y1; y1 = y;
                x[i] = (float)y;
            }
        }
    }
}
