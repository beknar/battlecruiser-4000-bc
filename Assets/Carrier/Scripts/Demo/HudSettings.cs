using UnityEngine;

namespace CarrierGame.Demo
{
    /// <summary>
    /// How the HUD is set up, in the pause menu, kept for next time: the captain's portrait on
    /// the console shown or not; the HUD's size (everything drawn on screen, the same as the
    /// +/- keys: smaller to see more of the game); the fleet's ships' small panels shown or not;
    /// and the bridge officers' cards (OfficerCard) shown, or their words as text only. Tests,
    /// reels and AI players use the defaults and keep nothing.
    /// </summary>
    public static class HudSettings
    {
        const string PrefCaptain = "hud.captain", PrefSize = "hud.size", PrefFleet = "hud.fleet", PrefOfficers = "hud.officers";

        static bool loaded;
        static bool showCaptain = true, fleetPanels = true, showOfficers = true;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() { loaded = false; showCaptain = true; fleetPanels = true; showOfficers = true; }

        static void Load()
        {
            if (loaded) return;
            loaded = true;
            if (LaunchArgs.Automated) return;
            try
            {
                showCaptain = PlayerPrefs.GetInt(PrefCaptain, 1) != 0;
                fleetPanels = PlayerPrefs.GetInt(PrefFleet, 1) != 0;
                showOfficers = PlayerPrefs.GetInt(PrefOfficers, 1) != 0;
                float size = PlayerPrefs.GetFloat(PrefSize, 1f);
                if (size >= 0.5f && size <= 3f) Hud.UserScale = SizeAt(StepOf(size));
            }
            catch { }
        }

        static void Save()
        {
            if (LaunchArgs.Automated) return;
            try
            {
                PlayerPrefs.SetInt(PrefCaptain, showCaptain ? 1 : 0);
                PlayerPrefs.SetInt(PrefFleet, fleetPanels ? 1 : 0);
                PlayerPrefs.SetInt(PrefOfficers, showOfficers ? 1 : 0);
                PlayerPrefs.SetFloat(PrefSize, Hud.UserScale);
                PlayerPrefs.Save();
            }
            catch { }
        }

        /// <summary>Read what was kept (as the level starts).</summary>
        public static void Begin() => Load();

        public static bool ShowCaptain
        {
            get { Load(); return showCaptain; }
            set { Load(); showCaptain = value; Save(); }
        }

        public static bool FleetPanels
        {
            get { Load(); return fleetPanels; }
            set { Load(); fleetPanels = value; Save(); }
        }

        /// <summary>The bridge officers' cards shown when they speak (their portrait, name and
        /// words), or not: their words as text only.</summary>
        public static bool ShowOfficers
        {
            get { Load(); return showOfficers; }
            set { Load(); showOfficers = value; Save(); }
        }

        /// <summary>The HUD's size, as a share of its own (Hud.UserScale).</summary>
        public static float Size => Hud.UserScale;

        // the sizes, in steps of 15% either side of 100%: 55% to 295%
        const int MinStep = -3, MaxStep = 13;
        static int StepOf(float size) => Mathf.Clamp(Mathf.RoundToInt((size - 1f) / 0.15f), MinStep, MaxStep);
        static float SizeAt(int step) => 1f + 0.15f * step;

        /// <summary>The smallest size there is (55%).</summary>
        public static float Smallest => SizeAt(MinStep);

        /// <summary>A step bigger (+1) or smaller (-1): the +/- keys and the pause menu. (On
        /// the steps either side of 100%, so it can always be got back to.)</summary>
        public static void ChangeSize(int dir)
        {
            Load();
            Hud.UserScale = SizeAt(Mathf.Clamp(StepOf(Hud.UserScale) + dir, MinStep, MaxStep));
            Save();
        }

        /// <summary>The pause menu's row: a step bigger, round to the smallest after the biggest.</summary>
        public static void NextSize()
        {
            Load();
            int step = StepOf(Hud.UserScale);
            Hud.UserScale = SizeAt(step >= MaxStep ? MinStep : step + 1);
            Save();
        }
    }
}
