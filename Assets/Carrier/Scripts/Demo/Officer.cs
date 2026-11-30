using UnityEngine;

namespace CarrierGame.Demo
{
    /// <summary>The bridge's five stations, each with its own officer (Officer.Roster).</summary>
    public enum Station { Helm, Tactical, Flight, Ops, Comms }

    /// <summary>
    /// An officer of the bridge crew: her station, her name and rank, and her station's colour.
    /// (The roster as the bridge crew's orders need it; the portraits' PR adds the rest of it.)
    /// </summary>
    public class Officer
    {
        public Station station;
        /// <summary>Her name in lower case, one word: what her files are called ("reyes").</summary>
        public string slug;
        public string name, rank;
        public Color colour;

        /// <summary>The five officers, one for each station, in the stations' order.</summary>
        public static readonly Officer[] Roster =
        {
            new Officer { station = Station.Helm, slug = "reyes", name = "Sofia Reyes", rank = "Lieutenant", colour = new Color(0.95f, 0.75f, 0.3f) },
            new Officer { station = Station.Tactical, slug = "haddad", name = "Zara Haddad", rank = "Lieutenant Commander", colour = new Color(0.9f, 0.3f, 0.25f) },
            new Officer { station = Station.Flight, slug = "zhao", name = "Mei Zhao", rank = "Lieutenant", colour = new Color(0.35f, 0.6f, 0.95f) },
            new Officer { station = Station.Ops, slug = "volkova", name = "Nadia Volkova", rank = "Lieutenant", colour = new Color(0.4f, 0.85f, 0.5f) },
            new Officer { station = Station.Comms, slug = "kahale", name = "Leilani Kahale", rank = "Ensign", colour = new Color(0.75f, 0.5f, 0.95f) },
        };

        /// <summary>The officer at a station.</summary>
        public static Officer For(Station s)
        {
            foreach (var o in Roster) if (o.station == s) return o;
            return Roster[0];
        }
    }
}
