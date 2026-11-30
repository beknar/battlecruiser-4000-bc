using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace CarrierGame.Voice
{
    /// <summary>
    /// The browser's voice for each speaker on the web (speechSynthesis has no voice of the game's
    /// own: it offers what the system has, by name). The wingman gets a man's English voice; each
    /// officer a woman's, a different one each where there are enough (Zira, Aria, Jenny,
    /// Samantha, Karen, Moira, Tessa, Fiona, "Google UK English Female" and the like, the better
    /// known first), and her own pitch and rate (speakers.json) either way, so that officers who
    /// share a voice still sound apart. Chosen here rather than in CarrierSpeech.jslib, so it's
    /// the same in every browser and can be tested.
    /// </summary>
    public static class WebVoices
    {
        /// <summary>A browser voice: its name ("Microsoft Zira - English (United States)") and language ("en-US").</summary>
        public struct BrowserVoice { public string name, lang; }

        // women's voices by name, the likelier to be good first (Edge's and Windows', then Apple's, then Google's)
        static readonly string[] Women = { "aria", "jenny", "zira", "sonia", "libby", "natasha", "clara", "emma", "michelle",
                                           "samantha", "karen", "moira", "tessa", "fiona", "serena", "kate", "victoria", "allison", "ava", "susan",
                                           "hazel", "catherine", "google uk english female", "female" };
        static readonly Regex Man = new Regex(@"\b(male|david|daniel|george|guy|mark|james|ryan|alex|fred|tom|oliver|thomas|arthur|aaron|rishi|lee|gordon|eric|christopher|roger|steffan|william|brian|andrew)\b",
                                              RegexOptions.IgnoreCase);

        /// <summary>The browser's list as CarrierSpeech.jslib gives it: a line for each voice, its name and language split by a tab.</summary>
        public static List<BrowserVoice> Parse(string list)
        {
            var o = new List<BrowserVoice>();
            if (string.IsNullOrEmpty(list)) return o;
            foreach (var line in list.Split('\n'))
            {
                if (line.Trim().Length == 0) continue;
                int tab = line.IndexOf('\t');
                o.Add(tab < 0 ? new BrowserVoice { name = line.Trim(), lang = "" } : new BrowserVoice { name = line.Substring(0, tab).Trim(), lang = line.Substring(tab + 1).Trim() });
            }
            return o;
        }

        static bool English(BrowserVoice v) => v.lang != null && v.lang.StartsWith("en", StringComparison.OrdinalIgnoreCase);
        static bool IsMan(BrowserVoice v) => Man.IsMatch(v.name ?? "") && !Regex.IsMatch(v.name ?? "", @"female", RegexOptions.IgnoreCase);

        /// <summary>How a woman's voice ranks by its name (-1: not known as one).</summary>
        static int WomanRank(BrowserVoice v)
        {
            if (IsMan(v)) return -1;
            string n = (v.name ?? "").ToLowerInvariant();
            for (int i = 0; i < Women.Length; i++)
                if (Regex.IsMatch(n, @"\b" + Regex.Escape(Women[i]) + @"\b")) return i;
            return -1;
        }

        /// <summary>The women's English voices there are, the better known first (the browser's order kept among equals).</summary>
        public static List<BrowserVoice> WomensVoices(IList<BrowserVoice> voices)
        {
            var en = voices.Where(English).ToList();
            return en.Select((v, i) => (v, i, r: WomanRank(v))).Where(t => t.r >= 0).OrderBy(t => t.r).ThenBy(t => t.i).Select(t => t.v).ToList();
        }

        /// <summary>The voice's name for a speaker (null: the browser's own default). The wingman:
        /// a man's English voice, else any English one. An officer: a woman's English voice, the
        /// officers taking them in the roster's order (each a different one while they last, then
        /// round again), else any English voice that isn't a man's, else any English one.</summary>
        public static string Choose(IList<BrowserVoice> voices, string speaker)
        {
            if (voices == null || voices.Count == 0) return null;
            var en = voices.Where(English).ToList();
            if (en.Count == 0) en = voices.ToList();
            var who = Speakers.For(speaker);
            bool woman = who != null ? who.web == "female" : Speakers.IsOfficer(speaker);
            if (!woman)
            {
                var man = en.FirstOrDefault(IsMan);
                return (man.name != null ? man : en[0]).name;
            }
            var women = WomensVoices(voices);
            if (women.Count > 0)
            {
                int i = Math.Max(0, Array.IndexOf(Speakers.Officers, Speakers.Id(speaker)));
                return women[i % women.Count].name;
            }
            var notMan = en.FirstOrDefault(v => !IsMan(v));
            return (notMan.name != null ? notMan : en[0]).name;
        }
    }
}
