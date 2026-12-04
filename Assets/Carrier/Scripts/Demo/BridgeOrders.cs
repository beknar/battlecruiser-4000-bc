using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace CarrierGame.Demo
{
    /// <summary>
    /// Orders to the bridge crew, read from words (BridgeCrew carries them out). A line is for
    /// the crew when it starts with a station ("Helm", "Navigation", "Nav"; "Tactical", "Weapons",
    /// "Guns"; "Flight", "Hangar", "CAG"; "Ops", "Operations", "Science"; "Comms",
    /// "Communications"), an officer's name ("Reyes"; "Sofia Reyes"), her rank and name
    /// ("Lieutenant Reyes", "Commander Haddad"), or "Bridge" ("Bridge crew", "All stations"),
    /// after a "hey" or "ok" if there is one. Each order goes to the station that does that kind
    /// of order, whoever was called ("Helm, fire missiles" is tactical's).
    ///
    /// The orders (Order.kind, and the station that does them):
    ///   helm      goto (a place: warp there, or fly to it when it is here), dock, undock, land,
    ///             takeoff, stop (full stop), comeabout (line up on the target), approach (fly to
    ///             the target), follow (a ship), where
    ///   tactical  target (nearest, next, previous, clear, wingman, or a name), attack, defend (a
    ///             ship), missiles, maingun, gunsfree, holdfire
    ///   flight    fighters, drones, dropships, wingattack, wingescort, wingreturn
    ///   ops       scan, mine (as the wingman's: CoopBot.MineTarget reads it), laseron, laseroff,
    ///             salvage (what the wreck was, "" the nearest; CoopBot.SalvageLocked for "salvage my
    ///             target", "salvage it": the wreck chosen, else the lock's), sell, cargo, jettison
    ///             (an ore, or "" for the cheapest)
    ///   comms     relay (Order.who: to whom; Order.arg: the message), lastmessage, status, help
    ///   any       belay ("belay that", "cancel", "as you were"; arg "helm" for "I have the helm")
    /// The wingman's orders are read by CoopBot.ParseOrder, and taken for the crew's where they
    /// mean something aboard ("hold" is a full stop). Several in a line ("warp to Gilgal, then
    /// dock") are carried out one after another, as the wingman's chains are.
    /// </summary>
    public static class BridgeOrders
    {
        /// <summary>One order: what kind, to what, and who does it.</summary>
        public struct Order
        {
            public string kind;
            /// <summary>What it is to: a place, a target, an ore, a message ("" for none).</summary>
            public string arg;
            /// <summary>Who a message is for (relay only): "wingman", "everyone" or a name.</summary>
            public string who;
            /// <summary>The station that carries it out.</summary>
            public Station station;
            /// <summary>The station called for it (null: the bridge, or nobody).</summary>
            public Station? to;

            public override string ToString() => $"{station}: {kind}{(string.IsNullOrEmpty(arg) ? "" : " " + arg)}";
        }

        /// <summary>A line to the crew, read: who it was for, what followed the call, and the
        /// orders in it (none: not an order, so "say again"; nothing said at all: just called).</summary>
        public class Heard
        {
            public Station? to;
            public string words = "";
            public readonly List<Order> orders = new List<Order>();
            public bool Understood => orders.Count > 0;
            /// <summary>Only a station or an officer called ("Helm?").</summary>
            public bool JustCalled => orders.Count == 0 && string.IsNullOrWhiteSpace(words);
        }

        public const string Belay = "belay";

        static readonly Dictionary<string, Station> Home = new Dictionary<string, Station>
        {
            ["goto"] = Station.Helm, ["dock"] = Station.Helm, ["undock"] = Station.Helm, ["land"] = Station.Helm,
            ["takeoff"] = Station.Helm, ["stop"] = Station.Helm, ["comeabout"] = Station.Helm, ["approach"] = Station.Helm,
            ["follow"] = Station.Helm, ["where"] = Station.Helm,
            ["target"] = Station.Tactical, ["attack"] = Station.Tactical, ["defend"] = Station.Tactical, ["missiles"] = Station.Tactical,
            ["maingun"] = Station.Tactical, ["gunsfree"] = Station.Tactical, ["holdfire"] = Station.Tactical,
            ["fighters"] = Station.Flight, ["drones"] = Station.Flight, ["dropships"] = Station.Flight,
            ["wingattack"] = Station.Flight, ["wingescort"] = Station.Flight, ["wingreturn"] = Station.Flight,
            ["scan"] = Station.Ops, ["mine"] = Station.Ops, ["laseron"] = Station.Ops, ["laseroff"] = Station.Ops,
            ["salvage"] = Station.Ops, ["sell"] = Station.Ops, ["cargo"] = Station.Ops, ["jettison"] = Station.Ops,
            ["relay"] = Station.Comms, ["lastmessage"] = Station.Comms, ["status"] = Station.Comms, ["help"] = Station.Comms,
        };

        /// <summary>The station that carries out an order of this kind (belay: helm, unless
        /// BridgeCrew finds the station busy with something).</summary>
        public static Station StationFor(string kind) => kind != null && Home.TryGetValue(kind, out var s) ? s : Station.Helm;

        /// <summary>Every kind of order the crew knows.</summary>
        public static IEnumerable<string> Kinds => Home.Keys.Concat(new[] { Belay });

        /// <summary>Orders over as soon as they are given (said, or a key pressed).</summary>
        public static bool Instant(string kind) =>
            kind == "stop" || kind == "comeabout" || kind == "approach" || kind == "where" || kind == "target" || kind == "missiles"
            || kind == "maingun" || kind == "gunsfree" || kind == "holdfire" || kind == "fighters" || kind == "drones" || kind == "dropships"
            || kind == "wingattack" || kind == "wingescort" || kind == "wingreturn" || kind == "scan" || kind == "laseron" || kind == "laseroff"
            || kind == "cargo" || kind == "jettison" || kind == "relay" || kind == "lastmessage" || kind == "status" || kind == "help";

        /// <summary>Orders that go on till another comes (nothing can follow them in a chain).</summary>
        public static bool Standing(string kind) => kind == "follow" || kind == "defend";

        // ------------------------------------------------------------ who it is for

        /// <summary>An officer's surname ("Reyes").</summary>
        public static string Surname(Officer o) => o == null || string.IsNullOrEmpty(o.name) ? "" : o.name.Substring(o.name.LastIndexOf(' ') + 1);

        /// <summary>A station's name as the HUD shows it ("HELM").</summary>
        public static string Label(Station s) => s.ToString().ToUpperInvariant();

        static readonly (Station station, string[] words)[] StationWords =
        {
            (Station.Helm, new[] { "helm", "navigation", "nav" }),
            (Station.Tactical, new[] { "tactical", "weapons", "guns" }),
            (Station.Flight, new[] { "flight", "hangar", "cag" }),
            (Station.Ops, new[] { "ops", "operations", "science" }),
            (Station.Comms, new[] { "comms", "communications" }),
        };

        /// <summary>The words a station answers to ("helm", "navigation", "nav").</summary>
        public static string[] WordsFor(Station s) => StationWords.First(x => x.station == s).words;

        static List<(string call, Station? station)> calls;

        /// <summary>Every way to call a station, longest first (so "lieutenant commander haddad"
        /// is found before "lieutenant", and "navigation" before "nav").</summary>
        static List<(string call, Station? station)> Calls
        {
            get
            {
                if (calls != null) return calls;
                var l = new List<(string, Station?)>();
                foreach (var (station, words) in StationWords)
                    foreach (var w in words) l.Add((w, station));
                foreach (var o in Officer.Roster)
                {
                    string sur = Surname(o).ToLowerInvariant();
                    string first = o.name.Substring(0, Math.Max(0, o.name.LastIndexOf(' '))).Trim().ToLowerInvariant();
                    string rank = (o.rank ?? "").ToLowerInvariant();
                    l.Add((sur, o.station));
                    if (first.Length > 0) l.Add((first + " " + sur, o.station));
                    if (rank.Length > 0) l.Add((rank + " " + sur, o.station));
                    // (the rank as it is said short: a lieutenant commander is "Commander"; a
                    // lieutenant "Lieutenant" or "Lt")
                    if (rank == "lieutenant commander") { l.Add(("commander " + sur, o.station)); l.Add(("lt commander " + sur, o.station)); l.Add(("lieutenant " + sur, o.station)); }
                    if (rank == "lieutenant") l.Add(("lt " + sur, o.station));
                }
                l.Add(("bridge crew", null));
                l.Add(("bridge", null));
                l.Add(("all stations", null));
                return calls = l.OrderByDescending(c => c.Item1.Length).ToList();
            }
        }

        /// <summary>Every way to call the crew, in lower case: the stations' words, the officers'
        /// names, ranks and names, and "bridge" (the voice commands listen for them).</summary>
        public static IEnumerable<string> CallWords => Calls.Select(c => c.call);

        /// <summary>What follows the call to the crew at the start of a line ("Helm, warp to
        /// Gilgal": "warp to Gilgal"), and who was called (`to`; null for "Bridge"); null when
        /// the line isn't to the crew.</summary>
        public static string AddressedPart(string text, out Station? to)
        {
            string t = (text ?? "").Trim();
            string rest = Called(t, out to);
            if (rest != null) return rest;
            // (after a greeting: "hey Helm, ...", "ok Reyes ...")
            foreach (var g in CoopWire.Greetings)
                if (t.Length > g.Length && t.StartsWith(g, StringComparison.OrdinalIgnoreCase) && !char.IsLetterOrDigit(t[g.Length]))
                    return Called(t.Substring(g.Length).TrimStart(',', ' ', '!'), out to);
            return null;
        }

        static string Called(string text, out Station? to)
        {
            to = null;
            string lower = text.ToLowerInvariant();
            foreach (var (call, station) in Calls)
            {
                if (!lower.StartsWith(call, StringComparison.Ordinal)) continue;
                // (the whole word: "helmet" isn't to the helm, nor "helm's" a call to it)
                if (lower.Length > call.Length && (char.IsLetterOrDigit(lower[call.Length]) || lower[call.Length] == '\'')) continue;
                to = station;
                return text.Substring(call.Length).TrimStart(',', ':', ' ', '!', ';', '-', '.', '?').Trim();
            }
            return null;
        }

        // ------------------------------------------------------------ the orders in a line

        /// <summary>A line read: null when it isn't to the crew (and `unaddressedToo` is false: in
        /// single player, with nobody else to talk to, every line is taken as the bridge's).</summary>
        public static Heard Read(string text, bool unaddressedToo = false)
        {
            string rest = AddressedPart(text, out var to);
            if (rest == null && !unaddressedToo) return null;
            var h = new Heard { to = to, words = rest ?? (text ?? "").Trim() };
            var orders = Orders(h.words, to);
            // (a station's word that starts the order itself: "guns free"; and "weapons hold" is
            // holding fire, not a full stop: the whole line read as an order of that station's own)
            if (rest != null && rest.Length > 0)
            {
                var whole = Orders(text, null);
                if (whole != null && (orders == null || (to.HasValue && whole.All(x => x.station == to.Value))))
                {
                    if (orders == null) h.to = null;
                    orders = whole;
                    h.words = (text ?? "").Trim();
                }
            }
            if (orders != null) h.orders.AddRange(orders);
            return h;
        }

        const RegexOptions Rx = RegexOptions.IgnoreCase | RegexOptions.CultureInvariant;
        static readonly Regex ThenRx = new Regex(@"\s*(?:,\s*and\s+then\b|,\s*then\b|\band\s+then\b|\bthen\b|;|,\s*and\b|\band\b|,(?!\d))\s*", Rx);
        static readonly HashSet<string> Politeness = new HashSet<string> { "go", "please", "thanks", "thank you", "now", "cheers", "ok", "okay" };

        /// <summary>The orders in words (one, or several: "warp to Gilgal, then dock"); null
        /// unless every part is an order. A station called between them ("warp to Gilgal, then
        /// Tactical, target the nearest") is the one called for the orders after it.</summary>
        public static List<Order> Orders(string words, Station? to)
        {
            string w = (words ?? "").Trim().TrimEnd('?', '!', '.').Trim();
            if (w.Length == 0) return null;
            var parts = new List<(int at, string text)>();
            int from = 0;
            foreach (Match m in ThenRx.Matches(w))
            {
                parts.Add((from, w.Substring(from, m.Index - from).Trim()));
                from = m.Index + m.Length;
            }
            parts.Add((from, w.Substring(from).Trim()));
            parts = parts.Where(p => p.text.Length > 0 && !Politeness.Contains(p.text.ToLowerInvariant().TrimEnd('!', '.'))).ToList();
            List<Order> Whole()
            {
                var one = One(w);
                return one == null ? null : new List<Order> { With(one.Value, to) };
            }
            if (parts.Count <= 1) return Whole();
            var list = new List<Order>();
            Station? called = to;
            for (int i = 0; i < parts.Count; i++)
            {
                string p = parts[i].text;
                string rest = AddressedPart(p, out var st);
                if (rest != null)
                {
                    called = st;
                    if (rest.Length == 0) continue;
                    p = rest;
                }
                var o = One(p);
                if (o == null) return Whole();
                // (a message to pass on takes the rest of the line, "and"s and all)
                if (o.Value.kind == "relay")
                {
                    string all = w.Substring(parts[i].at);
                    all = AddressedPart(all, out _) ?? all;
                    var r = One(all) ?? o;
                    list.Add(With(r.Value, called));
                    break;
                }
                list.Add(With(o.Value, called));
            }
            return list.Count > 0 ? list : Whole();
        }

        static Order With(Order o, Station? to)
        {
            o.to = to;
            o.station = StationFor(o.kind);
            return o;
        }

        static Order? Make(string kind, string arg = "", string who = "") => new Order { kind = kind, arg = arg ?? "", who = who ?? "", station = StationFor(kind) };

        static readonly Regex HelmRx = new Regex(@"^(?:i\s+have|i've\s+got|i\s+got|i'll\s+take|i\s+will\s+take|give\s+me)\s+the\s+(?:helm|conn|controls|stick)$|^my\s+helm$", Rx);
        static readonly Regex BelayRx = new Regex(
            @"^(?:belay|belay\s+(?:that|it|my\s+last|that\s+order|the\s+last\s+order)|cancel|cancel\s+(?:that|it|the\s+order|that\s+order|all\s+orders|everything)" +
            @"|as\s+you\s+were|stand\s+down|never\s*mind|abort|abort\s+(?:that|it)|scratch\s+that|forget\s+(?:it|that))$", Rx);
        static readonly Regex HelpRx = new Regex(@"^(?:help|orders|list\s+(?:the\s+)?orders|what\s+are\s+(?:the|your)\s+orders|what\s+can\s+you\s+do)$", Rx);
        static readonly Regex RelayRx = new Regex(
            @"^(?:tell|signal|message|radio|hail|relay\s+to|say\s+to|pass\s+(?:it\s+|this\s+|that\s+|a\s+message\s+|word\s+)?(?:on\s+)?to|send\s+(?:a\s+message\s+|word\s+)?to)\s+" +
            @"(?<who>the\s+wingm[ae]n|wingm[ae]n|the\s+others|everyone|everybody|all\s+ships|all\s+players|[^\s,:]+)\s*(?:[,:]\s*|\s+)(?:to\s+|that\s+)?(?<msg>\S.*)$", Rx);
        static readonly Regex LastRx = new Regex(
            @"^(?:read\s+(?:me\s+)?(?:back\s+)?(?:the\s+)?last\s+message(?:\s+back)?|(?:the\s+)?last\s+message|what\s+was\s+the\s+last\s+message" +
            @"|what\s+did\s+(?:they|he|she|the\s+wingman)\s+say|any\s+(?:new\s+)?messages)$", Rx);
        static readonly Regex StatusRx = new Regex(@"^(?:status|status\s+report|report|sitrep|sit\s+rep|damage\s+report|ship\s+status|report\s+status|how\s+are\s+we\s+doing)$", Rx);
        static readonly Regex WhereRx = new Regex(@"^(?:where\s+are\s+we(?:\s+now)?|where\s+am\s+i|position(?:\s+report)?|our\s+position|what's\s+our\s+position|whats\s+our\s+position)$", Rx);
        static readonly Regex CargoRx = new Regex(
            @"^(?:cargo(?:\s+report)?|hold\s+report|manifest|inventory|what's\s+in\s+the\s+hold|whats\s+in\s+the\s+hold|what\s+is\s+in\s+the\s+hold" +
            @"|report\s+(?:the\s+)?(?:cargo|hold)|how\s+full\s+is\s+the\s+hold|check\s+the\s+hold|open\s+the\s+manifest|show\s+(?:me\s+)?the\s+(?:cargo|hold|manifest))$", Rx);
        static readonly Regex JettisonRx = new Regex(@"^(?:jettison|dump|eject)(?:\s+(?<what>.+))?$", Rx);
        static readonly Regex ScanRx = new Regex(
            @"^(?:(?:run\s+|start\s+|do\s+|give\s+me\s+)?(?:a\s+)?(?:mineral\s+|mining\s+)?scan(?:\s+(?:for\s+)?(?:minerals|deposits|ore|rocks|asteroids))?" +
            @"|sweep(?:\s+for\s+(?:minerals|deposits|ore))?|survey\s+the\s+(?:rocks|field|asteroids))$", Rx);
        static readonly Regex LaserOnRx = new Regex(
            @"^(?:(?:turn|switch|put|power)\s+)?(?:the\s+)?(?:mining\s+)?laser\s+on$|^(?:turn|switch|power)\s+(?:on|up)\s+the\s+(?:mining\s+)?laser$" +
            @"|^(?:start|begin)\s+(?:the\s+)?(?:mining\s+laser|laser|cutting)$|^(?:fire|engage)\s+the\s+mining\s+laser$", Rx);
        static readonly Regex LaserOffRx = new Regex(
            @"^(?:(?:turn|switch|put|power)\s+)?(?:the\s+)?(?:mining\s+)?laser\s+off$|^(?:turn|switch|power)\s+(?:off|down)\s+the\s+(?:mining\s+)?laser$" +
            @"|^(?:stop|cease)\s+(?:the\s+)?(?:mining\s+laser|laser|cutting)$", Rx);
        static readonly Regex MissilesRx = new Regex(
            @"^(?:fire|launch|loose|send)\s+(?:a\s+|the\s+|some\s+|our\s+)?(?:missiles?|missile\s+salvo|salvo|torpedoes|torpedo|birds)(?:\s+(?:at|on)\s+(?<what>.+))?$" +
            @"|^(?:missiles?\s+away|missile\s+salvo)$", Rx);
        static readonly Regex MainGunRx = new Regex(@"^(?:(?:charge|fire|power\s+up|ready|arm|use)\s+(?:the\s+)?(?:main|bow|spinal)\s+(?:gun|beam|cannon|weapon)|main\s+gun|bow\s+gun)$", Rx);
        static readonly Regex GunsFreeRx = new Regex(@"^(?:(?:guns|weapons)\s+(?:free|hot)|open\s+fire|fire\s+at\s+will|auto[\s\-]?fire(?:\s+on)?)$", Rx);
        static readonly Regex HoldFireRx = new Regex(@"^(?:(?:hold|cease|check)\s+(?:your\s+)?fire|(?:guns|weapons)\s+(?:tight|hold|cold|safe)|auto[\s\-]?fire\s+off|stop\s+firing|cease\s+firing)$", Rx);
        static readonly Regex LaunchRx = new Regex(
            @"^(?:launch|scramble|send\s+out|deploy|put\s+up)(?:\s+(?:the\s+|all\s+|our\s+|some\s+|more\s+)?(?<what>fighters?|drones?|dropships?|drop\s+ships?|the\s+wing|wing|craft|birds|interceptors?))?$", Rx);
        static readonly Regex WingAttackRx = new Regex(
            @"^(?:(?:the\s+)?(?:wing|fighters|squadron|craft)\s*,?\s*(?:attack|engage|go\s+in)(?:\s+(?:my|the|our)\s+target)?" +
            @"|send\s+(?:in\s+)?(?:the\s+)?(?:wing|fighters|craft)(?:\s+in)?|attack\s+with\s+the\s+wing)$", Rx);
        static readonly Regex WingEscortRx = new Regex(
            @"^(?:(?:the\s+)?(?:wing|fighters|craft)\s*,?\s*(?:escort(?:\s+us)?|form\s+up|cover\s+us|defend\s+us)|escort\s+us|cover\s+us)$", Rx);
        static readonly Regex WingReturnRx = new Regex(
            @"^(?:(?:recall|recover)\s+(?:the\s+)?(?:wing|fighters|drones|craft|birds|squadron)|bring\s+(?:the\s+)?(?:wing|fighters|drones|craft|birds)\s+(?:home|back|in)" +
            @"|(?:the\s+)?(?:wing|fighters|craft)\s*,?\s*(?:return|come\s+home|rtb|land)|rtb)$", Rx);
        static readonly Regex ComeAboutRx = new Regex(
            @"^(?:come\s+about|bring\s+(?:us|her)\s+(?:about|around|round)|line\s+(?:us\s+|her\s+)?up|give\s+me\s+a\s+broadside|broadside|turn\s+to\s+engage|bring\s+the\s+guns\s+to\s+bear)" +
            @"(?:\s+(?:on|onto|to|with)\s+(?:the\s+)?(?:target|it|them|enemy|her|him))?$", Rx);
        static readonly Regex ApproachRx = new Regex(
            @"^(?:(?:fly|close|move|head|go|take\s+us|bring\s+us|get\s+us)\s+(?:to|on|in\s+on|in\s+to|toward|towards|closer\s+to|in\s+close\s+to)\s+(?:the\s+|our\s+|my\s+)?target" +
            @"|close\s+(?:the\s+)?(?:distance|range)|intercept(?:\s+the\s+target)?|close\s+in)$", Rx);
        static readonly Regex StopRx = new Regex(
            @"^(?:(?:full|all)\s+stop|stop(?:\s+(?:the\s+ship|engines|here|her))?|halt|hold(?:\s+(?:position|here|still))?|station\s*keep(?:ing)?|cut\s+(?:the\s+)?engines|heave\s+to|stay\s+here)$", Rx);
        static readonly Regex UndockRx = new Regex(@"^(?:undock|cast\s+off|leave\s+(?:the\s+)?(?:station|dock|berth|port)|take\s+us\s+out|clear\s+the\s+berth|release\s+(?:the\s+)?(?:moorings|clamps))$", Rx);
        static readonly Regex LandRx = new Regex(@"^(?:land|touch\s+down|set\s+(?:us|her|it)\s+down|take\s+us\s+down|bring\s+us\s+down|land\s+(?:us|the\s+ship|her))(?:\s+(?:on|at|by)\s+(?<where>.+))?$", Rx);
        static readonly Regex TakeOffRx = new Regex(
            @"^(?:take\s*off|lift\s*off|take\s+us\s+up|get\s+us\s+(?:off|up)|back\s+(?:up\s+)?to\s+orbit|climb\s+to\s+orbit|return\s+to\s+orbit|launch\s+from\s+(?:the\s+)?(?:surface|ground|pad))$", Rx);
        static readonly Regex GotoRx = new Regex(
            @"^(?:warp|jump|fly|head|travel|navigate|move|proceed|set\s+(?:a\s+)?course|plot\s+(?:a\s+)?course|lay\s+in\s+a\s+course|take\s+us|bring\s+us|get\s+us|make|go)\s+(?:to|for)\s+(?<where>.+)$" +
            @"|^(?:course\s+(?:for|to)|warp)\s+(?<where>.+)$", Rx);
        static readonly Regex DockRx = new Regex(@"^(?:dock|dock\s+(?:us|her|the\s+ship)|take\s+us\s+in|bring\s+us\s+in|bring\s+her\s+in)(?:\s+(?:at|with|in|on)\s+(?<where>.+))?$", Rx);
        static readonly Regex FollowRx = new Regex(@"^(?:follow|escort|form\s+up\s+on|form\s+on|fall\s+in\s+(?:on|with|behind)|keep\s+station\s+on|stay\s+with|tail|shadow)(?:\s+(?<who>.+))?$", Rx);
        static readonly Regex DefendRx = new Regex(@"^(?:defend|cover|protect|guard)\s+(?<who>.+)$", Rx);
        static readonly Regex UntargetRx = new Regex(@"^(?:(?:clear|drop|release|lose)\s+(?:the\s+|our\s+|my\s+)?(?:target|lock)|cancel\s+(?:the\s+)?target|untarget|stop\s+targeting|target\s+clear|no\s+target)$", Rx);
        static readonly Regex TargetRx = new Regex(@"^(?:target|lock(?:\s+on(?:to)?|\s+up|\s+onto)?|select|acquire|designate|paint)\s+(?<what>.+)$", Rx);
        static readonly Regex TargetAloneRx = new Regex(@"^(?:(?<what>next|nearest|closest|previous|new)\s+target|target)$", Rx);
        static readonly Regex SalvageLockRx = new Regex(
            @"^(?:start\s+|begin\s+)?(?:salvag(?:e|ing)|scaveng(?:e|ing)|strip)\s+(?:it|that|this|that\s+one|this\s+one|(?:the|our|that|my)\s+(?:target|lock)|the\s+locked\s+target)$", Rx);
        static readonly Regex AttackRx = new Regex(@"^(?:attack|engage|kill|take\s+out|destroy|go\s+after|open\s+up\s+on|fire\s+on|fire\s+at|shoot(?:\s+at)?)(?:\s+(?<what>.+))?$", Rx);

        static string NoThe(string x)
        {
            x = (x ?? "").Trim();
            foreach (var a in new[] { "the ", "that ", "this ", "a " })
                if (x.StartsWith(a, StringComparison.OrdinalIgnoreCase)) return x.Substring(a.Length).Trim();
            return x;
        }

        /// <summary>What a target order is to: "nearest", "next", "previous", "wingman" (what
        /// the wingman has locked), "clear", or a target's name.</summary>
        public static string TargetArg(string what)
        {
            string w = (what ?? "").Trim().ToLowerInvariant();
            w = Regex.Replace(w, @"\s+", " ");
            if (Regex.IsMatch(w, @"^(?:the\s+)?(?:nearest|closest)(?:\s+(?:enemy|hostile|ship|one|target|contact|bogey))?$|^(?:the\s+)?(?:nearest|closest)\s+one$")) return "nearest";
            if (Regex.IsMatch(w, @"^(?:the\s+)?next(?:\s+(?:one|target|enemy|hostile|contact))?$")) return "next";
            if (Regex.IsMatch(w, @"^(?:the\s+)?(?:previous|last)(?:\s+(?:one|target))?$")) return "previous";
            if (Regex.IsMatch(w, @"^(?:the\s+)?wingm[ae]n's(?:\s+(?:target|lock))?$|^what\s+the\s+wingman(?:'s|\s+is)\s+(?:shooting(?:\s+at)?|targeting|fighting|attacking)$")) return "wingman";
            return NoThe(what);
        }

        /// <summary>What an attack is on: "" (the target we have, else the nearest enemy),
        /// "nearest", or a target's name.</summary>
        static string AttackArg(string what)
        {
            string w = (what ?? "").Trim().ToLowerInvariant();
            if (w.Length == 0 || Regex.IsMatch(w, @"^(?:(?:my|the|our|that)\s+)?(?:target|lock)$|^(?:it|them|her|him|that|that\s+ship)$")) return "";
            string t = TargetArg(what);
            return t == "next" || t == "previous" ? "" : t;
        }

        /// <summary>The ore a jettison order names ("" for the cheapest aboard).</summary>
        static string JettisonArg(string what)
        {
            string w = (what ?? "").Trim().ToLowerInvariant();
            w = Regex.Replace(w, @"\s+(?:overboard|over\s+the\s+side|out\s+the\s+airlock)$", "");
            w = Regex.Replace(w, @"^(?:all\s+(?:of\s+)?(?:the\s+|our\s+)?|the\s+|our\s+|some\s+)", "");
            w = Regex.Replace(w, @"\s+(?:ore|ores)$", "").Trim();
            if (w.Length == 0 || w == "cargo" || w == "ore" || w == "it" || w == "rocks" || w == "load" || w == "cheapest" || w == "cheapest ore"
                || w == "least valuable" || w == "least valuable ore" || w == "junk") return "";
            return w;
        }

        /// <summary>One order in words (no call to the crew before it); null if it isn't one.</summary>
        public static Order? One(string words)
        {
            string w = CoopBot.Plain(words ?? "").Replace('’', '\'').Trim().TrimEnd('?', '!', '.', ',').Trim();
            if (w.Length == 0) return null;
            Match m;
            // stopping what the crew is doing
            if (HelmRx.IsMatch(w)) return Make(Belay, "helm");
            if (BelayRx.IsMatch(w)) return Make(Belay);
            if (HelpRx.IsMatch(w)) return Make("help");
            // comms
            if ((m = RelayRx.Match(w)).Success)
            {
                string who = m.Groups["who"].Value.Trim().ToLowerInvariant();
                // ("tell me a joke": talk, not a message to pass on)
                if (who == "me" || who == "us") return null;
                who = Regex.IsMatch(who, @"^(?:the\s+)?wingm[ae]n$") ? "wingman"
                    : Regex.IsMatch(who, @"^(?:the\s+others|everyone|everybody|all\s+ships|all\s+players)$") ? "everyone" : m.Groups["who"].Value.Trim();
                return Make("relay", m.Groups["msg"].Value.Trim(), who);
            }
            if (LastRx.IsMatch(w)) return Make("lastmessage");
            if (StatusRx.IsMatch(w)) return Make("status");
            // ops
            if (CargoRx.IsMatch(w)) return Make("cargo");
            if ((m = JettisonRx.Match(w)).Success) return Make("jettison", JettisonArg(m.Groups["what"].Value));
            if (ScanRx.IsMatch(w)) return Make("scan");
            if (LaserOnRx.IsMatch(w)) return Make("laseron");
            if (LaserOffRx.IsMatch(w)) return Make("laseroff");
            // ("salvage my target", "salvage it": the wreck chosen, or the lock's: BridgeCrew)
            if (SalvageLockRx.IsMatch(w)) return Make("salvage", CoopBot.SalvageLocked);
            // tactical (missiles before the hangar's launch)
            if ((m = MissilesRx.Match(w)).Success) return Make("missiles", m.Groups["what"].Success ? AttackArg(m.Groups["what"].Value) : "");
            if (MainGunRx.IsMatch(w)) return Make("maingun");
            if (GunsFreeRx.IsMatch(w)) return Make("gunsfree");
            if (HoldFireRx.IsMatch(w)) return Make("holdfire");
            // flight
            if ((m = LaunchRx.Match(w)).Success)
            {
                string what = m.Groups["what"].Value.ToLowerInvariant();
                return Make(what.StartsWith("drone") ? "drones" : what.StartsWith("drop") ? "dropships" : "fighters");
            }
            if (WingAttackRx.IsMatch(w)) return Make("wingattack");
            if (WingEscortRx.IsMatch(w)) return Make("wingescort");
            if (WingReturnRx.IsMatch(w)) return Make("wingreturn");
            // helm
            if (ComeAboutRx.IsMatch(w)) return Make("comeabout");
            if (ApproachRx.IsMatch(w)) return Make("approach");
            if (StopRx.IsMatch(w)) return Make("stop");
            if (UndockRx.IsMatch(w)) return Make("undock");
            if (TakeOffRx.IsMatch(w)) return Make("takeoff");
            if ((m = LandRx.Match(w)).Success) return Make("land", m.Groups["where"].Success ? m.Groups["where"].Value.Trim() : "");
            if (WhereRx.IsMatch(w)) return Make("where");
            if ((m = DockRx.Match(w)).Success) return Make("dock", m.Groups["where"].Success ? NoThe(m.Groups["where"].Value) : "");
            if ((m = GotoRx.Match(w)).Success) return Make("goto", m.Groups["where"].Value.Trim());
            if ((m = FollowRx.Match(w)).Success)
            {
                string who = m.Groups["who"].Success ? NoThe(m.Groups["who"].Value) : "";
                return Make("follow", who.Equals("me", StringComparison.OrdinalIgnoreCase) ? "" : who);
            }
            // tactical: targets, and fights
            if (UntargetRx.IsMatch(w)) return Make("target", "clear");
            if ((m = TargetAloneRx.Match(w)).Success)
            {
                string what = m.Groups["what"].Value.ToLowerInvariant();
                return Make("target", what == "next" || what == "new" ? "next" : what == "previous" ? "previous" : "nearest");
            }
            if ((m = TargetRx.Match(w)).Success) return Make("target", TargetArg(m.Groups["what"].Value));
            if ((m = DefendRx.Match(w)).Success)
            {
                string who = NoThe(m.Groups["who"].Value);
                // ("cover me", "protect us": whatever is on our own ship)
                if (Regex.IsMatch(who, @"^(?:me|us|the\s+ship|our\s+ship)$", Rx)) return Make("attack");
                return Make("defend", who);
            }
            if ((m = AttackRx.Match(w)).Success)
            {
                string what = m.Groups["what"].Success ? m.Groups["what"].Value : "";
                // ("go after the platinum": mining, when it is ore that is asked for)
                if (what.Length > 0)
                {
                    CoopBot.MineTarget(what, out var oc);
                    if (oc.kind != Wingman.OreChoice.Kind.Nearest) return Make("mine", NoThe(what));
                }
                return Make("attack", AttackArg(what));
            }
            // the wingman's orders, where they mean something aboard
            var p = CoopBot.ParseOrder(w);
            if (p == null) return null;
            string arg = p.Value.arg ?? "";
            switch (p.Value.kind)
            {
                case "follow": return Make("follow", NoThe(arg));
                case "regroup": return Make("wingreturn");
                case "hold": return Make("stop");
                case "attack": return Make("attack", AttackArg(arg));
                case "assist": return Make("attack");
                case "defend": return arg.Length == 0 ? Make("attack") : Make("defend", NoThe(arg));
                case "where": return Make("where");
                case "goto": return Make("goto", arg);
                case "dock": return Make("dock");
                case "mine": return Make("mine", arg);
                case "sell": return Make("sell");
                case "salvage": return Make("salvage", arg);
                case "status": return Make("status");
                case "help": return Make("help");
                case "cargo": return Make("cargo");
                // (credits, cargo to hand over, a new name, the chat mode: the wingman's own)
                default: return null;
            }
        }

        // ------------------------------------------------------------ the help text

        /// <summary>An order as the help text shows it ("warp to &lt;place&gt;"), the station
        /// that does it, and what it reads as (the kind, and what it is to, with the example's
        /// words in place of the blanks: BridgeOrdersTests reads every one).</summary>
        public struct HelpItem
        {
            public Station station;
            public string say, kind, arg;
            public HelpItem(Station station, string say, string kind, string arg = "")
            {
                this.station = station;
                this.say = say;
                this.kind = kind;
                this.arg = arg;
            }
        }

        /// <summary>The blanks in the help text, and the words the tests fill them with.</summary>
        public static readonly (string blank, string example)[] Blanks =
        {
            ("<place>", "Gilgal"), ("<name>", "Fang Hunter"), ("<ship>", "the wingman"), ("<ore>", "platinum"), ("<message>", "mine"),
        };

        public static readonly HelpItem[] Help =
        {
            new HelpItem(Station.Helm, "warp to <place>", "goto", "Gilgal"),
            new HelpItem(Station.Helm, "fly to <place>", "goto", "Gilgal"),
            new HelpItem(Station.Helm, "dock", "dock"),
            new HelpItem(Station.Helm, "undock", "undock"),
            new HelpItem(Station.Helm, "land", "land"),
            new HelpItem(Station.Helm, "take off", "takeoff"),
            new HelpItem(Station.Helm, "full stop", "stop"),
            new HelpItem(Station.Helm, "come about", "comeabout"),
            new HelpItem(Station.Helm, "fly to the target", "approach"),
            new HelpItem(Station.Helm, "follow <ship>", "follow", "wingman"),
            new HelpItem(Station.Helm, "where are we", "where"),
            new HelpItem(Station.Tactical, "target the nearest", "target", "nearest"),
            new HelpItem(Station.Tactical, "next target", "target", "next"),
            new HelpItem(Station.Tactical, "target <name>", "target", "Fang Hunter"),
            new HelpItem(Station.Tactical, "target the wingman's", "target", "wingman"),
            new HelpItem(Station.Tactical, "clear the target", "target", "clear"),
            new HelpItem(Station.Tactical, "attack", "attack"),
            new HelpItem(Station.Tactical, "attack my target", "attack"),
            new HelpItem(Station.Tactical, "attack <name>", "attack", "Fang Hunter"),
            new HelpItem(Station.Tactical, "defend <ship>", "defend", "wingman"),
            new HelpItem(Station.Tactical, "fire missiles", "missiles"),
            new HelpItem(Station.Tactical, "charge the main gun", "maingun"),
            new HelpItem(Station.Tactical, "guns free", "gunsfree"),
            new HelpItem(Station.Tactical, "hold fire", "holdfire"),
            new HelpItem(Station.Flight, "launch fighters", "fighters"),
            new HelpItem(Station.Flight, "launch drones", "drones"),
            new HelpItem(Station.Flight, "launch dropships", "dropships"),
            new HelpItem(Station.Flight, "wing attack", "wingattack"),
            new HelpItem(Station.Flight, "wing escort", "wingescort"),
            new HelpItem(Station.Flight, "recall the wing", "wingreturn"),
            new HelpItem(Station.Ops, "mineral scan", "scan"),
            new HelpItem(Station.Ops, "mine", "mine"),
            new HelpItem(Station.Ops, "mine <ore>", "mine", "platinum"),
            new HelpItem(Station.Ops, "mining laser on", "laseron"),
            new HelpItem(Station.Ops, "mining laser off", "laseroff"),
            new HelpItem(Station.Ops, "salvage", "salvage"),
            new HelpItem(Station.Ops, "salvage my target", "salvage", CoopBot.SalvageLocked),
            new HelpItem(Station.Ops, "salvage it", "salvage", CoopBot.SalvageLocked),
            new HelpItem(Station.Ops, "sell the ore", "sell"),
            new HelpItem(Station.Ops, "cargo report", "cargo"),
            new HelpItem(Station.Ops, "jettison <ore>", "jettison", "platinum"),
            new HelpItem(Station.Comms, "tell the wingman <message>", "relay", "mine"),
            new HelpItem(Station.Comms, "tell everyone <message>", "relay", "mine"),
            new HelpItem(Station.Comms, "last message", "lastmessage"),
            new HelpItem(Station.Comms, "status report", "status"),
        };

        /// <summary>The help text for a station: who she is, what calls her and her orders
        /// ("HELM, Lieutenant Reyes (helm, navigation, nav): warp to &lt;place&gt;, ...").</summary>
        public static string HelpLine(Station s)
        {
            var o = Officer.For(s);
            return $"{Label(s)}, {o.rank} {Surname(o)} ({string.Join(", ", WordsFor(s))}): {string.Join(", ", Help.Where(h => h.station == s).Select(h => h.say))}";
        }

        /// <summary>The help text's last line: what goes for every station.</summary>
        public const string HelpAll = "ANY STATION, or \"Bridge\": belay that, I have the helm, help. Several at once: \"Helm, warp to Gilgal, then dock\".";
    }
}
