using UnityEngine;
using UnityEngine.InputSystem;

namespace CarrierGame.Demo
{
    /// <summary>Keyboard, mouse and gamepad (Xbox 360 / XInput) controls for the player's ship,
    /// and the actions they trigger (also driven by the self-tests and reels). Flying is the same
    /// in every mode of play; the other keys are the mode's own (Modes: 1-5, or Back + LB/RB on
    /// the pad), and Tab (Back + Y) opens the mode's menu. It sets the level up around itself as
    /// it wakes (GameSession: the HUD, co-op, the pause menu).</summary>
    public class CarrierDemoInput : MonoBehaviour
    {
        public CarrierController carrier;
        public OrbitCamera orbitCamera;
        [Tooltip("The level's hostiles, as the scene has them (Targets keeps the live list).")]
        public Transform[] targets;
        [Tooltip("Lock onto the first target when the game starts (off for an ambush: the enemies start hidden).")]
        public bool targetOnStart = true;

        int targetIndex, followIndex = -1;
        ShipHud hud;

        /// <summary>Rudder from the self-test or reel autopilot; used while the player isn't steering.</summary>
        [System.NonSerialized] public float? autoRudder;
        /// <summary>Pitch, elevator and roll input from the self-test; used while the player isn't flying.</summary>
        [System.NonSerialized] public float? autoPitch, autoElevator, autoRoll;
        /// <summary>The pilot is steering (the rudder, the nose, the elevator thrusters or the roll),
        /// this frame: it takes the controls back from an auto-pilot. (Never while a panel, the
        /// comms line or the warp drive has the controls. The tests set it too.)</summary>
        public bool PilotFlying { get; internal set; }
        /// <summary>The pilot is moving the throttle this frame (W / S, the left stick): the bridge
        /// crew hands the ship back for it, as it does for the steering.</summary>
        public bool PilotThrottle { get; internal set; }

        WarpDrive warp;
        /// <summary>The landing controller, if this level has one.</summary>
        static PlanetLanding Landing => PlanetLanding.Instance;

        void Awake()
        {
            if (carrier != null) warp = carrier.GetComponent<WarpDrive>();
            Targets.Reset(targets);
            Targets.Removed += TargetRemoved;
            hud = GameSession.Begin(this);
        }

        void Start()
        {
            if (carrier != null && Targets.All.Count > 0 && targetOnStart) carrier.SetTarget(Targets.All[0]);
            if (carrier != null && orbitCamera != null && orbitCamera.target == carrier.transform)
            {
                orbitCamera.distance = ShipViewDistance;
                orbitCamera.offset = ShipViewOffset;
            }
        }

        void OnDestroy() => Targets.Removed -= TargetRemoved;

        /// <summary>Something left the list: keep our place in it, and stop aiming at it.</summary>
        void TargetRemoved(Transform t, int i)
        {
            if (i < targetIndex) targetIndex--;
            if (targetIndex >= Targets.AllWithFriendly().Count) targetIndex = 0;
            if (carrier != null && carrier.target == t) carrier.SetTarget(null);
        }

        GameMenu menu;
        /// <summary>The pause menu (GameSession puts it up as the level starts).</summary>
        GameMenu Menu => menu != null ? menu : (menu = GetComponent<GameMenu>());

        void Update()
        {
            if (carrier == null) return;
            Rearm();
            var k = Keyboard.current;
            var pad = Gamepad.current;
            PadSupport.Track(pad, k, Mouse.current);
            // the pause menu has the keys, mouse and pad while it is open
            if (GameMenu.IsOpen || GameMenu.JustClosed) return;
            // and the comms line being typed into has the keys (the ship flies on as it was)
            bool chatting = InputFocus.Has(InputFocus.Panel.Chat) || InputFocus.JustReleased(InputFocus.Panel.Chat);

            // the system map has the keys and the pad while it is open; the warp drive flies the
            // ship while it is charging or in warp
            bool warpFlying = (warp != null && warp.Current != WarpDrive.State.Ready) || PlanetLanding.Transitioning;
            // (and so has an industrial site's screen)
            bool panel = SystemMap.IsOpen || SystemMap.JustClosed || IndustryPanel.IsOpen || IndustryPanel.JustClosed || chatting;
            if (panel || warpFlying)
            {
                // (the pilot's hands are off the controls: a key held as the panel opened isn't steering)
                PilotFlying = PilotThrottle = false;
                WatchDestruction();
                if (!carrier.Destroyed)
                {
                    carrier.rudder = autoRudder ?? 0f;
                    carrier.pitchInput = autoPitch ?? 0f;
                    carrier.elevator = autoElevator ?? 0f;
                    carrier.rollInput = autoRoll ?? 0f;
                }
                if (warpFlying && !panel)
                {
                    if ((k != null && (k.escapeKey.wasPressedThisFrame || k.pKey.wasPressedThisFrame)) || (pad != null && pad.startButton.wasPressedThisFrame)) Menu.Open();
                }
                return;
            }

            float turn = 0f, throttleRate = 0f, pitch = 0f, lift = 0f, roll = 0f;
            // (a mode's menu takes the up/down arrows and the D-pad's up/down to choose with)
            bool listUp = ModeMenu.IsOpen;
            if (k != null)
            {
                KeyboardControls(k);
                if (k.aKey.isPressed) turn = -1f;
                else if (k.dKey.isPressed) turn = 1f;
                if (k.wKey.isPressed) throttleRate += 1f;
                if (k.sKey.isPressed) throttleRate -= 1f;
                if (k.upArrowKey.isPressed && !listUp) pitch += 1f;           // nose up
                if (k.downArrowKey.isPressed && !listUp) pitch -= 1f;         // nose down
                if (k.spaceKey.isPressed) lift += 1f;              // elevator thrusters up
                if (k.leftCtrlKey.isPressed || k.rightCtrlKey.isPressed) lift -= 1f;
                if (!carrier.HasHangar)                            // Q/E roll (a carrier's are its wing's orders)
                {
                    if (k.qKey.isPressed) roll -= 1f;
                    if (k.eKey.isPressed) roll += 1f;
                }
            }
            if (orbitCamera != null) orbitCamera.padTriggerZoom = !GunshipPad;
            if (pad != null)
            {
                PadControls(pad);
                Vector2 ls = pad.leftStick.ReadValue();   // the stick already has a dead zone
                if (Mathf.Abs(ls.x) > Mathf.Abs(turn)) turn = ls.x;
                if (Mathf.Abs(ls.y) > Mathf.Abs(throttleRate)) throttleRate = ls.y;
                if (GunshipPad)
                {
                    if (!pad.selectButton.isPressed)
                    {
                        if (pad.dpad.up.isPressed && !listUp) pitch = 1f;
                        else if (pad.dpad.down.isPressed && !listUp) pitch = -1f;
                        if (pad.dpad.left.isPressed) roll = -1f;
                        else if (pad.dpad.right.isPressed) roll = 1f;
                    }
                    float padLift = pad.rightTrigger.ReadValue() - pad.leftTrigger.ReadValue();
                    if (Mathf.Abs(padLift) > 0.05f && Mathf.Abs(padLift) > Mathf.Abs(lift)) lift = padLift;
                }
            }
            PilotFlying = turn != 0f || pitch != 0f || lift != 0f || roll != 0f;
            PilotThrottle = throttleRate != 0f;
            WatchDestruction();
            if (carrier.Destroyed) return;
            carrier.rudder = turn != 0f || !autoRudder.HasValue ? turn : autoRudder.Value;
            if (MainGun != null && mainGun.Current != MainBeam.State.Idle) mainGun.target = Targets.IsFriendly(carrier.target) ? null : carrier.target;
            carrier.pitchInput = Mathf.Clamp(pitch != 0f || !autoPitch.HasValue ? pitch : autoPitch.Value, -1f, 1f);
            carrier.elevator = Mathf.Clamp(lift != 0f || !autoElevator.HasValue ? lift : autoElevator.Value, -1f, 1f);
            carrier.rollInput = Mathf.Clamp(roll != 0f || !autoRoll.HasValue ? roll : autoRoll.Value, -1f, 1f);
            if (throttleRate != 0f) carrier.throttle = Mathf.Clamp01(carrier.throttle + throttleRate * Time.deltaTime * 0.3f);
        }

        bool wasDestroyed;

        void WatchDestruction()
        {
            bool dead = carrier.Destroyed;
            if (dead && !wasDestroyed)
            {
                Notices.Post($"{carrier.shipName} destroyed!");
                PadSupport.Rumble(1f, 0.8f, 1.2f);
            }
            else if (!dead && wasDestroyed)
            {
                Notices.Post($"{carrier.shipName} back in action: shield and hull restored");
                if (orbitCamera != null && orbitCamera.target == carrier.transform) orbitCamera.distance = ShipViewDistance;
            }
            wasDestroyed = dead;
        }

        /// <summary>The frigate's pad layout (no hangar, so the D-pad and triggers fly the ship).</summary>
        bool GunshipPad => carrier != null && !carrier.HasHangar;

        public void LevelOff()
        {
            carrier.LevelOff();
            Notices.Post("Levelling off");
        }

        void KeyboardControls(Keyboard k)
        {
            // (with a mode's menu open, Esc and Tab are its: they close it)
            bool listUp = ModeMenu.IsOpen || ModeMenu.JustClosed;
            // P too: in a browser at full screen, the first Esc only leaves full screen (with a
            // mode's menu open, Esc is the menu's, and P closes it and pauses)
            if ((k.escapeKey.wasPressedThisFrame && !listUp) || k.pKey.wasPressedThisFrame) { ModeMenu.Close(); Menu.Open(); return; }
            if (k.hKey.wasPressedThisFrame) hud.ToggleHelp();
            if (k.equalsKey.wasPressedThisFrame || k.numpadPlusKey.wasPressedThisFrame) HudSettings.ChangeSize(+1);
            if (k.minusKey.wasPressedThisFrame || k.numpadMinusKey.wasPressedThisFrame) HudSettings.ChangeSize(-1);
            if (k.f11Key.wasPressedThisFrame && !LaunchArgs.OnWeb) GameSession.ToggleFullScreen();   // in a browser, F11 is the browser's
            if (k.nKey.wasPressedThisFrame)
            {
                if (k.shiftKey.isPressed) MusicDirector.Next();   // Shift+N: another song
                else ToggleMute();
            }

            // the modes: 1-5, and the mode's menu (Tab)
            if (k.digit1Key.wasPressedThisFrame) Modes.Set(ModeOfPlay.Combat);
            if (k.digit2Key.wasPressedThisFrame) Modes.Set(ModeOfPlay.Mining);
            if (k.digit3Key.wasPressedThisFrame) Modes.Set(ModeOfPlay.Navigation);
            if (k.digit4Key.wasPressedThisFrame) Modes.Set(ModeOfPlay.Services);
            if (k.digit5Key.wasPressedThisFrame) Modes.Set(ModeOfPlay.Fleet);
            if (k.tabKey.wasPressedThisFrame && !listUp) OpenModeMenu();
            if (carrier.Destroyed) return;   // nothing to fly or fight with until it respawns
            if (k.lKey.wasPressedThisFrame) LevelOff();

            switch (Modes.Current)
            {
                case ModeOfPlay.Combat: CombatKeys(k); break;
                case ModeOfPlay.Mining: MiningKeys(k); break;
                case ModeOfPlay.Navigation: if (k.xKey.wasPressedThisFrame) Navigation?.Stop("Auto-travel off: the helm is yours"); break;
                case ModeOfPlay.Fleet: FleetKeys(k); break;
            }
        }

        /// <summary>The combat mode's keys: the guns, the main gun, missiles, targeting, lining
        /// up (the kinetic strike's Y is read by KineticStrike, in this mode).</summary>
        void CombatKeys(Keyboard k)
        {
            if (k.fKey.wasPressedThisFrame) FireGuns();
            if (k.gKey.wasPressedThisFrame) ToggleAutoFire();
            if (k.bKey.wasPressedThisFrame) ChargeMainGun();
            if (k.rKey.wasPressedThisFrame) FireMissiles();
            // (with the menu open, C and Z act on the row chosen: CombatMode.Keys)
            if (!ModeMenu.IsOpen && !ModeMenu.JustClosed)
            {
                if (k.cKey.wasPressedThisFrame) Combat?.ToggleLineUp();
                // Z: salvage (flying to the wreck first if it is out of reach); Shift+Z the next wreck
                if (k.zKey.wasPressedThisFrame) { if (k.shiftKey.isPressed) Salvage.Instance?.ChooseNext(); else Salvage.Instance?.Toggle(); }
                // U: fly to the target
                if (k.uKey.wasPressedThisFrame) Combat?.FlyToTarget();
            }
            // targeting: T cycles (Shift+T back), a click picks a ship, X stops targeting
            if (k.tKey.wasPressedThisFrame) { if (k.shiftKey.isPressed) PreviousTarget(); else NextTarget(); }
            if (k.xKey.wasPressedThisFrame || k.backspaceKey.wasPressedThisFrame) ClearTarget();
            // J: aim at the target's weapons, engines or shield generator in turn (and back to the hull)
            if (k.jKey.wasPressedThisFrame) CycleAim();
            var mouse = Mouse.current;
            if (mouse != null && mouse.leftButton.wasPressedThisFrame) PickAt(mouse.position.ReadValue());
            // the fleet: V attacks the target, Shift+V forms up
            var fleet = FleetDirector.Instance;
            if (k.vKey.wasPressedThisFrame && fleet != null) fleet.Order(k.shiftKey.isPressed ? FleetPilot.Order.FormUp : FleetPilot.Order.Attack);
        }

        /// <summary>The fleet mode's keys: the orders (to the ship chosen in its menu, or all),
        /// and the camera on a ship of the fleet.</summary>
        void FleetKeys(Keyboard k)
        {
            var fleet = FleetDirector.Instance;
            if (fleet == null || ModeMenu.IsOpen || ModeMenu.JustClosed) return;   // (the menu's then)
            if (k.fKey.wasPressedThisFrame) fleet.Order(FleetPilot.Order.Follow);
            if (k.gKey.wasPressedThisFrame) fleet.Order(FleetPilot.Order.Guard);
            if (k.rKey.wasPressedThisFrame) fleet.Order(FleetPilot.Order.FormUp);
            if (k.vKey.wasPressedThisFrame) fleet.Order(FleetPilot.Order.Attack);
            if (k.zKey.wasPressedThisFrame) fleet.Order(FleetPilot.Order.Hold);
            if (k.bKey.wasPressedThisFrame) fleet.ViewNext();
        }

        /// <summary>The mining mode's keys: the laser, the scan, the hold.</summary>
        void MiningKeys(Keyboard k)
        {
            if (k.vKey.wasPressedThisFrame) MineralScan();
            if (k.iKey.wasPressedThisFrame) ToggleManifest();
            // (with the menu open, Z, C and J act on the row chosen, and O and F are its own too:
            // MiningMode.Keys)
            if (ModeMenu.IsOpen || ModeMenu.JustClosed) return;
            if (k.zKey.wasPressedThisFrame) ToggleMiningLaser();
            if (k.jKey.wasPressedThisFrame) Jettison();
            if (k.cKey.wasPressedThisFrame) Mining?.ToggleApproach();
            // T (Shift+T back): choose the next deposit found, in the list's order (C then flies there)
            if (k.tKey.wasPressedThisFrame) Mining?.CycleDeposit(k.shiftKey.isPressed ? -1 : 1);
            // O: the list's order (nearest, most valuable, richest first); F: its mineral
            if (k.oKey.wasPressedThisFrame) Mining?.CycleOrder();
            if (k.fKey.wasPressedThisFrame) Mining?.CycleFilter();
        }

        MiningMode mining;
        /// <summary>The mining mode's menu and its flying to a deposit (on this object).</summary>
        public MiningMode Mining => mining != null ? mining : (mining = GetComponent<MiningMode>());

        CombatMode combat;
        /// <summary>The combat mode's menu and line-up (on this object).</summary>
        public CombatMode Combat => combat != null ? combat : (combat = GetComponent<CombatMode>());

        /// <summary>The menu of the mode the player is in (Tab, Back + Y).</summary>
        public void OpenModeMenu()
        {
            IMenuSource src = null;
            switch (Modes.Current)
            {
                case ModeOfPlay.Combat: src = Combat; break;
                case ModeOfPlay.Mining: src = Mining; break;
                case ModeOfPlay.Navigation: src = Navigation; break;
                case ModeOfPlay.Fleet: src = FleetDirector.Instance; break;
                case ModeOfPlay.Services:
                    // (the site's own screen: docked at it, or on its pad)
                    var site = IndustryPanel.Instance;
                    if (site != null && site.Here() != null && site.Open()) return;
                    if (Docking.Docked || PlanetLanding.OnSurface) { NotFitted("Services: nothing is offered here"); return; }
                    NotFitted(PadSupport.UsingPad ? "Services: dock at a station or land on a site's pad first (Back + B)"
                                                  : "Services: dock at a station or land on a site's pad first (K)");
                    return;
            }
            if (src == null) { NotFitted($"{Modes.Name(Modes.Current)} mode has no menu yet"); return; }
            ModeMenu.Toggle(src);
        }

        // ------------------------------------------------------------ main gun, shield, CIWS

        MainBeam mainGun;
        Shield shield;
        CiwsDirector ciws;
        Health hull;
        MiningLaser miningLaser;
        MineralSensor sensor;
        CargoHold cargo;
        bool systemsFound;

        void FindSystems()
        {
            if (systemsFound || carrier == null) return;
            systemsFound = true;
            mainGun = carrier.GetComponentInChildren<MainBeam>();
            shield = carrier.GetComponentInChildren<Shield>(true);
            ciws = carrier.GetComponent<CiwsDirector>();
            hull = carrier.GetComponent<Health>();
            miningLaser = carrier.GetComponentInChildren<MiningLaser>();
            sensor = carrier.GetComponentInChildren<MineralSensor>();
            cargo = carrier.GetComponent<CargoHold>();
        }

        /// <summary>The ship was swapped for another (PlayerFrigate.SwapTo): find its systems and
        /// its size again.</summary>
        public void ShipChanged()
        {
            systemsFound = false;
            shipRadius = 0f;
            warp = carrier != null ? carrier.GetComponent<WarpDrive>() : null;
        }

        public MainBeam MainGun { get { FindSystems(); return mainGun; } }
        public MiningLaser Laser { get { FindSystems(); return miningLaser; } }
        public MineralSensor Sensor { get { FindSystems(); return sensor; } }
        public CargoHold Cargo { get { FindSystems(); return cargo; } }
        public Health Hull { get { FindSystems(); return hull; } }
        public Shield ShieldGen { get { FindSystems(); return shield; } }
        public CiwsDirector Ciws { get { FindSystems(); return ciws; } }
        public WarpDrive Warp => warp;

        // ------------------------------------------------------------ mining

        /// <summary>Switch the mining laser on (it cuts the nearest deposit in range) or off.</summary>
        public void ToggleMiningLaser() => ToggleMiningLaser(out _);

        /// <summary>As the key does (ToggleMiningLaser); false, and why, if the laser wouldn't go on.</summary>
        public bool ToggleMiningLaser(out string why)
        {
            why = "";
            if (Laser == null) { why = "we've no mining laser"; NotFitted($"The {carrier.shipName.ToLower()} has no mining laser"); return false; }
            if (miningLaser.On)
            {
                miningLaser.TurnOff();
                SoundFX.Ui(Sfx.UiClear);
                Notices.Post("Mining laser off");
                return true;
            }
            if (!miningLaser.TurnOn(out why)) { NotFitted("Mining laser: " + why); return false; }
            SoundFX.Ui(Sfx.UiLock);
            Notices.Post($"Mining laser on: cutting the nearest deposit within {miningLaser.range / 1000f:F1} km");
            PadSupport.Rumble(0.15f, 0.1f, 0.2f);
            return true;
        }

        /// <summary>Sweep for minerals: the finds are marked on screen.</summary>
        public void MineralScan() => MineralScan(out _);

        /// <summary>As the key does (MineralScan); false, and why, if the sensor wouldn't sweep.</summary>
        public bool MineralScan(out string why)
        {
            why = "";
            if (Sensor == null) { why = "we've no mineral sensor"; NotFitted($"The {carrier.shipName.ToLower()} has no mineral sensor"); return false; }
            if (!sensor.Scan(out why)) { NotFitted("Mineral scan: " + why); return false; }
            Notices.Post($"Mineral scan: sweeping out to {sensor.ScanRange / 1000f:F0} km");
            return true;
        }

        public void ToggleManifest()
        {
            if (Cargo == null) { NotFitted($"The {carrier.shipName.ToLower()} has no cargo hold"); return; }
            MiningDisplay.ManifestOpen = !MiningDisplay.ManifestOpen;
        }

        /// <summary>Dump the cheapest mineral in the hold, to make room for better.</summary>
        public void Jettison()
        {
            if (Cargo == null) { NotFitted($"The {carrier.shipName.ToLower()} has no cargo hold"); return; }
            var m = cargo.Cheapest();
            if (m == null) { NotFitted("The cargo hold is empty"); return; }
            Jettison(m.Value);
        }

        /// <summary>Put all of one mineral over the side (the mining menu's J, or the cheapest).</summary>
        public void Jettison(Mineral m)
        {
            if (Cargo == null || cargo[m] <= 0f) return;
            float t = cargo.Jettison(m);
            SoundFX.Ui(Sfx.UiClear);
            Notices.Post($"Jettisoned {t:F1} t of {Minerals.Name(m).ToLower()}: {cargo.Used:F0} of {cargo.capacity:F0} t aboard");
        }

        /// <summary>One autopilot flies the ship at a time: the one starting (`keep`) stops the
        /// others (the combat line-up, the mining approach, navigation's auto-travel, AutoFly).</summary>
        public void StopAutopilotsBut(Object keep)
        {
            if (!ReferenceEquals(keep, Combat)) Combat?.StopLineUp();
            if (!ReferenceEquals(keep, Mining)) Mining?.StopApproach();
            if (!ReferenceEquals(keep, Navigation)) Navigation?.Stop();
            var fly = AutoFly.Instance;
            if (fly != null && !ReferenceEquals(keep, fly)) fly.Stop();
        }

        /// <summary>The ship isn't the pilot's to fly by an autopilot just now: in warp, landing,
        /// taking off or docking, or with the comms line, the map or a site's screen up.</summary>
        public bool ShipHeld => (Warp != null && Warp.Current != WarpDrive.State.Ready) || PlanetLanding.Transitioning || Docking.Busy
                                || InputFocus.Has(InputFocus.Panel.Chat) || SystemMap.IsOpen || IndustryPanel.IsOpen;

        /// <summary>Start charging the bow beam (it fires by itself after 10 s, straight ahead,
        /// locking on if the target is close to the bow line); pressing again cancels the charge.</summary>
        public void ChargeMainGun()
        {
            if (carrier.Destroyed) return;
            FindSystems();
            if (mainGun == null) { NotFitted($"The {carrier.shipName.ToLower()} has no main gun"); return; }
            switch (mainGun.Current)
            {
                case MainBeam.State.Idle:
                    if (WeaponsOut()) break;
                    mainGun.target = Targets.IsFriendly(carrier.target) ? null : carrier.target;
                    mainGun.StartCharge();
                    Notices.Post($"Main gun charging: {mainGun.chargeTime:F0} s, keep the bow on the target");
                    PadSupport.Rumble(0.2f, 0.1f, 0.3f);
                    break;
                case MainBeam.State.Charging:
                    mainGun.Cancel();
                    Notices.Post("Main gun charge cancelled");
                    break;
            }
        }

        // ------------------------------------------------------------ gamepad

        bool backCombo;

        /// <summary>The pad held Back and pressed B this frame: land or take off, dock or undock
        /// (read by PlanetLanding and Docking, in every mode).</summary>
        public static bool PadLandPressed(Gamepad p) => p != null && p.selectButton.isPressed && p.buttonEast.wasPressedThisFrame;

        /// <summary>Xbox 360 layout. Flying is the same in every mode (left stick, D-pad, triggers),
        /// and so is Back with another button: D-pad up/down text size, left/right zoom, LB/RB the
        /// mode, Y the mode's menu, A level off, B land or dock. Back alone (on release) shows or
        /// hides the controls; Start opens the pause menu; R3 the system map. The face buttons and
        /// shoulders are the mode's own.</summary>
        void PadControls(Gamepad p)
        {
            bool back = p.selectButton.isPressed;
            if (p.startButton.wasPressedThisFrame) { ModeMenu.Close(); Menu.Open(); return; }
            bool listUp = ModeMenu.IsOpen || ModeMenu.JustClosed;

            if (back)
            {
                if (p.dpad.up.wasPressedThisFrame) { HudSettings.ChangeSize(+1); backCombo = true; }
                if (p.dpad.down.wasPressedThisFrame) { HudSettings.ChangeSize(-1); backCombo = true; }
                // Back + D-pad left/right: zoom the camera (left/right alone roll the ship)
                if (GunshipPad && orbitCamera != null)
                {
                    float z = (p.dpad.left.isPressed ? 1f : 0f) - (p.dpad.right.isPressed ? 1f : 0f);
                    if (z != 0f)
                    {
                        orbitCamera.distance = Mathf.Clamp(orbitCamera.distance * Mathf.Pow(3.3f, z * Time.unscaledDeltaTime),
                                                           orbitCamera.minDistance, orbitCamera.maxDistance);
                        backCombo = true;
                    }
                }
                if (p.leftShoulder.wasPressedThisFrame) { Modes.Step(-1); backCombo = true; }
                if (p.rightShoulder.wasPressedThisFrame) { Modes.Step(+1); backCombo = true; }
                if (p.buttonNorth.wasPressedThisFrame) { if (!listUp) OpenModeMenu(); backCombo = true; }
                if (p.buttonSouth.wasPressedThisFrame) { if (!carrier.Destroyed) LevelOff(); backCombo = true; }
                if (p.buttonEast.wasPressedThisFrame) backCombo = true;     // (land or dock: PlanetLanding, Docking)
                if (p.buttonWest.wasPressedThisFrame && Modes.Is(ModeOfPlay.Combat) && !carrier.Destroyed) { Salvage.Instance?.Toggle(); backCombo = true; }
                // (Back + L3: aim at a component, as J; Back + X is the salvage's)
                if (p.leftStickButton.wasPressedThisFrame && Modes.Is(ModeOfPlay.Combat) && !carrier.Destroyed) { CycleAim(); backCombo = true; }
            }
            if (p.selectButton.wasReleasedThisFrame) { if (!backCombo) hud.ToggleHelp(); backCombo = false; }
            if (p.rightStickButton.wasPressedThisFrame && warp == null) CycleCamera();    // R3 (the system map, with a warp drive)
            if (carrier.Destroyed || back) return;

            switch (Modes.Current)
            {
                case ModeOfPlay.Combat: CombatPad(p, listUp); break;
                case ModeOfPlay.Mining: MiningPad(p, listUp); break;
                case ModeOfPlay.Navigation: NavigationPad(p, listUp); break;
                case ModeOfPlay.Services: if (!listUp && p.buttonSouth.wasPressedThisFrame) OpenModeMenu(); break;   // A
                case ModeOfPlay.Fleet: FleetPad(p, listUp); break;
            }
            // right stick orbits: handled by OrbitCamera
        }

        void CombatPad(Gamepad p, bool listUp)
        {
            // (A and B are a menu's while it is open)
            if (!listUp && p.buttonSouth.wasPressedThisFrame) Combat?.ToggleLineUp();     // A
            if (!listUp && p.buttonEast.wasPressedThisFrame) ClearTarget();               // B
            if (p.buttonWest.wasPressedThisFrame && !listUp) ChargeMainGun();            // X
            if (p.buttonNorth.wasPressedThisFrame) NextTarget();                          // Y
            if (p.rightShoulder.wasPressedThisFrame) FireGuns();                          // RB
            if (p.leftShoulder.wasPressedThisFrame) FireMissiles();                       // LB
            if (p.leftStickButton.wasPressedThisFrame) ToggleAutoFire();                  // L3
        }

        void FleetPad(Gamepad p, bool listUp)
        {
            var fleet = FleetDirector.Instance;
            if (fleet == null) return;
            if (!listUp && p.buttonSouth.wasPressedThisFrame) fleet.Order(FleetPilot.Order.Follow);   // A
            if (!listUp && p.buttonEast.wasPressedThisFrame) fleet.Order(FleetPilot.Order.Hold);      // B
            if (p.buttonWest.wasPressedThisFrame) fleet.Order(FleetPilot.Order.Guard);                // X
            if (p.buttonNorth.wasPressedThisFrame) fleet.Order(FleetPilot.Order.FormUp);              // Y
            if (p.rightShoulder.wasPressedThisFrame) fleet.Order(FleetPilot.Order.Attack);            // RB
            if (p.leftShoulder.wasPressedThisFrame) fleet.ViewNext();                                 // LB
        }

        void NavigationPad(Gamepad p, bool listUp)
        {
            if (p.buttonWest.wasPressedThisFrame && !listUp && PlanetFlight.Instance != null && !PlanetLanding.Busy) PlanetFlight.Instance.ToggleCruise();   // X
            var nav = Navigation;
            if (nav == null || listUp) return;
            if (p.buttonEast.wasPressedThisFrame) nav.Stop("Auto-travel off: the helm is yours");                    // B
            // A: fly to the course set (or choose one); LB: and land or dock there
            if (p.buttonSouth.wasPressedThisFrame) { if (nav.Course != null) nav.TravelTo(nav.Course, NavigationMode.Then.Arrive); else OpenModeMenu(); }
            if (p.leftShoulder.wasPressedThisFrame && nav.Course != null)
                nav.TravelTo(nav.Course, NavigationMode.FinishFor(nav.Course));
        }

        NavigationMode navigation;
        /// <summary>The navigation mode's menu and auto-travel (on this object).</summary>
        public NavigationMode Navigation => navigation != null ? navigation : (navigation = GetComponent<NavigationMode>());

        void MiningPad(Gamepad p, bool listUp)
        {
            if (!listUp && p.buttonSouth.wasPressedThisFrame) ToggleMiningLaser();       // A
            if (!listUp && p.buttonEast.wasPressedThisFrame) Jettison();                 // B
            if (!listUp && p.buttonWest.wasPressedThisFrame) Mining?.ToggleApproach();   // X
            if (p.buttonNorth.wasPressedThisFrame) MineralScan();                         // Y
            if (p.rightShoulder.wasPressedThisFrame) ToggleManifest();                    // RB
        }

        // ------------------------------------------------------------ actions (keys, pad and the auto test)

        public void LaunchFighters() { if (Hangar()) { carrier.LaunchFighters(); PadSupport.Rumble(0.15f, 0.3f, 0.2f); } }
        public void LaunchDrones() { if (Hangar()) { carrier.LaunchDrones(); PadSupport.Rumble(0.1f, 0.25f, 0.15f); } }
        public void LaunchDropships() { if (Hangar()) { carrier.LaunchDropships(); PadSupport.Rumble(0.3f, 0.2f, 0.25f); } }
        public void WingEscort() { if (Hangar()) carrier.OrderWing(Craft.Order.Escort); }
        public void WingReturn() { if (Hangar()) carrier.OrderWing(Craft.Order.Return); }

        /// <summary>True if the ship carries craft; otherwise says so.</summary>
        bool Hangar()
        {
            if (carrier.HasHangar) return true;
            NotFitted($"The {carrier.shipName.ToLower()} has no hangar: no fighters, drones or dropships");
            return false;
        }

        void NotFitted(string message)
        {
            SoundFX.Ui(Sfx.UiError);
            Notices.Post(message);
        }

        /// <summary>True if the ship's weapons are knocked out (ShipSystems); then says so.</summary>
        bool WeaponsOut()
        {
            if (!ShipSystems.WeaponsDownOn(carrier)) return false;
            NotFitted("Our weapons are knocked out: they come back as they are repaired");
            return true;
        }

        /// <summary>With a target, each gun that can bear on it fires as soon as it is lined up
        /// (never on the way round); with no target, everything fires where it points.</summary>
        public void FireGuns()
        {
            if (carrier.Destroyed || WeaponsOut()) return;
            if (Targets.IsFriendly(carrier.target)) { NotFitted($"Guns held: {Targets.NameOf(carrier.target)} is friendly"); return; }
            int fired = 0;
            foreach (var t in carrier.mainTurrets)
            {
                if (!t) continue;
                if (carrier.target == null) { t.Fire(); fired++; }
                else if (t.RequestFire()) fired++;
            }
            if (fired == 0)
            {
                NotFitted("No guns bear on the target: turn to bring a broadside round");
                return;
            }
            PadSupport.Rumble(0.6f, 0.2f, 0.18f);
        }

        public void ToggleAutoFire()
        {
            bool on = false;
            foreach (var t in carrier.mainTurrets) if (t) on = t.autoFire = !t.autoFire;
            Notices.Post(on ? "Main guns: auto-fire ON" : "Main guns: auto-fire OFF");
        }


        float nextRearm;

        /// <summary>Docked at a station, or landed at a site: the magazine is refilled.</summary>
        void Rearm()
        {
            var ml = carrier.missiles;
            if (ml == null || !ml.NeedsRearming || Time.unscaledTime < nextRearm) return;
            nextRearm = Time.unscaledTime + 1f;
            var panel = IndustryPanel.Instance;
            bool atSite = Docking.Docked || (panel != null && panel.Here() != null);
            if (!atSite || carrier.Destroyed) return;
            int n = ml.Rearm();
            if (n > 0) Notices.Post($"Rearmed: {n} missile{(n == 1 ? "" : "s")} loaded ({ml.Stock} aboard)");
        }

        public void FireMissiles()
        {
            if (!carrier.HasMissiles) { NotFitted($"The {carrier.shipName.ToLower()} has no missiles: guns only"); return; }
            if (carrier.target == null) { NoTarget(); return; }
            if (Targets.IsFriendly(carrier.target)) { NotFitted($"Missiles held: {Targets.NameOf(carrier.target)} is friendly"); return; }
            if (carrier.missiles.Stock == 0) { NotFitted("Out of missiles: rearm docked at a station or landed at a site"); return; }
            if (WeaponsOut()) return;
            carrier.FireMissiles();
            PadSupport.Rumble(0.35f, 0.5f, 0.35f);
        }

        public void WingAttack()
        {
            if (!Hangar()) return;
            if (carrier.target == null) NoTarget();
            else if (Targets.IsFriendly(carrier.target)) NotFitted($"The wing won't attack {Targets.NameOf(carrier.target)}: it is friendly");
            else carrier.OrderWing(Craft.Order.Attack);
        }

        public void NextTarget() => CycleTarget(+1);

        /// <summary>The target before this one in the list (Shift+T).</summary>
        public void PreviousTarget() => CycleTarget(-1);

        /// <summary>The next (or previous) target in the list that isn't still hiding in an
        /// ambush and is within range; with none chosen yet, the one at the list's place first.</summary>
        void CycleTarget(int dir)
        {
            var targets = Targets.AllWithFriendly();
            if (targets.Count == 0) return;
            for (int tries = 0; tries < targets.Count; tries++)
            {
                targetIndex = carrier.target == null && tries == 0 ? (targetIndex % targets.Count + targets.Count) % targets.Count
                                                                   : (targetIndex + dir + targets.Count) % targets.Count;
                var t = targets[targetIndex];
                if (t == null || Sensors.Hidden(t)) continue;
                if (!TargetDisplay.InRange(t, carrier.transform.position)) continue;
                Select(t);
                return;
            }
            NoTarget();
        }

        /// <summary>Stop targeting: guns stow, craft attacking it go back to escort.</summary>
        public void ClearTarget()
        {
            if (carrier.target == null) return;
            carrier.SetTarget(null);
            SoundFX.Ui(Sfx.UiClear);
            Notices.Post("Target cleared: guns stowed, attacking craft back to escort");
        }

        /// <summary>Aim at the target's next component (J, Back + L3): its weapons, its engines,
        /// its shield generator, then its hull again. A new target starts at the hull.</summary>
        public void CycleAim()
        {
            if (carrier.Destroyed) return;
            if (carrier.target == null) { NoTarget(); return; }
            if (carrier.target.GetComponentInParent<ShipSystems>() == null) { NotFitted($"{Targets.NameOf(carrier.target)} has no components to aim at"); return; }
            var root = carrier.transform.root;
            var next = ShipSystems.Next(ShipSystems.AimOf(root));
            ShipSystems.SetAim(root, next);
            SoundFX.Ui(Sfx.UiLock);
            Notices.Post($"Aiming at the target's {ShipSystems.Label(next)}");
        }

        public void CycleCamera()
        {
            if (orbitCamera == null) return;
            // cycle the camera between the carrier and each craft in the air
            followIndex++;
            if (followIndex >= carrier.Wing.Count) followIndex = -1;
            bool onCarrier = followIndex < 0 || carrier.Wing[followIndex] == null;
            orbitCamera.target = onCarrier ? carrier.transform : carrier.Wing[followIndex].transform;
            orbitCamera.distance = onCarrier ? ShipViewDistance : 80f;
            orbitCamera.offset = onCarrier ? ShipViewOffset : Vector3.zero;
        }

        float shipRadius;

        /// <summary>Radius of the player's ship, from its renderers.</summary>
        public float ShipRadius
        {
            get
            {
                if (shipRadius <= 0f && carrier != null)
                {
                    var rs = carrier.GetComponentsInChildren<Renderer>();
                    var b = new Bounds(carrier.transform.position, Vector3.zero);
                    foreach (var r in rs) if (r is MeshRenderer || r is SkinnedMeshRenderer) b.Encapsulate(r.bounds);
                    shipRadius = Mathf.Max(20f, b.extents.magnitude);
                }
                return shipRadius;
            }
        }

        /// <summary>A comfortable camera distance for the whole ship.</summary>
        public float ShipViewDistance => ShipRadius * 3.1f;
        public Vector3 ShipViewOffset => new Vector3(0f, ShipRadius * 0.1f, 0f);

        public static void ToggleMute()
        {
            SoundFX.Muted = !SoundFX.Muted;
            Notices.Post(SoundFX.Muted ? "Sound off" : "Sound on");
        }

        public void SelectTarget(Transform t) => Select(t);

        void Select(Transform t)
        {
            if (t == null) return;
            int i = IndexOf(t);
            if (i >= 0) targetIndex = i;
            carrier.SetTarget(t);
            SoundFX.Ui(Sfx.UiLock);
        }

        static int IndexOf(Transform t)
        {
            var targets = Targets.AllWithFriendly();
            for (int i = 0; i < targets.Count; i++) if (targets[i] == t) return i;
            return -1;
        }

        void NoTarget()
        {
            SoundFX.Ui(Sfx.UiError);
            Notices.Post(PadSupport.UsingPad ? "No target: press Y to pick one (combat mode)" : "No target: press T or click a ship (combat mode, 1)");
        }

        /// <summary>Target the hostile under (or nearest to) the mouse click.</summary>
        void PickAt(Vector2 screen)
        {
            var cam = Camera.main;
            if (cam == null) return;
            if (hud.Covers(new Vector2(screen.x, Screen.height - screen.y))) return;
            var targets = Targets.AllWithFriendly();

            Transform best = null;
            // the nearest thing under the cursor that isn't our own ship or its shield
            var hits = Physics.RaycastAll(cam.ScreenPointToRay(screen), 40000f, ~0, QueryTriggerInteraction.Ignore);
            System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));
            foreach (var hit in hits)
            {
                if (hit.transform.IsChildOf(carrier.transform)) continue;
                foreach (var t in targets)
                    if (t != null && hit.transform.IsChildOf(t) && !CombatPilot.IsHidden(t) && TargetDisplay.InRange(t, carrier.transform.position)) best = t;
                break;
            }
            if (best == null)
            {
                float bestDist = 70f * Hud.S;
                foreach (var t in targets)
                {
                    if (t == null) continue;
                    var h = t.GetComponent<Health>();
                    if (h != null && h.Dead) continue;
                    if (CombatPilot.IsHidden(t) || !TargetDisplay.InRange(t, carrier.transform.position)) continue;
                    Vector3 sp = cam.WorldToScreenPoint(t.position);
                    if (sp.z <= 0f) continue;
                    float d = Vector2.Distance(new Vector2(sp.x, sp.y), screen);
                    if (d < bestDist) { bestDist = d; best = t; }
                }
            }
            if (best != null && best != carrier.target) Select(best);
        }
    }
}
