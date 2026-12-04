using System.Collections;
using System.Collections.Generic;
using System.Linq;
using CarrierGame.Demo;
using CarrierGame.Voice;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace CarrierGame.Tests
{
    /// <summary>The bridge crew carrying orders out, given as they would be typed: the helm warps
    /// to a place and says when it has arrived, docks at the station in range and undocks; flight
    /// launches fighters; tactical targets the nearest enemy and fires missiles; and the player
    /// steering takes the helm back from the crew's pilot ("You have the helm."), as "belay that"
    /// does. The frigate, its drive, launcher and bay, the station and the enemies are made here;
    /// the ship's controls (CarrierDemoInput) are never woken, as their Awake builds the whole
    /// HUD: the crew only presses their keys, and the test steers for the player (PilotFlying).</summary>
    public class BridgeCrewPlayTests : PlayModeFixture
    {
        CarrierController ship;
        CarrierDemoInput demo;
        WarpDrive drive;
        BridgeCrew crew;
        readonly List<(Station station, string text)> replies = new List<(Station, string)>();

        void Heard(Station s, string text, bool urgent) => replies.Add((s, text));

        [SetUp]
        public void Rig()
        {
            Modes.Reset();
            Targets.Reset(new Transform[0]);
            replies.Clear();
            Docking.QuickDock = true;     // (docking with the fade, quickly: the test is of the order)
            var go = Make("Test frigate");
            go.SetActive(false);
            go.AddComponent<Health>().maxHealth = 1000f;
            ship = go.AddComponent<CarrierController>();
            ship.shipName = "Test frigate";
            ship.maxSpeed = 100f;
            drive = go.AddComponent<WarpDrive>();
            drive.chargeTime = 0.3f;      // (a warp of a second or two)
            drive.baseTravelTime = 0.3f;
            drive.kmPerSecond = 2000f;
            drive.arriveTime = 0.3f;
            go.SetActive(true);
            var controls = Make("Controls");
            controls.SetActive(false);
            demo = controls.AddComponent<CarrierDemoInput>();
            demo.carrier = ship;
            demo.ShipChanged();           // (its warp drive: Awake never runs)
            crew = Make("Bridge crew").AddComponent<BridgeCrew>();
            crew.demo = demo;
            BridgeCrew.Replied += Heard;
        }

        [TearDown]
        public void Clear()
        {
            BridgeCrew.Replied -= Heard;
            Docking.QuickDock = false;
            if (demo != null) demo.PilotFlying = false;
            if (ship != null) foreach (var c in ship.Wing.ToList()) if (c != null) Object.Destroy(c.gameObject);
            foreach (var m in Object.FindObjectsByType<Missile>(FindObjectsInactive.Include, FindObjectsSortMode.None)) Object.Destroy(m.gameObject);
            Modes.Reset();
        }

        bool Said(Station s, string key) => crew.Said.Contains((s, key));

        static IEnumerator Until(System.Func<bool> done, float seconds)
        {
            float until = Time.time + seconds;
            while (!done() && Time.time < until) yield return null;
        }

        Transform Enemy(string name, Vector3 at)
        {
            var go = Make(name, at);
            go.AddComponent<TargetInfo>().displayName = name;   // (hostile, as a TargetInfo is)
            go.AddComponent<Health>().maxHealth = 500f;
            return go.transform;
        }

        [UnityTest]
        public IEnumerator TheHelmWarpsToAPlaceAndSaysWhenWeHaveArrived()
        {
            var gilgal = Make("Gilgal", new Vector3(0f, 0f, 300000f)).AddComponent<WarpPoint>();
            gilgal.displayName = "Gilgal";
            gilgal.kind = WarpPoint.Kind.Station;
            gilgal.arrivalDistance = 5000f;
            yield return null;
            Assert.That(crew.Take("Helm, warp to Gilgal"), Is.True);
            Assert.That(Said(Station.Helm, "ack_goto"), Is.True, crew.LastLine);
            Assert.That(replies.Last().station, Is.EqualTo(Station.Helm));
            Assert.That(replies.Last().text, Does.Contain("Gilgal"));
            Assert.That(crew.LastLine, Does.StartWith("HELM (Reyes): "));
            Assert.That(crew.HasControls, Is.True, "the helm has the controls");
            Assert.That(BridgeCrew.HudLine, Does.StartWith("HELM"));
            yield return Until(() => Said(Station.Helm, "done_goto") || Said(Station.Helm, "cant_goto") || Said(Station.Helm, "cant"), 20f);
            Assert.That(Said(Station.Helm, "done_goto"), Is.True, crew.LastLine);
            Assert.That(drive.Current, Is.EqualTo(WarpDrive.State.Ready), "said once out of the warp, not in its last stretch");
            Assert.That(Vector3.Distance(ship.transform.position, gilgal.Position), Is.LessThan(20000f), "there");
            Assert.That(drive.Warps, Is.GreaterThan(0), "by warp");
            yield return null;
            Assert.That(crew.Pilot.enabled, Is.False, "the crew's pilot off: nothing more to fly");
            Assert.That(crew.HasControls, Is.False);
            Assert.That(demo.autoRudder.HasValue, Is.False, "the controls let go of");
            Assert.That(BridgeCrew.HudLine, Is.Null);
            // somewhere not on the charts: why not
            crew.Take("Helm, warp to Nowhere At All");
            Assert.That(Said(Station.Helm, "cant"), Is.True, crew.LastLine);
            Assert.That(replies.Last().text, Does.Contain("Nowhere At All"));
        }

        [UnityTest]
        public IEnumerator TheHelmDocksAtTheStationInRangeAndUndocks()
        {
            var station = Make("Test Station", new Vector3(0f, 0f, 700f));
            var berth = new GameObject("Berth");
            berth.transform.SetParent(station.transform, false);
            var inst = station.AddComponent<Installation>();
            inst.displayName = "Test Station";
            inst.canDock = true;
            inst.berth = berth.transform;
            var dock = Make("Docking").AddComponent<Docking>();
            dock.carrier = ship;
            dock.drive = drive;
            yield return null;
            Assert.That(dock.Candidate(out string why), Is.EqualTo(inst), why);
            crew.Take("Reyes, dock");
            Assert.That(Said(Station.Helm, "ack_dock"), Is.True, crew.LastLine);
            yield return Until(() => Docking.Docked, 10f);
            Assert.That(Docking.Docked, Is.True);
            Assert.That(dock.At, Is.EqualTo(inst));
            yield return null;
            Assert.That(Said(Station.Helm, "done_dock"), Is.True, crew.LastLine);
            Assert.That(replies.Last().text, Does.Contain("Test Station"));
            crew.Take("Helm, dock");
            Assert.That(replies.Last().text, Does.Contain("already"), "docked already");
            crew.Take("Helm, undock");
            Assert.That(Said(Station.Helm, "ack_undock"), Is.True, crew.LastLine);
            yield return Until(() => dock.Current == Docking.State.Free, 10f);
            yield return null;
            Assert.That(Said(Station.Helm, "done_undock"), Is.True, crew.LastLine);
        }

        [UnityTest]
        public IEnumerator FlightLaunchesFighters()
        {
            var bay = Make("Flank bay").AddComponent<LaunchBay>();
            bay.launchPoints = new[] { bay.transform };
            bay.interval = 0.05f;
            var proto = Make("Fighter");
            proto.SetActive(false);      // (the craft launched are copies of it, asleep: the test is of the order)
            ship.flankBays = new[] { bay };
            ship.fighterPrefab = proto.AddComponent<Craft>();
            ship.fighterStock = 6;
            yield return null;
            crew.Take("Flight, launch fighters");
            Assert.That(Said(Station.Flight, "done_fighters"), Is.True, crew.LastLine);
            Assert.That(ship.fighterStock, Is.EqualTo(4), "two from the bay");
            yield return new WaitForSeconds(0.4f);
            Assert.That(ship.Wing.Count, Is.EqualTo(2), "both out");
            // none left aboard: flight says why not
            ship.fighterStock = 0;
            crew.Take("Bridge, launch fighters");
            Assert.That(Said(Station.Flight, "cant"), Is.True, crew.LastLine);
            Assert.That(replies.Last().text, Does.Contain("out of fighters"));
        }

        [UnityTest]
        public IEnumerator TacticalTargetsTheNearestAndFiresMissiles()
        {
            var far = Enemy("Vrask Maw", new Vector3(0f, 0f, 9000f));
            var near = Enemy("Vrask Skink", new Vector3(2000f, 0f, 2000f));
            Targets.Reset(new[] { far, near });
            var cells = Make("Missile cells");
            cells.SetActive(false);       // (so its Awake sees the cells)
            var launcher = cells.AddComponent<MissileLauncher>();
            launcher.cells = new[] { cells.transform, cells.transform };
            launcher.magazine = 4;
            var proto = Make("Missile");
            proto.SetActive(false);       // (the missiles fired are copies of it, asleep)
            launcher.missilePrefab = proto.AddComponent<Missile>();
            cells.SetActive(true);
            ship.missiles = launcher;
            yield return null;
            // no target yet: missiles held, and why
            crew.Take("Tactical, fire missiles");
            Assert.That(Said(Station.Tactical, "cant"), Is.True, crew.LastLine);
            Assert.That(launcher.Stock, Is.EqualTo(4));
            crew.Take("Tactical, target the nearest, then fire missiles");
            Assert.That(ship.target, Is.EqualTo(near), "the nearest");
            Assert.That(Said(Station.Tactical, "done_target"), Is.True);
            Assert.That(Said(Station.Tactical, "done_missiles"), Is.True, crew.LastLine);
            yield return new WaitForSeconds(0.5f);
            Assert.That(launcher.Stock, Is.LessThan(4), "missiles away");
            // another station called: tactical has it
            crew.Take("Helm, target the Maw");
            Assert.That(ship.target, Is.EqualTo(far));
            Assert.That(replies.Last().station, Is.EqualTo(Station.Tactical));
        }

        [UnityTest]
        public IEnumerator ThePlayerSteeringTakesTheHelmBack()
        {
            var skink = Enemy("Vrask Skink", new Vector3(0f, 0f, 6000f));
            Targets.Reset(new[] { skink });
            yield return null;
            crew.Take("Tactical, attack the Skink");
            Assert.That(Said(Station.Tactical, "ack_attack"), Is.True, crew.LastLine);
            yield return null;
            yield return null;
            Assert.That(crew.Pilot != null && crew.Pilot.enabled, Is.True, "the crew's pilot flies her");
            Assert.That(crew.HasControls, Is.True);
            Assert.That(demo.autoRudder.HasValue, Is.True, "with the rudder");
            Assert.That(ship.target, Is.EqualTo(skink));
            demo.PilotFlying = true;      // (the player steers)
            yield return null;
            Assert.That(Said(Station.Helm, "helm_back"), Is.True, crew.LastLine);
            Assert.That(replies.Last().station, Is.EqualTo(Station.Helm));
            Assert.That(crew.Pilot.enabled, Is.False, "the pilot off");
            Assert.That(crew.HasControls, Is.False);
            Assert.That(demo.autoRudder.HasValue, Is.False, "the controls let go of");
            demo.PilotFlying = false;
            yield return null;
            yield return null;
            Assert.That(demo.autoRudder.HasValue, Is.False, "and not taken again");
            // "belay that" stops it the same way
            crew.Take("Tactical, attack the Skink");
            yield return null;
            Assert.That(crew.HasControls, Is.True);
            crew.Take("Bridge, belay that");
            Assert.That(Said(Station.Tactical, "belay"), Is.True, crew.LastLine);
            Assert.That(crew.Pilot.enabled, Is.False);
            Assert.That(crew.HasControls, Is.False);
            Assert.That(demo.autoRudder.HasValue, Is.False);
        }

        [UnityTest]
        public IEnumerator OpsSalvagesTheWreckChosenOrTheLocksAndSaysWhyNot()
        {
            var hold = ship.gameObject.AddComponent<CargoHold>();
            hold.capacity = 600f;
            demo.ShipChanged();           // (its hold found again)
            var beam = Make("Salvage beam").AddComponent<Salvage>();
            beam.demo = demo;
            // a wreck near, and a raider that waits dead when destroyed (as an installation does)
            var near = Wreck.Make(Make("Pirate Cruiser", new Vector3(800f, 0f, 0f)).transform, "Pirate Cruiser",
                                  new[] { ("SteelPlate", 10f) }, 30f, null, false);
            var skink = Enemy("Vrask Skink", new Vector3(0f, 0f, 3000f));
            var skinkHull = skink.GetComponent<Health>();
            skinkHull.respawnDelay = 600f;
            Targets.Reset(new[] { skink });
            try
            {
                yield return null;
                // nothing chosen, nothing locked
                crew.Take("Ops, salvage my target");
                Assert.That(Said(Station.Ops, "cant"), Is.True, crew.LastLine);
                Assert.That(replies.Last().text, Does.Contain("nothing chosen to salvage"));
                Assert.That(crew.Pilot == null || !crew.Pilot.enabled, Is.True, "nothing flown");
                // a live ship locked: not a wreck yet
                demo.SelectTarget(skink);
                Assert.That(ship.target, Is.EqualTo(skink));
                crew.Take("Ops, salvage my target");
                Assert.That(replies.Last().station, Is.EqualTo(Station.Ops));
                Assert.That(replies.Last().text, Does.Contain("Vrask Skink isn't a wreck yet"), crew.LastLine);
                // destroyed: the lock's own wreck (by its Health), not the nearer one
                var skinkWreck = Wreck.Make(skink, "Vrask Skink", new[] { ("SteelPlate", 5f) }, 30f, skinkHull, false);
                skinkHull.Damage(1e7f);
                yield return null;
                Assert.That(skinkHull.Dead, Is.True);
                Assert.That(ship.target, Is.EqualTo(skink), "still locked, dead");
                crew.Take("Ops, salvage my target");
                Assert.That(Said(Station.Ops, "ack_salvage"), Is.True, crew.LastLine);
                Assert.That(replies.Last().text, Does.Contain("Vrask Skink"));
                Assert.That(crew.Pilot.Current, Is.EqualTo(Wingman.Order.Salvage));
                Assert.That(crew.Pilot.SalvageTarget, Is.EqualTo(skinkWreck), "the lock's wreck");
                crew.Take("Bridge, belay that");
                yield return null;
                // a wreck chosen in the combat menu: that one, before the lock's
                beam.Choose(near);
                crew.Take("Ops, salvage it");
                Assert.That(replies.Last().text, Does.Contain("Pirate Cruiser"), crew.LastLine);
                Assert.That(crew.Pilot.SalvageTarget, Is.EqualTo(near), "the wreck chosen");
                crew.Take("Bridge, belay that");
            }
            finally
            {
                foreach (var w in Wreck.All.ToList()) if (w != null) Object.Destroy(w.gameObject);
                Wreck.All.Clear();
            }
        }

        [UnityTest]
        public IEnumerator AReplyIsOnHerCardOrAsTextNeverBoth()
        {
            BridgeSpeech.Hook();
            var card = Make("Officer card").AddComponent<OfficerCard>();
            bool voice = BridgeVoice.Enabled, shown = HudSettings.ShowOfficers;
            try
            {
                BridgeVoice.Enabled = false;      // (her card at once, typed at its own pace)
                HudSettings.ShowOfficers = true;
                yield return null;
                Assert.That(BridgeSpeech.OnCard, Is.True, "the officers' cards are shown");
                int notices = Notices.Count, lines = CoopChat.Lines.Count;
                Assert.That(crew.Take("Helm, full stop"), Is.True);
                Assert.That(Said(Station.Helm, "done_stop"), Is.True, crew.LastLine);
                Assert.That(card.Showing, Is.SameAs(Officer.For(Station.Helm)), "on her card");
                Assert.That(card.Text, Is.EqualTo(replies.Last().text));
                Assert.That(Notices.Count, Is.EqualTo(notices), "not on the notices as well");
                Assert.That(CoopChat.Lines.Count, Is.EqualTo(lines), "nor on the comms line");
                Assert.That(crew.LastLine, Does.StartWith("HELM (Reyes): "), "kept, for the tests");
                // with the officers as text only: as text, and no card
                HudSettings.ShowOfficers = false;
                int cards = card.Shown.Count;
                crew.Take("Helm, where are we?");
                Assert.That(Said(Station.Helm, "done_where"), Is.True, crew.LastLine);
                Assert.That(Notices.Count, Is.EqualTo(notices + 1));
                Assert.That(Notices.Last, Does.StartWith("HELM (Reyes): "));
                Assert.That(CoopChat.Lines.Count, Is.EqualTo(lines + 1));
                Assert.That(card.Shown.Count, Is.EqualTo(cards), "no card");
            }
            finally
            {
                BridgeVoice.Enabled = voice;
                HudSettings.ShowOfficers = shown;
            }
        }

        [UnityTest]
        public IEnumerator HerCardGoesUpAsSheStartsToSayIt()
        {
            BridgeSpeech.Hook();
            var card = Make("Officer card").AddComponent<OfficerCard>();
            var queue = SpeechQueue.Instance != null ? SpeechQueue.Instance : Make("Speech queue").AddComponent<SpeechQueue>();
            bool voice = BridgeVoice.Enabled, shown = HudSettings.ShowOfficers;
            try
            {
                BridgeVoice.Enabled = true;
                HudSettings.ShowOfficers = true;
                queue.Hush();
                yield return null;
                int spoken = queue.StockSpoken + queue.LiveSpoken;
                int notices = Notices.Count, waiting = BridgeSpeech.Waiting;
                Assert.That(crew.Take("Helm, full stop"), Is.True);
                string said = replies.Last().text;
                Assert.That(BridgeSpeech.Waiting, Is.EqualTo(waiting + 1), "waiting for her voice");
                Assert.That(card.Showing, Is.Null, "her card not up till she starts");
                float until = Time.realtimeSinceStartup + 5f;
                while (card.Showing == null && Time.realtimeSinceStartup < until) yield return null;
                Assert.That(card.Showing, Is.SameAs(Officer.For(Station.Helm)), "her card, as she starts");
                Assert.That(card.Text, Is.EqualTo(said));
                Assert.That(BridgeSpeech.Waiting, Is.EqualTo(waiting));
                Assert.That(Notices.Count, Is.EqualTo(notices), "not as text as well");
                // (her stock clip: "full stop" has no blanks; or the live voice, or neither on a
                // machine without one, when the card goes up at its own pace)
                if (queue.StockSpoken + queue.LiveSpoken > spoken) Assert.That(queue.NowSpeaker, Is.EqualTo("reyes").Or.Null);
            }
            finally
            {
                queue.Hush();
                BridgeVoice.Enabled = voice;
                HudSettings.ShowOfficers = shown;
            }
        }
    }
}
