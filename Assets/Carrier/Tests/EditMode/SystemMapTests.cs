using System.Collections.Generic;
using System.Linq;
using CarrierGame.Demo;
using NUnit.Framework;
using UnityEngine;

namespace CarrierGame.Tests
{
    /// <summary>The system map's choice of a planet over its moons: at the whole system's view a
    /// moon is drawn on its planet, so a click there, Tab and the arrows take the planet; zoomed in
    /// far enough to draw it apart, the moon can be chosen. And what is listed round a planet
    /// (Places.Around): its moons, its own points of interest, then each moon's.</summary>
    public class SystemMapTests
    {
        readonly List<GameObject> made = new List<GameObject>();
        WarpPoint star, planet, moon, outerMoon, other;
        SystemMap map;

        [TearDown]
        public void TearDown()
        {
            foreach (var go in made)
            {
                if (go == null) continue;
                foreach (var w in go.GetComponents<WarpPoint>()) WarpPoint.All.Remove(w);
                Object.DestroyImmediate(go);
            }
            made.Clear();
        }

        WarpPoint Point(string name, WarpPoint.Kind kind, Vector3 at, float radius, WarpPoint parent = null)
        {
            var go = new GameObject(name);
            made.Add(go);
            go.transform.position = at;
            var w = go.AddComponent<WarpPoint>();
            w.displayName = name;
            w.kind = kind;
            w.bodyRadius = radius;
            w.arrivalDistance = Mathf.Max(5000f, radius * 1.5f);
            w.orbitParent = parent;
            if (!WarpPoint.All.Contains(w)) WarpPoint.All.Add(w);
            return w;
        }

        /// <summary>A system laid out as the Kestrel system is: a planet 4 million km out, its moons
        /// 1,500 and 2,200 km from it (so at the whole system's view, a fraction of a pixel).
        /// `planetAtOrigin`: all of it moved so the planet is at the world's origin, as it is with
        /// the ship there (the origin goes with the ship), where a float is exact to the metre.</summary>
        void MakeSystem(bool planetAtOrigin = false)
        {
            Vector3 o = planetAtOrigin ? new Vector3(-4.0e9f, 0f, 0f) : Vector3.zero;
            star = Point("Test Star", WarpPoint.Kind.Star, o, 0f);
            planet = Point("Testa", WarpPoint.Kind.Planet, o + new Vector3(4.0e9f, 0f, 0f), 320000f);
            moon = Point("Testa Minor", WarpPoint.Kind.Moon, planet.Position + new Vector3(1.5e6f, 0f, 0f), 70000f, planet);
            outerMoon = Point("Testa Major", WarpPoint.Kind.Moon, planet.Position + new Vector3(0f, 0f, -2.2e6f), 45000f, planet);
            other = Point("Othera", WarpPoint.Kind.Planet, o + new Vector3(0f, 0f, 2.0e9f), 240000f);
            var go = new GameObject("Test map");
            made.Add(go);
            map = go.AddComponent<SystemMap>();
            map.screenSize = new Vector2(1920f, 1080f);
            map.RefreshOrder();
            map.ResetView();
            map.Layout();
        }

        [Test]
        public void AClickOnAPlanetTakesThePlanetNotAMoon()
        {
            MakeSystem();
            Vector2 at = map.ScreenPosOf(moon);
            Assert.That(Vector2.Distance(at, map.ScreenPosOf(planet)), Is.LessThan(1f), "at the whole system's view the moon is drawn on its planet");
            Assert.That(map.PassedOver(moon), Is.True);
            Assert.That(map.PassedOver(planet), Is.False, "a planet is never passed over");
            Assert.That(map.PointAt(at), Is.SameAs(planet), "a click on the moon's spot takes the planet");
            Assert.That(map.PointAt(map.ScreenPosOf(outerMoon)), Is.SameAs(planet));
            Assert.That(map.PointAt(map.ScreenPosOf(other)), Is.SameAs(other));
        }

        [Test]
        public void ZoomedInTheMoonCanBeChosen()
        {
            MakeSystem();
            map.ZoomAt(map.ScreenPosOf(planet), 1e6f);
            Assert.That(map.Zoom, Is.EqualTo(map.MaxZoom).Within(0.01f), "zoomed all the way in");
            Assert.That(Vector2.Distance(map.ScreenPosOf(moon), map.ScreenPosOf(planet)), Is.GreaterThan(SystemMap.MoonApartPx * Hud.S));
            Assert.That(map.PassedOver(moon), Is.False);
            Assert.That(map.PointAt(map.ScreenPosOf(moon)), Is.SameAs(moon), "drawn apart, a click on the moon takes the moon");
            Assert.That(map.PointAt(map.ScreenPosOf(planet)), Is.SameAs(planet), "and one on the planet the planet");
        }

        [Test]
        public void TabAndTheArrowsPassOverMoonsUntilZoomedIn()
        {
            MakeSystem();
            var seen = new HashSet<WarpPoint>();
            for (int i = 0; i < 10; i++) { map.Step(1); seen.Add(map.Selected); }
            Assert.That(seen, Has.Member(planet).And.Member(other).And.Member(star));
            Assert.That(seen, Has.No.Member(moon).And.No.Member(outerMoon), "at the whole system's view Tab never stops on a moon");
            for (int i = 0; i < 10; i++) { map.Step(-1); seen.Add(map.Selected); }
            Assert.That(seen, Has.No.Member(moon).And.No.Member(outerMoon), "nor does Shift+Tab");
            map.Select(planet);
            foreach (var dir in new[] { Vector2.left, Vector2.right, Vector2.up, Vector2.down })
            {
                map.Select(planet);
                map.StepToward(dir);
                Assert.That(map.Selected, Is.Not.SameAs(moon).And.Not.SameAs(outerMoon), $"an arrow ({dir}) doesn't step onto a moon either");
            }

            map.ZoomAt(map.ScreenPosOf(planet), 1e6f);
            seen.Clear();
            for (int i = 0; i < 10; i++) { map.Step(1); seen.Add(map.Selected); }
            Assert.That(seen, Has.Member(moon).And.Member(outerMoon), "zoomed in, Tab steps onto the moons");
            map.Select(planet);
            map.StepToward(Vector2.right);
            Assert.That(map.Selected, Is.SameAs(moon), "and the arrow toward a moon drawn apart chooses it");
        }

        [Test]
        public void AroundAPlanetAreItsMoonsThenItsOwnThenTheMoons()
        {
            MakeSystem();
            var high = Landmark("Testa High Orbit", planet, Vector3.up * 500000f);
            var north = Landmark("Testa Northern Reach", planet, new Vector3(0f, 240000f, 210000f));
            // (a station in orbit: its place is the body it is within reach of)
            var station = Point("Testa Highport", WarpPoint.Kind.Station, planet.Position + new Vector3(0f, 0f, 400000f), 0f);
            var moonHigh = Landmark("Testa Minor High Orbit", moon, Vector3.up * 120000f);
            var outerHigh = Landmark("Testa Major High Orbit", outerMoon, Vector3.up * 80000f);

            var around = Places.Around(planet);
            Assert.That(around.Take(2), Is.EqualTo(new[] { moon, outerMoon }), "the moons first, the nearer first");
            Assert.That(around.Skip(2).Take(3), Is.EquivalentTo(new[] { high, north, station }), "then the planet's own points of interest");
            Assert.That(around.Skip(5), Is.EqualTo(new[] { moonHigh, outerHigh }), "then each moon's, moon by moon");
            Assert.That(around, Is.Unique);
            Assert.That(Places.PointsOfInterest(planet, planet.Position), Has.No.Member(moon), "a moon is still a place of its own");

            Assert.That(Places.Around(moon), Is.EqualTo(new[] { moonHigh }), "round a moon: only its own");
            Assert.That(Places.Around(other), Is.Empty, "a planet with nothing round it");
            Assert.That(Places.Around(null), Is.Empty);
        }

        WarpPoint Landmark(string name, WarpPoint body, Vector3 offset)
        {
            var w = Point(name, WarpPoint.Kind.Landmark, body.Position + offset, 0f);
            w.follow = body;
            w.followOffset = offset;
            return w;
        }

        [Test]
        public void TheLocalMapShowsThePlanetItsMoonsAndWhatIsRoundThem()
        {
            MakeSystem();
            var high = Landmark("Testa High Orbit", planet, Vector3.up * 500000f);
            var moonHigh = Landmark("Testa Minor High Orbit", moon, Vector3.up * 120000f);
            Assert.That(map.OpenLocal(), Is.False, "not with the map closed");
            Assert.That(InputFocus.Take(InputFocus.Panel.SystemMap), Is.True);
            try
            {
                map.Select(other);
                Assert.That(map.LocalTarget, Is.SameAs(other), "a planet chosen: its local map");
                map.Select(star);
                Assert.That(map.LocalTarget, Is.Null, "the star (and the ship nowhere): no local map, and no button");
                Assert.That(map.LocalButtonRect.width, Is.Zero);
                map.Select(moon);
                Assert.That(map.LocalTarget, Is.SameAs(planet), "a moon chosen: its planet's");

                Assert.That(map.OpenLocal(), Is.True);
                Assert.That(map.Local, Is.True);
                Assert.That(map.LocalPlanet, Is.SameAs(planet));
                Assert.That(map.LocalPoints, Is.EqualTo(new[] { planet, moon, outerMoon, high, moonHigh }), "the planet, its moons, then what is round each");
                Assert.That(map.Selected, Is.SameAs(moon), "the choice kept: it is on the local map");
                Assert.That(map.LocalButtonRect.width, Is.GreaterThan(0f), "BACK beside WARP");
                Assert.That(map.PassedOver(moon), Is.False, "every moon is drawn apart");
                Assert.That(map.PointAt(map.ScreenPosOf(moon)), Is.SameAs(moon));
                Assert.That(map.PointAt(map.ScreenPosOf(outerMoon)), Is.SameAs(outerMoon));
                Assert.That(map.PointAt(map.ScreenPosOf(planet)), Is.SameAs(planet));
                float off = Vector2.Distance(map.ScreenPosOf(high), map.ScreenPosOf(planet));
                Assert.That(off, Is.GreaterThan(11f * Hud.S), "the high orbit, straight up, is drawn off the planet's disc, not on its middle");
                Assert.That(map.PointAt(map.ScreenPosOf(high)), Is.SameAs(high), "and can be clicked");
                var seen = new HashSet<WarpPoint>();
                for (int i = 0; i < 6; i++) { map.Step(1); seen.Add(map.Selected); }
                Assert.That(seen, Is.EquivalentTo(map.LocalPoints), "Tab steps through all of it");
                Assert.That(map.CanFlyTo(high), Is.False, "the ship isn't at the planet: a warp, not a flight");

                map.Select(moonHigh);
                map.CloseLocal();
                Assert.That(map.Local, Is.False);
                Assert.That(map.LocalPoints, Is.Empty);
                Assert.That(map.Selected, Is.SameAs(moon), "back on the system map, a point of interest gives way to its place");
            }
            finally
            {
                InputFocus.Release(InputFocus.Panel.SystemMap);
            }
        }

        /// <summary>The local map of the test planet, opened (the map's focus taken: released by
        /// the caller).</summary>
        void OpenLocalMap()
        {
            Assert.That(InputFocus.Take(InputFocus.Panel.SystemMap), Is.True);
            map.Select(planet);
            Assert.That(map.OpenLocal(), Is.True);
        }

        /// <summary>How much the map's square shows across (m).</summary>
        float Across()
        {
            var r = map.MapRect;
            return map.FromScreen(new Vector2(r.xMax, r.center.y)).x - map.FromScreen(new Vector2(r.xMin, r.center.y)).x;
        }

        [Test]
        public void TheLocalMapZoomsAboutThePointerWithinItsLimits()
        {
            MakeSystem(planetAtOrigin: true);
            OpenLocalMap();
            try
            {
                Assert.That(map.Zoom, Is.EqualTo(1f), "it opens fitted");
                float fitted = Across();
                Assert.That(fitted, Is.GreaterThan(2.2e6f * 2f), "fitted, the whole moon system is in");
                Vector2 at = map.ScreenPosOf(moon);
                map.ZoomAt(at, 3f);
                Assert.That(map.Zoom, Is.EqualTo(3f).Within(1e-3f));
                Assert.That(Vector2.Distance(map.ScreenPosOf(moon), at), Is.LessThan(1f), "the moon stays under the pointer");
                map.ZoomAt(at, 1e6f);
                Assert.That(map.Zoom, Is.EqualTo(map.MaxZoom).Within(1e-3f), "zoomed all the way in");
                Assert.That(Across(), Is.EqualTo(SystemMap.LocalAcrossM).Within(SystemMap.LocalAcrossM * 0.02f), "all the way in, about 200 km across");
                Assert.That(Vector2.Distance(map.ScreenPosOf(moon), at), Is.LessThan(1f), "and the moon still under the pointer");
                map.ZoomAt(at, 1e-6f);
                Assert.That(map.Zoom, Is.EqualTo(1f), "no further out than the whole moon system");
                Assert.That(Across(), Is.EqualTo(fitted).Within(fitted * 1e-3f));

                // the view is the planet's: it goes round with it
                map.ZoomAt(at, 4f);
                Vector2 before = map.ScreenPosOf(moon);
                var shift = new Vector3(3.0e5f, 0f, -2.0e5f);
                planet.transform.position += shift;
                moon.transform.position += shift;
                map.Layout();
                Assert.That(Vector2.Distance(map.ScreenPosOf(moon), before), Is.LessThan(1f), "zoomed in, the view goes round with the planet");
                map.Pan(new Vector2(100f, 0f));
                Assert.That(map.ScreenPosOf(moon).x - before.x, Is.EqualTo(100f).Within(0.5f), "a drag moves it");
                map.Pan(new Vector2(1e9f, 0f));
                Vector2 middle = map.FromScreen(map.MapRect.center);
                float fromPlanet = Vector2.Distance(middle, new Vector2(planet.Position.x, planet.Position.z));
                // (the outer moon's 2,200 km, and a little; fitted it shows 10% more, and the view
                // goes a little past that)
                Assert.That(fromPlanet, Is.LessThan(2.7e6f), "a drag can't take it off into nowhere");
                map.FitLocal();
                map.Layout();
                Assert.That(map.Zoom, Is.EqualTo(1f), "Home fits it again");
                Assert.That(Vector2.Distance(map.ScreenPosOf(planet), map.MapRect.center), Is.LessThan(1f), "on the planet");

                map.ZoomAt(at, 5f);
                map.CloseLocal();
                Assert.That(map.Zoom, Is.EqualTo(1f), "the system map's zoom is its own");
                Assert.That(map.OpenLocal(), Is.True);
                Assert.That(map.Zoom, Is.EqualTo(1f), "and the local map opens fitted again");
            }
            finally
            {
                InputFocus.Release(InputFocus.Panel.SystemMap);
            }
        }

        [Test]
        public void AClickOnEmptySpaceOnTheLocalMapPutsAWaypointThere()
        {
            MakeSystem(planetAtOrigin: true);
            OpenLocalMap();
            try
            {
                // (between the planet and the outer moon, clear of everything drawn)
                Vector3 spot = planet.Position + new Vector3(-0.9e6f, 0f, -0.7e6f);
                Vector2 gui = map.ScreenPosOf(spot);
                Assert.That(map.PointAt(gui), Is.Null, "nothing drawn there");
                map.Click(gui);
                var wp = map.Waypoint;
                Assert.That(wp, Is.Not.Null, "a click on empty space puts a waypoint");
                Assert.That(Vector3.Distance(wp.position, spot), Is.LessThan(100f), $"where it was clicked ({wp.position} for {spot})");
                Assert.That(wp.position.y, Is.EqualTo(planet.Position.y).Within(1f), "level with the planet");
                Assert.That(map.WaypointMovedOut, Is.Null);
                Assert.That(wp.parent, Is.SameAs(planet.transform), "in the planet's frame (with no orbit here: the planet)");
                Assert.That(wp.GetComponent<WarpPoint>(), Is.Null, "a plain transform, not a place");
                Assert.That(WarpPoint.All.Any(w => w != null && w.transform == wp), Is.False, "nor on the place lists");
                Assert.That(map.CanFlyTo(map.Selected), Is.False);
                Assert.That(map.Selected, Is.SameAs(planet), "the choice is kept under it");

                var shift = new Vector3(5000f, 0f, 2000f);
                planet.transform.position += shift;
                map.Layout();
                Assert.That(Vector3.Distance(wp.position, spot + shift), Is.LessThan(100f), "it goes with the planet");

                Vector2 elsewhere = map.ScreenPosOf(spot + shift + new Vector3(0.3e6f, 0f, 0f));
                map.Click(elsewhere);
                Assert.That(map.Waypoint, Is.SameAs(wp), "a second click elsewhere moves it");
                Assert.That(Vector3.Distance(wp.position, spot + shift + new Vector3(0.3e6f, 0f, 0f)), Is.LessThan(100f));

                map.Click(map.ScreenPosOf(moon));
                Assert.That(map.Waypoint, Is.Null, "a click on a point takes it away");
                Assert.That(wp == null, Is.True, "and it is gone");
                Assert.That(map.Selected, Is.SameAs(moon));

                map.Click(gui);
                Assert.That(map.Waypoint, Is.Not.Null);
                map.Back();
                Assert.That(map.Waypoint, Is.Null, "Esc takes it away");
                Assert.That(map.Local, Is.True, "and stays on the local map");
                map.Back();
                Assert.That(map.Local, Is.False, "Esc again: the system map");

                map.Click(map.ScreenPosOf(spot));
                Assert.That(map.Waypoint, Is.Null, "no waypoint on the system map");
            }
            finally
            {
                InputFocus.Release(InputFocus.Panel.SystemMap);
            }
        }

        [Test]
        public void AWaypointInsideABodyIsMovedOut()
        {
            MakeSystem(planetAtOrigin: true);
            OpenLocalMap();
            try
            {
                // zoomed all the way in on the planet, a click on its disc
                map.ZoomAt(map.ScreenPosOf(planet), 1e6f);
                Vector3 inside = planet.Position + new Vector3(0.08e6f, 0f, 0.06e6f);
                Vector2 gui = map.ScreenPosOf(inside);
                Assert.That(map.PointAt(gui), Is.Null, "away from the planet's middle: nothing drawn there");
                map.Click(gui);
                var wp = map.Waypoint;
                Assert.That(wp, Is.Not.Null);
                Assert.That(map.WaypointMovedOut, Is.SameAs(planet));
                float safe = SystemMap.SafeRadius(planet);
                Assert.That(safe, Is.GreaterThanOrEqualTo(planet.bodyRadius + SystemMap.WaypointClearance));
                Vector3 off = wp.position - planet.Position;
                Assert.That(off.magnitude, Is.EqualTo(safe).Within(10f), "moved out to a safe height");
                Assert.That(Vector3.Angle(off, inside - planet.Position), Is.LessThan(0.5f), "straight out from where it was clicked");

                // inside a moon, too, and right on a body's middle
                Assert.That(map.SetWaypoint(moon.Position + new Vector3(1000f, 0f, 0f)), Is.Not.Null);
                Assert.That(map.WaypointMovedOut, Is.SameAs(moon));
                Assert.That(Vector3.Distance(map.Waypoint.position, moon.Position), Is.EqualTo(SystemMap.SafeRadius(moon)).Within(10f));
                map.SetWaypoint(outerMoon.Position);
                Assert.That(map.WaypointMovedOut, Is.SameAs(outerMoon));
                Assert.That(Vector3.Distance(map.Waypoint.position, outerMoon.Position), Is.EqualTo(SystemMap.SafeRadius(outerMoon)).Within(10f));

                // out in space: left where it is
                Vector3 clear = planet.Position + new Vector3(0f, 0f, 0.9e6f);
                Vector3 p = clear;
                Assert.That(SystemMap.OutOfBodies(ref p, new[] { planet, moon, outerMoon }), Is.Null);
                Assert.That(p, Is.EqualTo(clear));
            }
            finally
            {
                InputFocus.Release(InputFocus.Panel.SystemMap);
            }
        }
    }
}
