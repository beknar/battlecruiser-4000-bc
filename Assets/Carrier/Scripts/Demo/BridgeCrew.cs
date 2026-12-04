using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace CarrierGame.Demo
{
    /// <summary>
    /// The bridge crew of the player's own ship: five officers at their stations (Officer), who
    /// take orders (BridgeOrders: typed on the comms line, in single player as in co-op; never
    /// sent over comms; spoken ones come from VoiceInput) and carry them out, saying so
    /// (bridge_replies.json, raised as Replied: BridgeSpeech says each reply in her voice and puts
    /// up her card, OfficerCard; with the pause menu's "Bridge officers: text only" it is shown as
    /// text on the notices and the comms line instead, "HELM (Reyes): Aye. Laying in a course for
    /// Gilgal.").
    ///
    /// How each station does it:
    ///   - the flying and the fighting (warp to a place, attack, follow or defend a ship, mine,
    ///     salvage, sell) are a Wingman's, on the player's own ship in its crew mode: it is on only
    ///     while it has an order of the crew's to fly, so it never fights the player for the controls;
    ///   - travel at the place the ship is, docking and landing go the way the system map's buttons
    ///     and the K key do (NavigationMode.TravelTo, Docking, PlanetLanding);
    ///   - the rest press the player's own keys (CarrierDemoInput's methods): the targets, the
    ///     missiles, the bow gun, the guns, the hangar, the scan, the laser, the hold;
    ///   - comms passes a message to the wingman or everyone on the co-op channel (CoopChat.Say),
    ///     and with no co-op says there's no one to pass it to.
    /// Several orders in a line are carried out one after another. "Belay that" (cancel, as you
    /// were, I have the helm) stops what the crew is doing, and so does the player steering or
    /// moving the throttle: the helm says "You have the helm.". While the crew has the controls
    /// the HUD says what it is doing (HudLine: "HELM: warping to Gilgal").
    /// </summary>
    public class BridgeCrew : MonoBehaviour
    {
        public CarrierDemoInput demo;

        public static BridgeCrew Instance { get; private set; }

        /// <summary>An officer has answered: her station, what she said (without her name), and
        /// whether it is urgent (to go before other lines). BridgeSpeech says it in her voice and
        /// puts up her card; the crew shows it as text itself when the officers' cards are off.</summary>
        public static event Action<Station, string, bool> Replied;

        /// <summary>Which of her lines the reply being raised now (Replied) is ("ack_goto",
        /// "cant": bridge_replies.json's key), for the face on her card.</summary>
        public static string ReplyKey { get; private set; } = "";

        /// <summary>There's a crew to give orders to (the comms line opens for it without co-op).</summary>
        public static bool Aboard => Instance != null && Instance.isActiveAndEnabled && Instance.demo != null;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() { Instance = null; Replied = null; ReplyKey = ""; }

        void OnEnable() => Instance = this;
        void OnDisable() { if (Instance == this) Instance = null; }
        void OnDestroy() { if (pilot != null) Destroy(pilot.gameObject); }

        /// <summary>What the crew has said, by station and line (the tests read it).</summary>
        internal readonly List<(Station station, string key)> Said = new List<(Station, string)>();
        /// <summary>The last reply, as shown ("HELM (Reyes): Aye. Course laid in for Gilgal.").</summary>
        public string LastLine { get; private set; } = "";

        // ------------------------------------------------------------ what the crew is doing

        enum Result { Done, Going, Failed }

        /// <summary>An order being carried out, and how to tell it is over.</summary>
        class Task
        {
            public BridgeOrders.Order order;
            /// <summary>0 going on, 1 done, -1 it couldn't be.</summary>
            public Func<int> over;
            /// <summary>What it is doing, in a few words (the HUD).</summary>
            public Func<string> doing;
            /// <summary>What is said when it is done, or when it couldn't be.</summary>
            public Action done, failed;
            /// <summary>Calling it off (belay, a new order, the player steering).</summary>
            public Action stop;
            /// <summary>The crew has the controls: the player steering takes them back.</summary>
            public bool flying;
            /// <summary>Flown by the crew's pilot (it is turned off when no such order is on).</summary>
            public bool piloted;
        }

        Task task;
        readonly List<BridgeOrders.Order> pending = new List<BridgeOrders.Order>();
        Wingman pilot;
        string lastRemark = "";

        /// <summary>The crew's pilot (a Wingman in crew mode), once it has flown; on only while
        /// it has an order to fly.</summary>
        public Wingman Pilot => pilot;
        /// <summary>The crew has the controls now.</summary>
        public bool HasControls => task != null && task.flying;
        /// <summary>The station carrying out an order now (null: none).</summary>
        public Station? Busy => task != null ? task.order.station : (Station?)null;
        /// <summary>What the crew is doing ("" when nothing).</summary>
        public string Doing => task != null && task.doing != null ? task.doing() ?? "" : "";
        /// <summary>Orders still to come of the last line.</summary>
        public int Pending => pending.Count;

        /// <summary>The HUD's line while the crew has the controls ("HELM: warping to Gilgal");
        /// null otherwise.</summary>
        public static string HudLine
        {
            get
            {
                var c = Instance;
                if (c == null || !c.HasControls) return null;
                string d = c.Doing;
                return d.Length == 0 ? null : $"{BridgeOrders.Label(c.task.order.station)}: <color=#bfe6ff>{d}</color>";
            }
        }

        CarrierController Ship => demo != null ? demo.carrier : null;
        Vector3 Me => Ship.transform.position;
        NavigationMode Nav => demo != null ? demo.Navigation : null;

        // ------------------------------------------------------------ hearing orders

        /// <summary>A line typed on the comms line: true if it was the crew's, and then it is shown
        /// on the comms line, marked as to the bridge, and carried out (it isn't sent).</summary>
        public static bool Hear(string text) => Aboard && Instance.Take(text, true);

        /// <summary>Take a line: true if it was for the crew. In single player every line is, as
        /// there is no one else to talk to. In co-op a line that starts with a station or an
        /// officer is ("Helm, dock"; "Bridge, ..."), and one that calls nobody is when it is an
        /// order the crew understands and there's no AI wingman in this level to take it
        /// (UnaddressedIsCrews); with a wingman here it goes to the wingman on comms, as talk
        /// does. `typed`: from the comms line (shown there first).</summary>
        public bool Take(string text, bool typed = false)
        {
            if (demo == null || string.IsNullOrWhiteSpace(text)) return false;
            bool alone = !CoopClient.Active;
            var heard = BridgeOrders.Read(text, alone);
            if (heard == null && !alone && UnaddressedIsCrews(text))
            {
                var h = BridgeOrders.Read(text, true);
                if (h != null && h.Understood) heard = h;
            }
            if (heard == null) return false;
            if (typed) CoopChat.ShowLocal($"To the bridge: {CoopChat.Clean(text)}");
            // (single player: words for the wingman, with no wingman to give them to)
            if (alone && !heard.Understood && BridgeOrders.AddressedPart(text, out _) == null && CoopBot.AddressedPart(text, "Wingman") != null)
            {
                Say(Station.Comms, "nobody");
                return true;
            }
            Give(heard);
            return true;
        }

        /// <summary>The co-op routing rule: is a line that calls no station or officer the crew's,
        /// when it is an order they understand? In single player always. In co-op when there is
        /// no AI wingman in this level to take it (one in another system can't see the ship to
        /// help), and the line isn't to someone on the channel by name ("Wingman, ...", "Ann,
        /// ...", "everyone, ..."). With a wingman here it stays the wingman's.</summary>
        public static bool UnaddressedIsCrews(string text)
        {
            var c = CoopClient.Instance;
            if (c == null || !CoopClient.Active) return true;
            return UnaddressedIsCrews(text, c.Players, c.MyId, LevelHere(c));
        }

        /// <summary>The routing rule for a roster (the tests give one): `level`, the level this
        /// game is in (a scene's name, as the roster has it).</summary>
        public static bool UnaddressedIsCrews(string text, IEnumerable<CoopPlayer> players, int myId, string level)
        {
            var others = (players ?? Enumerable.Empty<CoopPlayer>()).Where(p => p != null && p.id != myId).ToList();
            if (others.Any(p => (p.ai || CoopBot.IsBot(p)) && p.level == level)) return false;
            return !ToSomeone(text, others.Select(p => p.name));
        }

        /// <summary>A line to someone on the channel by name: a wingman ("Wingman, ...", or any
        /// of `names`), or everyone ("all ships", "everyone").</summary>
        public static bool ToSomeone(string text, IEnumerable<string> names)
        {
            if (CoopBot.AddressedPart(text, "Wingman") != null) return true;
            foreach (var n in names ?? Enumerable.Empty<string>())
                if (!string.IsNullOrWhiteSpace(n) && CoopBot.AddressedPart(text, n.Trim()) != null) return true;
            return false;
        }

        /// <summary>The level this game is in, as the roster says it: my own entry's, else the
        /// room's, else the scene's name.</summary>
        static string LevelHere(CoopClient c)
        {
            var mine = c.Players.FirstOrDefault(p => p != null && p.id == c.MyId);
            if (mine != null && !string.IsNullOrEmpty(mine.level)) return mine.level;
            return !string.IsNullOrEmpty(c.RoomLevel) ? c.RoomLevel : SceneManager.GetActiveScene().name;
        }

        /// <summary>Carry out a line's orders: those over at once now, as they come; a line with
        /// one that takes time calls off what the crew was doing and runs its orders one after
        /// another.</summary>
        public void Give(BridgeOrders.Heard heard)
        {
            if (heard == null) return;
            if (!heard.Understood)
            {
                Say(heard.to ?? Station.Comms, heard.JustCalled ? "here" : "say_again");
                return;
            }
            var orders = new List<BridgeOrders.Order>(heard.orders);
            if (orders[0].kind == BridgeOrders.Belay)
            {
                Belay(orders[0]);
                orders.RemoveAt(0);
                if (orders.Count == 0) return;
            }
            // (mining and salvaging sell when the hold is full: "mine and sell" is mining)
            for (int i = orders.Count - 1; i > 0; i--)
                if (orders[i].kind == "sell" && (orders[i - 1].kind == "mine" || orders[i - 1].kind == "salvage")) orders.RemoveAt(i);
            // (one that goes on till another comes is over as soon as another comes)
            for (int i = orders.Count - 2; i >= 0; i--)
                if (BridgeOrders.Standing(orders[i].kind) && orders.Skip(i + 1).Any(x => !BridgeOrders.Instant(x.kind))) orders.RemoveAt(i);
            // (a target, missiles, a report: done now, whatever else is going on)
            if (orders.All(o => BridgeOrders.Instant(o.kind) || o.kind == BridgeOrders.Belay))
            {
                for (int i = 0; i < orders.Count; i++)
                {
                    pendingAfter = orders.Count - i - 1;
                    var r = Carry(orders[i]);
                    pendingAfter = 0;
                    if (r == Result.Failed) break;
                }
                return;
            }
            StopAll();
            pending.AddRange(orders);
            NextStep();
        }

        // the orders of a line of instant ones still to come (for "so the rest is off")
        int pendingAfter;

        void NextStep()
        {
            while (task == null && pending.Count > 0)
            {
                var o = pending[0];
                pending.RemoveAt(0);
                if (Carry(o) == Result.Failed) { pending.Clear(); return; }
            }
        }

        void Update()
        {
            if (Ship == null) return;
            // the player steering, or on the throttle, takes the controls back
            if (HasControls && (demo.PilotFlying || demo.PilotThrottle))
            {
                StopAll();
                Say(Station.Helm, "helm_back");
                return;
            }
            if (task != null)
            {
                int how = task.over != null ? task.over() : 1;
                if (how != 0)
                {
                    var t = task;
                    task = null;
                    if (how > 0) { t.done?.Invoke(); NextStep(); }
                    else { t.failed?.Invoke(); pending.Clear(); }
                }
            }
            // (the pilot flies the crew's orders only: off as soon as it has none)
            if (pilot != null && pilot.enabled && (task == null || !task.piloted)) StopPilot();
        }

        /// <summary>Whatever the crew is doing, and what was still to come, called off.</summary>
        void StopAll()
        {
            pending.Clear();
            var t = task;
            task = null;
            t?.stop?.Invoke();
            StopPilot();
        }

        /// <summary>The crew's pilot off, and the controls let go of if it had them.</summary>
        void StopPilot()
        {
            if (pilot == null) return;
            bool was = pilot.enabled;
            // (holding: the mining laser and the salvage beam off, the leader let go of)
            if (pilot.Current != Wingman.Order.Hold || pilot.HasLeader) pilot.Hold();
            pilot.enabled = false;
            if (was && demo != null) demo.autoRudder = demo.autoPitch = demo.autoElevator = demo.autoRoll = null;
        }

        /// <summary>The crew's pilot, on, for an order: the player's other autopilots stopped
        /// (one flies the ship at a time).</summary>
        Wingman FlyWith()
        {
            if (pilot == null)
            {
                var go = new GameObject("Bridge crew's pilot");
                go.transform.SetParent(transform, false);
                pilot = go.AddComponent<Wingman>();
                pilot.enabled = false;
                pilot.fightsBack = false;
                pilot.Sold += what => Say(Station.Ops, "done_sold", ("what", what));
                pilot.Remark += what =>
                {
                    // (the salvage run over: said as its outcome, not as a remark)
                    if (task != null && task.order.kind == "salvage" && what.StartsWith("nothing")) lastRemark = what;
                    else Say(Station.Ops, "remark", ("what", what));
                };
            }
            pilot.demo = demo;
            demo.StopAutopilotsBut(null);
            pilot.enabled = true;
            return pilot;
        }

        /// <summary>A task flown by the crew's pilot: its order over when `over` says, its
        /// failure said with what the pilot says it couldn't do.</summary>
        Task Piloted(BridgeOrders.Order o, Wingman pl, Func<int> over, Action done)
        {
            return new Task
            {
                order = o, over = over, done = done, flying = true, piloted = true,
                doing = () => pl.Doing,
                failed = () => Say(o.station, "cant", ("why", Rest(Why(pl.Doing)))),
                stop = () =>
                {
                    StopPilot();
                    // (on its way in to dock, at a market say: called off too)
                    Docking.Instance?.CancelApproach("belayed");
                    var nav = Nav;
                    if (nav != null && nav.Travelling) nav.Stop();
                },
            };
        }

        /// <summary>Why the pilot says it couldn't ("can't warp to Gilgal: under fire": "under fire").</summary>
        static string Why(string doing)
        {
            doing = doing ?? "";
            int at = doing.IndexOf(": ", StringComparison.Ordinal);
            return at >= 0 ? doing.Substring(at + 2) : doing.Length > 0 ? doing : "it couldn't be done";
        }

        /// <summary>A reason, with the rest of a line's orders said to be off when there are any.</summary>
        string Rest(string why) => pending.Count > 0 || pendingAfter > 0 ? $"{why}, so the rest is off" : why;

        // ------------------------------------------------------------ saying so

        /// <summary>An officer's reply to an order: said by the station that does it, which says
        /// it has it first when another station was called for it.</summary>
        void Say(BridgeOrders.Order o, string key, params (string blank, string value)[] blanks)
        {
            string line = BridgeReplies.Get(o.station, key, blanks);
            if (o.to.HasValue && o.to.Value != o.station) line = BridgeReplies.Get(o.station, "handoff") + " " + line;
            Show(o.station, key, line);
        }

        void Say(Station s, string key, params (string blank, string value)[] blanks) => Show(s, key, BridgeReplies.Get(s, key, blanks));

        void Show(Station s, string key, string text, bool urgent = false)
        {
            Said.Add((s, key));
            if (Said.Count > 100) Said.RemoveAt(0);
            ReplyKey = key ?? "";
            Replied?.Invoke(s, text, urgent);
            string line = $"{BridgeOrders.Label(s)} ({BridgeOrders.Surname(Officer.For(s))}): {text}";
            LastLine = line;
            // (on her card when the officers are shown, BridgeSpeech: there and only there; as
            // text on the notices and the comms line when they aren't)
            if (CarrierGame.Voice.BridgeSpeech.OnCard) return;
            Notices.Post(line);
            CoopChat.ShowLocal(line);
        }

        Result Fail(BridgeOrders.Order o, string why, string key = "cant", params (string blank, string value)[] more)
        {
            var blanks = new List<(string, string)>(more) { ("why", Rest(why)) };
            Say(o, key, blanks.ToArray());
            return Result.Failed;
        }

        void Belay(BridgeOrders.Order o)
        {
            Station who = o.arg == "helm" ? Station.Helm : task != null ? task.order.station : o.to ?? Station.Helm;
            StopAll();
            Say(who, o.arg == "helm" ? "helm_back" : "belay");
        }

        // ------------------------------------------------------------ carrying them out

        static bool Dead(Transform t) => t == null || !t.gameObject.activeInHierarchy || (t.TryGetComponent(out Health h) && h.Dead);
        static string Name(Transform t) => Wingman.NameOf(t);

        // (not "Start": Unity takes a method of that name for the MonoBehaviour message, and logs a
        // script error for its parameter)
        Result Carry(BridgeOrders.Order o)
        {
            var cc = Ship;
            if (cc == null) return Result.Failed;
            bool talk = o.station == Station.Comms || o.kind == BridgeOrders.Belay;
            if (cc.Destroyed && !talk) return Fail(o, "we've been destroyed: wait till she's back in action");
            switch (o.kind)
            {
                case BridgeOrders.Belay: Belay(o); return Result.Done;
                case "goto": return Goto(o);
                case "dock": return DockOrder(o);
                case "undock": return Undock(o);
                case "land": return Land(o);
                case "takeoff": return TakeOff(o);
                case "stop":
                {
                    StopPilot();
                    demo.StopAutopilotsBut(null);
                    cc.throttle = 0f;
                    Say(o, "done_stop");
                    return Result.Done;
                }
                case "comeabout":
                {
                    var t = cc.target;
                    if (t == null) return Fail(o, "we've no target: lock one first");
                    if (Targets.IsFriendly(t)) return Fail(o, $"{Name(t)} is friendly");
                    var combat = demo.Combat;
                    if (combat == null) return Fail(o, "she can't line up from here");
                    StopPilot();
                    Modes.Set(ModeOfPlay.Combat);
                    combat.StartLineUp();
                    if (!combat.LiningUp) return Fail(o, "she won't line up on it");
                    Say(o, "done_comeabout", ("target", Name(t)));
                    return Result.Done;
                }
                case "approach":
                {
                    var t = cc.target;
                    var fly = AutoFly.Instance;
                    if (t == null) return Fail(o, "we've no target: lock one first");
                    if (demo.Combat == null || fly == null) return Fail(o, "she can't fly to it from here");
                    StopPilot();
                    // (FlyToTarget again would turn it off)
                    if (!(fly.Active && fly.Label == Name(t))) demo.Combat.FlyToTarget();
                    Say(o, "done_approach", ("target", Name(t)));
                    return Result.Done;
                }
                case "follow":
                case "defend":
                {
                    var ship = FindShip(o.arg, out string name);
                    if (ship == null)
                        return Fail(o, o.arg.Length == 0 || IsWingman(o.arg) ? "there's no wingman in the game" : $"there's no {o.arg} out there");
                    var pl = FlyWith();
                    if (o.kind == "follow") pl.Follow(ship); else pl.Defend(ship);
                    Say(o, o.kind == "follow" ? "ack_follow" : "ack_defend", ("target", name));
                    // (on till another order comes)
                    task = Piloted(o, pl, () => pl.Current == Wingman.Order.Follow || pl.Current == Wingman.Order.Defend || pl.Fighting ? 0 : -1, null);
                    return Result.Going;
                }
                case "where":
                    Say(o, "done_where", ("what", WhereWeAre()));
                    return Result.Done;
                case "target": return TargetOrder(o);
                case "attack": return Attack(o);
                case "missiles": return Missiles(o);
                case "maingun":
                {
                    var gun = demo.MainGun;
                    if (gun == null) return Fail(o, "we've no main gun");
                    if (gun.Current == MainBeam.State.Charging) return Fail(o, "it's charging already");
                    if (gun.Current == MainBeam.State.Firing) return Fail(o, "it's firing now");
                    if (ShipSystems.WeaponsDownOn(cc)) return Fail(o, "our weapons are knocked out");
                    demo.ChargeMainGun();
                    if (gun.Current == MainBeam.State.Idle) return Fail(o, "it wouldn't charge");
                    Say(o, "done_maingun", ("target", cc.target != null ? Name(cc.target) : "ahead"));
                    return Result.Done;
                }
                case "gunsfree":
                case "holdfire":
                {
                    var guns = cc.mainTurrets;
                    if (guns == null || !guns.Any(g => g != null)) return Fail(o, "we've no guns");
                    bool on = o.kind == "gunsfree";
                    foreach (var g in guns) if (g) g.autoFire = on;
                    Notices.Post(on ? "Main guns: auto-fire ON" : "Main guns: auto-fire OFF");
                    Say(o, on ? "done_gunsfree" : "done_holdfire");
                    return Result.Done;
                }
                case "fighters":
                case "drones":
                case "dropships":
                    return Launch(o);
                case "wingattack":
                case "wingescort":
                case "wingreturn":
                    return WingOrder(o);
                case "scan":
                {
                    if (!demo.MineralScan(out string why)) return Fail(o, why);
                    Say(o, "done_scan");
                    return Result.Done;
                }
                case "laseron":
                case "laseroff":
                {
                    var laser = demo.Laser;
                    if (laser == null) return Fail(o, "we've no mining laser");
                    bool want = o.kind == "laseron";
                    // (the crew mining: that is called off, or it would turn the laser on again)
                    if (task != null && task.order.kind == "mine") StopAll();
                    if (laser.On == want) return Fail(o, want ? "the laser's on already" : "the laser's off already");
                    if (!demo.ToggleMiningLaser(out string why)) return Fail(o, why);
                    Say(o, want ? "done_laseron" : "done_laseroff");
                    return Result.Done;
                }
                case "mine": return Mine(o);
                case "salvage": return SalvageOrder(o);
                case "sell":
                {
                    var hold = demo.Cargo;
                    if (hold == null) return Fail(o, "we've no cargo hold");
                    if (hold.OreTonnes < 0.5f) return Fail(o, "there's no ore aboard to sell");
                    var pl = FlyWith();
                    int sales = pl.Sales;
                    pl.SellNow();
                    Say(o, "ack_sell");
                    // (the sale is said as it is made, Sold; over once she is out of the market)
                    task = Piloted(o, pl, () => pl.Current == Wingman.Order.Mine ? 0 : pl.Sales > sales ? 1 : -1, null);
                    return Result.Going;
                }
                case "cargo":
                {
                    var hold = demo.Cargo;
                    if (hold == null) return Fail(o, "we've no cargo hold");
                    MiningDisplay.ManifestOpen = true;
                    Say(o, "done_cargo", ("what", CoopBot.CargoLine(hold)));
                    return Result.Done;
                }
                case "jettison": return Jettison(o);
                case "relay": return Relay(o);
                case "lastmessage": return LastMessage(o);
                case "status":
                    Say(o, "done_status", ("what", Status()));
                    return Result.Done;
                case "help":
                    foreach (Station s in Enum.GetValues(typeof(Station))) CoopChat.ShowLocal(BridgeOrders.HelpLine(s));
                    CoopChat.ShowLocal(BridgeOrders.HelpAll);
                    // (and the whole list, with the wingman's, on screen: OrdersPanel)
                    OrdersPanel.Open();
                    Notices.Post("The bridge crew's orders are on the comms line (F1: the ORDERS list)");
                    return Result.Done;
            }
            return Fail(o, "that isn't an order I know");
        }

        // ---- the helm

        Result Goto(BridgeOrders.Order o)
        {
            var p = CoopBot.Place(o.arg);
            if (p == null) return Fail(o, o.arg.Length > 0 ? $"there's no {o.arg} on the charts" : "where to? Name the place");
            Vector3 me = Me;
            var nav = Nav;
            var here = Places.At(me);
            // a point of interest at the place we're at: flown to, as the map's FLY TO does
            if (nav != null && !Places.IsPlace(p) && here != null && Places.PlaceOf(p) == here)
            {
                if (Vector3.Distance(me, p.ArrivalPoint(me)) < 2500f) { Say(o, "already_there", ("place", p.displayName)); return Result.Done; }
                string why = Docking.Busy ? "we're docked: undock first" : PlanetLanding.Busy ? "we're on the ground: take off first"
                           : demo.Warp != null && demo.Warp.Current != WarpDrive.State.Ready ? "we're in warp" : null;
                if (why != null) return Fail(o, why);
                StopPilot();
                Modes.Set(ModeOfPlay.Navigation);
                int arrivals = nav.Arrivals;
                if (!nav.TravelTo(p, NavigationMode.Then.Arrive)) return Fail(o, $"the auto-travel won't take her to {p.displayName}");
                Say(o, "ack_flyto", ("place", p.displayName));
                task = new Task
                {
                    order = o, flying = true,
                    doing = () => $"flying to {p.displayName}",
                    over = () => nav.Arrivals > arrivals ? 1 : nav.Travelling ? 0 : -1,
                    done = () => Say(Station.Helm, "done_goto", ("place", p.displayName)),
                    failed = () => Say(Station.Helm, "cant", ("why", Rest($"we stopped short of {p.displayName}"))),
                    stop = () => { if (nav.Travelling) nav.Stop(); },
                };
                return Result.Going;
            }
            // anywhere else: a warp there
            if (Vector3.Distance(me, p.Position) < Mathf.Max(20000f, p.arrivalDistance * 2f)) { Say(o, "already_there", ("place", p.displayName)); return Result.Done; }
            var drive = demo.Warp;
            if (drive == null) return Fail(o, "we've no warp drive");
            if (PlanetLanding.Busy) return Fail(o, "we're on the ground: take off first");
            // (docked: the pilot undocks first)
            if (!Docking.Busy && !drive.CanWarp(out string no)) return Fail(o, no, "cant_goto", ("place", p.displayName));
            var pl = FlyWith();
            pl.Goto(p);
            Say(o, "ack_goto", ("place", p.displayName));
            // (the pilot calls it arrived within 20 km, still in the warp's last stretch: over
            // once the drive is out of it, so "we've arrived" isn't said in the tunnel, and a
            // "then dock" after it isn't refused as in warp; its "arrived" kept, as holding
            // after it says "holding position")
            bool arrived = false;
            var t = Piloted(o, pl, () =>
            {
                if (pl.Current == Wingman.Order.Goto) return 0;
                if (pl.Doing.StartsWith("arrived")) arrived = true;
                if (!arrived) return -1;
                return drive.Current == WarpDrive.State.Ready ? 1 : 0;
            }, () => Say(Station.Helm, "done_goto", ("place", p.displayName)));
            t.failed = () => Say(Station.Helm, "cant_goto", ("place", p.displayName), ("why", Rest(Why(pl.Doing))));
            task = t;
            return Result.Going;
        }

        /// <summary>The nearest friendly station or base to dock at, at the place we're at.</summary>
        Installation DockHere()
        {
            var here = Places.At(Me);
            Installation best = null;
            float bd = float.MaxValue;
            foreach (var i in Installation.All)
            {
                if (i == null || !i.canDock || i.hostile || i.Point == null) continue;
                if ((Places.PlaceOf(i.Point) ?? i.Point) != here) continue;
                float d = (i.BerthPosition - Me).sqrMagnitude;
                if (d < bd) { bd = d; best = i; }
            }
            return best;
        }

        Result DockOrder(BridgeOrders.Order o)
        {
            var d = Docking.Instance;
            if (d == null) return Fail(o, "there's nowhere to dock here");
            if (Docking.Docked) return Fail(o, $"we're docked at {(d.At != null ? d.At.displayName : "a station")} already");
            if (d.Current != Docking.State.Free) return Fail(o, "we're docking already");
            if (PlanetLanding.Busy) return Fail(o, "we're on the ground: take off first");
            var s = d.Candidate(out string why);
            var nav = Nav;
            // (a station asked for by name: one here is flown in to; one elsewhere needs a warp first)
            Installation named = null;
            if (o.arg.Length > 0)
            {
                named = Installation.All.FirstOrDefault(i => i != null && i.canDock && !i.hostile && i.displayName.IndexOf(o.arg, StringComparison.OrdinalIgnoreCase) >= 0);
                if (named == null) return Fail(o, $"there's nowhere called {o.arg} to dock");
                if (named != s)
                {
                    var wp = named.Point;
                    if (wp == null || (Places.PlaceOf(wp) ?? wp) != Places.At(Me)) return Fail(o, $"{named.displayName} isn't here: warp there first");
                    s = null;
                }
            }
            Installation at;
            StopPilot();
            if (s != null)
            {
                // in its approach: K's docking (in range, brought in; farther out, flown in first)
                if (why != "") return Fail(o, why);
                if (!d.Dock()) return Fail(o, $"the docking computer won't take her in to {s.displayName}");
                at = s;
            }
            else
            {
                at = named ?? DockHere();
                if (at == null || at.Point == null || nav == null) return Fail(o, "there's nowhere to dock in range");
                Modes.Set(ModeOfPlay.Navigation);
                if (!nav.TravelTo(at.Point, NavigationMode.Then.Dock)) return Fail(o, $"the auto-travel won't take her to {at.displayName}");
            }
            Say(o, "ack_dock", ("place", at.displayName));
            float began = Time.time;
            task = new Task
            {
                order = o, flying = true,
                doing = () => Docking.Busy ? $"docking at {at.displayName}" : $"flying in to {at.displayName}",
                over = () => Docking.Docked ? 1 : Docking.Busy || (nav != null && nav.Travelling) || Time.time - began < 0.5f ? 0 : -1,
                done = () => Say(Station.Helm, "done_dock", ("place", at.displayName)),
                failed = () => Say(Station.Helm, "cant", ("why", Rest($"the docking at {at.displayName} was called off"))),
                stop = () =>
                {
                    d.CancelApproach("belayed");
                    if (nav != null && nav.Travelling) nav.Stop();
                },
            };
            return Result.Going;
        }

        Result Undock(BridgeOrders.Order o)
        {
            var d = Docking.Instance;
            if (!Docking.Docked) return Fail(o, d != null && d.Current == Docking.State.Undocking ? "we're undocking already" : "we're not docked");
            string from = d.At != null ? d.At.displayName : "the station";
            StopPilot();
            if (!d.Undock()) return Fail(o, "the moorings won't release");
            Say(o, "ack_undock", ("place", from));
            task = new Task
            {
                order = o,
                doing = () => $"undocking from {from}",
                over = () => d == null || d.Current == Docking.State.Free ? 1 : 0,
                done = () => Say(Station.Helm, "done_undock", ("place", from)),
            };
            return Result.Going;
        }

        Result Land(BridgeOrders.Order o)
        {
            var pl = PlanetLanding.Instance;
            if (pl == null) return Fail(o, "there's nowhere to land here");
            if (PlanetLanding.OnSurface) return Fail(o, "we're on the ground already");
            if (PlanetLanding.Busy || pl.Autopilot) return Fail(o, "we're landing already");
            var nav = Nav;
            string where;
            // a pad named, at the place we're at: flown to and landed on, as K does from the menu
            var pad = o.arg.Length > 0 ? CoopBot.Place(o.arg) : null;
            if (pad != null && nav != null && !Places.IsPlace(pad) && Places.PlaceOf(pad) == Places.At(Me) && NavigationMode.FinishFor(pad) == NavigationMode.Then.Land)
            {
                StopPilot();
                Modes.Set(ModeOfPlay.Navigation);
                if (!nav.TravelTo(pad, NavigationMode.Then.Land)) return Fail(o, $"the auto-travel won't take her to {pad.displayName}");
                where = pad.displayName;
            }
            else
            {
                if (!pl.CanLand(out var body, out string why)) return Fail(o, why);
                StopPilot();
                demo.StopAutopilotsBut(null);
                if (!pl.Land()) return Fail(o, "the landing was refused");
                where = body.LandingBody.displayName;
            }
            Say(o, "ack_land", ("place", where));
            float began = Time.time;
            task = new Task
            {
                order = o, flying = true,
                doing = () => $"landing on {where}",
                over = () => PlanetLanding.OnSurface ? 1 : PlanetLanding.Busy || pl.Autopilot || (nav != null && nav.Travelling) || Time.time - began < 1f ? 0 : -1,
                done = () => Say(Station.Helm, "done_land", ("place", where)),
                failed = () => Say(Station.Helm, "cant", ("why", Rest("the landing was called off"))),
                stop = () =>
                {
                    if (pl != null && pl.Autopilot) pl.CancelAutoLand();
                    if (nav != null && nav.Travelling) nav.Stop();
                },
            };
            return Result.Going;
        }

        Result TakeOff(BridgeOrders.Order o)
        {
            var pl = PlanetLanding.Instance;
            if (pl == null || !PlanetLanding.OnSurface) return Fail(o, "we're not on the ground");
            StopPilot();
            if (!pl.Climb()) return Fail(o, "she won't lift off");
            Say(o, "ack_takeoff");
            float began = Time.time;
            task = new Task
            {
                order = o,
                doing = () => "climbing to orbit",
                over = () => pl == null || pl.Current == PlanetLanding.State.InSpace ? 1 : Time.time - began > 180f ? -1 : 0,
                done = () => Say(Station.Helm, "done_takeoff"),
                failed = () => Say(Station.Helm, "cant", ("why", Rest("the climb didn't make orbit"))),
            };
            return Result.Going;
        }

        static bool IsWingman(string s) => System.Text.RegularExpressions.Regex.IsMatch((s ?? "").Trim(), @"^(?:the\s+|our\s+)?wingm[ae]n$", System.Text.RegularExpressions.RegexOptions.IgnoreCase);

        /// <summary>A ship of ours by name: the wingman ("" or "wingman": an AI wingman in co-op),
        /// another player, or a ship of the fleet; null if there's none.</summary>
        Transform FindShip(string arg, out string name)
        {
            name = "";
            string a = (arg ?? "").Trim();
            bool wingman = a.Length == 0 || IsWingman(a);
            var c = CoopClient.Instance;
            var w = CoopWorld.Instance;
            if (CoopClient.Active && c != null && w != null)
                foreach (var p in c.Players)
                {
                    if (p == null || p.id == c.MyId) continue;
                    if (wingman ? !CoopBot.IsBot(p) : p.name.IndexOf(a, StringComparison.OrdinalIgnoreCase) < 0) continue;
                    var r = w.RemoteOf(p.id);
                    if (r == null) continue;
                    name = p.name;
                    return r.transform;
                }
            var fleet = FleetDirector.Instance;
            if (!wingman && fleet != null)
                foreach (var s in fleet.Ships)
                    if (s != null && !string.IsNullOrEmpty(s.displayName) && s.displayName.IndexOf(a, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        name = s.displayName;
                        return s.transform;
                    }
            return null;
        }

        /// <summary>Where the ship is, as the helm says it ("near Gilgal, 12 km off").</summary>
        string WhereWeAre()
        {
            if (Docking.Docked && Docking.Instance.At != null) return $"docked at {Docking.Instance.At.displayName}";
            if (PlanetLanding.OnSurface && PlanetLanding.Instance.Body != null) return $"down on {PlanetLanding.Instance.Body.displayName}";
            var near = WarpPoint.Nearest(Me);
            if (near == null) return "out in open space";
            return $"near {near.displayName}, {CoopBot.HowFar(Vector3.Distance(near.Position, Me))} off";
        }

        // ---- tactical

        /// <summary>The nearest hostile the sensors see and the T key would target.</summary>
        Transform NearestHostile()
        {
            Vector3 me = Me;
            Transform best = null;
            float bd = float.MaxValue;
            foreach (var t in Targets.All)
            {
                if (t == null || !t.gameObject.activeInHierarchy) continue;
                if (!t.TryGetComponent(out TargetInfo info) || !info.Hostile) continue;
                if (t.TryGetComponent(out Health h) && h.Dead) continue;
                if (Sensors.Hidden(t) || !TargetDisplay.InRange(t, me)) continue;
                float d = (t.position - me).sqrMagnitude;
                if (d < bd) { bd = d; best = t; }
            }
            return best;
        }

        /// <summary>A target by name: an enemy (as the wingman finds one), else anything
        /// targetable whose name has it in.</summary>
        Transform Named(string name)
        {
            var t = Wingman.FindTargetLoose(name, Me);
            if (t != null) return t;
            return Targets.AllWithFriendly().FirstOrDefault(x => x != null && x.gameObject.activeInHierarchy && Name(x).IndexOf(name, StringComparison.OrdinalIgnoreCase) >= 0);
        }

        /// <summary>What the AI wingman has locked (co-op), or null and why not.</summary>
        static Transform WingmanLock(out string why)
        {
            why = "there's no wingman in the game";
            var c = CoopClient.Instance;
            var w = CoopWorld.Instance;
            if (!CoopClient.Active || c == null || w == null) return null;
            foreach (var p in c.Players)
            {
                if (p == null || p.id == c.MyId || !CoopBot.IsBot(p)) continue;
                var r = w.RemoteOf(p.id);
                if (r == null) { why = $"I can't see {p.name}'s ship from here"; continue; }
                var t = Wingman.LockOf(r);
                if (t != null) return t;
                why = $"{p.name} has nothing locked";
            }
            return null;
        }

        Result TargetOrder(BridgeOrders.Order o)
        {
            var cc = Ship;
            Transform t;
            switch (o.arg)
            {
                case "clear":
                    if (cc.target == null) return Fail(o, "we've nothing locked");
                    demo.ClearTarget();
                    Say(o, "done_cleartarget");
                    return Result.Done;
                case "next":
                case "previous":
                    if (o.arg == "next") demo.NextTarget(); else demo.PreviousTarget();
                    if (cc.target == null) return Fail(o, "there's nothing in range to target");
                    Say(o, "done_target", ("target", Name(cc.target)));
                    return Result.Done;
                case "nearest":
                    t = NearestHostile();
                    if (t == null) return Fail(o, "there's nothing hostile on the scope");
                    break;
                case "wingman":
                    t = WingmanLock(out string why);
                    if (t == null) return Fail(o, why);
                    break;
                default:
                    t = Named(o.arg);
                    if (t == null) return Fail(o, $"there's nothing called {o.arg} on the scope");
                    break;
            }
            demo.SelectTarget(t);
            Say(o, "done_target", ("target", Name(t)));
            return Result.Done;
        }

        /// <summary>Hostile, by its target info (on it, or on what it is part of).</summary>
        static bool Hostile(Transform t)
        {
            if (t == null || Targets.IsFriendly(t)) return false;
            var info = t.GetComponentInParent<TargetInfo>();
            return info != null && info.Hostile;
        }

        /// <summary>Its side, as the target display says it ("friendly", "neutral"; "unknown" with
        /// no target info).</summary>
        static string SideOf(Transform t)
        {
            if (Targets.IsFriendly(t)) return "friendly";
            var info = t != null ? t.GetComponentInParent<TargetInfo>() : null;
            return info != null ? info.FactionLabel.ToLowerInvariant() : "unknown";
        }

        /// <summary>Destroyed: gone for good, or dead (one that respawns waits dead).</summary>
        static bool Destroyed(Transform t) => t == null || (t.TryGetComponent(out Health h) && h.Dead);

        /// <summary>"attack", "attack my target" (arg ""): the lock, if it is hostile (one that
        /// isn't is refused, with its name and side); with nothing locked, or the lock destroyed,
        /// the nearest hostile, and the reply says it is the nearest. "attack the nearest", or a
        /// target by name. Over, done, when it is destroyed; if the pilot lets it go first, the
        /// reason is said (gone from the scope, out of sensor range).</summary>
        Result Attack(BridgeOrders.Order o)
        {
            var cc = Ship;
            Transform t;
            bool nearest = false;
            if (o.arg.Length == 0)
            {
                var locked = cc.target;
                if (locked != null && !Dead(locked))
                {
                    if (!Hostile(locked)) return Fail(o, $"{Name(locked)} isn't hostile: it's {SideOf(locked)}");
                    t = locked;
                }
                else
                {
                    t = NearestHostile();
                    nearest = true;
                    if (t == null)
                        return Fail(o, locked != null ? $"{Name(locked)} is destroyed already, and there's nothing else hostile on the scope" : "there's nothing hostile on the scope");
                }
            }
            else
            {
                t = o.arg == "nearest" ? NearestHostile() : Named(o.arg);
                if (t == null) return Fail(o, o.arg != "nearest" ? $"there's nothing called {o.arg} on the scope" : "there's nothing hostile on the scope");
            }
            if (!Hostile(t)) return Fail(o, $"{Name(t)} isn't hostile: it's {SideOf(t)}");
            string name = Name(t);
            var pl = FlyWith();
            pl.Attack(t);
            Say(o, "ack_attack", ("target", nearest ? $"{name}, the nearest hostile" : name));
            var fight = Piloted(o, pl, () => AttackOver(t, pl), () => Say(Station.Tactical, "done_attack", ("target", name)));
            fight.failed = () => Say(Station.Tactical, "cant", ("why", Rest(AttackLost(t, name, pl))));
            task = fight;
            return Result.Going;
        }

        /// <summary>How an attack on `t` is going: 1 done (it is destroyed: the pilot's "target
        /// destroyed" is the order done, not a "can't"), 0 going on, -1 over without it (gone from
        /// the scope, or let go of: AttackLost says why).</summary>
        int AttackOver(Transform t, Wingman pl)
        {
            if (Destroyed(t)) return 1;
            // (not destroyed, but gone: warped out, or taken off the scope; the pilot would go
            // after the next one it found, which isn't what was ordered)
            if (!t.gameObject.activeInHierarchy) return -1;
            return pl.Current == Wingman.Order.Attack ? 0 : -1;
        }

        /// <summary>Why an attack is over without `t` destroyed, as tactical says it.</summary>
        string AttackLost(Transform t, string name, Wingman pl)
        {
            if (t == null) return $"we've lost {name}";
            if (!t.gameObject.activeInHierarchy) return $"{name} has gone off the scope: it warped out, or left";
            if (Sensors.Hidden(t) || !TargetDisplay.InRange(t, Me)) return $"we've lost {name}: it's out of sensor range";
            string why = Why(pl.Doing);
            return why == "target destroyed" ? $"the pilot broke off from {name}" : why;
        }

        Result Missiles(BridgeOrders.Order o)
        {
            var cc = Ship;
            if (!cc.HasMissiles) return Fail(o, "we've no missiles, guns only");
            if (o.arg.Length > 0)
            {
                var at = o.arg == "nearest" ? NearestHostile() : Named(o.arg);
                if (at == null) return Fail(o, $"there's nothing called {o.arg} on the scope");
                demo.SelectTarget(at);
            }
            var t = cc.target;
            if (t == null) return Fail(o, "we've no target: lock one first");
            if (Targets.IsFriendly(t)) return Fail(o, $"{Name(t)} is friendly");
            if (cc.missiles.Stock == 0) return Fail(o, "we're out of missiles: rearm at a station or a site");
            if (ShipSystems.WeaponsDownOn(cc)) return Fail(o, "our weapons are knocked out");
            demo.FireMissiles();
            Say(o, "done_missiles", ("target", Name(t)));
            return Result.Done;
        }

        // ---- flight

        Result Launch(BridgeOrders.Order o)
        {
            var cc = Ship;
            if (!cc.HasHangar) return Fail(o, "we've no hangar: no fighters, drones or dropships");
            bool flanks = cc.flankBays != null && cc.flankBays.Any(b => b != null);
            switch (o.kind)
            {
                case "fighters":
                    if (cc.fighterPrefab == null || !flanks) return Fail(o, "we carry no fighters");
                    if (cc.fighterStock <= 0) return Fail(o, "the hangar's out of fighters");
                    if (cc.flankBays.All(b => b == null || b.Busy)) return Fail(o, "the bays are busy launching");
                    demo.LaunchFighters();
                    break;
                case "drones":
                    if (cc.dronePrefab == null || !flanks) return Fail(o, "we carry no drones");
                    if (cc.droneStock <= 0) return Fail(o, "the hangar's out of drones");
                    if (cc.flankBays.All(b => b == null || b.Busy)) return Fail(o, "the bays are busy launching");
                    demo.LaunchDrones();
                    break;
                default:
                    if (cc.dropshipPrefab == null || cc.ventralHangar == null) return Fail(o, "we carry no dropships");
                    if (cc.dropshipStock <= 0) return Fail(o, "the hangar's out of dropships");
                    if (cc.ventralHangar.Busy) return Fail(o, "the hangar is busy launching");
                    demo.LaunchDropships();
                    break;
            }
            Say(o, "done_" + o.kind);
            return Result.Done;
        }

        Result WingOrder(BridgeOrders.Order o)
        {
            var cc = Ship;
            if (!cc.HasHangar) return Fail(o, "we've no hangar, so no wing");
            if (cc.Wing.Count == 0) return Fail(o, "the wing's all aboard: launch it first");
            if (o.kind == "wingattack")
            {
                var t = cc.target;
                if (t == null) return Fail(o, "we've no target: lock one first");
                if (Targets.IsFriendly(t)) return Fail(o, $"{Name(t)} is friendly");
                demo.WingAttack();
                Say(o, "done_wingattack", ("target", Name(t)));
                return Result.Done;
            }
            if (o.kind == "wingescort") demo.WingEscort(); else demo.WingReturn();
            Say(o, "done_" + o.kind);
            return Result.Done;
        }

        // ---- ops

        Result Mine(BridgeOrders.Order o)
        {
            if (demo.Laser == null || demo.Sensor == null || demo.Cargo == null || demo.Mining == null) return Fail(o, "we've no mining gear");
            string name = CoopBot.MineTarget(o.arg, out var choice);
            WarpPoint field = null;
            if (name.Length > 0)
            {
                field = CoopBot.Place(name);
                if (field == null || field.kind != WarpPoint.Kind.AsteroidField)
                    return Fail(o, choice.kind == Wingman.OreChoice.Kind.Nearest && name.IndexOf(' ') < 0
                        ? $"I know no asteroid field or ore called {name}" : $"I know no asteroid field called {name}");
            }
            var pl = FlyWith();
            pl.Mine(field, choice);
            int sales = pl.Sales;
            string place = field != null ? field.displayName : "the nearest asteroid field";
            if (choice.kind == Wingman.OreChoice.Kind.Mineral) Say(o, "ack_mine_ore", ("ore", choice.MineralName), ("place", place));
            else Say(o, "ack_mine", ("place", choice.kind == Wingman.OreChoice.Kind.MostValuable ? place + " for the most valuable ore" : place));
            // (on till another order comes; in a chain, over with the first load sold)
            task = Piloted(o, pl, () => pl.Current != Wingman.Order.Mine ? -1 : pending.Count > 0 && pl.Sales > sales ? 1 : 0, null);
            return Result.Going;
        }

        /// <summary>"salvage my target", "salvage it": the wreck meant. Wrecks can't be locked
        /// (they are the combat menu's, not targets), so it is, in turn: the wreck chosen in the
        /// combat menu or being worked by the beam; the wreck of the lock, destroyed (matched by
        /// its Health: Wreck.From), or of the ship that was locked when it died (Salvage's
        /// TargetWreck); else null and why: the lock isn't a wreck yet, or nothing is chosen.</summary>
        Wreck LockedWreck(out string why)
        {
            why = null;
            var sv = Salvage.Instance;
            if (sv.Working != null && !sv.Working.Empty) return sv.Working;
            if (sv.Chosen != null && !sv.Chosen.Empty) return sv.Chosen;
            var locked = Ship.target;
            if (locked != null)
            {
                string name = Name(locked);
                var h = locked.GetComponentInParent<Health>();
                if (h != null && h.Dead)
                {
                    var w = Wreck.All.FirstOrDefault(x => x != null && !x.Empty && x.From == h);
                    if (w != null) return w;
                    why = $"there's nothing left of {name} to salvage";
                    return null;
                }
                if (locked.gameObject.activeInHierarchy)
                {
                    why = Hostile(locked) ? $"{name} isn't a wreck yet" : $"{name} is {SideOf(locked)}, not a wreck";
                    return null;
                }
            }
            var gone = sv.TargetWreck();
            if (gone != null) return gone;
            why = "nothing chosen to salvage: choose a wreck in the combat menu, or lock a ship and destroy it";
            return null;
        }

        Result SalvageOrder(BridgeOrders.Order o)
        {
            if (demo.Cargo == null) return Fail(o, "we've no cargo hold");
            if (Salvage.Instance == null) return Fail(o, "we've no salvage beam");
            string name = Wingman.WreckName(o.arg);
            Wreck w;
            if (o.arg == CoopBot.SalvageLocked)
            {
                w = LockedWreck(out string why);
                if (w == null) return Fail(o, why);
                name = w.Of;
            }
            else if (name.Length > 0)
            {
                w = Wingman.WreckNamed(name, Me);
                if (w == null) return Fail(o, $"there's no wreck of {name} to salvage");
            }
            else
            {
                w = Wingman.NearestWreck(Me);
                if (w == null) return Fail(o, "there are no wrecks within 30 km");
            }
            var pl = FlyWith();
            lastRemark = "";
            pl.SalvageWrecks(w, name);
            Say(o, "ack_salvage", ("target", w.Of));
            task = Piloted(o, pl, () => pl.Current == Wingman.Order.Salvage ? 0 : pl.SalvageFinished ? 1 : -1,
                           () => Say(Station.Ops, "done_salvage", ("what", lastRemark.Length > 0 ? lastRemark : "nothing left to take")));
            return Result.Going;
        }

        Result Jettison(BridgeOrders.Order o)
        {
            var hold = demo.Cargo;
            if (hold == null) return Fail(o, "we've no cargo hold");
            Mineral m;
            if (o.arg.Length == 0)
            {
                var cheapest = hold.Cheapest();
                if (cheapest == null) return Fail(o, "there's no ore in the hold");
                m = cheapest.Value;
            }
            else
            {
                if (!Minerals.TryParse(o.arg, out m)) return Fail(o, $"I know no ore called {o.arg}");
                if (hold[m] <= 0f) return Fail(o, $"there's no {Minerals.Name(m).ToLowerInvariant()} aboard");
            }
            demo.Jettison(m);
            Say(o, "done_jettison", ("ore", Minerals.Name(m).ToLowerInvariant()));
            return Result.Done;
        }

        // ---- comms

        Result Relay(BridgeOrders.Order o)
        {
            var c = CoopClient.Instance;
            if (!CoopClient.Active || c == null) { Say(o, "nobody"); return Result.Failed; }
            string to, text;
            if (o.who == "wingman")
            {
                var bot = c.Players.FirstOrDefault(p => p != null && p.id != c.MyId && CoopBot.IsBot(p));
                if (bot == null) return Fail(o, "there's no wingman in the game");
                to = bot.name;
                text = $"{bot.name}, {o.arg}";
            }
            else if (o.who == "everyone")
            {
                to = "everyone";
                text = $"Everyone, {o.arg}";
            }
            else
            {
                var p = c.Players.FirstOrDefault(x => x != null && x.id != c.MyId && x.name.IndexOf(o.who, StringComparison.OrdinalIgnoreCase) >= 0);
                if (p == null) return Fail(o, $"there's no one called {o.who} on the channel");
                to = p.name;
                text = $"{p.name}, {o.arg}";
            }
            if (!CoopChat.Say(text)) return Fail(o, "the channel's down");
            Say(o, "done_relay", ("target", to), ("what", o.arg));
            return Result.Done;
        }

        Result LastMessage(BridgeOrders.Order o)
        {
            int me = CoopClient.Instance != null ? CoopClient.Instance.MyId : 0;
            for (int i = CoopChat.Lines.Count - 1; i >= 0; i--)
            {
                var l = CoopChat.Lines[i];
                if (l.from == CoopChat.LocalId || l.from == me) continue;
                Say(o, "done_lastmessage", ("what", CoopChat.Shown(l)));
                return Result.Done;
            }
            if (!CoopClient.Active) { Say(o, "nobody"); return Result.Failed; }
            return Fail(o, "nothing has come in on the channel yet");
        }

        static string Percent(float f) => $"{Mathf.RoundToInt(Mathf.Clamp01(f) * 100f)}%";

        /// <summary>The status report: hull, shield, the drive, where we are, the target, and
        /// what the crew is doing.</summary>
        string Status()
        {
            var cc = Ship;
            var parts = new List<string>();
            var hull = demo.Hull;
            if (hull != null) parts.Add($"hull {Percent(hull.Current / Mathf.Max(1f, hull.maxHealth))}");
            var shield = demo.ShieldGen;
            if (shield != null) parts.Add(shield.Up ? $"shield {Percent(shield.Fraction)}" : "shield down");
            var drive = demo.Warp;
            if (drive != null)
                parts.Add(drive.Current != WarpDrive.State.Ready ? "in warp" : drive.CanWarp(out string why) ? "warp drive ready" : $"warp drive locked, {why}");
            parts.Add(WhereWeAre());
            if (cc.target != null) parts.Add($"target {Name(cc.target)} at {CoopBot.HowFar(Vector3.Distance(cc.target.position, Me))}");
            if (cc.HasMissiles && cc.missiles.Stock >= 0) parts.Add($"{cc.missiles.Stock} missiles aboard");
            if (task != null) parts.Add($"{task.order.station.ToString().ToLowerInvariant()}: {Doing}");
            return string.Join("; ", parts) + ".";
        }
    }
}
