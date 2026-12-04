using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using CarrierGame.Demo;
using NUnit.Framework;
using UnityEngine;

namespace CarrierGame.Tests
{
    /// <summary>The bridge crew's orders read from words (BridgeOrders): who a line is for (a
    /// station, an officer by name or by rank and name, the bridge), which station carries each
    /// order out, every order in the help text read as itself, chains, "belay that", and talk
    /// that isn't an order. And the crew's replies (bridge_replies.json): every line the crew says
    /// is there, three ways or more, with only the blanks it fills and no title for the player.</summary>
    public class BridgeOrdersTests
    {
        static BridgeOrders.Order OnlyOrder(string line, bool unaddressed = false)
        {
            var h = BridgeOrders.Read(line, unaddressed);
            Assert.That(h, Is.Not.Null, $"'{line}' is for the crew");
            Assert.That(h.orders.Count, Is.EqualTo(1), $"'{line}': {string.Join(" | ", h.orders)}");
            return h.orders[0];
        }

        [Test]
        public void TheRosterHasAnOfficerAtEachStation()
        {
            Assert.That(Officer.Roster.Length, Is.EqualTo(5));
            foreach (Station s in Enum.GetValues(typeof(Station))) Assert.That(Officer.For(s).station, Is.EqualTo(s));
            Assert.That(Officer.Roster.Select(o => o.slug), Is.EquivalentTo(new[] { "reyes", "haddad", "zhao", "volkova", "kahale" }));
            Assert.That(BridgeOrders.Surname(Officer.For(Station.Tactical)), Is.EqualTo("Haddad"));
        }

        [Test]
        public void ALineIsForTheStationOrOfficerItStartsWith()
        {
            void For(string line, Station? station, string rest)
            {
                Assert.That(BridgeOrders.AddressedPart(line, out var to), Is.EqualTo(rest), line);
                Assert.That(to, Is.EqualTo(station), line);
            }
            For("Helm, warp to Gilgal", Station.Helm, "warp to Gilgal");
            For("Navigation: dock", Station.Helm, "dock");
            For("Nav, dock", Station.Helm, "dock");
            For("Tactical, fire missiles", Station.Tactical, "fire missiles");
            For("Weapons, hold fire", Station.Tactical, "hold fire");
            For("Guns: target the nearest", Station.Tactical, "target the nearest");
            For("Flight, launch fighters", Station.Flight, "launch fighters");
            For("Hangar, launch drones", Station.Flight, "launch drones");
            For("CAG, recall the wing", Station.Flight, "recall the wing");
            For("Ops, mineral scan", Station.Ops, "mineral scan");
            For("Operations, cargo report", Station.Ops, "cargo report");
            For("Science, mineral scan", Station.Ops, "mineral scan");
            For("Comms, status report", Station.Comms, "status report");
            For("Communications, last message", Station.Comms, "last message");
            // her name, her first name and name, her rank and name
            For("Reyes, dock", Station.Helm, "dock");
            For("Sofia Reyes, dock", Station.Helm, "dock");
            For("Lieutenant Reyes, dock", Station.Helm, "dock");
            For("Lt Reyes dock", Station.Helm, "dock");
            For("Lieutenant Commander Haddad, fire missiles", Station.Tactical, "fire missiles");
            For("Commander Haddad, fire missiles", Station.Tactical, "fire missiles");
            For("Zhao, launch fighters", Station.Flight, "launch fighters");
            For("Lieutenant Volkova, mine", Station.Ops, "mine");
            For("Ensign Kahale, status", Station.Comms, "status");
            For("Kahale", Station.Comms, "");
            // the bridge, and a greeting first
            For("Bridge, launch fighters", null, "launch fighters");
            For("Bridge crew: full stop", null, "full stop");
            For("hey Helm, dock", Station.Helm, "dock");
            // not to the crew
            Assert.That(BridgeOrders.AddressedPart("Helmet on, everyone", out _), Is.Null);
            Assert.That(BridgeOrders.AddressedPart("helm's a bit slow today", out _), Is.Null);
            Assert.That(BridgeOrders.AddressedPart("Wingman, follow me", out _), Is.Null);
            Assert.That(BridgeOrders.Read("Wingman, follow me"), Is.Null, "in co-op, the wingman's");
            Assert.That(BridgeOrders.Read("dock"), Is.Null, "in co-op, a line to nobody isn't the crew's");
            Assert.That(BridgeOrders.Read("dock", true).orders.Single().kind, Is.EqualTo("dock"), "in single player it is");
        }

        [Test]
        public void EachOrderGoesToTheStationThatDoesIt()
        {
            var o = OnlyOrder("Helm, fire missiles");
            Assert.That(o.kind, Is.EqualTo("missiles"));
            Assert.That(o.station, Is.EqualTo(Station.Tactical), "tactical answers: it has it");
            Assert.That(o.to, Is.EqualTo(Station.Helm), "though the helm was called");
            o = OnlyOrder("Bridge, launch fighters");
            Assert.That(o.station, Is.EqualTo(Station.Flight));
            Assert.That(o.to, Is.Null);
            Assert.That(OnlyOrder("Reyes, mineral scan").station, Is.EqualTo(Station.Ops));
            Assert.That(OnlyOrder("Tactical, warp to Gilgal").station, Is.EqualTo(Station.Helm));
            Assert.That(OnlyOrder("Kahale, mine platinum").station, Is.EqualTo(Station.Ops));
            Assert.That(OnlyOrder("Zhao, status").station, Is.EqualTo(Station.Comms));
            // a station's word that starts the order itself
            o = OnlyOrder("guns free");
            Assert.That(o.kind, Is.EqualTo("gunsfree"));
            Assert.That(o.station, Is.EqualTo(Station.Tactical));
            Assert.That(OnlyOrder("Weapons hold").kind, Is.EqualTo("holdfire"));
            // the wingman's orders, as the crew takes them
            Assert.That(OnlyOrder("Helm, hold position").kind, Is.EqualTo("stop"));
            Assert.That(OnlyOrder("Tactical, attack my target").kind, Is.EqualTo("attack"));
            Assert.That(OnlyOrder("Tactical, attack my target").arg, Is.EqualTo(""));
            Assert.That(OnlyOrder("Ops, salvage the wreck of the Fang Hunter").arg, Is.EqualTo("Fang Hunter"));
            Assert.That(OnlyOrder("Ops, go after the platinum").kind, Is.EqualTo("mine"), "ore asked for: mining");
            Assert.That(OnlyOrder("Tactical, go after the Skink").kind, Is.EqualTo("attack"));
            Assert.That(OnlyOrder("Ops, can you mine the most valuable ore please").kind, Is.EqualTo("mine"));
            Assert.That(OnlyOrder("Helm, set a course for Thalassa Highport").arg, Is.EqualTo("Thalassa Highport"));
            Assert.That(OnlyOrder("Ops, jettison the platinum").arg, Is.EqualTo("platinum"));
            Assert.That(OnlyOrder("Ops, jettison the cheapest ore").arg, Is.EqualTo(""), "the cheapest");
            Assert.That(OnlyOrder("Tactical, cancel the target").arg, Is.EqualTo("clear"), "a target cancelled, not the orders");
        }

        [Test]
        public void EveryOrderInTheHelpTextReadsAsItself()
        {
            Assert.That(BridgeOrders.Help.Length, Is.GreaterThan(30));
            foreach (Station s in Enum.GetValues(typeof(Station)))
                Assert.That(BridgeOrders.Help.Count(h => h.station == s), Is.GreaterThan(2), $"{s} has orders in the help");
            foreach (var item in BridgeOrders.Help)
            {
                string said = item.say;
                foreach (var (blank, example) in BridgeOrders.Blanks) said = said.Replace(blank, example);
                Assert.That(said, Does.Not.Contain("<"), $"'{item.say}': every blank has an example");
                var one = BridgeOrders.One(said);
                Assert.That(one.HasValue, Is.True, $"'{said}' is an order");
                Assert.That(one.Value.kind, Is.EqualTo(item.kind), said);
                Assert.That(one.Value.station, Is.EqualTo(item.station), said);
                if (item.arg.Length > 0) Assert.That(one.Value.arg, Is.EqualTo(item.arg).IgnoreCase, said);
                // and called for by the station's own word
                string word = BridgeOrders.WordsFor(item.station)[0];
                var o = OnlyOrder($"{word}, {said}");
                Assert.That(o.kind, Is.EqualTo(item.kind), $"{word}, {said}");
                Assert.That(o.to, Is.EqualTo(item.station));
                Assert.That(BridgeOrders.HelpLine(item.station), Does.Contain(item.say));
            }
            Assert.That(OnlyOrder("Comms, tell the wingman mine").who, Is.EqualTo("wingman"));
            Assert.That(OnlyOrder("Comms, tell everyone mine").who, Is.EqualTo("everyone"));
            Assert.That(BridgeOrders.HelpLine(Station.Helm), Does.StartWith("HELM, Lieutenant Reyes (helm, navigation, nav): warp to <place>"));
        }

        [Test]
        public void SeveralOrdersInALineAreTakenOneAfterAnother()
        {
            string Kinds(string line) => string.Join(" | ", BridgeOrders.Read(line, true).orders.Select(x => x.arg.Length > 0 ? $"{x.station} {x.kind} {x.arg}" : $"{x.station} {x.kind}"));
            Assert.That(Kinds("Helm, warp to Gilgal, then dock"), Is.EqualTo("Helm goto Gilgal | Helm dock"));
            Assert.That(Kinds("Tactical, target the nearest and fire missiles"), Is.EqualTo("Tactical target nearest | Tactical missiles"));
            Assert.That(Kinds("Bridge, warp to Gilgal and then launch fighters"), Is.EqualTo("Helm goto Gilgal | Flight fighters"));
            Assert.That(Kinds("Ops, mine; then sell"), Is.EqualTo("Ops mine | Ops sell"));
            // a station called between them is called for those after it
            var h = BridgeOrders.Read("warp to Gilgal, then Tactical, target the nearest", true);
            Assert.That(h.orders.Count, Is.EqualTo(2));
            Assert.That(h.orders[0].to, Is.Null);
            Assert.That(h.orders[1].to, Is.EqualTo(Station.Tactical));
            // a message to pass on takes the rest of the line, "then"s and all
            var relay = OnlyOrder("Comms, tell the wingman to mine, then sell");
            Assert.That(relay.kind, Is.EqualTo("relay"));
            Assert.That(relay.who, Is.EqualTo("wingman"));
            Assert.That(relay.arg, Is.EqualTo("mine, then sell"));
            // (the instant ones and the standing ones, for the chain's running)
            Assert.That(BridgeOrders.Instant("missiles") && BridgeOrders.Instant("target") && !BridgeOrders.Instant("goto") && !BridgeOrders.Instant("dock"), Is.True);
            Assert.That(BridgeOrders.Standing("follow") && !BridgeOrders.Standing("goto"), Is.True);
        }

        [Test]
        public void BelayThatStopsTheCrew()
        {
            foreach (var line in new[] { "belay that", "Helm, belay that", "Bridge, cancel", "as you were", "Tactical, stand down", "never mind", "cancel that order" })
            {
                var o = OnlyOrder(line, true);
                Assert.That(o.kind, Is.EqualTo(BridgeOrders.Belay), line);
                Assert.That(o.arg, Is.EqualTo(""), line);
            }
            foreach (var line in new[] { "I have the helm", "Bridge, I have the conn", "Reyes, I've got the helm" })
            {
                var o = OnlyOrder(line, true);
                Assert.That(o.kind, Is.EqualTo(BridgeOrders.Belay), line);
                Assert.That(o.arg, Is.EqualTo("helm"), line);
            }
            Assert.That(OnlyOrder("Helm, belay that").to, Is.EqualTo(Station.Helm));
        }

        [Test]
        public void TalkIsNotAnOrder()
        {
            var h = BridgeOrders.Read("Helm, nice flying");
            Assert.That(h, Is.Not.Null, "to the helm");
            Assert.That(h.Understood, Is.False, "but not an order: say again");
            Assert.That(h.JustCalled, Is.False);
            Assert.That(BridgeOrders.Read("Helm").JustCalled, Is.True, "only called");
            Assert.That(BridgeOrders.Read("Reyes?").JustCalled, Is.True);
            foreach (var talk in new[] { "how are you", "tell me a joke", "what a lovely view", "give me 500 credits", "your name is Ace", "the drive sounds odd" })
                Assert.That(BridgeOrders.One(talk).HasValue, Is.False, talk);
            Assert.That(BridgeOrders.Read("Bridge, what a lovely view").Understood, Is.False);
        }

        // ------------------------------------------------------------ the replies

        [Test]
        public void EveryLineTheCrewSaysIsInTheFileThreeWaysOrMore()
        {
            foreach (Station s in Enum.GetValues(typeof(Station)))
                foreach (var key in BridgeReplies.Common.Concat(BridgeReplies.Keys[s]))
                    Assert.That(BridgeReplies.Lines(s, key).Length, Is.GreaterThanOrEqualTo(3), $"{s}: '{key}' three ways or more");
            // every line in the file is one the crew says
            foreach (var kv in BridgeReplies.All)
                Assert.That(BridgeReplies.Common.Contains(kv.Key.Item2) || BridgeReplies.Keys[kv.Key.Item1].Contains(kv.Key.Item2), Is.True,
                            $"{kv.Key.Item1}: '{kv.Key.Item2}' is said");
            // and every one the crew's code asks for is in Keys
            string src = File.ReadAllText(Path.Combine(Application.dataPath, "Carrier/Scripts/Demo/BridgeCrew.cs"));
            // (a key written whole: "done_" + o.kind is the launches' and the wing's, in Keys)
            var asked = Regex.Matches(src, @"Say\((?:o|Station\.(\w+))\s*,\s*""(\w+)""\s*[,)]").Cast<Match>().ToList();
            Assert.That(asked.Count, Is.GreaterThan(30));
            foreach (var m in asked)
            {
                string key = m.Groups[2].Value;
                if (m.Groups[1].Success)
                {
                    var s = (Station)Enum.Parse(typeof(Station), m.Groups[1].Value);
                    Assert.That(BridgeReplies.Common.Contains(key) || BridgeReplies.Keys[s].Contains(key), Is.True, $"{s}: '{key}'");
                }
                else Assert.That(BridgeReplies.Common.Contains(key) || BridgeReplies.Keys.Values.Any(k => k.Contains(key)), Is.True, $"'{key}'");
            }
        }

        [Test]
        public void SalvageMyTargetIsTheLockOrTheWreckChosen()
        {
            // the lock (or the wreck chosen): "my target", "my lock", "it", "that", "the target"
            foreach (var said in new[] { "salvage my target", "Ops, salvage my target", "salvage it", "Ops, salvage that", "salvage the target",
                                         "salvage my lock", "strip it", "Volkova, salvage that one" })
            {
                var o = OnlyOrder(said, true);
                Assert.That(o.kind, Is.EqualTo("salvage"), said);
                Assert.That(o.arg, Is.EqualTo(CoopBot.SalvageLocked), said);
                Assert.That(o.station, Is.EqualTo(Station.Ops), said);
            }
            // a wreck by name, and the nearest
            Assert.That(OnlyOrder("salvage the wreck of the Fang Hunter", true).arg, Is.EqualTo("Fang Hunter"));
            Assert.That(OnlyOrder("Ops, salvage the wreck of Pirate Cruiser").arg, Is.EqualTo("Pirate Cruiser"));
            Assert.That(OnlyOrder("salvage", true).arg, Is.EqualTo(""));
            Assert.That(OnlyOrder("salvage the wrecks", true).arg, Is.EqualTo(""));
            Assert.That(OnlyOrder("salvage that wreck", true).arg, Is.EqualTo(""), "that wreck: the nearest, not the lock");
            // and "attack my target" is the lock's attack
            Assert.That(OnlyOrder("attack my target", true).kind, Is.EqualTo("attack"));
            Assert.That(OnlyOrder("attack my target", true).arg, Is.EqualTo(""));
            // in the help, so the voice grammar has them
            Assert.That(BridgeOrders.Help.Select(h => h.say), Has.Member("attack my target").And.Member("salvage my target").And.Member("salvage it"));
        }

        static CoopPlayer Player(int id, string name, string level, bool bot = false) =>
            new CoopPlayer { id = id, name = name, level = level, client = bot ? CoopBot.ClientName : "game", ai = bot };

        [Test]
        public void InCoopAnOrderToNobodyIsTheCrewsWithNoWingmanHere()
        {
            var me = Player(1, "Tester", "StarSystem");
            // the wingman in another system (it can't see the ship): the crew's
            var away = new List<CoopPlayer> { me, Player(2, "Wingman", "NineHells", true) };
            Assert.That(BridgeCrew.UnaddressedIsCrews("attack my target", away, 1, "StarSystem"), Is.True);
            Assert.That(BridgeCrew.UnaddressedIsCrews("salvage my target", away, 1, "StarSystem"), Is.True);
            // no wingman at all, another player here: the crew's
            var people = new List<CoopPlayer> { me, Player(3, "Ann", "StarSystem") };
            Assert.That(BridgeCrew.UnaddressedIsCrews("attack my target", people, 1, "StarSystem"), Is.True);
            // ... but not a line to someone by name
            Assert.That(BridgeCrew.UnaddressedIsCrews("Ann, attack my target", people, 1, "StarSystem"), Is.False);
            Assert.That(BridgeCrew.UnaddressedIsCrews("Wingman, attack my target", away, 1, "StarSystem"), Is.False);
            Assert.That(BridgeCrew.UnaddressedIsCrews("everyone, attack my target", people, 1, "StarSystem"), Is.False);
            // the wingman here: the wingman's, as before
            var here = new List<CoopPlayer> { me, Player(2, "Wingman", "StarSystem", true) };
            Assert.That(BridgeCrew.UnaddressedIsCrews("attack my target", here, 1, "StarSystem"), Is.False);
            // (an old bot that the server doesn't mark as AI, by its client name)
            var old = new List<CoopPlayer> { me, new CoopPlayer { id = 4, name = "Bot", level = "StarSystem", client = "bot" } };
            Assert.That(BridgeCrew.UnaddressedIsCrews("attack my target", old, 1, "StarSystem"), Is.False);
            Assert.That(BridgeCrew.ToSomeone("Helm, dock", new[] { "Ann" }), Is.False);
            Assert.That(BridgeCrew.ToSomeone("all ships, dock", new string[0]), Is.True);
        }

        [Test]
        public void TheRepliesFillOnlyTheirBlanksAndGiveNoTitle()
        {
            var title = new Regex(@"\b(?:sir|ma'am|madam|captain|skipper|commander)\b", RegexOptions.IgnoreCase);
            foreach (var kv in BridgeReplies.All)
                foreach (var line in kv.Value)
                {
                    foreach (Match m in Regex.Matches(line, @"\{(\w+)\}"))
                        Assert.That(BridgeReplies.BlanksAllowed, Has.Member(m.Groups[1].Value), $"{kv.Key}: {line}");
                    Assert.That(title.IsMatch(line), Is.False, $"{kv.Key}: no title for the player: {line}");
                }
            Assert.That(BridgeReplies.Lines(Station.Helm, "helm_back"), Has.Member("You have the helm."));
            Assert.That(BridgeReplies.Lines(Station.Helm, "ack_goto"), Has.Member("Aye. Laying in a course for {place}."));
            string said = BridgeReplies.Get(Station.Helm, "ack_goto", ("place", "Gilgal"));
            Assert.That(said, Does.Contain("Gilgal"));
            Assert.That(said, Does.Not.Contain("{"));
            Assert.That(BridgeReplies.Get(Station.Ops, "done_jettison", ("ore", "platinum")), Does.Contain("latinum"));
            // never the same twice running
            string last = null;
            for (int i = 0; i < 12; i++)
            {
                string now = BridgeReplies.Get(Station.Tactical, "done_missiles", ("target", "the Skink"));
                Assert.That(now, Is.Not.EqualTo(last));
                last = now;
            }
        }
    }
}
