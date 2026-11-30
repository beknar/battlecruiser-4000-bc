using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace CarrierGame.Voice
{
    /// <summary>One speaker's voice (Resources/Data/speakers.json): the live voice on Windows and
    /// Linux (a Flite voice, with its pitch and pace), the browser's, the stock clips' (the Piper
    /// voice they were recorded with, and their folder), and the sound put over it (the radio or
    /// the intercom).</summary>
    [Serializable]
    public class SpeakerVoice
    {
        /// <summary>The speaker: an officer's slug ("reyes"), or "wingman" for any AI wingman.</summary>
        public string id;
        /// <summary>Her name, as the roster has it (for reading only).</summary>
        public string name;
        /// <summary>An officer's station ("helm"): the replies in bridge_replies.json she says.</summary>
        public string station;
        /// <summary>"radio" (the wingman, over the comms) or "intercom" (an officer, aboard).</summary>
        public string sound;
        /// <summary>The Flite voice: "kal16" or "slt" (in the library), or a .flitevox file's name.</summary>
        public string flite;
        /// <summary>The live voice's pitch and pace, as multipliers (1: the voice's own).</summary>
        public float pitch, pace;
        /// <summary>The browser voice wanted: "male" or "female" (WebVoices picks one by name).</summary>
        public string web;
        /// <summary>The browser voice's pitch and rate.</summary>
        public float webPitch, webRate;
        /// <summary>The Piper voice of the stock clips (Tools/Voice/render_stock.py), and its length_scale.</summary>
        public string piper;
        public float length;
        /// <summary>The stock clips' folder under Resources, with their index.json.</summary>
        public string folder;

        /// <summary>The intercom's sound, not the radio's (an officer on the bridge).</summary>
        public bool Intercom => sound == "intercom";
    }

    /// <summary>
    /// Who can speak (Resources/Data/speakers.json, which render_stock.py reads too): the AI
    /// wingman and the five bridge officers, each with her own voice. A speaker is named as
    /// SpeechQueue.Say has it: "wingman:&lt;name&gt;" for a wingman, an officer's slug for an
    /// officer. Also where the officers' .flitevox voices are: Tools/Voice/flite/voices in the
    /// editor, flite-voices beside the Windows and Linux players (put there by the editor's
    /// ThirdPartyNotices, as Vosk's model is).
    /// </summary>
    public static class Speakers
    {
        /// <summary>The wingman's id (and the start of a wingman's speaker, "wingman:Fang").</summary>
        public const string Wingman = "wingman";
        /// <summary>The bridge officers' slugs, in the roster's order (Officer.Roster: helm,
        /// tactical, flight, ops, comms).</summary>
        public static readonly string[] Officers = { "reyes", "haddad", "zhao", "volkova", "kahale" };
        /// <summary>The folder of the .flitevox voices beside the players.</summary>
        public const string VoicesFolder = "flite-voices";

        [Serializable] class List { public string note; public SpeakerVoice[] speakers; }
        static Dictionary<string, SpeakerVoice> all;
        static string voicesPath;
        static bool looked;
        static readonly Dictionary<string, string> fliteFor = new Dictionary<string, string>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() { all = null; voicesPath = null; looked = false; fliteFor.Clear(); }

        /// <summary>Every speaker's voice, by id.</summary>
        public static IReadOnlyDictionary<string, SpeakerVoice> All
        {
            get
            {
                if (all != null) return all;
                all = new Dictionary<string, SpeakerVoice>();
                var ta = Resources.Load<TextAsset>("Data/speakers");
                var data = ta != null ? JsonUtility.FromJson<List>(ta.text) : null;
                if (data?.speakers != null)
                    foreach (var s in data.speakers)
                        if (s != null && !string.IsNullOrEmpty(s.id)) all[s.id] = s;
                if (all.Count == 0) Debug.LogWarning("[Voice] no speakers (Resources/Data/speakers.json)");
                return all;
            }
        }

        /// <summary>A speaker as SpeechQueue has it to its id: "wingman:Fang" is "wingman", "Reyes" is "reyes".</summary>
        public static string Id(string speaker)
        {
            if (string.IsNullOrWhiteSpace(speaker)) return "";
            string s = speaker.Trim().ToLowerInvariant();
            if (s == Wingman || s.StartsWith(Wingman + ":")) return Wingman;
            return s;
        }

        /// <summary>A speaker's voice (null: no such speaker).</summary>
        public static SpeakerVoice For(string speaker) => All.TryGetValue(Id(speaker), out var v) ? v : null;

        /// <summary>A bridge officer (not a wingman).</summary>
        public static bool IsOfficer(string speaker) => Array.IndexOf(Officers, Id(speaker)) >= 0;

        /// <summary>Of the places the .flitevox voices may be, given Application.dataPath, the first
        /// that has one (null: none): Tools/Voice/flite/voices in the editor; flite-voices beside
        /// the player, or in its _Data folder.</summary>
        public static string FindVoices(string dataPath, bool editor)
        {
            if (string.IsNullOrEmpty(dataPath)) return null;
            string parent = Path.GetDirectoryName(dataPath) ?? dataPath;
            var places = new List<string>();
            if (editor) places.Add(Path.Combine(parent, "Tools", "Voice", "flite", "voices"));
            places.Add(Path.Combine(parent, VoicesFolder));
            places.Add(Path.Combine(dataPath, VoicesFolder));
            foreach (var p in places)
            {
                try
                {
                    if (!Directory.Exists(p)) continue;
                    foreach (var f in Directory.GetFiles(p, "*.flitevox"))
                        if (IsVoiceFile(f)) return p;
                }
                catch (Exception) { }
            }
            return null;
        }

        /// <summary>A .flitevox voice, not Git LFS's pointer to one, nor one cut short: Flite's
        /// loader trusts the file it's given (a broken one may hang it), so only a whole one
        /// with the voice's header is handed to it.</summary>
        public static bool IsVoiceFile(string path)
        {
            try
            {
                var fi = new FileInfo(path);
                if (!fi.Exists || fi.Length < 1000000) return false;
                var head = new byte[20];
                using (var f = File.OpenRead(path)) if (f.Read(head, 0, head.Length) != head.Length) return false;
                return System.Text.Encoding.ASCII.GetString(head) == "CMU_FLITE_CG_VOXDATA";
            }
            catch (Exception) { return false; }
        }

        /// <summary>The folder with the .flitevox voices here (null: none). Main thread only (the first time).</summary>
        public static string VoicesPath
        {
            get
            {
                if (looked) return voicesPath;
                looked = true;
                voicesPath = FindVoices(Application.dataPath, Application.isEditor);
                return voicesPath;
            }
        }

        /// <summary>What the library is asked for, for a voice: "kal16" or "slt", or the
        /// .flitevox file's path. A file voice that isn't here is slt (the speaker keeps her
        /// own pitch and pace). Main thread only (the first time).</summary>
        public static string FliteVoice(SpeakerVoice v)
        {
            string f = v?.flite;
            if (string.IsNullOrEmpty(f) || f == "kal16") return "kal16";
            if (f == "slt") return "slt";
            if (fliteFor.TryGetValue(f, out var known)) return known;
            string dir = VoicesPath;
            string path = dir != null ? Path.Combine(dir, f + ".flitevox") : null;
            string use = path != null && IsVoiceFile(path) ? path : "slt";
            if (use == "slt") Debug.Log($"[Voice] no {f}.flitevox here: slt instead, at the speaker's own pitch and pace");
            fliteFor[f] = use;
            return use;
        }
    }
}
