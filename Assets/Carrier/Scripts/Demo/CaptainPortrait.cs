using UnityEngine;
using Ev = CarrierGame.Demo.CaptainEvents;

namespace CarrierGame.Demo
{
    /// <summary>
    /// The captain's portrait on the HUD, and what she makes of what is happening. She watches
    /// the ship: hits on the shield or hull, the shield going down, missiles coming in, enemies
    /// closing, the guns, missiles, fighters and bow beam firing, kills, warps, mining, scans,
    /// docking, landing, the ship lost and back again. Each gives her a face for a while (the more
    /// serious thing wins); between them, what the ship is doing sets her face (intent while
    /// mining or in a fight, awed in warp, calm when all is quiet).
    ///
    /// The face is alive. Each expression has three steps (a hint of it, clearly it, all of it):
    /// a new one grows through them, and on the way to another she relaxes back down through the
    /// steps of the one she is leaving (quicker for a sudden shock), each step blended into the
    /// next. She breathes and sways a little, blinks (eyelids half, then closed, then open),
    /// mouths the messages on the HUD, and the picture jolts and flashes red when the ship is hit.
    ///
    /// (The face's animation is a PortraitAnimator, which the bridge officers' cards share.)
    ///
    /// She also speaks: a short line for what has just happened (CaptainLines), typed out on the
    /// console's comms line while her mouth moves. Urgent news (a hit, the shield down, a
    /// missile, contact, a kill) can cut in quickly; anything else waits its turn, and she
    /// doesn't say the same kind of thing again too soon. When all is quiet she remarks on it
    /// now and then.
    /// </summary>
    public class CaptainPortrait : MonoBehaviour
    {
        public CarrierDemoInput demo;

        public static CaptainPortrait Instance { get; private set; }

        /// <summary>Her mood now (before blinks and talking).</summary>
        public Mood Mood { get; private set; } = Mood.Neutral;
        /// <summary>The picture on screen this moment (a blink or a word included).</summary>
        public Mood Shown => anim.Shown;
        /// <summary>What she is reacting to, in a few words.</summary>
        public string Reason { get; private set; } = Ev.AllQuiet;
        /// <summary>Every mood she has shown, with its reason, latest last (for the self-test).</summary>
        public readonly System.Collections.Generic.List<(Mood mood, string reason, float at)> History =
            new System.Collections.Generic.List<(Mood, string, float)>();

        // a reaction: a face held for a while, unless something more serious comes along
        Mood reaction;
        string reactionEv, reactionWhy;
        int reactionPrio = -1;
        float reactionUntil;

        // what was seen last frame, to notice changes
        float hullHitSeen = -100f, shieldHitSeen = -100f;
        bool shieldWasUp = true, wasDestroyed, gunWasFiring, wasDocked, wasLanded, laserWasFull;
        int shotsSeen, ciwsSeen, cellsSeen = -1, wingSeen, minedOutSeen, killsSeen, missilesSeen, hostilesSeen;
        bool started;
        WarpDrive.State warpWas = WarpDrive.State.Ready;
        float lastShotTime = -100f;

        // the animation: the expression on screen and how far into it, the blinks and the words
        // (shared with the officers' cards), and the hits' flash and jolt over it
        readonly PortraitAnimator anim = new PortraitAnimator(Captain.Steps, (m, k) => Captain.Face(Captain.Index, m, k));
        float hitFlash, shake;
        /// <summary>The expression showing and how strongly, 0 to 3 (for the self-test).</summary>
        public Mood Face => anim.Face;
        public float Level => anim.Level;

        // ---- what she says
        /// <summary>Her latest line, and the event it was about.</summary>
        public string Quote { get; private set; } = "";
        public string QuoteEvent { get; private set; } = "";
        public float QuoteAt { get; private set; } = -100f;
        /// <summary>Every line she has said (for the self-test).</summary>
        public readonly System.Collections.Generic.List<(string ev, string line, float at)> Said =
            new System.Collections.Generic.List<(string, string, float)>();
        public const float LettersPerSecond = 48f;
        string lastEvent = "";
        // urgent news she was mid-line for: said as soon as she can, if still news (even if
        // something newer shows by then: a missile warning is not lost to a kill a moment later)
        readonly System.Collections.Generic.List<(string ev, float at)> urgentWaiting = new System.Collections.Generic.List<(string, float)>();
        bool greeted;
        float nextIdle;
        readonly System.Collections.Generic.Dictionary<string, float> lastSaid = new System.Collections.Generic.Dictionary<string, float>();

        Health hull;
        Shield shield;
        WarpDrive warp;
        MissileLauncher missiles;
        CiwsDirector ciws;

        void Awake() => Instance = this;
        void OnDestroy() { if (Instance == this) Instance = null; }

        void Start()
        {
            var cc = demo != null ? demo.carrier : null;
            if (cc != null)
            {
                hull = demo.Hull;
                shield = demo.ShieldGen;
                warp = demo.Warp;
                missiles = cc.missiles;
                ciws = demo.Ciws;
                if (hull != null) hullHitSeen = hull.LastHitTime;
                if (shield != null) shieldHitSeen = shield.LastHitTime;
                shotsSeen = Shots(cc.mainTurrets);
                ciwsSeen = ciws != null ? Shots(ciws.mounts) : 0;
                cellsSeen = missiles != null ? missiles.ReadyCells : -1;
                wingSeen = cc.Wing.Count;
            }
            started = true;
            anim.Begin();
            nextIdle = Time.time + Random.Range(25f, 45f);
        }

        void OnEnable() { Captain.Changed += OnCaptainChanged; Notices.Posted += OnNotice; }
        void OnDisable() { Captain.Changed -= OnCaptainChanged; Notices.Posted -= OnNotice; }

        /// <summary>A new message on the HUD: she says it, the mouth opening and closing through its steps.</summary>
        void OnNotice(string message)
        {
            var cc = demo != null ? demo.carrier : null;
            if (started && cc != null && !cc.Destroyed) anim.TalkUntil = Mathf.Max(anim.TalkUntil, Time.time + 1.2f);
        }

        void OnCaptainChanged()
        {
            // the new captain says hello
            React(Mood.Smile, 9, 1.8f, Ev.ReportingForDuty);
            anim.TalkUntil = Time.time + 1.2f;
        }

        static int Shots(CarrierTurret[] guns)
        {
            int n = 0;
            if (guns != null) foreach (var g in guns) if (g != null) n += g.ShotsFired;
            return n;
        }

        /// <summary>Hold a face for `seconds`, unless something more pressing (a higher
        /// priority) is already showing: a reaction to `ev` (CaptainEvents), shown on the console
        /// as `why` (the event itself unless that gives more detail).</summary>
        public void React(Mood m, int priority, float seconds, string ev, string why = null)
        {
            if (Time.time < reactionUntil && priority < reactionPrio) return;
            reaction = m;
            reactionEv = ev;
            reactionWhy = why ?? ev;
            reactionPrio = priority;
            reactionUntil = Time.time + seconds;
        }

        void Update()
        {
            var cc = demo != null ? demo.carrier : null;
            if (cc == null) return;
            Watch(cc);

            // what to show: a reaction while it lasts, else what the ship is doing
            Mood m;
            string ev, why;
            if (cc.Destroyed) { m = Mood.Sad; ev = why = Ev.ShipLost; }
            else if (Time.time < reactionUntil) { m = reaction; ev = reactionEv; why = reactionWhy; }
            else { reactionPrio = -1; Steady(cc, out m, out ev, out why); }
            Set(m, ev, why);
            urgentWaiting.RemoveAll(u => Time.time - u.at > 3f);
            if (urgentWaiting.Count > 0 && Speak(urgentWaiting[0].ev, false)) urgentWaiting.RemoveAt(0);

            // taking command as the level starts
            if (!greeted && Time.timeSinceLevelLoad > 2f && !cc.Destroyed) { greeted = true; Speak(Ev.ReportingForDuty, true); }
            // all quiet for a while: a remark now and then
            if (Ev.Idle(lastEvent) && Time.time >= nextIdle)
            {
                Speak(lastEvent, true);
                nextIdle = Time.time + Random.Range(35f, 65f);
            }
            else if (!Ev.Idle(lastEvent)) nextIdle = Mathf.Max(nextIdle, Time.time + 20f);
            anim.Animate(Mood);

            hitFlash = Mathf.Max(0f, hitFlash - Time.deltaTime * 2.6f);
            shake = Mathf.Max(0f, shake - Time.deltaTime * 3f);
        }

        void Set(Mood m, string ev, string why)
        {
            Reason = why;
            // something new to talk about
            if (ev != lastEvent)
            {
                lastEvent = ev;
                if (!Ev.Idle(ev) && !Speak(ev, false) && Ev.Urgent.Contains(ev) && !urgentWaiting.Exists(u => u.ev == ev))
                    urgentWaiting.Add((ev, Time.time));
            }
            if (m == Mood) return;
            Mood = m;
            History.Add((m, why, Time.time));
            if (History.Count > 200) History.RemoveAt(0);
        }

        /// <summary>What the ship is doing, when nothing has just happened.</summary>
        void Steady(CarrierController cc, out Mood m, out string ev, out string why)
        {
            var gun = demo.MainGun;
            var landing = PlanetLanding.Instance;
            var dock = Docking.Instance;
            var laser = demo.Laser;
            var sensor = demo.Sensor;
            m = Mood.Neutral;
            ev = why = PlanetLanding.OnSurface ? Ev.OnTheSurface : Ev.AllQuiet;
            if (gun != null && gun.Current == MainBeam.State.Firing) { m = Mood.Determined; ev = why = Ev.MainGunFiring; return; }
            if (warp != null && warp.Current == WarpDrive.State.Warping) { m = Mood.Awe; ev = why = Ev.InWarp; return; }
            if (warp != null && warp.Current == WarpDrive.State.Charging) { m = Mood.Focused; ev = why = Ev.WarpDriveCharging; return; }
            if (landing != null && (landing.Current == PlanetLanding.State.Descending || landing.GoingDown)) { m = Mood.Focused; ev = why = Ev.GoingDown; return; }
            if (landing != null && (landing.Current == PlanetLanding.State.Ascending || landing.GoingUp)) { m = Mood.Focused; ev = why = Ev.TakingOff; return; }
            if (dock != null && (dock.Current == Docking.State.Docking || dock.Current == Docking.State.Undocking)) { m = Mood.Focused; ev = why = Ev.Docking; return; }
            if (dock != null && dock.Current == Docking.State.Docked) { m = Mood.Smile; ev = why = Ev.Docked; return; }
            if (hull != null && hull.Current < hull.maxHealth * 0.25f) { m = Mood.Alarmed; ev = why = Ev.HullCritical; return; }
            if (gun != null && gun.Current == MainBeam.State.Charging) { m = Mood.Focused; ev = why = Ev.MainGunCharging; return; }
            if (Time.time - lastShotTime < 1.5f) { m = Mood.Determined; ev = why = Ev.GunsFiring; return; }
            if (ShipConsole.HostilesNear > 0) { m = Mood.Focused; ev = Ev.HostilesNearby; why = ShipConsole.HostilesNear == 1 ? "HOSTILE NEARBY" : $"{ShipConsole.HostilesNear} HOSTILES NEARBY"; return; }
            if (laser != null && laser.Cutting) { m = Mood.Focused; ev = why = Ev.Mining; return; }
            if (sensor != null && sensor.Sweeping) { m = Mood.Focused; ev = why = Ev.Scanning; return; }
            if (cc.target != null && warp == null) { m = Mood.Focused; ev = why = Ev.TargetLocked; return; }
        }

        /// <summary>Notice what has just happened to the ship, and react.</summary>
        void Watch(CarrierController cc)
        {
            // lost, and back
            if (cc.Destroyed != wasDestroyed)
            {
                wasDestroyed = cc.Destroyed;
                if (!cc.Destroyed) React(Mood.Determined, 8, 2.5f, Ev.BackInAction);
                else { hitFlash = 1f; shake = 1f; }
            }
            if (cc.Destroyed)
            {
                // (the hit that destroyed it is not news when it comes back)
                if (hull != null) hullHitSeen = hull.LastHitTime;
                if (shield != null) shieldHitSeen = shield.LastHitTime;
                return;
            }

            // hits
            if (hull != null && hull.LastHitTime > hullHitSeen)
            {
                hullHitSeen = hull.LastHitTime;
                if (hull.LastHitAmount >= 5f)
                {
                    bool hard = hull.LastHitAmount >= hull.maxHealth * 0.04f || hull.Current < hull.maxHealth * 0.35f;
                    React(Mood.Pain, hard ? 7 : 6, hard ? 1.6f : 1.1f, Ev.HullHit);
                    hitFlash = hard ? 1f : 0.7f;
                    shake = hard ? 1f : 0.6f;
                }
            }
            if (shield != null)
            {
                if (shield.LastHitTime > shieldHitSeen)
                {
                    shieldHitSeen = shield.LastHitTime;
                    if (Time.time - lastShotTime < 1.5f) React(Mood.Determined, 5, 1f, Ev.ReturningFire);
                    else React(Mood.Alarmed, 5, 1.1f, Ev.ShieldsTakingFire);
                    hitFlash = Mathf.Max(hitFlash, 0.35f);
                    shake = Mathf.Max(shake, 0.25f);
                }
                if (shieldWasUp && !shield.Up) React(Mood.Alarmed, 8, 2.4f, Ev.ShieldsDown);
                shieldWasUp = shield.Up;
            }

            // threats
            if (ShipConsole.MissilesInbound > missilesSeen) React(Mood.Alarmed, 6, 1.5f, Ev.MissileInbound);
            missilesSeen = ShipConsole.MissilesInbound;
            if (hostilesSeen == 0 && ShipConsole.HostilesNear > 0) React(Mood.Alarmed, 4, 1.6f, Ev.Contact);
            hostilesSeen = ShipConsole.HostilesNear;
            // (as high as the main gun firing: the main gun makes most kills, while its own reaction still shows)
            if (ShipConsole.Kills > killsSeen) React(Mood.Smile, 6, 2.4f, Ev.TargetDestroyed);
            killsSeen = ShipConsole.Kills;

            // our own fire
            int shots = Shots(cc.mainTurrets);
            if (shots > shotsSeen) { lastShotTime = Time.time; React(Mood.Determined, 3, 1.2f, Ev.GunsFiring); }
            shotsSeen = shots;
            if (ciws != null)
            {
                int c = Shots(ciws.mounts);
                if (c > ciwsSeen) React(Mood.Determined, 2, 0.8f, Ev.PointDefenceFiring);
                ciwsSeen = c;
            }
            if (missiles != null)
            {
                int cells = missiles.ReadyCells;
                if (cellsSeen >= 0 && cells < cellsSeen) React(Mood.Determined, 4, 1.5f, Ev.MissilesAway);
                cellsSeen = cells;
            }
            if (cc.Wing.Count > wingSeen) React(Mood.Determined, 3, 1.5f, Ev.LaunchingTheWing);
            wingSeen = cc.Wing.Count;
            var gun = demo.MainGun;
            bool firing = gun != null && gun.Current == MainBeam.State.Firing;
            if (firing && !gunWasFiring) { React(Mood.Determined, 6, 2f, Ev.MainGunFiring); shake = Mathf.Max(shake, 0.3f); }
            gunWasFiring = firing;

            // travel
            if (warp != null)
            {
                if (warp.Current == WarpDrive.State.Ready && warpWas == WarpDrive.State.Arriving)
                    React(Mood.Smile, 3, 2f, Ev.Arrived);
                warpWas = warp.Current;
            }
            var landing = PlanetLanding.Instance;
            bool landed = landing != null && landing.Current == PlanetLanding.State.OnSurface;
            if (landed && !wasLanded) React(Mood.Smile, 3, 2f, Ev.Touchdown);
            wasLanded = landed;
            var dock = Docking.Instance;
            bool docked = dock != null && dock.Current == Docking.State.Docked;
            if (docked && !wasDocked) React(Mood.Smile, 4, 3f, Ev.Docked, "DOCKED: REPAIRED");
            wasDocked = docked;

            // mining
            var laser = demo.Laser;
            if (laser != null)
            {
                if (laser.DepositsMinedOut > minedOutSeen) React(Mood.Smile, 3, 2f, Ev.RockMinedOut);
                minedOutSeen = laser.DepositsMinedOut;
            }
            var cargo = demo.Cargo;
            bool full = cargo != null && cargo.Fraction > 0.999f;
            if (full && !laserWasFull) React(Mood.Smile, 3, 2.5f, Ev.HoldFull);
            laserWasFull = full;
        }

        // ------------------------------------------------------------------ speech

        /// <summary>Say a line about `ev`, if it is her turn to speak. False only if she is still
        /// busy with another line (it may be tried again).</summary>
        bool Speak(string ev, bool idle)
        {
            var cc = demo != null ? demo.carrier : null;
            if (cc == null || CaptainLines.CountFor(ev) == 0) return true;
            bool urgent = Ev.Urgent.Contains(ev);
            float sinceLine = Time.time - QuoteAt;
            float sinceSame = lastSaid.TryGetValue(ev, out float t) ? Time.time - t : 999f;
            // still saying the last line (unless this can't wait), or said this kind of thing just now
            float busy = Quote.Length / LettersPerSecond + 1.2f;
            if (!idle && sinceLine < (urgent ? 1.5f : Mathf.Max(4.5f, busy))) return false;
            if (sinceSame < (urgent ? 5f : 12f)) return true;
            string line = CaptainLines.Pick(ev, Blank);
            if (line == null) return true;
            Quote = line;
            QuoteEvent = ev;
            QuoteAt = Time.time;
            lastSaid[ev] = Time.time;
            Said.Add((ev, line, Time.time));
            if (Said.Count > 300) Said.RemoveAt(0);
            anim.TalkUntil = Time.time + line.Length / LettersPerSecond + 0.25f;
            nextIdle = Mathf.Max(nextIdle, Time.time + 20f);
            return true;
        }

        /// <summary>Fill in a blank in a line: the captain, the ship, where it is, how many hostiles.</summary>
        string Blank(string key)
        {
            var cc = demo.carrier;
            switch (key)
            {
                case "name": return Captain.Current.name;
                case "ship": return cc.shipName;
                case "place":
                    var here = WarpPoint.Nearest(cc.transform.position);
                    return here != null ? here.displayName : null;
                case "count": return ShipConsole.HostilesNear > 1 ? ShipConsole.HostilesNear.ToString() : null;
                default: return null;
            }
        }

        /// <summary>Her line as far as she has got through it, and how visible it still is (it
        /// fades a few seconds after she finishes).</summary>
        public string QuoteShown(out float alpha)
        {
            float age = Time.time - QuoteAt;
            float typed = Quote.Length / LettersPerSecond;
            alpha = Mathf.Clamp01(1f - (age - typed - 4f) / 1.2f);
            if (Quote.Length == 0 || alpha <= 0f) { alpha = 0f; return ""; }
            int n = Mathf.Clamp(Mathf.CeilToInt(age * LettersPerSecond), 0, Quote.Length);
            return Quote.Substring(0, n);
        }

        // ------------------------------------------------------------------ drawing

        /// <summary>Draw her in `r` (GUI coordinates), with a frame in the alert colour.</summary>
        public void Draw(Rect r, Color frame)
        {
            float s = Hud.S;
            Hud.Fill(r, new Color(0.01f, 0.02f, 0.05f, 0.95f));
            int who = Captain.Index;
            var now = Captain.Face(who, Mood.Neutral, 0);
            if (now == null)
            {
                GUI.Label(r, "<color=#6a7a8a>NO SIGNAL</color>", Hud.Text(14, true, TextAnchor.MiddleCenter));
                Hud.Outline(r, Mathf.Max(1f, 2f * s), frame);
                return;
            }
            var info = Captain.Roster[who];
            anim.DrawFace(r, info.eyes, info.mouth, shake);

            // the look of a comms screen: scan lines, and tints for the moment
            float t = Time.time;
            PortraitAnimator.ScanLines(r);
            var warpState = warp != null ? warp.Current : WarpDrive.State.Ready;
            if (warpState == WarpDrive.State.Warping || warpState == WarpDrive.State.Charging)
                Hud.Fill(r, new Color(0.3f, 0.55f, 1f, 0.1f + 0.06f * Mathf.Sin(t * 6f)));
            if (Mood == Mood.Sad) Hud.Fill(r, new Color(0f, 0f, 0f, 0.35f));
            if (hitFlash > 0f) Hud.Fill(r, new Color(1f, 0.15f, 0.1f, 0.38f * hitFlash));
            Hud.Outline(r, Mathf.Max(1f, 2f * s), frame);
            Hud.Corners(new Rect(r.x - 3f * s, r.y - 3f * s, r.width + 6f * s, r.height + 6f * s), 12f * s, Mathf.Max(1f, 2f * s), frame);
        }
    }
}
