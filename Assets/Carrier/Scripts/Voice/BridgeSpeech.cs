using System.Collections.Generic;
using System.Text.RegularExpressions;
using CarrierGame.Demo;
using UnityEngine;

namespace CarrierGame.Voice
{
    /// <summary>
    /// The bridge crew speaking back: each officer's reply (BridgeCrew.Replied) said in her own
    /// voice through the speech queue (SpeechQueue.Say with her slug: her stock clip, or the live
    /// voice), and her card on the HUD (OfficerCard) put up as she starts to say it, the line
    /// typed out in step with her voice and her face to suit the news (MoodFor).
    ///
    /// Where a reply shows (Route), so it is never shown twice:
    ///   - with the pause menu's "Bridge officers: shown" (HudSettings.ShowOfficers, and a HUD to
    ///     put her card on), on her card, and only there: BridgeCrew doesn't post it as text too.
    ///     With "Bridge crew voice: off", or no voice to say it here, her card goes up at once and
    ///     the line is typed at the card's own pace;
    ///   - with "Bridge officers: text only", as text (the notices and the comms line, as
    ///     BridgeCrew shows it), and said aloud if her voice is on.
    /// A line the speech queue drops as old news (waiting more than 12 s) is dropped from the
    /// card too, as the card drops one it can't show in time.
    /// </summary>
    public static class BridgeSpeech
    {
        /// <summary>What becomes of a reply: said aloud, put on her card, shown as text.</summary>
        public struct Ways
        {
            public bool voice, card, text;
            public override string ToString() => $"voice {voice}, card {card}, text {text}";
        }

        /// <summary>What becomes of a reply, given the pause menu's Bridge crew voice
        /// (`voiceOn`), Bridge officers (`officersShown`) and whether there's a HUD card to show
        /// it on (`hud`): on her card or as text, never both and never neither.</summary>
        public static Ways Route(bool voiceOn, bool officersShown, bool hud)
        {
            bool card = officersShown && hud;
            return new Ways { voice = voiceOn, card = card, text = !card };
        }

        /// <summary>Is a reply shown on her card now (and so not as text as well)?</summary>
        public static bool OnCard => hooked && Route(BridgeVoice.Enabled, HudSettings.ShowOfficers, OfficerCard.Instance != null).card;

        // ------------------------------------------------------------ her face

        // (her lines that are a fight: she's set on it)
        static readonly HashSet<string> Determined = new HashSet<string>
        {
            "ack_attack", "ack_defend", "done_target", "done_missiles", "done_maingun", "done_gunsfree", "done_comeabout",
            "done_approach", "done_wingattack",
        };
        // (her lines that are good news: arrived, landed, docked, the job done)
        static readonly HashSet<string> Pleased = new HashSet<string>
        {
            "done_goto", "done_dock", "done_undock", "done_land", "done_takeoff", "done_attack", "done_sold", "done_salvage",
            "done_wingreturn",
        };
        // (why she can't, when the reason is danger: under fire, enemies near, the ship hit)
        static readonly Regex Danger = new Regex(
            @"\b(?:under\s+fire|hostiles?|enem(?:y|ies)|destroyed|knocked\s+out|boarders?|boarding|tractor\s+beam|incoming|shields?\s+(?:are\s+|is\s+)?down)\b",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

        /// <summary>Her face for a reply: alarmed for an urgent one, or for "can't" with danger as
        /// the reason ("under fire", "hostiles nearby"); determined for an attack, a target or a
        /// salvo; smiling for an arrival or a job done ("We've arrived at Gilgal.", "Target
        /// destroyed."); calm for the rest. `key` is the reply's line (BridgeCrew.ReplyKey).</summary>
        public static Mood MoodFor(string key, string text, bool urgent)
        {
            if (urgent) return Mood.Alarmed;
            key = key ?? "";
            if (key.StartsWith("cant")) return Danger.IsMatch(text ?? "") ? Mood.Alarmed : Mood.Neutral;
            if (Determined.Contains(key)) return Mood.Determined;
            if (Pleased.Contains(key)) return Mood.Smile;
            return Mood.Neutral;
        }

        // ------------------------------------------------------------ the replies

        struct Line { public Station station; public string text; public Mood mood; }
        // the replies given to her voice, till each starts (her card goes up then) or is dropped
        static readonly List<Line> waiting = new List<Line>();
        static bool hooked;

        /// <summary>How many replies are waiting for her voice (for the tests).</summary>
        public static int Waiting => waiting.Count;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() { waiting.Clear(); hooked = false; }

        /// <summary>Listening to the crew and the speech queue (as the game starts; again does no harm).</summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        internal static void Hook()
        {
            BridgeCrew.Replied -= OnReplied;
            BridgeCrew.Replied += OnReplied;
            SpeechQueue.Speaking -= OnSpeaking;
            SpeechQueue.Speaking += OnSpeaking;
            SpeechQueue.Unsaid -= OnUnsaid;
            SpeechQueue.Unsaid += OnUnsaid;
            hooked = true;
        }

        /// <summary>An officer's reply: to her voice (her card follows as she starts it), or, with
        /// her voice off or none here to say it, straight onto her card.</summary>
        internal static void OnReplied(Station station, string text, bool urgent)
        {
            if (string.IsNullOrWhiteSpace(text)) return;
            text = text.Trim();
            var mood = MoodFor(BridgeCrew.ReplyKey, text, urgent);
            var o = Officer.For(station);
            if (BridgeVoice.Enabled && SpeechQueue.Say(o.slug, text, urgent))
            {
                waiting.Add(new Line { station = station, text = text, mood = mood });
                // (more than the queue would keep: the oldest gone)
                if (waiting.Count > 30) waiting.RemoveAt(0);
                return;
            }
            if (OnCard) OfficerCard.Show(station, text, mood);
        }

        /// <summary>The reply waiting for her voice with these words (taken off), if there is one.</summary>
        static bool Take(Station station, string text, out Mood mood)
        {
            mood = Mood.Neutral;
            int i = waiting.FindIndex(w => w.station == station && w.text == text);
            if (i < 0) return false;
            mood = waiting[i].mood;
            waiting.RemoveAt(i);
            return true;
        }

        /// <summary>A line starting to be spoken: an officer's card goes up, typed in step with her voice.</summary>
        internal static void OnSpeaking(string speaker, string text)
        {
            if (!Speakers.IsOfficer(speaker)) return;
            var o = Officer.Find(Speakers.Id(speaker));
            if (o == null) return;
            Take(o.station, text, out var mood);
            if (OnCard) OfficerCard.Show(o.station, text, mood, SpeechQueue.CurrentSeconds);
        }

        /// <summary>A line taken off unsaid: an officer's goes on her card now, at its own pace
        /// (unless it was old news).</summary>
        internal static void OnUnsaid(string speaker, string text, bool stale)
        {
            if (!Speakers.IsOfficer(speaker)) return;
            var o = Officer.Find(Speakers.Id(speaker));
            if (o == null || !Take(o.station, text, out var mood) || stale) return;
            if (OnCard) OfficerCard.Show(o.station, text, mood);
        }
    }
}
