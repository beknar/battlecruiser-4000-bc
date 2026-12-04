using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.InputSystem;

namespace CarrierGame.Demo
{
    /// <summary>
    /// The ORDERS list: every order the player can give, by who takes it (the five stations of the
    /// bridge, each with her officer and the words that call her, then what any station takes, and
    /// the AI wingman of a co-op game), each with an example as it is typed ("Helm, warp to
    /// Gilgal", "Wingman, salvage"). It is made from the parsers' own tables (BridgeOrders.Help,
    /// CoopBot.Help), so it lists what they understand, and OrdersPanelTests reads every example.
    /// Opened by F1 or "?" (Shift+/) in the game, Orders in the pause menu (back to the menu when it
    /// closes) and the crew's "help" order; the wheel, the arrows or W/S, Page Up/Down and the pad's
    /// sticks or D-pad scroll it, and Esc, F1 or the pad's B close it. The game stops while it is
    /// open, as for the pause menu (but not in co-op, where the others play on). IMGUI, so the same
    /// on Windows, Linux and the web.
    /// </summary>
    public class OrdersPanel : MonoBehaviour
    {
        /// <summary>One order in the list: as the help shows it, an example of it in full (with
        /// who it is for), what the example reads as, and the station that carries it out (null:
        /// the wingman's, or any station's).</summary>
        public struct Row
        {
            public string say, example, kind, arg;
            public Station? station;
        }

        /// <summary>Who takes a set of orders: a station (her officer, the words that call her),
        /// any station, or the AI wingman.</summary>
        public class Section
        {
            public string title, who, calls;
            public Color colour = Color.white;
            /// <summary>The AI wingman's orders (CoopBot reads these, not BridgeOrders).</summary>
            public bool wingman;
            public readonly List<Row> rows = new List<Row>();
        }

        public static OrdersPanel Instance { get; private set; }

        /// <summary>The list is up (it has the keys, mouse and pad).</summary>
        public static bool IsOpen => InputFocus.Has(InputFocus.Panel.Orders);
        /// <summary>Closed this frame or the last (so the key that closed it isn't also read by the game).</summary>
        public static bool JustClosed => InputFocus.JustReleased(InputFocus.Panel.Orders);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => Instance = null;

        // ------------------------------------------------------------ what it lists

        /// <summary>What any station takes, called as the bridge ("Bridge, belay that").</summary>
        static readonly (string say, string kind, string arg)[] Anywhere =
        {
            ("belay that", BridgeOrders.Belay, ""),
            ("I have the helm", BridgeOrders.Belay, "helm"),
            ("help", "help", ""),
        };

        static string Capital(string w) => string.IsNullOrEmpty(w) ? "" : char.ToUpperInvariant(w[0]) + w.Substring(1);

        /// <summary>The help's blanks filled with the examples' words ("warp to &lt;place&gt;":
        /// "warp to Gilgal").</summary>
        public static string Filled(string say)
        {
            foreach (var (blank, example) in BridgeOrders.Blanks) say = say.Replace(blank, example);
            return say;
        }

        /// <summary>The list: the five stations in order, any station, then the AI wingman (its
        /// examples called by `wingman`, its name in the game).</summary>
        public static List<Section> Sections(string wingman = "Wingman")
        {
            if (string.IsNullOrEmpty(wingman)) wingman = "Wingman";
            var list = new List<Section>();
            foreach (Station s in Enum.GetValues(typeof(Station)))
            {
                var o = Officer.For(s);
                var words = BridgeOrders.WordsFor(s);
                var sec = new Section
                {
                    title = BridgeOrders.Label(s),
                    who = $"{o.rank} {o.name}",
                    calls = string.Join(", ", words.Concat(new[] { BridgeOrders.Surname(o) })),
                    colour = o.colour,
                };
                string call = Capital(words[0]);
                foreach (var h in BridgeOrders.Help.Where(h => h.station == s))
                    sec.rows.Add(new Row { say = h.say, example = $"{call}, {Filled(h.say)}", kind = h.kind, arg = h.arg, station = s });
                list.Add(sec);
            }
            var any = new Section { title = "ANY STATION", who = "the whole bridge", calls = "bridge, bridge crew, all stations, or any station's", colour = new Color(1f, 0.75f, 0.4f) };
            foreach (var (say, kind, arg) in Anywhere)
                any.rows.Add(new Row { say = say, example = $"Bridge, {say}", kind = kind, arg = arg });
            // (several in a line: done one after another; the first is what the example reads as)
            any.rows.Add(new Row { say = "several at once", example = "Helm, warp to Gilgal, then dock", kind = "goto", arg = "Gilgal", station = Station.Helm });
            list.Add(any);
            var bot = new Section
            {
                title = "AI WINGMAN", who = $"{wingman}, on comms", calls = $"its name ({wingman}), all ships, everyone, wingmen",
                colour = new Color(0.55f, 0.85f, 1f), wingman = true,
            };
            foreach (var h in CoopBot.Help)
                bot.rows.Add(new Row { say = h.say, example = $"{wingman}, {h.example}", kind = h.kind, arg = h.arg });
            list.Add(bot);
            return list;
        }

        /// <summary>The list as plain text, a line a row (for the tests and the logs).</summary>
        public static string Text(string wingman = "Wingman")
        {
            var sb = new StringBuilder();
            foreach (var sec in Sections(wingman))
            {
                sb.Append($"{sec.title}: {sec.who} (call: {sec.calls})\n");
                foreach (var r in sec.rows) sb.Append($"  {r.say}    \"{r.example}\"\n");
            }
            return sb.ToString();
        }

        /// <summary>The AI wingman's name in this co-op game ("Wingman" when none is in it).</summary>
        public static string WingmanName
        {
            get
            {
                var c = CoopClient.Instance;
                if (c == null || !CoopClient.Active) return "Wingman";
                var bot = c.Players.FirstOrDefault(p => p != null && CoopBot.IsBot(p) && !string.IsNullOrEmpty(p.name));
                return bot != null ? bot.name : "Wingman";
            }
        }

        /// <summary>An AI wingman is in this co-op game.</summary>
        static bool WingmanInGame => CoopClient.Active && CoopClient.Instance.Players.Any(p => p != null && CoopBot.IsBot(p));

        /// <summary>How orders are given here: typed, and spoken where voice commands work (on the
        /// web, only on a page and in a browser that can listen).</summary>
        public static string HowToGive()
        {
            var sb = new StringBuilder();
            sb.Append("Typed: Enter opens the order line; type the order, who it is for first, then Enter.");
            string why = VoiceInput.WhyNot;
            if (why != null)
                sb.Append(LaunchArgs.OnWeb ? $" On the web here orders are typed only (voice commands: {why})." : $" Orders are typed only here (voice commands: {why}).");
            else if (VoiceInput.Enabled)
                sb.Append(LaunchArgs.OnWeb ? " Spoken: hold ` and say the same words." : " Spoken: hold ` (or the mouse's back button) and say the same words.");
            else
                sb.Append(" Spoken: the same words, with Voice commands on in the pause menu.");
            return sb.ToString();
        }

        // ------------------------------------------------------------ open and close

        bool paused, backToMenu;
        float savedTimeScale = 1f;
        int openedFrame = -10;
        float scroll, contentH, viewH, stickRepeat;
        List<Section> sections = new List<Section>();
        string how = "", wingmanNote = "";

        /// <summary>How far the list is scrolled, and how far it can be (pixels; for the self-test).</summary>
        public float Scrolled => scroll;
        public float ScrollRoom => Mathf.Max(0f, contentH - viewH);

        void OnEnable() => Instance = this;
        void OnDisable() { if (Instance == this) Instance = null; }

        void OnDestroy()
        {
            // (leaving the scene with it up: don't leave the game paused)
            if (!IsOpen) return;
            InputFocus.Release(InputFocus.Panel.Orders);
            Unpause();
        }

        /// <summary>Put the list up (`fromMenu`: the pause menu's Orders, which it goes back to
        /// when it closes). False when another panel has the input.</summary>
        public static bool Open(bool fromMenu = false)
        {
            if (Instance == null)
            {
                if (!Application.isPlaying) return false;
                new GameObject("Orders panel").AddComponent<OrdersPanel>();
            }
            return Instance != null && Instance.Show(fromMenu);
        }

        bool Show(bool fromMenu)
        {
            if (IsOpen) return true;
            if (!InputFocus.Take(InputFocus.Panel.Orders)) return false;
            openedFrame = Time.frameCount;
            backToMenu = fromMenu;
            scroll = 0f;
            string name = WingmanName;
            sections = Sections(name);
            how = HowToGive();
            wingmanNote = WingmanInGame ? $"{name} is in this co-op game: start an order with its name."
                        : CoopClient.Active ? "No AI wingman in this co-op game now; these are for when one is."
                        : "For a co-op game with an AI wingman in it (the pause menu's Co-op).";
            paused = !CoopClient.Active;
            if (paused)
            {
                savedTimeScale = Time.timeScale > 0f ? Time.timeScale : 1f;
                Time.timeScale = 0f;
                AudioListener.pause = true;
            }
            PadSupport.StopRumble();
            return true;
        }

        /// <summary>Take the list down (back to the pause menu, when it came from there).</summary>
        public void Close()
        {
            if (!IsOpen) return;
            InputFocus.Release(InputFocus.Panel.Orders);
            Unpause();
            if (backToMenu)
            {
                backToMenu = false;
                var menu = FindAnyObjectByType<GameMenu>();
                if (menu != null) menu.Open();
            }
        }

        void Unpause()
        {
            if (!paused) return;
            Time.timeScale = savedTimeScale;
            AudioListener.pause = false;
            paused = false;
        }

        // ------------------------------------------------------------ the keys

        void Update()
        {
            var k = Keyboard.current;
            var pad = Gamepad.current;
            if (!IsOpen)
            {
                // F1, or "?" (Shift+/): over the game only, not over another panel or the comms line
                if (k == null || InputFocus.PanelUp || GameMenu.JustClosed) return;
                bool ask = k.slashKey.wasPressedThisFrame && (k.leftShiftKey.isPressed || k.rightShiftKey.isPressed);
                if (k.f1Key.wasPressedThisFrame || ask) Show(false);
                return;
            }
            // not on the frame it opened: the key that opened it would close it again
            if (Time.frameCount == openedFrame) return;
            float s = Hud.S, row = 22f * s, dt = Time.unscaledDeltaTime;
            float move = 0f;
            if (k != null)
            {
                if (k.escapeKey.wasPressedThisFrame || k.f1Key.wasPressedThisFrame) { Close(); return; }
                if (k.upArrowKey.isPressed || k.wKey.isPressed) move -= 900f * s * dt;
                if (k.downArrowKey.isPressed || k.sKey.isPressed) move += 900f * s * dt;
                if (k.pageUpKey.wasPressedThisFrame) move -= viewH * 0.9f;
                if (k.pageDownKey.wasPressedThisFrame || k.spaceKey.wasPressedThisFrame) move += viewH * 0.9f;
                if (k.homeKey.wasPressedThisFrame) move -= 1e6f;
                if (k.endKey.wasPressedThisFrame) move += 1e6f;
            }
            if (pad != null)
            {
                if (pad.buttonEast.wasPressedThisFrame || pad.startButton.wasPressedThisFrame) { Close(); return; }
                float y = pad.leftStick.y.ReadValue() + pad.rightStick.y.ReadValue();
                if (pad.dpad.up.isPressed) y += 1f;
                if (pad.dpad.down.isPressed) y -= 1f;
                y = Mathf.Clamp(y, -1f, 1f);
                if (Mathf.Abs(y) > 0.2f) move -= y * 900f * s * dt;
                // (the shoulder buttons a page at a time)
                if (pad.leftShoulder.wasPressedThisFrame) move -= viewH * 0.9f;
                if (pad.rightShoulder.wasPressedThisFrame) move += viewH * 0.9f;
            }
            var mouse = Mouse.current;
            if (mouse != null)
            {
                // (a notch is 120 on Windows, less in a browser: three rows a notch, either way)
                float wheel = mouse.scroll.ReadValue().y;
                if (Mathf.Abs(wheel) > 0.01f) move -= Mathf.Sign(wheel) * Mathf.Clamp(Mathf.Abs(wheel) / 120f, 1f, 4f) * row * 3f;
            }
            ScrollBy(move);
        }

        /// <summary>Scroll the list by `px` (down for more than 0), kept to the list's length.</summary>
        public void ScrollBy(float px) => scroll = Mathf.Clamp(scroll + px, 0f, ScrollRoom);

        // ------------------------------------------------------------ drawing

        static string Hex(Color c) => ColorUtility.ToHtmlStringRGB(c);

        void OnGUI()
        {
            if (!IsOpen) return;
            GUI.depth = -100;   // over the HUD panels
            float s = Hud.S;
            float pad = 18f * s;
            Hud.Fill(new Rect(0, 0, Screen.width, Screen.height), new Color(0f, 0.01f, 0.03f, 0.55f));
            float w = Mathf.Min(960f * s, Screen.width - 32f);
            float h = Mathf.Min(Screen.height - 32f, Screen.height * 0.94f);
            var panel = new Rect((Screen.width - w) * 0.5f, (Screen.height - h) * 0.5f, w, h);
            Hud.Fill(panel, new Color(0.03f, 0.05f, 0.1f, 0.96f));
            Hud.Outline(panel, Mathf.Max(1f, 2f * s), new Color(1f, 0.72f, 0.3f, 0.8f));
            float y = panel.y + pad;
            GUI.Label(new Rect(panel.x, y, w, 34f * s), "ORDERS", Hud.Text(26, true, TextAnchor.MiddleCenter));
            y += 38f * s;
            // how to give them: typed, spoken, and the wingman's
            var note = new GUIStyle(Hud.Text(14)) { wordWrap = true };
            string notes = $"{how}\nTo the crew, start with a station, an officer's name or \"Bridge\": each order goes to the station that does it. " +
                           $"<color=#9aa4b0>{wingmanNote}</color>";
            float nh = note.CalcHeight(new GUIContent(notes), w - pad * 2f);
            GUI.Label(new Rect(panel.x + pad, y, w - pad * 2f, nh), notes, note);
            y += nh + 8f * s;
            float footH = 24f * s;
            var view = new Rect(panel.x + pad, y, w - pad * 2f, panel.yMax - pad - footH - y);
            viewH = view.height;

            // the list, scrolled, in a group that clips it
            float headH = 30f * s, rowH = 22f * s, gapH = 10f * s;
            var head = Hud.Text(17, false, TextAnchor.MiddleLeft);
            var say = Hud.Text(15, false, TextAnchor.MiddleLeft);
            float sayW = view.width * 0.42f;
            GUI.BeginGroup(view);
            float cy = -scroll;
            foreach (var sec in sections)
            {
                if (cy + headH > 0f && cy < view.height)
                {
                    Hud.Fill(new Rect(0f, cy + 2f * s, view.width, headH - 4f * s), new Color(1f, 1f, 1f, 0.06f));
                    GUI.Label(new Rect(6f * s, cy, view.width - 12f * s, headH),
                              $"<b><color=#{Hex(sec.colour)}>{sec.title}</color></b>   {sec.who}   <color=#9aa4b0>call: {sec.calls}</color>", head);
                }
                cy += headH;
                foreach (var r in sec.rows)
                {
                    if (cy + rowH > 0f && cy < view.height)
                    {
                        GUI.Label(new Rect(18f * s, cy, sayW - 18f * s, rowH), r.say, say);
                        GUI.Label(new Rect(sayW, cy, view.width - sayW, rowH), $"<color=#bfe6ff>\"{r.example}\"</color>", say);
                    }
                    cy += rowH;
                }
                cy += gapH;
            }
            GUI.EndGroup();
            contentH = cy + scroll;
            scroll = Mathf.Clamp(scroll, 0f, ScrollRoom);

            // the scroll bar
            if (ScrollRoom > 0f)
            {
                var track = new Rect(view.xMax + pad * 0.3f, view.y, Mathf.Max(3f, 4f * s), view.height);
                Hud.Fill(track, new Color(1f, 1f, 1f, 0.08f));
                float th = Mathf.Max(20f * s, view.height * view.height / contentH);
                float ty = view.y + (view.height - th) * (scroll / ScrollRoom);
                Hud.Fill(new Rect(track.x, ty, track.width, th), new Color(1f, 0.72f, 0.3f, 0.8f));
            }

            bool usingPad = PadSupport.UsingPad && Gamepad.current != null;
            string hint = usingPad ? "Sticks or D-pad scroll   LB / RB a page   B close"
                                   : "Wheel, Up / Down or W / S scroll   Page Up / Down a page   Esc or F1 close";
            GUI.Label(new Rect(panel.x, panel.yMax - pad - footH, w, footH), hint, Hud.Text(13, false, TextAnchor.MiddleCenter));
        }
    }
}
