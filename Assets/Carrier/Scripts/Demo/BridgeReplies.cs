using System;
using System.Collections.Generic;
using UnityEngine;

namespace CarrierGame.Demo
{
    /// <summary>
    /// The bridge crew's replies (Resources/Data/bridge_replies.json): for each station, the
    /// acknowledgements, the outcomes and the "can't" lines, each said three or more ways. Get
    /// picks one at random (never the one said last for that line, when there is another) and
    /// fills its blanks ({place}, {target}, {ore}, {why}, {what}). The officers' stock voices are
    /// to be recorded from the same file, as the wingman's are from wingman_replies.json.
    /// </summary>
    public static class BridgeReplies
    {
        public const string Resource = "Data/bridge_replies";

        [Serializable] class Entry { public string key; public string[] say; }
        [Serializable] class StationLines { public string station; public Entry[] lines; }
        [Serializable] class FileData { public string note; public StationLines[] stations; }

        static Dictionary<(Station, string), string[]> lines;
        static readonly Dictionary<(Station, string), string> last = new Dictionary<(Station, string), string>();
        static readonly System.Random rng = new System.Random();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() { lines = null; last.Clear(); }

        /// <summary>The lines each station says ("here", "say_again", "handoff", "cant" and
        /// "belay" for every one; each station's own after them): the file must have them all.</summary>
        public static readonly Dictionary<Station, string[]> Keys = new Dictionary<Station, string[]>
        {
            [Station.Helm] = new[] { "helm_back", "ack_goto", "ack_flyto", "done_goto", "already_there", "cant_goto", "ack_dock", "done_dock",
                                     "ack_undock", "done_undock", "ack_land", "done_land", "ack_takeoff", "done_takeoff", "done_stop",
                                     "done_comeabout", "done_approach", "ack_follow", "done_where" },
            [Station.Tactical] = new[] { "done_target", "done_cleartarget", "ack_attack", "done_attack", "ack_defend", "done_missiles",
                                         "done_maingun", "done_gunsfree", "done_holdfire" },
            [Station.Flight] = new[] { "done_fighters", "done_drones", "done_dropships", "done_wingattack", "done_wingescort", "done_wingreturn" },
            [Station.Ops] = new[] { "remark", "done_scan", "ack_mine", "ack_mine_ore", "done_sold", "done_laseron", "done_laseroff", "ack_salvage",
                                    "done_salvage", "ack_sell", "done_cargo", "done_jettison" },
            [Station.Comms] = new[] { "nobody", "done_relay", "done_lastmessage", "done_status" },
        };

        /// <summary>The lines every station has.</summary>
        public static readonly string[] Common = { "here", "say_again", "handoff", "cant", "belay" };

        /// <summary>The blanks a line may have.</summary>
        public static readonly string[] BlanksAllowed = { "place", "target", "ore", "why", "what" };

        /// <summary>Every station's lines by key (from the file, read once).</summary>
        public static IReadOnlyDictionary<(Station, string), string[]> All
        {
            get
            {
                if (lines != null) return lines;
                lines = new Dictionary<(Station, string), string[]>();
                var ta = Resources.Load<TextAsset>(Resource);
                var data = ta != null ? JsonUtility.FromJson<FileData>(ta.text) : null;
                if (data?.stations == null) { Debug.LogWarning($"[Bridge] no replies ({Resource})"); return lines; }
                foreach (var st in data.stations)
                {
                    if (st == null || st.lines == null || !Enum.TryParse(st.station, true, out Station station)) continue;
                    foreach (var e in st.lines)
                        if (e != null && !string.IsNullOrEmpty(e.key) && e.say != null && e.say.Length > 0) lines[(station, e.key)] = e.say;
                }
                return lines;
            }
        }

        /// <summary>The ways a station says a line (none: an empty list).</summary>
        public static string[] Lines(Station s, string key) => All.TryGetValue((s, key), out var l) ? l : new string[0];

        /// <summary>One of the ways station `s` says `key`, its blanks filled.</summary>
        public static string Get(Station s, string key, params (string blank, string value)[] blanks)
        {
            var pool = new List<string>();
            foreach (var l in Lines(s, key)) if (!string.IsNullOrEmpty(l)) pool.Add(l);
            if (pool.Count == 0) { Debug.LogWarning($"[Bridge] no reply '{key}' for {s}"); return key; }
            if (pool.Count > 1 && last.TryGetValue((s, key), out var was)) pool.Remove(was);
            string line = pool[rng.Next(pool.Count)];
            last[(s, key)] = line;
            if (blanks.Length == 0) return line;
            var facts = new Dictionary<string, string>();
            foreach (var (blank, value) in blanks) facts[blank.ToLowerInvariant()] = value ?? "";
            return Capital(WingmanPersonality.Fill(line, facts));
        }

        /// <summary>A line starting with a capital (a blank first, "{place}, as ordered").</summary>
        static string Capital(string s) => string.IsNullOrEmpty(s) || !char.IsLower(s[0]) ? s : char.ToUpperInvariant(s[0]) + s.Substring(1);
    }
}
