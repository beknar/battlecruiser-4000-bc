using System.Collections;
using System.Collections.Generic;
using System.Linq;
using CarrierGame.Voice;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using K = UnityEngine.InputSystem.Key;

namespace CarrierGame.Demo
{
    /// <summary>
    /// The bridge crew (-bridgetest, or ?bridgetest on the web): a run through every station by
    /// orders typed on the comms line (given to BridgeCrew.Hear, as the comms line's Enter gives
    /// them), each one's outcome checked in the game:
    ///   - helm: "warp to Lantern Arcology, then dock" (the warp, the arrival out of the warp,
    ///     the docking), then undock, and a warp to the Inner Belt;
    ///   - ops: a mineral scan there, then mining (her pilot flies to a rock and the laser cuts
    ///     it), and "belay that" stopping it;
    ///   - tactical: a practice raider targeted as the nearest, missiles (asked of the helm, so
    ///     tactical takes it: a salvo, or why not on a ship with none), an attack on it (her pilot
    ///     at it, the guns firing), and the player steering taking the helm back;
    ///   - flight: fighters launched and the wing recalled (on a ship with a hangar; on one without,
    ///     Zhao says why not);
    ///   - comms: a message to the wingman, with no one to pass it to in single player;
    ///   - your target: "attack my target" with a real lock, typed and spoken (VoiceInput.Heard),
    ///     and "salvage my target" alive (not a wreck yet) and destroyed (its wreck), in single
    ///     player and then, given -bridgecoop &lt;address:port&gt;, joined to a co-op server whose AI
    ///     wingman (bot.py) is in another system: the crew takes them, and who answered is logged.
    /// Every answer is checked: the right officer's card, with her name, drawn on the HUD; her
    /// voice saying it (her stock clip or the live voice); and, with the cards shown, not as a
    /// notice or a comms line too. Then once with the officers as text only: a notice instead,
    /// still said. Pictures of her card are taken as bridge_*.png. Her words (three ways to say
    /// each) and the numbers are logged on lines of their own, so the checks read the same every
    /// run.
    /// </summary>
    public partial class SystemTest
    {
        bool bridgeOnly;

        /// <summary>One of the crew's answers, as the test saw it.</summary>
        class CrewReply
        {
            public Station station;
            public string key = "", text;
            public float at;
            /// <summary>Where the lines heard, the notices and the comms line were when it was raised.</summary>
            public int spokenFrom, noticesFrom, chatFrom;
            /// <summary>Her card put up with it, her name on it, drawn on the HUD; said in her
            /// voice (from her stock clip); shown as text as well.</summary>
            public bool card, named, drawn, voiced, clip, asText;
        }

        readonly List<CrewReply> crewReplies = new List<CrewReply>();
        readonly List<string> crewNotices = new List<string>();
        readonly List<(string speaker, string text, bool clip)> crewSpoken = new List<(string, string, bool)>();
        // (the answers before this one are passed: each is waited for after the one before)
        int crewCursor, stockSeen;

        void OnCrewReplied(Station s, string text, bool urgent) =>
            crewReplies.Add(new CrewReply
            {
                station = s, key = BridgeCrew.ReplyKey ?? "", text = (text ?? "").Trim(), at = Time.time,
                spokenFrom = crewSpoken.Count, noticesFrom = crewNotices.Count, chatFrom = CoopChat.LastSeq,
            });

        void OnCrewNotice(string message) => crewNotices.Add(message ?? "");

        void OnCrewSpoken(string speaker, string text)
        {
            // (a stock clip counted before the line starts: one more than before is a clip)
            var q = SpeechQueue.Instance;
            bool clip = q != null && q.StockSpoken > stockSeen;
            if (q != null) stockSeen = q.StockSpoken;
            crewSpoken.Add((speaker ?? "", (text ?? "").Trim(), clip));
        }

        /// <summary>An order typed on the comms line, as its Enter gives it to the crew.</summary>
        bool ToBridge(string text)
        {
            crewCursor = crewReplies.Count;
            Log($"  to the bridge: \"{text}\"");
            bool taken = BridgeCrew.Hear(text);
            if (!taken) Log("    (the crew didn't take it)");
            return taken;
        }

        /// <summary>Wait (up to `seconds`) for the next answer from `station`, one of `keys`
        /// ("done_goto|cant": bridge_replies.json's keys; "" for any), then for her card and her
        /// voice (`onCard`: false with the officers as text only, when only her voice is waited
        /// for); `r` is filled in (its text null if no answer came). `shot`: a picture of her card,
        /// a moment after it goes up.</summary>
        IEnumerator Answer(Station station, string keys, float seconds, CrewReply r, string shot = null, bool onCard = true)
        {
            var want = string.IsNullOrEmpty(keys) ? null : keys.Split('|');
            CrewReply got = null;
            float until = Time.time + seconds;
            while (got == null)
            {
                for (int i = crewCursor; i < crewReplies.Count; i++)
                {
                    var c = crewReplies[i];
                    if (c.station != station || (want != null && !want.Contains(c.key))) continue;
                    got = c;
                    crewCursor = i + 1;
                    break;
                }
                if (got != null || Time.time > until) break;
                yield return null;
            }
            if (got == null)
            {
                var heard = crewReplies.Skip(crewCursor).Select(c => $"{BridgeOrders.Label(c.station)} {c.key}: {c.text}").ToArray();
                Log($"    no answer from {BridgeOrders.Label(station)}{(want != null ? $" ({keys})" : "")} in {seconds:F0} s; heard: {(heard.Length > 0 ? string.Join(" | ", heard) : "nothing")}");
                r.text = null;
                yield break;
            }
            r.station = got.station;
            r.key = got.key;
            r.text = got.text;
            r.at = got.at;
            var card = OfficerCard.Instance;
            var who = Officer.For(station);
            float cardAt = -1f;
            bool shotTaken = shot == null;
            until = Time.time + 20f;
            while (Time.time < until)
            {
                if (onCard && card != null && card.Showing != null && card.Showing.station == station && card.Text == got.text)
                {
                    r.card = true;
                    r.named = card.Showing.name == who.name && !string.IsNullOrEmpty(who.name);
                    if (OfficerCard.Area.width > 0f) r.drawn = true;
                    if (cardAt < 0f) cardAt = Time.time;
                    // (a moment after it goes up: faded in, her line half typed out)
                    if (!shotTaken && Time.time - cardAt > 1f) { Shot(shot); shotTaken = true; }
                }
                for (int i = got.spokenFrom; i < crewSpoken.Count; i++)
                    if (crewSpoken[i].speaker == who.slug && crewSpoken[i].text == got.text) { r.voiced = true; r.clip = crewSpoken[i].clip; }
                if (r.voiced && shotTaken && (!onCard || (r.card && r.drawn))) break;
                yield return null;
            }
            if (!shotTaken) Shot(shot);
            if (!onCard)
            {
                // (a moment for a card that shouldn't come)
                yield return new WaitForSeconds(0.5f);
                r.card = card != null && card.Shown.Any(x => x.station == station && x.text == got.text && x.at >= got.at);
            }
            r.asText = crewNotices.Skip(got.noticesFrom).Any(n => n.Contains(got.text))
                       || CoopChat.Lines.Any(l => l.seq > got.chatFrom && l.from == CoopChat.LocalId && (l.text ?? "").Contains(got.text));
        }

        /// <summary>The check of an answer: her card with her name, drawn, said in her voice, and
        /// not as text too. What she said is logged first (it varies).</summary>
        void CrewCheck(System.Action<bool, string> Check, CrewReply r, string what)
        {
            var o = Officer.For(r.station);
            if (r.text != null)
                Log($"    {BridgeOrders.Label(r.station)} ({BridgeOrders.Surname(o)}) [{r.key}]: \"{r.text}\" " +
                    $"({(r.voiced ? r.clip ? "her stock clip" : "the live voice" : "not said")}{(r.asText ? "; as text too" : "")})");
            bool ok = r.text != null && r.card && r.named && r.drawn && r.voiced && !r.asText;
            if (r.text != null && !ok) Log($"    card {r.card}, her name on it {r.named}, drawn {r.drawn}, said {r.voiced}, as text too {r.asText}");
            Check(ok, $"{what}: {o.name} ({BridgeOrders.Label(r.station)}) answers on her card, with her name, in her voice, and not as a notice too");
        }

        /// <summary>Who answered an order: the crew (her line) or not, and whether it went out on
        /// comms (to a wingman) since `seq0`.</summary>
        string WhoAnswered(CrewReply r, int seq0, string words)
        {
            bool sent = CoopChat.Lines.Any(l => l.seq > seq0 && l.from != CoopChat.LocalId && (l.text ?? "").Contains(words));
            string crewSaid = r.text != null && BridgeCrew.Instance != null ? $"the crew, \"{BridgeCrew.Instance.LastLine}\"" : "not the crew";
            return $"{crewSaid}; {(sent ? "sent on comms" : "nothing sent on comms")}";
        }

        /// <summary>"Bridge, belay that", and her answer waited for.</summary>
        IEnumerator BelayIt(Station busy)
        {
            ToBridge("Bridge, belay that");
            yield return Answer(busy, "belay", 6f, new CrewReply());
            yield return null;
        }

        /// <summary>"attack my target" and "salvage my target" with a real lock (a practice raider
        /// ahead): typed (BridgeCrew.Hear, as the comms line gives it), and spoken (VoiceInput.Heard,
        /// as the recogniser gives it: the routing, not the hearing), each one's answer and who gave
        /// it logged; then the raider destroyed and its wreck salvaged as "my target". `how`:
        /// "single player" or "co-op" (CoopClient.Active), in the checks' names.</summary>
        IEnumerator YourTarget(System.Action<bool, string> Check, BridgeCrew crew, string how)
        {
            Log($"  ---- your target ({how})");
            var t = cc.transform;
            var raider = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            raider.name = "Practice raider";
            raider.SetActive(false);
            raider.transform.localScale = Vector3.one * 60f;
            var rh = raider.AddComponent<Health>();
            rh.maxHealth = 1e6f;
            rh.cannotDie = true;
            var ri = raider.AddComponent<TargetInfo>();     // (hostile, as a TargetInfo is)
            ri.displayName = "Practice raider";
            ri.shipClass = "Target drone";
            raider.GetComponent<Renderer>().enabled = false;
            raider.transform.position = t.position + t.forward * 1500f + t.right * 300f;
            raider.SetActive(true);
            var rt = raider.transform;
            Targets.Add(rt);
            // (no wreck chosen from before: "my target" is the lock's)
            var sv = Salvage.Instance;
            if (sv != null) { sv.Stop(); sv.Choose(null); }
            try
            {
                demo.SelectTarget(rt);
                yield return null;

                // typed
                int seq0 = CoopChat.LastSeq;
                bool taken = ToBridge("attack my target");
                var r = new CrewReply();
                yield return Answer(Station.Tactical, "ack_attack|cant", 6f, r);
                Log($"    answered by {WhoAnswered(r, seq0, "attack my target")}");
                var pilot = crew.Pilot;
                Check(taken && r.key == "ack_attack" && pilot != null && pilot.enabled && pilot.Current == Wingman.Order.Attack && pilot.Target == rt,
                      $"{how}, typed \"attack my target\": the crew takes it, and tactical attacks the lock");
                yield return BelayIt(Station.Tactical);

                // spoken
                var voice = VoiceInput.Instance;
                if (voice == null) Log("    (no voice input in this build: the spoken order is left out)");
                else
                {
                    demo.SelectTarget(rt);
                    seq0 = CoopChat.LastSeq;
                    crewCursor = crewReplies.Count;
                    Log("  heard: \"attack my target\"");
                    voice.Heard("attack my target", true);
                    r = new CrewReply();
                    yield return Answer(Station.Tactical, "ack_attack|cant", 6f, r);
                    Log($"    answered by {WhoAnswered(r, seq0, "attack my target")}; to the bridge: '{VoiceInput.LastToCrew}'");
                    pilot = crew.Pilot;
                    Check(VoiceInput.LastToCrew == "attack my target" && r.key == "ack_attack" && pilot != null && pilot.Target == rt,
                          $"{how}, spoken \"attack my target\": the crew hears it, and tactical attacks the lock");
                    yield return BelayIt(Station.Tactical);
                }

                // salvage, the lock alive: not a wreck yet
                demo.SelectTarget(rt);
                seq0 = CoopChat.LastSeq;
                taken = ToBridge("salvage my target");
                r = new CrewReply();
                yield return Answer(Station.Ops, "ack_salvage|cant", 6f, r);
                Log($"    answered by {WhoAnswered(r, seq0, "salvage my target")}");
                Check(taken && r.key == "cant" && (r.text ?? "").Contains("isn't a wreck yet"),
                      $"{how}, \"salvage my target\" with the lock alive: ops says it isn't a wreck yet");

                // destroyed: its wreck is "my target"
                int wrecks0 = sv != null ? sv.WrecksMade : 0;
                rh.cannotDie = false;
                rh.Damage(1e7f);
                float wu = Time.time + 3f;
                while (Time.time < wu && rt != null) yield return null;
                // (by reference: a destroyed Health is == null, as is a derelict's From)
                var wreck = Wreck.All.FirstOrDefault(w => w != null && !w.Empty && ReferenceEquals(w.From, rh));
                string wreck0Of = wreck != null ? wreck.Of : null;
                Log($"    the raider destroyed: {(sv != null ? sv.WrecksMade - wrecks0 : 0)} wreck(s) left; the lock {(cc.target != null ? Targets.NameOf(cc.target) : "gone")}");
                seq0 = CoopChat.LastSeq;
                taken = ToBridge("salvage my target");
                r = new CrewReply();
                yield return Answer(Station.Ops, "ack_salvage|cant", 6f, r);
                Log($"    answered by {WhoAnswered(r, seq0, "salvage my target")}");
                pilot = crew.Pilot;
                // (the raider died beside us, so the beam may have stripped it before this looks:
                // her reply naming its wreck, and the pilot on it or done with it, is the order taken)
                Log($"    ops said: [{r.key}] \"{r.text}\"; the pilot {(pilot != null ? $"{pilot.Current}, finished {pilot.SalvageFinished}" : "none")}");
                Check(taken && wreck0Of != null && r.key == "ack_salvage" && (r.text ?? "").Contains(wreck0Of) && pilot != null
                      && ((pilot.Current == Wingman.Order.Salvage && pilot.SalvageTarget == wreck) || pilot.SalvageFinished || wreck == null || wreck.Empty),
                      $"{how}, \"salvage my target\" once it is destroyed: ops salvages its wreck");
                yield return BelayIt(Station.Ops);
            }
            finally
            {
                Targets.Remove(rt);
                if (raider != null) Destroy(raider);
                demo.ClearTarget();
                cc.throttle = 0f;
            }
        }

        IEnumerator BridgeTest(Keyboard kb)
        {
            int checks = 0, passed = 0;
            void Check(bool ok, string what)
            {
                checks++;
                if (ok) passed++;
                Log($"{(ok ? "ok" : "FAIL")}: {what}");
            }
            var crew = BridgeCrew.Instance;
            var card = OfficerCard.Instance;
            var queue = SpeechQueue.Instance;
            Check(BridgeCrew.Aboard && card != null && queue != null && !CoopClient.Active,
                  "the bridge crew is aboard in single player, with the officers' cards on the HUD and the speech queue");
            if (!BridgeCrew.Aboard || card == null || queue == null) { Log($"FAIL: the bridge crew ({passed} of {checks})"); yield break; }
            var hull = cc.GetComponent<Health>();
            if (hull != null) hull.cannotDie = true;
            // (the pause menu's settings as a player has them by default: her voice on, her card shown)
            bool voice0 = BridgeVoice.Enabled, shown0 = HudSettings.ShowOfficers;
            BridgeVoice.Enabled = true;
            HudSettings.ShowOfficers = true;
            crewReplies.Clear();
            crewNotices.Clear();
            crewSpoken.Clear();
            crewCursor = 0;
            stockSeen = queue.StockSpoken;
            int stock0 = queue.StockSpoken, live0 = queue.LiveSpoken;
            BridgeCrew.Replied += OnCrewReplied;
            Notices.Posted += OnCrewNotice;
            SpeechQueue.Speaking += OnCrewSpoken;
            GameObject enemy = null;
            try
            {
                Check(BridgeSpeech.OnCard, "with the officers shown, an answer goes on her card (BridgeSpeech.OnCard)");
                Log($"  the crew: {string.Join(", ", Officer.Roster.Select(o => $"{o.rank} {o.name} ({o.StationName}, {o.FacesFound()} of {Officer.FacesWanted} pictures)"))}");

                // ---- the comms line opens in single player for the crew's orders
                yield return Key(kb, K.Enter);
                bool open = CoopChat.Typing;
                yield return Key(kb, K.Escape);
                yield return null;
                if (GameMenu.IsOpen && !CoopChat.Typing) yield return Key(kb, K.Escape);
                Check(open && !CoopChat.Typing, "Enter opens the comms line in single player, for the crew's orders, and Esc closes it");

                // ---- helm: a warp, then docking, in one line
                var r = new CrewReply();
                var dock = Docking.Instance;
                var lantern = Point("Lantern Arcology");
                int warps0 = drive.Warps, seq0 = CoopChat.LastSeq;
                Check(lantern != null && dock != null, "Lantern Arcology is on the charts, and the ship can dock");
                ToBridge("Helm, warp to Lantern Arcology, then dock");
                Check(CoopChat.Lines.Any(l => l.seq > seq0 && l.from == CoopChat.LocalId && (l.text ?? "").StartsWith("To the bridge: Helm, warp to Lantern Arcology")),
                      "the order is on the comms line, marked as to the bridge (and not sent)");
                yield return Answer(Station.Helm, "ack_goto|cant_goto|cant", 6f, r, "bridge_helm_card");
                CrewCheck(Check, r, "Helm, warp to Lantern Arcology, then dock");
                Log($"    the console: '{BridgeCrew.HudLine}'");
                Check(r.key == "ack_goto" && crew.HasControls && crew.Busy == Station.Helm && (BridgeCrew.HudLine ?? "").StartsWith("HELM"),
                      "the helm lays in the course and has the controls, the console saying what she is doing");
                r = new CrewReply();
                yield return Answer(Station.Helm, "done_goto|cant_goto|cant", 90f, r);
                float km = lantern != null ? Vector3.Distance(cc.transform.position, lantern.Position) / 1000f : -1f;
                Log($"    {km:F1} km from Lantern Arcology, {drive.Warps - warps0} warp(s), the drive {drive.Current}");
                Check(r.key == "done_goto" && drive.Warps > warps0 && drive.Current == WarpDrive.State.Ready && km >= 0f && km < 20f,
                      "she warps there, and says she has arrived once out of the warp");
                CrewCheck(Check, r, "the arrival");
                r = new CrewReply();
                yield return Answer(Station.Helm, "ack_dock|cant", 10f, r);
                CrewCheck(Check, r, "then the docking");
                r = new CrewReply();
                // (from where the warp left her, 5 km out, flown in to the berth as K would)
                yield return Answer(Station.Helm, "done_dock|cant", 200f, r, "bridge_helm_docked");
                yield return null;
                string at = dock != null && dock.At != null ? dock.At.displayName : "nowhere";
                Log($"    docked at {at}: {Docking.Docked}");
                Check(r.key == "done_dock" && Docking.Docked && at == "Lantern Arcology", "she docks at Lantern Arcology, and says so");
                CrewCheck(Check, r, "docked");
                var panel = IndustryPanel.Instance;
                if (IndustryPanel.IsOpen && panel != null) { panel.Close(); yield return null; }

                // ---- helm: undock
                ToBridge("Helm, undock");
                r = new CrewReply();
                yield return Answer(Station.Helm, "ack_undock|cant", 6f, r);
                CrewCheck(Check, r, "Helm, undock");
                r = new CrewReply();
                yield return Answer(Station.Helm, "done_undock|cant", 30f, r);
                Check(r.key == "done_undock" && dock != null && dock.Current == Docking.State.Free, "she undocks, and says so once clear");
                CrewCheck(Check, r, "undocked");
                cc.throttle = 0f;

                // ---- helm: on to the Inner Belt, for ops
                var belt = Point("Inner Belt");
                warps0 = drive.Warps;
                ToBridge("Helm, warp to Inner Belt");
                r = new CrewReply();
                yield return Answer(Station.Helm, "ack_goto|cant_goto|cant", 6f, r);
                CrewCheck(Check, r, "Helm, warp to Inner Belt");
                r = new CrewReply();
                yield return Answer(Station.Helm, "done_goto|cant_goto|cant", 90f, r);
                km = belt != null ? Vector3.Distance(cc.transform.position, belt.Position) / 1000f : -1f;
                Log($"    {km:F1} km from the Inner Belt, {drive.Warps - warps0} warp(s)");
                Check(r.key == "done_goto" && drive.Warps > warps0 && km >= 0f && km < 20f, "she warps to the Inner Belt, and says she has arrived");
                CrewCheck(Check, r, "at the Inner Belt");
                yield return new WaitForSeconds(1f);

                // ---- ops: a mineral scan, then mining, then "belay that"
                var sensor = demo.Sensor;
                var laser = demo.Laser;
                var hold = demo.Cargo;
                int scans0 = sensor != null ? sensor.Scans : 0;
                ToBridge("Ops, mineral scan");
                r = new CrewReply();
                yield return Answer(Station.Ops, "done_scan|cant", 6f, r, "bridge_ops_card");
                Check(r.key == "done_scan" && sensor != null && sensor.Scans > scans0, "Ops, mineral scan: the sensor sweeps");
                CrewCheck(Check, r, "Ops, mineral scan");
                float su = Time.time + 10f;
                while (sensor != null && sensor.Sweeping && Time.time < su) yield return null;
                Log($"    {(sensor != null ? sensor.Finds.Count : 0)} finds");
                float load0 = hold != null ? hold.Used : 0f;
                ToBridge("Ops, mine");
                r = new CrewReply();
                yield return Answer(Station.Ops, "ack_mine|ack_mine_ore|cant", 6f, r);
                CrewCheck(Check, r, "Ops, mine");
                // (the pilot gives up on a rock after 150 s and takes another: past that, so a slow approach
                // isn't a failure)
                float mu = Time.time + 200f;
                while (Time.time < mu && !(laser != null && laser.Cutting) && !(hold != null && hold.Used > load0 + 0.01f)) yield return null;
                var pilot = crew.Pilot;
                bool mining = pilot != null && pilot.enabled && pilot.Current == Wingman.Order.Mine && crew.HasControls;
                bool cutting = (laser != null && laser.Cutting) || (hold != null && hold.Used > load0 + 0.01f);
                Log($"    after {Time.time - (mu - 200f):F0} s: the pilot {(pilot != null ? $"{pilot.Current}, {pilot.Step}: {pilot.Doing}" : "none")}; " +
                    $"the laser on {(laser != null && laser.On)}, cutting {(laser != null && laser.Cutting)}; the hold {load0:F1} -> {(hold != null ? hold.Used : 0f):F1} t");
                Check(mining && cutting, "the crew's pilot flies her to a rock, and the mining laser cuts it");
                Shot("bridge_mining");
                ToBridge("Bridge, belay that");
                r = new CrewReply();
                yield return Answer(Station.Ops, "belay", 6f, r, "bridge_belay_card");
                yield return null;
                Check(r.key == "belay" && !crew.HasControls && (crew.Pilot == null || !crew.Pilot.enabled) && !(laser != null && laser.On) && demo.autoRudder == null,
                      "Bridge, belay that: ops, the station at work, stands down; the pilot off, the laser off, the controls let go of");
                CrewCheck(Check, r, "Bridge, belay that");
                cc.throttle = 0f;

                // ---- tactical: a practice raider ahead, targeted as the nearest
                var t = cc.transform;
                enemy = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                enemy.name = "Practice raider";
                enemy.SetActive(false);
                enemy.transform.localScale = Vector3.one * 60f;
                var eh = enemy.AddComponent<Health>();
                eh.maxHealth = 1e9f;
                eh.cannotDie = true;
                var ei = enemy.AddComponent<TargetInfo>();     // (hostile, as a TargetInfo is)
                ei.displayName = "Practice raider";
                ei.shipClass = "Target drone";
                enemy.GetComponent<Renderer>().enabled = false;
                enemy.transform.position = t.position + t.forward * 1500f + t.right * 300f;
                enemy.SetActive(true);
                Targets.Add(enemy.transform);
                demo.ClearTarget();
                yield return null;
                ToBridge("Tactical, target the nearest");
                r = new CrewReply();
                yield return Answer(Station.Tactical, "done_target|cant", 6f, r, "bridge_tactical_card");
                Check(r.key == "done_target" && cc.target == enemy.transform, $"Tactical, target the nearest: the practice raider ({(cc.target != null ? Targets.NameOf(cc.target) : "none")})");
                CrewCheck(Check, r, "Tactical, target the nearest");

                // missiles, asked of the helm: tactical has it
                int missiles0 = cc.HasMissiles ? cc.missiles.Stock : 0;
                ToBridge("Helm, fire missiles");
                r = new CrewReply();
                yield return Answer(Station.Tactical, "done_missiles|cant", 6f, r);
                if (cc.HasMissiles)
                {
                    yield return new WaitForSeconds(1f);
                    Log($"    missiles {missiles0} -> {cc.missiles.Stock}");
                    Check(r.key == "done_missiles" && cc.missiles.Stock < missiles0, "Helm, fire missiles: tactical has it, and a salvo is away at the target");
                }
                else Check(r.key == "cant" && (r.text ?? "").Contains("missiles"), "Helm, fire missiles: tactical has it, and says why not (the ship carries none)");
                CrewCheck(Check, r, "Helm, fire missiles");

                // the attack: her pilot at it, the guns firing on it
                int Shots() => cc.mainTurrets != null ? cc.mainTurrets.Where(g => g != null).Sum(g => g.ShotsFired) : 0;
                int shots0 = Shots();
                float dmg0 = eh.TotalDamage;
                ToBridge("Tactical, attack");
                r = new CrewReply();
                yield return Answer(Station.Tactical, "ack_attack|cant", 6f, r);
                CrewCheck(Check, r, "Tactical, attack");
                float au = Time.time + 40f;
                while (Time.time < au && Shots() == shots0 && eh.TotalDamage <= dmg0) yield return null;
                pilot = crew.Pilot;
                bool attacking = pilot != null && pilot.enabled && pilot.Current == Wingman.Order.Attack && pilot.Target == enemy.transform && crew.HasControls;
                Log($"    after {Time.time - (au - 40f):F0} s: {Shots() - shots0} shots fired, {eh.TotalDamage - dmg0:F0} damage to it; the pilot {(pilot != null ? $"{pilot.Current}: {pilot.Doing}" : "none")}");
                Check(r.key == "ack_attack" && attacking && (Shots() > shots0 || eh.TotalDamage > dmg0), "the crew's pilot attacks it, the guns firing on it");
                Shot("bridge_attack");

                // ---- the player steering takes the helm back
                InputSystem.QueueStateEvent(kb, new KeyboardState(K.A));
                yield return new WaitForSeconds(0.3f);
                InputSystem.QueueStateEvent(kb, new KeyboardState());
                yield return null;
                r = new CrewReply();
                yield return Answer(Station.Helm, "helm_back", 6f, r, "bridge_helm_back_card");
                yield return null;
                Check(r.key == "helm_back" && !crew.HasControls && (crew.Pilot == null || !crew.Pilot.enabled) && demo.autoRudder == null,
                      "the player steering takes the controls back: \"You have the helm.\"");
                CrewCheck(Check, r, "steering");
                Targets.Remove(enemy.transform);
                Destroy(enemy);
                enemy = null;
                demo.ClearTarget();
                cc.throttle = 0f;

                // ---- flight: the wing launched and recalled, on a ship with a hangar
                if (cc.HasHangar)
                {
                    int wing0 = cc.Wing.Count;
                    ToBridge("Flight, launch fighters");
                    r = new CrewReply();
                    yield return Answer(Station.Flight, "done_fighters|cant", 6f, r, "bridge_flight_card");
                    yield return new WaitForSeconds(3f);
                    Log($"    the wing: {wing0} -> {cc.Wing.Count} out");
                    Check(r.key == "done_fighters" && cc.Wing.Count > wing0, "Flight, launch fighters: the fighters are out");
                    CrewCheck(Check, r, "Flight, launch fighters");
                    ToBridge("Flight, recall the wing");
                    r = new CrewReply();
                    yield return Answer(Station.Flight, "done_wingreturn|cant", 6f, r);
                    float wu = Time.time + 60f;
                    while (Time.time < wu && cc.Wing.Count > 0) yield return null;
                    Log($"    {cc.Wing.Count} still out after {Time.time - (wu - 60f):F0} s");
                    Check(r.key == "done_wingreturn" && cc.Wing.Count == 0, "Flight, recall the wing: it comes home");
                    CrewCheck(Check, r, "Flight, recall the wing");
                }
                else
                {
                    Log($"  (the {cc.shipName} has no hangar: Zhao says so, and the launch and the recall are left out)");
                    ToBridge("Flight, launch fighters");
                    r = new CrewReply();
                    yield return Answer(Station.Flight, "done_fighters|cant", 6f, r, "bridge_flight_card");
                    Check(r.key == "cant" && (r.text ?? "").Contains("hangar") && cc.Wing.Count == 0, "Flight, launch fighters: no hangar aboard, and flight says so");
                    CrewCheck(Check, r, "Flight, launch fighters");
                }

                // ---- comms: a message for the wingman, with no one to pass it to
                int sent0 = CoopChat.Lines.Count(l => l.from != CoopChat.LocalId);
                ToBridge("Comms, tell the wingman to mine");
                r = new CrewReply();
                yield return Answer(Station.Comms, "nobody|done_relay|cant", 6f, r, "bridge_comms_card");
                Check(r.key == "nobody" && CoopChat.Lines.Count(l => l.from != CoopChat.LocalId) == sent0,
                      "Comms, tell the wingman to mine: in single player there's no one to pass it to, and nothing is sent");
                CrewCheck(Check, r, "Comms, tell the wingman");

                // ---- the officers as text only: a notice and a comms line instead of her card, still said
                HudSettings.ShowOfficers = false;
                ToBridge("Helm, where are we?");
                r = new CrewReply();
                yield return Answer(Station.Helm, "done_where", 6f, r, onCard: false);
                bool noticed = r.text != null && crewNotices.Any(n => n.StartsWith("HELM (Reyes): ") && n.Contains(r.text));
                if (r.text != null) Log($"    HELM (Reyes) [{r.key}]: \"{r.text}\" ({(r.voiced ? r.clip ? "her stock clip" : "the live voice" : "not said")})");
                Check(r.key == "done_where" && !BridgeSpeech.OnCard && !r.card && noticed && r.asText && r.voiced,
                      "with the officers as text only, her answer is a notice and a comms line instead of her card, and still said");
                HudSettings.ShowOfficers = true;

                // ---- your target: "attack my target" and "salvage my target", typed and spoken,
                // in single player and then in co-op with the AI wingman in another system
                yield return YourTarget(Check, crew, "single player");
                string coop = LaunchArgs.ValueOf("-bridgecoop");
                if (string.IsNullOrEmpty(coop)) Log("  (no -bridgecoop server: the co-op checks are left out)");
                else
                {
                    int colon = coop.LastIndexOf(':');
                    int port = 7777;
                    string host = colon > 0 ? coop.Substring(0, colon) : coop;
                    if (colon > 0) int.TryParse(coop.Substring(colon + 1), out port);
                    CoopClient.Connect(host, port, "Tester", CoopKey.Given);
                    float cu = Time.time + 20f;
                    while (Time.time < cu && !CoopClient.Active) yield return null;
                    // (the roster: the AI wingman, bot.py, waits in the Nine Hells)
                    var c = CoopClient.Instance;
                    while (Time.time < cu && CoopClient.Active && !c.Players.Any(p => p != null && p.id != c.MyId && CoopBot.IsBot(p))) yield return null;
                    if (c != null)
                        Log($"  co-op: {(CoopClient.Active ? "connected" : "not connected")} ({c.Status}); the roster: " +
                            string.Join(", ", c.Players.Where(p => p != null).Select(p => $"{p.name} ({p.client}) in {p.level}")));
                    bool away = c != null && c.Players.Any(p => p != null && p.id != c.MyId && CoopBot.IsBot(p) && p.level != c.RoomLevel);
                    Check(CoopClient.Active && away && BridgeCrew.UnaddressedIsCrews("attack my target"),
                          "co-op, with the AI wingman in another system: an order to nobody in particular is the crew's (UnaddressedIsCrews)");
                    if (CoopClient.Active) yield return YourTarget(Check, crew, "co-op");
                    CoopClient.Disconnect();
                    cu = Time.time + 5f;
                    while (Time.time < cu && CoopClient.Active) yield return null;
                }
                Log($"  {crewReplies.Count} answers; {queue.StockSpoken - stock0} said from stock clips, {queue.LiveSpoken - live0} by the live voice");
            }
            finally
            {
                BridgeCrew.Replied -= OnCrewReplied;
                Notices.Posted -= OnCrewNotice;
                SpeechQueue.Speaking -= OnCrewSpoken;
                BridgeVoice.Enabled = voice0;
                HudSettings.ShowOfficers = shown0;
                if (enemy != null) { Targets.Remove(enemy.transform); Destroy(enemy); }
                if (hull != null) hull.cannotDie = false;
                if (CoopClient.Active) CoopClient.Disconnect();
            }
            Log($"{(passed == checks ? "PASS" : "FAIL")}: the bridge crew ({passed} of {checks})");
        }
    }
}
