using System.Collections.Generic;
using UnityEngine;

namespace CarrierGame.Demo
{
    /// <summary>The bridge's stations, each with an officer of her own (Officer.Roster).</summary>
    public enum Station { Helm, Tactical, Flight, Ops, Comms }

    /// <summary>
    /// The bridge officers of the player's own ship: one at each station, each with her name, rank,
    /// her station's colour (the piping on her uniform, and her card's frame) and her portraits.
    /// The speech queue knows her by her slug ("reyes"), and her card on the HUD (OfficerCard)
    /// shows her.
    ///
    /// Her portraits are in Resources/Bridge: "&lt;slug&gt;_neutral", and each of her moods in steps,
    /// "&lt;slug&gt;_&lt;mood&gt;_1" to "_3" (a hint of it, clearly it, all of it) for smiling,
    /// determined and alarmed, and "_1" and "_2" (half and full) for blinking and talking: 14 in
    /// all. They were made as the captains' were (a base portrait from Juggernaut XL, every step
    /// an edit of it with FLUX.1 Kontext, then lined up with OpenCV), by Tools/Portraits.
    /// </summary>
    public sealed class Officer
    {
        public readonly Station station;
        /// <summary>Her short name, in her pictures' names and to the speech queue ("reyes").</summary>
        public readonly string slug;
        public readonly string name, rank;
        /// <summary>Her station's colour: the piping on her uniform, and her card's frame.</summary>
        public readonly Color colour;
        /// <summary>Where her eyes and mouth are in her pictures (0 to 1, from the top left): a
        /// blink or a word over a strong expression changes only these (Tools/Portraits/align.py
        /// prints them).</summary>
        public readonly Rect eyes, mouth;

        Officer(Station station, string slug, string name, string rank, Color colour, Rect eyes, Rect mouth)
        {
            this.station = station; this.slug = slug; this.name = name; this.rank = rank; this.colour = colour;
            this.eyes = eyes; this.mouth = mouth;
        }

        /// <summary>The five officers, in the order of the stations. The piping's colours are
        /// emerald green (helm), crimson (tactical), yellow (flight), violet (ops) and white (comms).</summary>
        public static readonly Officer[] Roster =
        {
            new Officer(Station.Helm, "reyes", "Sofia Reyes", "Lieutenant", new Color(0.25f, 0.85f, 0.45f),
                        new Rect(0.274f, 0.264f, 0.446f, 0.213f), new Rect(0.326f, 0.463f, 0.330f, 0.233f)),
            new Officer(Station.Tactical, "haddad", "Zara Haddad", "Lieutenant Commander", new Color(0.95f, 0.22f, 0.22f),
                        new Rect(0.322f, 0.258f, 0.450f, 0.215f), new Rect(0.377f, 0.450f, 0.332f, 0.235f)),
            new Officer(Station.Flight, "zhao", "Mei Zhao", "Lieutenant", new Color(1f, 0.85f, 0.2f),
                        new Rect(0.307f, 0.256f, 0.447f, 0.214f), new Rect(0.352f, 0.468f, 0.330f, 0.233f)),
            new Officer(Station.Ops, "volkova", "Nadia Volkova", "Lieutenant", new Color(0.7f, 0.45f, 1f),
                        new Rect(0.361f, 0.221f, 0.540f, 0.258f), new Rect(0.346f, 0.422f, 0.493f, 0.376f)),
            new Officer(Station.Comms, "kahale", "Leilani Kahale", "Ensign", new Color(0.92f, 0.95f, 1f),
                        new Rect(0.184f, 0.237f, 0.515f, 0.247f), new Rect(0.244f, 0.421f, 0.471f, 0.359f)),
        };

        /// <summary>The officer at a station.</summary>
        public static Officer For(Station station)
        {
            foreach (var o in Roster) if (o.station == station) return o;
            return Roster[0];
        }

        /// <summary>An officer by her slug, her name or her surname (any case); null if none.</summary>
        public static Officer Find(string who)
        {
            if (string.IsNullOrEmpty(who)) return null;
            foreach (var o in Roster)
                if (string.Equals(o.slug, who, System.StringComparison.OrdinalIgnoreCase)
                    || string.Equals(o.name, who, System.StringComparison.OrdinalIgnoreCase)
                    || string.Equals(o.Surname, who, System.StringComparison.OrdinalIgnoreCase))
                    return o;
            return null;
        }

        /// <summary>Her surname ("Reyes").</summary>
        public string Surname => name.Substring(name.LastIndexOf(' ') + 1);

        /// <summary>Her station's name ("Helm").</summary>
        public string StationName => station.ToString();

        // ------------------------------------------------------------ her portraits

        /// <summary>The moods she has pictures for, besides the calm face.</summary>
        public static readonly Mood[] Moods = { Mood.Smile, Mood.Determined, Mood.Alarmed, Mood.Blink, Mood.Talk };

        /// <summary>How many steps she has of a mood (0 for the calm face, and for a mood she has
        /// no pictures of).</summary>
        public static int Steps(Mood mood) =>
            mood == Mood.Blink || mood == Mood.Talk ? 2 : mood == Mood.Smile || mood == Mood.Determined || mood == Mood.Alarmed ? 3 : 0;

        /// <summary>The nearest mood she has pictures for: a wince is alarm, intent is determination,
        /// awe is surprise; grief she keeps to herself (the calm face).</summary>
        public static Mood Nearest(Mood mood)
        {
            switch (mood)
            {
                case Mood.Pain: return Mood.Alarmed;
                case Mood.Focused: return Mood.Determined;
                case Mood.Awe: return Mood.Alarmed;
                case Mood.Sad: return Mood.Neutral;
                default: return mood;
            }
        }

        /// <summary>How many pictures each officer should have: the calm face and every step (14).</summary>
        public static int FacesWanted
        {
            get { int n = 1; foreach (var m in Moods) n += Steps(m); return n; }
        }

        static readonly Dictionary<string, Texture2D> cache = new Dictionary<string, Texture2D>();

        /// <summary>The name of her picture for a mood at a step (0 = calm), without the folder.</summary>
        public string PictureName(Mood mood, int step) =>
            mood == Mood.Neutral || step <= 0 ? $"{slug}_neutral" : $"{slug}_{mood.ToString().ToLowerInvariant()}_{step}";

        /// <summary>Her picture for a mood at a step, exactly as stored (null if missing).</summary>
        Texture2D Load(Mood mood, int step)
        {
            string key = PictureName(mood, step);
            if (!cache.TryGetValue(key, out var tex)) cache[key] = tex = Resources.Load<Texture2D>("Bridge/" + key);
            return tex;
        }

        /// <summary>Her picture for a mood at a step (0 = calm; past the last step, the last),
        /// the nearest mood she has for one she hasn't, falling back to a weaker step, then the
        /// calm face, if one is missing.</summary>
        public Texture2D Face(Mood mood, int step)
        {
            mood = Nearest(mood);
            for (int k = Mathf.Min(step, Steps(mood)); k > 0; k--)
            {
                var tex = Load(mood, k);
                if (tex != null) return tex;
            }
            return Load(Mood.Neutral, 0);
        }

        /// <summary>How many of her pictures there are (for the tests).</summary>
        public int FacesFound()
        {
            int n = Load(Mood.Neutral, 0) != null ? 1 : 0;
            foreach (var m in Moods)
                for (int k = 1; k <= Steps(m); k++) if (Load(m, k) != null) n++;
            return n;
        }
    }
}
