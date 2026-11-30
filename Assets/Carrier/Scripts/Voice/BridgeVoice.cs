using System.Collections.Generic;
using CarrierGame.Demo;
using UnityEngine;

namespace CarrierGame.Voice
{
    /// <summary>
    /// The bridge officers' voices: each officer speaks her replies in a voice of her own
    /// (speakers.json), over the bridge's intercom rather than the radio, through the speech
    /// queue (SpeechQueue.Say with her slug). Her fixed replies are recorded ahead of time
    /// (Tools/Voice/render_stock.py, Resources/BridgeVoice/&lt;slug&gt;/index.json), anything else
    /// is said by the live voice. Turned on or off in the pause menu (Bridge crew voice), and
    /// kept; on by default. When it's off the replies still show as text.
    /// </summary>
    public static class BridgeVoice
    {
        const string PrefKey = "voice.bridge";
        /// <summary>The officers' stock clips: a folder each under this, named by her slug.</summary>
        public const string Folder = "BridgeVoice";

        /// <summary>The bridge crew's voices on (the pause menu's setting, kept; on unless turned off).</summary>
        public static bool Enabled
        {
            get => PlayerPrefs.GetInt(PrefKey, 1) == 1;
            set
            {
                PlayerPrefs.SetInt(PrefKey, value ? 1 : 0);
                PlayerPrefs.Save();
                if (!value && SpeechQueue.Instance != null) SpeechQueue.Instance.Hush(wingman: false, bridge: true);
            }
        }

        public static string MenuLine => Enabled ? "Bridge crew voice: on" : "Bridge crew voice: off";
    }

    /// <summary>The stock clips: lines recorded ahead of time (Tools/Voice/render_stock.py), a
    /// folder of them under Resources for each speaker, with an index.json from each line (as
    /// it's matched: Key) to its clip.</summary>
    public static class StockVoice
    {
        [System.Serializable] class Entry { public string key, clip, text; }
        [System.Serializable] class IndexFile { public string note, voice; public Entry[] clips; }
        static readonly Dictionary<string, Dictionary<string, string>> indexes = new Dictionary<string, Dictionary<string, string>>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => indexes.Clear();

        /// <summary>A line as it's matched to a clip: lower case, apostrophes dropped, anything
        /// but letters and digits a space, spaces single (render_stock.py's key()).</summary>
        public static string Key(string text) => WingmanPersonality.Normalize(text);

        /// <summary>A folder's clips: each line as matched (Key) to its clip's name (empty: none yet).</summary>
        public static IReadOnlyDictionary<string, string> Index(string folder)
        {
            if (string.IsNullOrEmpty(folder)) return new Dictionary<string, string>();
            if (indexes.TryGetValue(folder, out var known)) return known;
            var index = new Dictionary<string, string>();
            var ta = Resources.Load<TextAsset>(folder + "/index");
            var data = ta != null ? JsonUtility.FromJson<IndexFile>(ta.text) : null;
            if (data?.clips != null) foreach (var c in data.clips) if (c != null && !string.IsNullOrEmpty(c.key)) index[c.key] = c.clip;
            indexes[folder] = index;
            return index;
        }

        /// <summary>The stock clip for a line in a folder (null: none; it's for the live voice).</summary>
        public static AudioClip Clip(string folder, string text) =>
            Index(folder).TryGetValue(Key(text), out var name) ? Resources.Load<AudioClip>(folder + "/" + name) : null;
    }
}
