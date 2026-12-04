using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using K = UnityEngine.InputSystem.Key;

namespace CarrierGame.Demo
{
    /// <summary>
    /// The system map's local map (part of -navtest): at Thalassa, L shows the planet, its moons
    /// and every point of interest round them, Thalassa's high orbit drawn off its disc; Esc goes
    /// back to the system map and L comes back; WARP on Selene's high orbit warps there; and from
    /// there, FLY TO on a point of interest at Selene flies there, in navigation mode, with the map
    /// (opened from combat mode) closed behind it and the trip still going, WARP offered beside
    /// it. Then the local map zooms about the pointer in to about 200 km across and Home fits it;
    /// every point on it is warped to clear of the bodies; and a waypoint put off Selene (a plain
    /// transform, not a place) is warped to, and gone once the warp is over.
    /// </summary>
    public partial class SystemTest
    {
        IEnumerator LocalMapTest(Keyboard kb, System.Action<bool, string> Check)
        {
            var thalassa = Point("Thalassa");
            var selene = Point("Selene");
            var seleneHigh = Point("Selene High Orbit");
            var thalassaHigh = Point("Thalassa High Orbit");
            var nav = demo.Navigation;
            if (thalassa == null || selene == null || seleneHigh == null || nav == null)
            {
                Check(false, "the local map: Thalassa, Selene, Selene High Orbit and navigation mode are there");
                yield break;
            }
            if (Places.At(cc.transform.position) != thalassa) yield return WarpTo(kb, "Thalassa", "lm_thalassa");

            // ---- at Thalassa: the map opens on it, with LOCAL MAP beside WARP
            yield return Key(kb, K.Digit3);
            yield return Key(kb, K.M);
            Check(SystemMap.IsOpen && map.Selected == thalassa && map.LocalTarget == thalassa && map.LocalButtonRect.width > 0f && !map.Local,
                  $"at Thalassa the map opens on Thalassa ({map.Selected?.displayName}), with LOCAL MAP beside WARP");

            // ---- L: the planet, its moons and every point of interest round them
            yield return Key(kb, K.L);
            var shown = map.LocalPoints.Where(w => w != null).Select(w => w.displayName).ToList();
            float highOff = thalassaHigh != null ? Vector2.Distance(map.ScreenPosOf(thalassaHigh), map.ScreenPosOf(thalassa)) : -1f;
            Check(SystemMap.IsOpen && map.Local && map.LocalPlanet == thalassa && shown.FirstOrDefault() == "Thalassa"
                  && shown.Contains("Selene") && shown.Contains("Mnemos") && shown.Contains("Thalassa Highport") && shown.Contains("Selene High Orbit"),
                  $"L: the local map of Thalassa, {shown.Count} points: {string.Join(", ", shown)}");
            Check(thalassaHigh != null && highOff > 11f * Hud.S,
                  $"Thalassa High Orbit (straight up) is drawn off the planet's disc, not on its middle ({highOff:F0} px from it)");
            Vector2 c0 = map.ScreenPosOf(thalassa);
            Shot("lm_local_map");
            yield return new WaitForSeconds(1f);
            float moved = Vector2.Distance(map.ScreenPosOf(thalassa), c0);
            Check(moved < 1f, $"the local map stays on Thalassa as it goes round ({moved:F2} px in a second)");

            // ---- Esc: back to the system map (still open); L: the local map again
            yield return Key(kb, K.Escape);
            bool back = SystemMap.IsOpen && !map.Local;
            yield return Key(kb, K.L);
            Check(back && SystemMap.IsOpen && map.Local, $"Esc goes back to the system map, the map still open ({back}); L shows the local map again ({map.Local})");

            // ---- WARP on Selene's high orbit (a point of interest at a moon): warped there
            for (int i = 0; i < 40 && map.Selected != seleneHigh; i++) yield return Key(kb, K.Tab);
            bool chosen = map.Selected == seleneHigh;
            Check(chosen && !map.CanFlyTo(seleneHigh), $"Tab on the local map reaches Selene High Orbit ({map.Selected?.displayName}): from Thalassa, a warp");
            if (!chosen) { if (SystemMap.IsOpen) map.Close(); yield break; }
            yield return Warp(() => Key(kb, K.Enter), "the local map's WARP", "lm_selene_high", false);
            float off = Vector3.Distance(cc.transform.position, seleneHigh.Position);
            var at = Places.At(cc.transform.position);
            Check(!SystemMap.IsOpen && at == selene && off < 20000f,
                  $"warped to Selene High Orbit from the local map ({off / 1000f:F1} km from it, at {at?.displayName})");

            // ---- the map opened from combat mode; on the local map, FLY TO a point of interest
            // at Selene: flown to in real time, and the trip goes on once the map has closed (it
            // doesn't go back to combat mode, which would stop it)
            yield return Key(kb, K.Digit1);
            yield return Key(kb, K.M);
            bool fromCombat = SystemMap.IsOpen && Modes.Is(ModeOfPlay.Navigation);
            yield return Key(kb, K.L);
            var flyTo = map.LocalPoints.FirstOrDefault(w => w != null && w.displayName == "Selene Northern Reach")
                        ?? map.LocalPoints.FirstOrDefault(w => w != null && w != seleneHigh && Places.PlaceOf(w) == selene);
            for (int i = 0; i < 40 && flyTo != null && map.Selected != flyTo; i++) yield return Key(kb, K.Tab);
            bool canFly = flyTo != null && map.Selected == flyTo && map.CanFlyTo(flyTo);
            Check(canFly && map.AlsoWarpButtonRect.width > 0f && map.LocalButtonRect.width > 0f,
                  $"with FLY TO offered ({flyTo?.displayName}), WARP is beside it (FLY TO for real time, WARP to jump), and BACK");
            int warps0 = drive.Warps;
            yield return Key(kb, K.Enter);
            bool flying = flyTo != null && nav.Travelling && nav.Course == flyTo;
            yield return new WaitForSeconds(3f);
            Shot("lm_fly_to");
            Check(fromCombat && canFly && flying && nav.Travelling && !SystemMap.IsOpen && Modes.Is(ModeOfPlay.Navigation) && drive.Warps == warps0,
                  $"FLY TO on {flyTo?.displayName} (at Selene, where the ship is: {canFly}) flies there with no warp, and 3 s on still is " +
                  $"({nav.Travelling}, {nav.Phase}; map open {SystemMap.IsOpen}; mode {Modes.Current}; '{Notices.Last}')");
            yield return Key(kb, K.X);
            cc.throttle = 0f;

            // ---- the local map zoomed: about the pointer, in to about 200 km across; Home fits it
            yield return Key(kb, K.M);
            yield return Key(kb, K.L);
            if (!SystemMap.IsOpen || !map.Local) { Check(false, "M then L: the local map again, for the zoom and the waypoint"); yield break; }
            Vector2 under = map.ScreenPosOf(selene);
            map.ZoomAt(under, 1e6f);
            yield return null;
            var mr = map.MapRect;
            float across = map.FromScreen(new Vector2(mr.xMax, mr.center.y)).x - map.FromScreen(new Vector2(mr.xMin, mr.center.y)).x;
            float slid = Vector2.Distance(map.ScreenPosOf(selene), under);
            Shot("lm_zoomed");
            yield return Key(kb, K.Home);
            bool fitted = Mathf.Approximately(map.Zoom, 1f) && Vector2.Distance(map.ScreenPosOf(thalassa), map.MapRect.center) < 2f;
            Check(across > SystemMap.LocalAcrossM * 0.9f && across < SystemMap.LocalAcrossM * 1.1f && slid < 3f && fitted,
                  $"the local map zooms about the pointer, in to {across / 1000f:F0} km across (Selene moved {slid:F1} px), Home fits it again ({fitted})");

            // ---- WARP works for every point it lists: each one's drop-out point is clear of
            // every planet and moon
            var bodies = map.LocalPoints.Where(w => w != null && (w.kind == WarpPoint.Kind.Planet || w.kind == WarpPoint.Kind.Moon)).ToList();
            var buried = map.LocalPoints.Where(w => w != null && bodies.Any(b => Vector3.Distance(w.ArrivalPoint(cc.transform.position), b.Position) < b.bodyRadius))
                            .Select(w => w.displayName).ToList();
            Check(map.LocalPoints.Count > 3 && buried.Count == 0,
                  $"a warp to each of the local map's {map.LocalPoints.Count} points drops out clear of the bodies{(buried.Count > 0 ? "; not " + string.Join(", ", buried) : "")}");

            // ---- a waypoint: a spot of the player's own, off Selene; Enter warps there
            Vector3 side = Vector3.Cross(selene.Position - thalassa.Position, Vector3.up);
            side.y = 0f;
            Vector3 spot = selene.Position + side.normalized * (selene.bodyRadius + 150000f);
            var marker = map.SetWaypoint(spot);
            // (it is in Thalassa's frame, so it keeps its place from Thalassa as it goes round)
            Vector3 fromThalassa = marker != null ? marker.position - thalassa.Position : Vector3.zero;
            bool plain = marker != null && marker.GetComponent<WarpPoint>() == null && !WarpPoint.All.Any(w => w != null && w.transform == marker);
            Shot("lm_waypoint");
            int warps1 = drive.Warps;
            yield return Key(kb, K.Enter);
            bool engaged = drive.Current == WarpDrive.State.Charging && drive.DestinationSpot == marker && marker != null;
            string said = Notices.Last;
            float until = Time.time + 60f;
            // (measured as it drops out: after that a moon's frame nearby may carry the ship on)
            while (Time.time < until && engaged && (drive.Current == WarpDrive.State.Charging || drive.Current == WarpDrive.State.Warping)) yield return null;
            float offWaypoint = Vector3.Distance(cc.transform.position, thalassa.Position + fromThalassa);
            while (Time.time < until && engaged && drive.Current != WarpDrive.State.Ready) yield return null;
            yield return new WaitForSeconds(0.5f);
            Shot("lm_waypoint_there");
            Check(engaged && plain && !SystemMap.IsOpen && drive.Warps == warps1 + 1 && offWaypoint < WarpDrive.SpotMinDistance,
                  $"a waypoint put on the local map (a plain transform: {plain}), warped to: dropped out {offWaypoint:F0} m from it ('{said}')");
            Check(marker == null, "the waypoint is gone once the warp is over");
        }
    }
}
