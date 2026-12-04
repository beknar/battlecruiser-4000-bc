using System.Collections.Generic;
using System.Linq;
using CarrierGame.Demo;
using CarrierGame.Voice;
using NUnit.Framework;
using UnityEngine;

namespace CarrierGame.Tests
{
    /// <summary>Speaking to the bridge crew, and the crew speaking back: spoken words go to the
    /// right station, with the stations' names put right where they were misheard ("health,
    /// dock"); the crew hears them first, then a wingman; the officers' grammar for Vosk; her face
    /// for each reply; and a reply shown on her card or as text, never both.</summary>
    public class CrewVoiceTests
    {
        static readonly List<string> One = new List<string> { "Wingman" };
        static readonly List<string> None = new List<string>();

        /// <summary>What the crew does with words given it (null: they weren't the crew's).</summary>
        static BridgeOrders.Order? CrewOrder(string heard, bool alone, out string words, out string corrected)
        {
            var who = VoiceCommand.Route(new[] { heard }, true, alone, One, null, out words, out _, out corrected);
            if (who != VoiceCommand.Hearer.Crew) return null;
            var h = BridgeOrders.Read(words, alone);
            return h != null && h.Understood ? h.orders[0] : (BridgeOrders.Order?)null;
        }

        // (in co-op: each was said to the crew, so none is a wingman's)
        [TestCase("helm warp to Thalassa", Station.Helm, "goto")]
        [TestCase("lieutenant reyes full stop", Station.Helm, "stop")]
        [TestCase("Commander Haddad, fire missiles", Station.Tactical, "missiles")]
        [TestCase("weapons guns free", Station.Tactical, "gunsfree")]
        [TestCase("flight launch fighters", Station.Flight, "fighters")]
        [TestCase("ops mineral scan", Station.Ops, "scan")]
        [TestCase("comms status report", Station.Comms, "status")]
        [TestCase("bridge belay that", Station.Helm, BridgeOrders.Belay)]
        // (an order for another station: the station that does it)
        [TestCase("helm fire missiles", Station.Tactical, "missiles")]
        public void SpokenWordsGoToTheRightStation(string heard, Station station, string kind)
        {
            var o = CrewOrder(heard, false, out string words, out string corrected);
            Assert.That(o.HasValue, Is.True, $"\"{heard}\" to the bridge as \"{words}\"");
            Assert.That(o.Value.station, Is.EqualTo(station), heard);
            Assert.That(o.Value.kind, Is.EqualTo(kind), heard);
            Assert.That(corrected, Is.Null, "nothing to put right");
        }

        // (as Windows' dictation or the browser might hear them; and Vosk, for the names its
        // model hasn't got: "volkov", "folk over", "cahill")
        [TestCase("health, dock", Station.Helm, "dock", "\"health\" as \"helm\"")]
        [TestCase("elm warp to Thalassa", Station.Helm, "goto", "\"elm\" as \"helm\"")]
        [TestCase("film full stop", Station.Helm, "stop", "\"film\" as \"helm\"")]
        [TestCase("tactful, fire missiles", Station.Tactical, "missiles", "\"tactful\" as \"tactical\"")]
        [TestCase("practical target the nearest", Station.Tactical, "target", "\"practical\" as \"tactical\"")]
        [TestCase("hey tactful, fire missiles", Station.Tactical, "missiles", "\"tactful\" as \"tactical\"")]
        [TestCase("fight launch fighters", Station.Flight, "fighters", "\"fight\" as \"flight\"")]
        [TestCase("fright, recall the wing", Station.Flight, "wingreturn", "\"fright\" as \"flight\"")]
        [TestCase("hops mineral scan", Station.Ops, "scan", "\"hops\" as \"ops\"")]
        [TestCase("opps, mine platinum", Station.Ops, "mine", "\"opps\" as \"ops\"")]
        [TestCase("calms status report", Station.Comms, "status", "\"calms\" as \"comms\"")]
        [TestCase("comes, last message", Station.Comms, "lastmessage", "\"comes\" as \"comms\"")]
        [TestCase("volkov mine platinum", Station.Ops, "mine", "\"volkov\" as \"volkova\"")]
        [TestCase("folk over mine platinum", Station.Ops, "mine", "\"folk over\" as \"volkova\"")]
        [TestCase("lieutenant volkov mineral scan", Station.Ops, "scan", "\"lieutenant volkov\" as \"lieutenant volkova\"")]
        [TestCase("cahill tell the wingman to mine", Station.Comms, "relay", "\"cahill\" as \"kahale\"")]
        [TestCase("the helm dock", Station.Helm, "dock", "\"the\" left out")]
        public void TheStationsMishearingsArePutRight(string heard, Station station, string kind, string said)
        {
            var o = CrewOrder(heard, false, out string words, out string corrected);
            Assert.That(o.HasValue, Is.True, $"\"{heard}\" to the bridge as \"{words}\"");
            Assert.That(o.Value.station, Is.EqualTo(station), words);
            Assert.That(o.Value.kind, Is.EqualTo(kind), words);
            Assert.That(corrected, Is.EqualTo(said));
            Assert.That(BridgeOrders.AddressedPart(words, out _), Is.Not.Null, $"\"{words}\" calls the crew");
        }

        [TestCase("Helm, dock", false)]
        [TestCase("helm warp to Thalassa", false)]
        [TestCase("come about", true)]            // (an order of the helm's as it is, in single player)
        [TestCase("comes about", false)]          // ("comms about" is no order either)
        [TestCase("fight the corsair", false)]
        [TestCase("elmer dock", false)]           // (the whole word only)
        [TestCase("help", true)]
        [TestCase("health", false)]               // (nothing after it)
        [TestCase("hops", false)]
        public void AnOrderOrTalkIsNeverRewritten(string heard, bool alone)
        {
            Assert.That(VoiceCommand.FixCall(heard, alone, out string corrected), Is.EqualTo(heard));
            Assert.That(corrected, Is.Null);
        }

        [Test]
        public void TheCrewHearsFirstThenTheWingman()
        {
            // co-op: to the crew only when a station or an officer is called
            Assert.That(VoiceCommand.Route(new[] { "helm dock" }, true, false, One, null, out string words, out _, out _), Is.EqualTo(VoiceCommand.Hearer.Crew));
            Assert.That(words, Is.EqualTo("helm dock"));
            Assert.That(VoiceCommand.Route(new[] { "dock" }, true, false, One, null, out words, out string to, out _), Is.EqualTo(VoiceCommand.Hearer.Wingman));
            Assert.That(words, Is.EqualTo("Wingman, dock"));
            Assert.That(to, Is.EqualTo("Wingman"));
            Assert.That(VoiceCommand.Route(new[] { "wingman follow me" }, true, false, One, null, out words, out _, out _), Is.EqualTo(VoiceCommand.Hearer.Wingman));
            // (of the guesses, the first that is an order for either; the crew's before the wingman's)
            Assert.That(VoiceCommand.Route(new[] { "helm duck tape", "helm dock" }, true, false, One, null, out words, out _, out string corrected), Is.EqualTo(VoiceCommand.Hearer.Crew));
            Assert.That(words, Is.EqualTo("helm dock"));
            Assert.That(corrected, Does.Contain("helm duck tape"));
            Assert.That(VoiceCommand.Route(new[] { "wingman mine", "helm mine" }, true, false, One, null, out words, out _, out _), Is.EqualTo(VoiceCommand.Hearer.Wingman), "the best guess was the wingman's order");
            // (a station called with no order: hers, to say again; just called: "Helm here")
            Assert.That(VoiceCommand.Route(new[] { "helm how's the weather" }, true, false, One, null, out words, out _, out _), Is.EqualTo(VoiceCommand.Hearer.Crew));
            Assert.That(VoiceCommand.Route(new[] { "helm" }, true, false, One, null, out words, out _, out _), Is.EqualTo(VoiceCommand.Hearer.Crew));
            // no wingman in the game: the crew's, or nobody's
            Assert.That(VoiceCommand.Route(new[] { "helm dock" }, true, false, None, null, out _, out _, out _), Is.EqualTo(VoiceCommand.Hearer.Crew));
            Assert.That(VoiceCommand.Route(new[] { "dock" }, true, false, None, null, out _, out _, out _), Is.EqualTo(VoiceCommand.Hearer.Nobody));
            Assert.That(VoiceCommand.Route(new[] { "dock" }, false, false, None, null, out _, out _, out _), Is.EqualTo(VoiceCommand.Hearer.Nobody));
            // single player: every line is the crew's, an order or not
            Assert.That(VoiceCommand.Route(new[] { "dock" }, true, true, None, null, out words, out _, out _), Is.EqualTo(VoiceCommand.Hearer.Crew));
            Assert.That(words, Is.EqualTo("dock"));
            Assert.That(VoiceCommand.Route(new[] { "how's it going" }, true, true, None, null, out _, out _, out _), Is.EqualTo(VoiceCommand.Hearer.Crew));
            // no crew aboard: as it always was
            Assert.That(VoiceCommand.Route(new[] { "helm dock" }, false, false, One, null, out words, out _, out _), Is.EqualTo(VoiceCommand.Hearer.Wingman));
            Assert.That(VoiceCommand.Route(new string[0], true, true, One, null, out _, out _, out _), Is.EqualTo(VoiceCommand.Hearer.Nobody));
        }

        [Test]
        public void InCoopWithNoWingmanHereAnOrderToNobodyIsTheCrews()
        {
            // (the wingman in another system: crewOrders, BridgeCrew.UnaddressedIsCrews)
            Assert.That(VoiceCommand.Route(new[] { "attack my target" }, true, false, One, null, out string words, out _, out _, null, true), Is.EqualTo(VoiceCommand.Hearer.Crew));
            Assert.That(words, Is.EqualTo("attack my target"));
            Assert.That(VoiceCommand.Route(new[] { "salvage my target" }, true, false, None, null, out words, out _, out _, null, true), Is.EqualTo(VoiceCommand.Hearer.Crew));
            // still the wingman's when it's called by name, and talk isn't the crew's
            Assert.That(VoiceCommand.Route(new[] { "wingman attack my target" }, true, false, One, null, out words, out _, out _, null, true), Is.EqualTo(VoiceCommand.Hearer.Wingman));
            Assert.That(VoiceCommand.Route(new[] { "how's it going" }, true, false, One, null, out _, out _, out _, null, true), Is.EqualTo(VoiceCommand.Hearer.Wingman));
            // the wingman here (no crewOrders): the wingman's, as before
            Assert.That(VoiceCommand.Route(new[] { "attack my target" }, true, false, One, null, out words, out _, out _), Is.EqualTo(VoiceCommand.Hearer.Wingman));
            Assert.That(words, Is.EqualTo("Wingman, attack my target"));
        }

        [Test]
        public void VoiceInputGivesTheCrewItsWordsAndTheWingmanTheRest()
        {
            var go = new GameObject("Voice input (test)");
            try
            {
                var v = go.AddComponent<VoiceInput>();
                // co-op, with a wingman: the crew's is never sent
                string sent = VoiceInput.LastSent;
                v.Heard("health dock", true, One, crewForTest: true, coopForTest: true);
                Assert.That(VoiceInput.LastToCrew, Is.EqualTo("Helm dock"));
                Assert.That(VoiceInput.LastSent, Is.EqualTo(sent), "not sent");
                Assert.That(Notices.Last, Does.Contain("to the bridge"), "what was put right is said");
                v.Heard("mine", true, One, crewForTest: true, coopForTest: true);
                Assert.That(VoiceInput.LastSent, Is.EqualTo("Wingman, mine"));
                Assert.That(VoiceInput.LastToCrew, Is.Null);
                // no wingman: "no AI wingman" only for words that weren't the crew's
                v.Heard("dock", true, None, crewForTest: true, coopForTest: true);
                Assert.That(Notices.Last, Does.Contain("no AI wingman in the game"));
                v.Heard("reyes dock", true, None, crewForTest: true, coopForTest: true);
                Assert.That(VoiceInput.LastToCrew, Is.EqualTo("reyes dock"));
                // single player: the crew's, whatever it is
                int before = Notices.Count;
                v.Heard("dock", true, None, crewForTest: true);
                Assert.That(VoiceInput.LastToCrew, Is.EqualTo("dock"));
                Assert.That(Notices.Count, Is.EqualTo(before), "nothing to say about it");
                // no crew and no wingman: as before
                v.Heard("dock", true, None, crewForTest: false);
                Assert.That(Notices.Last, Does.Contain("no AI wingman in the game"));
                Assert.That(VoiceInput.LastToCrew, Is.Null);
            }
            finally { Object.DestroyImmediate(go); }
        }

        [Test]
        public void TheGrammarHasTheCrewsStationsNamesAndOrders()
        {
            var places = new[] { "Thalassa", "Gilgal", "Inner Belt", "The Forge" };
            var g = VoiceCommand.GrammarPhrases(One, places);
            foreach (var want in new[] { "helm", "navigation", "tactical", "flight", "ops", "comms", "bridge", "bridge crew",
                                         "reyes", "lieutenant reyes", "sofia reyes", "commander haddad", "lieutenant commander haddad",
                                         "zhao", "volkov", "folk over", "ensign kahala", "cahill",
                                         "helm warp to Thalassa", "helm warp to the Thalassa", "reyes warp to Gilgal", "warp to The Forge",
                                         "helm dock", "lieutenant reyes full stop", "commander haddad fire missiles", "weapons guns free",
                                         "flight launch fighters", "flight launch drop ships", "ops mineral scan", "volkov mine",
                                         "folk over mine", "mine helium three", "comms status report", "cahill last message",
                                         "tell the wingman to mine",
                                         "bridge belay that", "I have the helm", "then dock", "tactical target what the wingman is targeting" })
                Assert.That(g, Has.Member(want), want);
            // (the names its model hasn't got, as it has them: no "volkova", "kahale", "dropships")
            foreach (var p in g)
                Assert.That(p, Does.Not.Contain("volkova").And.Not.Contain("kahale").And.Not.Contain("dropships").And.Not.Contain("wingman's"), p);
            // every order in the help text, after each station's own first word (but a target's name)
            foreach (var h in BridgeOrders.Help.Where(h => !h.say.Contains("<")))
                Assert.That(g, Has.Member(VoiceCommand.ForVosk(BridgeOrders.WordsFor(h.station)[0] + " " + h.say)[0]), h.say);
            // and still the wingman's
            Assert.That(g, Has.Member("Wingman follow me"));
            Assert.That(g, Has.Member("give me two thousand credits"));
            // the keywords (Windows without dictation): the stations and surnames with each order
            var k = VoiceCommand.Phrases(One, places);
            foreach (var want in new[] { "helm dock", "helm warp to Thalassa", "volkova mineral scan", "tactical fire missiles", "bridge belay that" })
                Assert.That(k, Has.Member(want), want);
            // (Vosk learns which word follows which: "volkov mine platinum" is heard though not
            // given whole; VoskTests hears the recordings)
        }

        [TestCase("cant", "Can't warp to Gilgal: under fire.", false, Mood.Alarmed)]
        [TestCase("cant_goto", "Can't warp to Gilgal: hostiles nearby.", false, Mood.Alarmed)]
        [TestCase("cant", "Can't do that: we've been destroyed: wait till she's back in action.", false, Mood.Alarmed)]
        [TestCase("cant", "Can't do that: we've no missiles, guns only.", false, Mood.Neutral)]
        [TestCase("ack_goto", "Aye. Laying in a course for Gilgal.", true, Mood.Alarmed)]
        [TestCase("ack_attack", "Engaging the Skink.", false, Mood.Determined)]
        [TestCase("done_missiles", "Missiles away.", false, Mood.Determined)]
        [TestCase("done_target", "Target locked.", false, Mood.Determined)]
        [TestCase("done_goto", "We've arrived at Gilgal.", false, Mood.Smile)]
        [TestCase("done_dock", "Docked.", false, Mood.Smile)]
        [TestCase("done_attack", "Target destroyed.", false, Mood.Smile)]
        [TestCase("ack_goto", "Aye. Laying in a course for Gilgal.", false, Mood.Neutral)]
        [TestCase("done_status", "Hull 100%.", false, Mood.Neutral)]
        [TestCase("say_again", "Say again?", false, Mood.Neutral)]
        [TestCase(null, "Aye.", false, Mood.Neutral)]
        public void HerFaceSuitsTheNews(string key, string text, bool urgent, Mood mood)
        {
            Assert.That(BridgeSpeech.MoodFor(key, text, urgent), Is.EqualTo(mood));
        }

        [Test]
        public void EveryFixedReplyHasHerClip()
        {
            foreach (var o in Officer.Roster)
            {
                var v = Speakers.For(o.slug);
                var index = StockVoice.Index(v.folder);
                int fixedLines = 0;
                foreach (var key in BridgeReplies.Common.Concat(BridgeReplies.Keys[o.station]))
                    foreach (var line in BridgeReplies.Lines(o.station, key).Where(l => !l.Contains("{")))
                    {
                        fixedLines++;
                        Assert.That(index.ContainsKey(StockVoice.Key(line)), Is.True, $"{o.slug}: no clip for \"{line}\" (Tools/Voice/render_stock.py)");
                    }
                Assert.That(fixedLines, Is.GreaterThan(10), o.slug);
                // (one heard: the clip is there, and imported)
                string first = BridgeReplies.Lines(o.station, "here").First(l => !l.Contains("{"));
                Assert.That(StockVoice.Clip(v.folder, first), Is.Not.Null, $"{o.slug}: \"{first}\"'s clip (git lfs pull, if it's only a pointer)");
            }
            // (a place a warp can be to: recorded with each one)
            Assert.That(StockVoice.Index(Speakers.For("reyes").folder).ContainsKey(StockVoice.Key("We've arrived at Thalassa.")), Is.True);
        }

        [Test]
        public void AReplyIsOnHerCardOrAsTextNeverBoth()
        {
            foreach (bool voice in new[] { false, true })
                foreach (bool officers in new[] { false, true })
                    foreach (bool hud in new[] { false, true })
                    {
                        var w = BridgeSpeech.Route(voice, officers, hud);
                        string why = $"voice {voice}, officers {officers}, HUD {hud}: {w}";
                        Assert.That(w.card != w.text, Is.True, "on her card or as text, not both, not neither: " + why);
                        Assert.That(w.card, Is.EqualTo(officers && hud), why);
                        Assert.That(w.voice, Is.EqualTo(voice), why);
                    }
            // (no HUD here: as text, as the crew shows it)
            Assert.That(BridgeSpeech.OnCard, Is.False);
        }
    }
}
