using System.Collections.Generic;
using CarrierGame.Voice;
using UnityEngine;

namespace CarrierGame.Demo
{
    /// <summary>
    /// The AI wingman's voice, in the player's game: every line an AI wingman says on the comms
    /// channel is spoken over the radio by the speech queue (SpeechQueue, which the bridge
    /// officers share, so no two voices talk over each other).
    ///   - Stock phrases: a line it always says the same way (its personality's lines, its fixed
    ///     replies, those naming a place) was recorded ahead of time (Tools/Voice/render_stock.py,
    ///     Resources/WingmanVoice/index.json) and is played from its clip.
    ///   - Anything else (numbers, people's names, an LLM's own words) goes to the live voice
    ///     (SpeechQueue.Live: the game's small speech engine, or the browser's), when there is one.
    /// The clean text is spoken, not the jammed text shown. Turned on or off in the pause menu
    /// (Wingman voice), and kept; on by default.
    /// </summary>
    public static class WingmanVoice
    {
        const string PrefKey = "voice.wingman";
        public const string Folder = "WingmanVoice";

        /// <summary>The wingman's voice on (the pause menu's setting, kept; on unless turned off).</summary>
        public static bool Enabled
        {
            get => PlayerPrefs.GetInt(PrefKey, 1) == 1;
            set
            {
                PlayerPrefs.SetInt(PrefKey, value ? 1 : 0);
                PlayerPrefs.Save();
                if (!value && SpeechQueue.Instance != null) SpeechQueue.Instance.Hush(wingman: true, bridge: false);
            }
        }

        public static string MenuLine => Enabled ? "Wingman voice: on" : "Wingman voice: off";

        /// <summary>The stock phrases: each line as matched (Key) to its clip's name.</summary>
        public static IReadOnlyDictionary<string, string> Stock => StockVoice.Index(Folder);

        /// <summary>A line as it's matched to a clip: lower case, apostrophes dropped, anything
        /// but letters and digits a space, spaces single (render_stock.py's key()).</summary>
        public static string Key(string text) => StockVoice.Key(text);

        /// <summary>The stock clip for a line (null: none; it's for the live voice).</summary>
        public static AudioClip StockClip(string text) => StockVoice.Clip(Folder, text);

        /// <summary>A line written to be read, not heard: a list of orders ("follow me / hold",
        /// "warp to &lt;place&gt;"), as help and the greeting are.</summary>
        public static bool ForReading(string text) =>
            text != null && (text.Contains(" / ") || text.Contains("<") || text.Contains("[") || text.Contains("|"));
    }
}
