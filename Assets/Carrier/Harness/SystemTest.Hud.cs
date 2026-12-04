using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

namespace CarrierGame.Demo
{
    /// <summary>
    /// -hudtest (or ?hudtest): the ship's console and the captain. The console is in the bottom-
    /// left corner with its bars and lights, and the old status text is gone from the top left;
    /// all five captains have all their faces. Then the ship goes through what can happen to it,
    /// and the captain must react to each: a hit on the shield, a hull hit, the bow gun charging
    /// and firing, a scan, a warp, docking, a landing, a fight at Corsair Haven (contact, hits,
    /// guns firing, a kill), the ship lost and back, and a message spoken. Last, a captain is
    /// chosen by clicking her portrait in the pause menu, and every captain is pictured. The
    /// player's own choice of captain is put back at the end.
    /// </summary>
    public partial class SystemTest
    {
        bool hudOnly;

        IEnumerator HudTest(Keyboard kb, Mouse mouse)
        {
            var results = new List<(string, bool)>();
            var cap = CaptainPortrait.Instance;
            var hull = cc.GetComponent<Health>();
            var shield = cc.GetComponentInChildren<Shield>(true);
            int chosen0 = Captain.Index;
            if (cap == null) { Log("FAIL: no captain on the HUD"); yield break; }
            yield return new WaitForSeconds(3f);

            // ---- the console
            var r = ShipConsole.Rect;
            bool corner = r.width > 200f && r.xMin < 40f && Screen.height - r.yMax < 40f && r.yMin > Screen.height * 0.3f;
            var help = ShipHud.HelpRect;
            Log($"console at ({r.xMin:F0}, {r.yMin:F0}) {r.width:F0} x {r.height:F0} on a {Screen.width} x {Screen.height} screen; " +
                $"top-left panel {help.width:F0} x {help.height:F0} (the controls only); alerts '{ShipConsole.Alerts}'");
            Shot("h0_console");
            results.Add(("the console is in the bottom-left corner", corner && (help.height == 0f || help.yMax < r.yMin)));
            // the controls box: a key cap a row, in one column or two, on the screen and clear of the console
            var shipHud = FindAnyObjectByType<ShipHud>();
            string keys = shipHud != null ? shipHud.HelpText(false) : "";
            Log($"controls box {help.width:F0} x {help.height:F0}, {(shipHud != null ? shipHud.HelpColumns : 0)} column(s){(shipHud != null && shipHud.HelpCut ? ", rows cut" : "")}");
            results.Add(("the controls box is on the screen, above the console, every key shown",
                         help.width > 0f && help.xMax <= Screen.width && help.yMax < r.yMin && shipHud != null && !shipHud.HelpCut
                         && new[] { "throttle", "level off", "text size", "menu", "hide help" }.All(k => keys.Contains(k))));

            // ---- the captains' faces
            int[] found = Captain.Roster.Select((c, i) => Captain.FacesFound(i)).ToArray();
            int moods = Captain.FacesWanted;
            Log($"faces: {string.Join(", ", Captain.Roster.Select((c, i) => $"{c.name} {found[i]}/{moods}"))}");
            results.Add(("five captains, every face at every step", Captain.Roster.Length == 5 && found.All(n => n == moods)));

            // ---- what she can say
            int lines = CaptainLines.Count;
            var thin = CaptainLines.Events.Where(e => CaptainLines.CountFor(e) < 5).ToArray();
            Log($"lines: {lines} for {CaptainLines.Events.Length} events; fewest {CaptainLines.Events.Min(e => CaptainLines.CountFor(e))}" +
                (thin.Length > 0 ? $"; too few for {string.Join(", ", thin)}" : ""));
            results.Add(("at least 250 lines, at least 5 for every event", lines >= 250 && thin.Length == 0));

            // ---- reactions
            yield return Settle();
            Log($"at rest: {cap.Mood} '{cap.Reason}'");
            results.Add(("calm when all is quiet", cap.Mood == Mood.Neutral));

            // an expression grows through its steps: watch a smile come on
            var levels = new List<float>();
            cap.React(Mood.Smile, 9, 2.5f, "TEST SMILE");
            float watch = Time.time + 1.2f;
            while (Time.time < watch) { if (cap.Face == Mood.Smile) levels.Add(cap.Level); yield return null; }
            int distinct = levels.Select(l => Mathf.FloorToInt(l * 4f)).Distinct().Count();
            Log($"  a smile coming on: {levels.Count} frames, from {(levels.Count > 0 ? levels.Min() : 0f):F2} to {(levels.Count > 0 ? levels.Max() : 0f):F2} ({distinct} distinct quarter-steps)");
            results.Add(("an expression grows through its steps", levels.Count > 10 && distinct >= 8 && levels.Max() > 2.9f));
            yield return Settle();

            // a hit on the shield, then one on the hull
            hull.Damage(250f, cc.transform.position + cc.transform.forward * 60f, HitKind.Cannon);
            yield return Expect(cap, Mood.Alarmed, "SHIELD", 1f, "h1_shield_hit", results, "alarmed when the shield is hit");
            yield return Settle();
            hull.Damage(500f);
            yield return Expect(cap, Mood.Pain, "HULL", 1f, "h2_hull_hit", results, "wincing when the hull is hit");
            hull.Repair();
            yield return Settle();

            // the bow gun: intent while it charges, set-jawed as it fires
            demo.ChargeMainGun();
            yield return Expect(cap, Mood.Focused, "CHARGING", 2f, "h3_charging", results, "intent while the bow gun charges");
            yield return Expect(cap, Mood.Determined, "MAIN GUN", 14f, "h4_firing", results, "determined as the bow gun fires");
            yield return Settle();

            // a scan
            demo.MineralScan();
            yield return Expect(cap, Mood.Focused, "SCANNING", 2f, "h5_scan", results, "intent while scanning");
            yield return Settle();

            // a warp: awed in the tunnel, pleased to arrive
            int seen = cap.History.Count;
            yield return WarpTo(kb, "Thalassa Highport", "h6_warp");
            bool awe = cap.History.Skip(seen).Any(h => h.mood == Mood.Awe);
            bool arrived = cap.History.Skip(seen).Any(h => h.mood == Mood.Smile && h.reason == "ARRIVED");
            Log($"  warp: {Moods(cap, seen)}");
            results.Add(("awed in warp, pleased to arrive", awe && arrived));

            // docking: repaired and pleased
            var dock = Docking.Instance;
            seen = cap.History.Count;
            var hp = Installation.All.FirstOrDefault(i => i.displayName == "Thalassa Highport");
            if (dock != null && hp != null)
            {
                yield return FlyTo(hp.BerthPosition, hp.dockRange * 0.8f, 60f);
                cc.throttle = 0f;
                yield return new WaitForSeconds(drive.recentHitSeconds + 0.5f);
                dock.Dock();
                float until = Time.time + 8f;
                while (dock.Current != Docking.State.Docked && Time.time < until) yield return null;
                yield return new WaitForSeconds(0.5f);
                Shot("h7_docked");
                bool docked = cap.History.Skip(seen).Any(h => h.mood == Mood.Smile && h.reason.StartsWith("DOCKED"));
                Log($"  docking: {dock.Current}; {Moods(cap, seen)}");
                results.Add(("pleased to dock", docked));
                dock.Undock();
                yield return new WaitForSeconds(3f);
            }

            // a landing: intent on the way down, pleased at touchdown
            var landing = PlanetLanding.Instance;
            seen = cap.History.Count;
            if (landing != null && landing.LandOn(Point("Thalassa")))
            {
                yield return WaitLanding(landing, PlanetLanding.State.OnSurface, 60f);
                yield return new WaitForSeconds(0.6f);
                Shot("h8_landed");
                bool down = cap.History.Skip(seen).Any(h => h.mood == Mood.Focused && h.reason == "GOING DOWN");
                bool touch = cap.History.Skip(seen).Any(h => h.mood == Mood.Smile && h.reason == "TOUCHDOWN");
                Log($"  landing: {landing.Current}; {Moods(cap, seen)}");
                results.Add(("intent going down, pleased at touchdown", down && touch));
                landing.TakeOff();
                yield return WaitLanding(landing, PlanetLanding.State.InSpace, 30f);
            }
            else results.Add(("intent going down, pleased at touchdown", false));

            // a fight: contact, hits taken, guns firing, a gun destroyed
            hull.cannotDie = true;
            seen = cap.History.Count;
            int kills0 = ShipConsole.Kills;
            yield return WarpTo(kb, "Corsair Haven", "h9_haven");
            bool fought = false;
            yield return GridTest(kb, "Corsair Haven", "Haven Gun A", "h9_haven", 25f, ok => fought = ok);
            var fight = cap.History.Skip(seen).ToList();
            bool contact = fight.Any(h => h.reason == "CONTACT" || h.reason.Contains("HOSTILE"));
            bool hit = fight.Any(h => h.mood == Mood.Alarmed && h.reason.Contains("SHIELD") || h.mood == Mood.Pain || h.reason == "RETURNING FIRE");
            bool firing = fight.Any(h => h.mood == Mood.Determined);
            bool kill = ShipConsole.Kills > kills0 && fight.Any(h => h.reason == "TARGET DESTROYED");
            Log($"  the fight: {Moods(cap, seen)}; kills {ShipConsole.Kills - kills0}");
            results.Add(("in a fight: contact, under fire, firing back, a kill", contact && hit && firing && kill));
            hull.cannotDie = false;
            hull.Repair();
            if (shield != null) shield.SetOffline(false);

            // the ship lost, and back
            seen = cap.History.Count;
            hull.Damage(hull.Current + 10f);
            yield return Expect(cap, Mood.Sad, "LOST", 2f, "h10_lost", results, "grieving when the ship is lost");
            string lostAlert = ShipConsole.Alerts;
            float back = Time.time + 30f;
            while (cc.Destroyed && Time.time < back) yield return null;
            yield return Expect(cap, Mood.Determined, "BACK", 3f, "h11_back", results, "back in action after the respawn");
            Log($"  lost: alert '{lostAlert}'");
            yield return Settle();

            // a message: she says it
            int talks = 0;
            Notices.Post("Captain on the bridge");
            float stop = Time.time + 1f;
            while (Time.time < stop) { if (cap.Shown == Mood.Talk) talks++; yield return null; }
            // and blinks, now and then
            int blinks = 0;
            stop = Time.time + 8f;
            while (Time.time < stop) { if (cap.Shown == Mood.Blink) blinks++; yield return null; }
            Log($"  a message: {talks} frames talking in 1 s; {blinks} frames blinking in 8 s");
            results.Add(("talks when a message shows, and blinks", talks > 0 && blinks > 0));

            // she has been talking all along: about what was happening, each line in its turn
            var said = cap.Said.ToList();
            var events = said.Select(x => x.ev).Distinct().ToList();
            float closest = 999f;
            for (int i = 1; i < said.Count; i++) closest = Mathf.Min(closest, said[i].at - said[i - 1].at);
            Log($"  she said {said.Count} lines about {events.Count} kinds of thing ({string.Join(", ", events)}); closest two {closest:F1} s apart");
            foreach (var x in said.Take(14)) Log($"    [{x.ev}] {x.line}");
            Shot("h12_speaking");
            results.Add(("she speaks lines about what happens", said.Count >= 10 && events.Count >= 10 && closest >= 1.4f &&
                                                                 said.All(x => !x.line.Contains("{")) && events.Contains("TARGET DESTROYED")));

            // ---- the pause menu: the captain can't be changed once the game has started; the
            // HUD size's < and > make it smaller and bigger
            var menu = FindAnyObjectByType<GameMenu>();
            yield return Key(kb, UnityEngine.InputSystem.Key.Escape);
            yield return new WaitForSecondsRealtime(0.4f);
            int before = Captain.Index;
            Vector2 at = menu != null ? menu.CaptainScreenPos() : Vector2.zero;
            yield return Click(mouse, new Vector2(at.x, Screen.height - at.y));
            yield return new WaitForSecondsRealtime(0.3f);
            Shot("h12_menu");
            bool noRow = menu != null && menu.IndexOfLabel("Captain") < 0;
            int rows = 0;
            float sizeBefore = Hud.UserScale;
            while (menu != null && rows++ < 12)
            {
                // (right on every row but the HUD size's and the song's, which it changes)
                string row = menu.SelectedLabel;
                if (!row.StartsWith("HUD size") && !row.StartsWith("Song")) yield return Key(kb, UnityEngine.InputSystem.Key.RightArrow);
                yield return Key(kb, UnityEngine.InputSystem.Key.DownArrow);
            }
            bool kept = Captain.Index == before;
            Log($"  menu: no captain row {noRow}; her portrait clicked and right arrow on every row: still {Captain.Current.name} ({kept})");
            results.Add(("the captain can't be changed in the pause menu", noRow && kept));
            // the HUD size row: a click on its < side smaller, on its > side bigger
            int sizeRow = menu != null ? menu.IndexOfLabel("HUD size") : -1;
            float size0 = Hud.UserScale;
            if (Mathf.Abs(size0 - sizeBefore) > 0.01f) Log($"  (the HUD size moved from {sizeBefore:P0} on the way down the rows)");
            Vector2 less = menu != null ? menu.ItemArrowScreenPos(sizeRow, -1) : Vector2.zero;
            Vector2 more = menu != null ? menu.ItemArrowScreenPos(sizeRow, +1) : Vector2.zero;
            yield return Click(mouse, new Vector2(more.x, Screen.height - more.y));
            yield return new WaitForSecondsRealtime(0.2f);
            float size1 = Hud.UserScale;
            yield return Click(mouse, new Vector2(less.x, Screen.height - less.y));
            yield return new WaitForSecondsRealtime(0.2f);
            float size2 = Hud.UserScale;
            yield return Click(mouse, new Vector2(less.x, Screen.height - less.y));
            yield return new WaitForSecondsRealtime(0.2f);
            float size3 = Hud.UserScale;
            // (back to where it was: one step down from it, net)
            for (int i = 0; i < 3 && Hud.UserScale < size0 - 0.01f; i++) HudSettings.ChangeSize(+1);
            Log($"  HUD size: {size0:P0}; > {size1:P0}; < {size2:P0}; < {size3:P0}");
            results.Add(("the HUD size's < makes it smaller and > bigger", sizeRow >= 0 && size1 > size0 && size2 < size1 && size3 < size2));
            // the star system row: this one's name; right asks about the next (named, with what
            // the move means for the save), and left takes it back without going anywhere
            {
                string scene0 = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
                for (int i = 0; i < 20 && menu != null && !menu.SelectedLabel.StartsWith("Star system"); i++)
                    yield return Key(kb, UnityEngine.InputSystem.Key.DownArrow);
                string shown = menu != null ? menu.SelectedLabel : "";
                yield return Key(kb, UnityEngine.InputSystem.Key.RightArrow);
                yield return new WaitForSecondsRealtime(0.2f);
                string asked = menu != null ? menu.SelectedLabel : "";
                Shot("h12_menu_system");
                yield return Key(kb, UnityEngine.InputSystem.Key.LeftArrow);
                string undone = menu != null ? menu.SelectedLabel : "";
                bool stayed = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name == scene0;
                bool another = StarSystems.Step(StarSystems.Current, +1, StarSystems.Available) != StarSystems.Current;
                Log($"  menu star system: '{shown}'; right: '{asked}'; left: '{undone}'; still in {scene0} {stayed}");
                results.Add(("the pause menu's star system row names this system, and a move to another asks first, naming the save",
                             shown.StartsWith($"Star system:") && shown.Contains(StarSystems.Current.name) && stayed && undone == shown &&
                             (another ? asked.StartsWith("Move to the") && asked.Contains("save") : asked == shown)));
            }
            yield return Key(kb, UnityEngine.InputSystem.Key.Escape);
            yield return new WaitForSeconds(0.3f);

            // ---- the ORDERS list: F1, "?", the pause menu's Orders (SystemTest.Orders)
            yield return OrdersTest(kb, mouse, results);

            // every captain on the console
            for (int i = 0; i < Captain.Roster.Length; i++)
            {
                Captain.Index = i;
                yield return new WaitForSeconds(2.2f);
                Shot($"h13_captain_{i + 1}_{Captain.Roster[i].id}");
            }
            Captain.Index = chosen0;     // the player's own choice back
            yield return new WaitForSeconds(0.5f);

            int passed = results.Count(x => x.Item2);
            foreach (var (name, ok) in results) Log($"  {(ok ? "ok  " : "FAIL")} {name}");
            Log(passed == results.Count
                ? $"PASS: HUD and captain ({passed} of {results.Count})"
                : $"FAIL: HUD and captain ({passed} of {results.Count} passed: failed {string.Join(", ", results.Where(x => !x.Item2).Select(x => x.Item1))})");
        }

        static string Moods(CaptainPortrait cap, int from) =>
            string.Join(" > ", cap.History.Skip(from).Select(h => $"{h.mood} '{h.reason}'"));

        /// <summary>Wait for a reaction to pass (or a few seconds).</summary>
        IEnumerator Settle()
        {
            yield return new WaitForSeconds(3.5f);
        }

        /// <summary>Wait up to `seconds` for her to show `mood` with a reason containing `why`.</summary>
        IEnumerator Expect(CaptainPortrait cap, Mood mood, string why, float seconds, string shot, List<(string, bool)> results, string name)
        {
            float until = Time.time + seconds;
            while (Time.time < until && !(cap.Mood == mood && cap.Reason.Contains(why))) yield return null;
            bool ok = cap.Mood == mood && cap.Reason.Contains(why);
            yield return new WaitForSeconds(0.15f);
            Shot(shot);
            Log($"  {name}: {cap.Mood} '{cap.Reason}' (want {mood}); alerts '{ShipConsole.Alerts}'");
            results.Add((name, ok));
        }
    }
}
