using System;
using System.Collections.Generic;
using System.Linq;
using CarrierGame.Demo;
using UnityEngine;

namespace CarrierGame.Voice
{
    /// <summary>
    /// Everything said aloud in the player's game, one line after another, whoever says it: an AI
    /// wingman over the radio, and the bridge officers over the intercom (each in her own voice:
    /// speakers.json). One queue for them all, so no two voices talk over each other.
    ///   - Urgent lines (a missile inbound, the shields down) go to the front, after any urgent
    ///     ones already waiting; a line waiting more than 12 s is dropped (it's old news).
    ///   - A line with a stock clip (recorded ahead of time: Tools/Voice/render_stock.py, a
    ///     folder of them for each speaker) is played from it; anything else goes to the live
    ///     voice (SpeechQueue.Live: the game's small speech engine, or the browser's), which
    ///     starts on it at once, so it's ready by its turn.
    ///   - Nothing is said over the player while they hold push-to-talk.
    /// The wingman's lines come from the comms channel (what an AI wingman says there); anyone
    /// else's are given to Say. Each kind is turned on or off in the pause menu (Wingman voice,
    /// Bridge crew voice).
    /// </summary>
    public partial class SpeechQueue : MonoBehaviour
    {
        /// <summary>A line waiting longer than this is dropped (it's old news).</summary>
        public const float MaxWait = 12f;

        /// <summary>The game's queue (null: none yet, or in batch mode, or in a game that is itself an AI wingman).</summary>
        public static SpeechQueue Instance { get; private set; }

        /// <summary>A line starting to be spoken: who (as given to Say: "wingman:Fang", "reyes")
        /// and what. For the HUD's card, which shows while she talks.</summary>
        public static event Action<string, string> Speaking;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() { Instance = null; Speaking = null; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            // (not in a game that is itself an AI wingman: it would speak the other bots' lines)
            if (Instance != null || Application.isBatchMode || CoopBot.Enabled) return;
            var go = new GameObject("Speech queue");
            DontDestroyOnLoad(go);
            go.AddComponent<SpeechQueue>();
        }

        /// <summary>Say a line, in its speaker's voice, after those already waiting (an urgent
        /// one before any that aren't). The speaker is "wingman:&lt;name&gt;" for a wingman, an
        /// officer's slug ("reyes") for an officer. Nothing if there's no queue, the speaker's
        /// voice is turned off, or the speaker isn't known.</summary>
        public static void Say(string speaker, string text, bool urgent = false)
        {
            if (Instance != null) Instance.Add(speaker, text, urgent);
        }

        /// <summary>Who is speaking now (as given to Say; null: nobody).</summary>
        public static string CurrentSpeaker => Instance != null ? Instance.NowSpeaker : null;

        /// <summary>Is this speaker speaking now: an officer by her slug, a wingman as
        /// "wingman:&lt;name&gt;", or "wingman" for any wingman.</summary>
        public static bool IsSpeaking(string speaker)
        {
            string now = CurrentSpeaker;
            if (now == null || string.IsNullOrWhiteSpace(speaker) || Speakers.Id(now) != Speakers.Id(speaker)) return false;
            return Speakers.Id(speaker) != Speakers.Wingman || speaker.Trim().ToLowerInvariant() == Speakers.Wingman
                   || string.Equals(now.Trim(), speaker.Trim(), StringComparison.OrdinalIgnoreCase);
        }

        // ------------------------------------------------------------ the waiting lines

        /// <summary>A line waiting its turn.</summary>
        public class Line
        {
            public string speaker, text;
            public SpeakerVoice voice;
            public bool urgent;
            /// <summary>When it was said (Time.unscaledTime).</summary>
            public float at;
            /// <summary>Its stock clip (null: it's the live voice's).</summary>
            public AudioClip clip;
            /// <summary>The live voice's ticket for it (-1: none).</summary>
            public int ticket = -1;
        }

        /// <summary>The waiting lines, in the order they're said: the urgent ones first (in the
        /// order they came), then the rest (likewise). A line waiting longer than MaxWait goes.</summary>
        public class Lines
        {
            readonly List<Line> list = new List<Line>();
            public int Count => list.Count;
            public IEnumerable<Line> All => list;

            public void Add(Line line)
            {
                if (line == null) return;
                if (!line.urgent) { list.Add(line); return; }
                int i = 0;
                while (i < list.Count && list[i].urgent) i++;
                list.Insert(i, line);
            }

            /// <summary>The next to be said (null: none).</summary>
            public Line Peek() => list.Count > 0 ? list[0] : null;

            /// <summary>The next taken off (null: none).</summary>
            public Line Take()
            {
                var l = Peek();
                if (l != null) list.RemoveAt(0);
                return l;
            }

            /// <summary>The lines waiting longer than MaxWait at this time, taken off.</summary>
            public List<Line> DropOld(float now) => Remove(l => now - l.at > MaxWait);

            /// <summary>The lines that match, taken off.</summary>
            public List<Line> Remove(Func<Line, bool> which)
            {
                var gone = list.Where(which).ToList();
                if (gone.Count > 0) list.RemoveAll(l => which(l));
                return gone;
            }
        }

        readonly Lines queue = new Lines();
        AudioSource source;
        /// <summary>Spoken so far: from a stock clip, and by the live voice (for the tests).</summary>
        public int StockSpoken { get; private set; }
        public int LiveSpoken { get; private set; }
        /// <summary>The line being spoken now, and its speaker (null: none).</summary>
        public string NowLine { get; private set; }
        public string NowSpeaker { get; private set; }
        /// <summary>The lines waiting (for the tests).</summary>
        public int Waiting => queue.Count;
        float liveUntil;
        bool nowWingman;
        static readonly HashSet<string> unknown = new HashSet<string>();

        void Awake()
        {
            if (Instance == null) Instance = this;
            source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0f;
            source.volume = 0.9f;
            source.ignoreListenerPause = true;
        }

        void OnEnable() => CoopChat.Received += OnLine;
        void OnDisable() => CoopChat.Received -= OnLine;

        void OnDestroy()
        {
            LiveStop();
            foreach (var w in queue.All) LiveForget(w.ticket);
            if (Instance == this) Instance = null;
        }

        /// <summary>A line on the comms channel: spoken if an AI wingman (not this game) said it.</summary>
        void OnLine(CoopChat.Line line)
        {
            var c = CoopClient.Instance;
            if (c == null || line.from == c.MyId) return;
            var p = c.Players.FirstOrDefault(x => x != null && x.id == line.from);
            if (p == null || !(p.ai || CoopBot.IsBot(p))) return;
            // (its lines start with its name: "Wingman: holding position.")
            string text = line.text;
            if (line.name.Length > 0 && text.StartsWith(line.name + ":", StringComparison.OrdinalIgnoreCase)) text = text.Substring(line.name.Length + 1);
            if (WingmanVoice.ForReading(text)) return;
            Add(Speakers.Wingman + ":" + line.name, text);
        }

        /// <summary>Is this speaker's voice on (the pause menu's Wingman voice, or Bridge crew voice).</summary>
        static bool On(string speaker) => Speakers.Id(speaker) == Speakers.Wingman ? WingmanVoice.Enabled : BridgeVoice.Enabled;

        /// <summary>Say a line in this queue (SpeechQueue.Say is the game's own queue's).</summary>
        public void Add(string speaker, string text, bool urgent = false)
        {
            if (string.IsNullOrWhiteSpace(text) || string.IsNullOrWhiteSpace(speaker)) return;
            var voice = Speakers.For(speaker);
            if (voice == null)
            {
                if (unknown.Add(speaker)) Debug.LogWarning($"[Voice] no voice for the speaker \"{speaker}\" (Resources/Data/speakers.json)");
                return;
            }
            if (!On(speaker)) return;
            text = text.Trim();
            var clip = StockVoice.Clip(voice.folder, text);
            queue.Add(new Line
            {
                speaker = speaker, text = text, voice = voice, urgent = urgent, at = Time.unscaledTime, clip = clip,
                // (no stock clip: the live voice starts on it now, so it's ready by its turn)
                ticket = clip == null ? LiveSubmit(voice, text) : -1,
            });
        }

        void Play(AudioClip clip)
        {
            var old = source.clip;
            source.volume = SoundFX.Muted ? 0f : 0.9f;
            source.clip = clip;
            source.Play();
            // (a live line's clip was made for it: gone once another plays)
            if (old != null && old != clip && old.name == LiveClipName) Destroy(old);
        }

        const string LiveClipName = "speech live";

        /// <summary>Everything stopped and the queue cleared.</summary>
        public void Hush() => Hush(wingman: true, bridge: true);

        /// <summary>The wingman's lines, or the officers', stopped and dropped (its voice turned off).</summary>
        public void Hush(bool wingman, bool bridge)
        {
            foreach (var w in queue.Remove(l => Speakers.Id(l.speaker) == Speakers.Wingman ? wingman : bridge)) LiveForget(w.ticket);
            if (NowSpeaker != null && (nowWingman ? wingman : bridge))
            {
                if (source != null) source.Stop();
                LiveStop();
                NowSpeaker = null;
                NowLine = null;
            }
        }

        void Started(Line w)
        {
            NowSpeaker = w.speaker;
            NowLine = w.text;
            nowWingman = Speakers.Id(w.speaker) == Speakers.Wingman;
            try { Speaking?.Invoke(w.speaker, w.text); }
            catch (Exception e) { Debug.LogException(e); }
        }

        void Update()
        {
            // (lines waiting too long dropped, whatever is speaking)
            foreach (var w in queue.DropOld(Time.unscaledTime)) LiveForget(w.ticket);
            if (LiveBusy)
            {
                // (the browser's voice muted with the game, and given up on if it never says it's done)
                if (SoundFX.Muted || Time.unscaledTime > liveUntil) LiveStop();
                return;
            }
            if (source.isPlaying) return;
            NowSpeaker = null;
            NowLine = null;
            // (not over the player while they're talking)
            if (VoiceInput.Now == VoiceInput.State.Listening) return;
            while (queue.Count > 0)
            {
                var w = queue.Peek();
                if (w.clip != null)
                {
                    queue.Take();
                    Play(w.clip);
                    StockSpoken++;
                    Started(w);
                    return;
                }
                switch (LiveTake(w, out var live))
                {
                    case Live.Waiting: return;   // (still being made: a moment)
                    case Live.Clip: queue.Take(); Play(live); LiveSpoken++; Started(w); return;
                    case Live.Spoken: queue.Take(); LiveSpoken++; Started(w); liveUntil = Time.unscaledTime + 3f + 0.12f * w.text.Length; return;
                    default: queue.Take(); continue;   // (no live voice here: shown, not said)
                }
            }
        }
    }
}
