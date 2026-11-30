using System.Collections.Generic;
using UnityEngine;

namespace CarrierGame.Demo
{
    /// <summary>
    /// A bridge officer's card on the HUD, above the ship's console, while she speaks: her
    /// portrait (animated as the captain's is: she mouths the line, blinks, and smiles, is
    /// determined or is alarmed with the news), her name, rank and station, and her line typed
    /// out. It fades a few seconds after she finishes. When officers talk in turn, their cards
    /// take turns as well: a line waits until the one before it is said, and a line waiting
    /// longer than the speech queue keeps one (12 s) is dropped. Two lines in a row from the same
    /// officer keep her card up.
    ///
    /// OfficerCard.Show puts a line up (the speech queue calls it as each officer's line starts).
    /// With the pause menu's "Bridge officers: text only" the cards aren't drawn (the lines are
    /// shown as text elsewhere), though they still take their turns.
    /// </summary>
    public class OfficerCard : MonoBehaviour
    {
        public static OfficerCard Instance { get; private set; }

        /// <summary>How fast a line is typed out when the length of her voice isn't known.</summary>
        public const float LettersPerSecond = 48f;
        /// <summary>How long the card stays after she finishes, then how long it takes to fade.</summary>
        public const float Hold = 3.5f, FadeOut = 0.8f;
        // (a line waiting: the card gives way sooner, and faster)
        const float GiveWay = 0.5f, FadeQuick = 0.25f, FadeIn = 0.2f;
        /// <summary>A line not shown within this long is dropped (as the speech queue drops it).</summary>
        public const float Stale = 12f;

        struct Line
        {
            public Officer who;
            public string text;
            public Mood mood;
            public float speaking, queued;
        }

        readonly List<Line> waiting = new List<Line>();
        Line now;
        bool up;
        float cardAt, lineAt, typeRate, saidBy, fadeFrom = -1f;
        PortraitAnimator anim;
        GUIStyle wrapped;

        /// <summary>The officer whose card is up (null when none).</summary>
        public Officer Showing => up ? now.who : null;
        /// <summary>Her line on the card, all of it, and her mood.</summary>
        public string Text => up ? now.text : "";
        public Mood Mood => up ? now.mood : Mood.Neutral;
        /// <summary>How visible the card is, 0 to 1 (fading in, then out).</summary>
        public float Alpha { get; private set; }
        /// <summary>How many lines are waiting their turn.</summary>
        public int Waiting => waiting.Count;
        /// <summary>The face on the card (for the tests).</summary>
        public PortraitAnimator Face => anim;
        /// <summary>Every line put up, latest last (for the self-test): who, what, when.</summary>
        public readonly List<(Station station, string text, float at)> Shown = new List<(Station, string, float)>();

        void Awake()
        {
            Instance = this;
            anim = new PortraitAnimator(Officer.Steps, (m, k) => up && now.who != null ? now.who.Face(m, k) : null);
        }

        void Start() => anim.Begin();

        void OnDestroy() { if (Instance == this) { Instance = null; Area = Rect.zero; } }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() { Instance = null; Area = Rect.zero; }

        /// <summary>
        /// Put up the card of the officer at `station`, saying `text` with `mood` on her face
        /// (moods she has no pictures for are shown as the nearest she has). `speaking` is how
        /// long her voice takes to say it, in seconds (0 if it isn't known: the line is typed at
        /// LettersPerSecond); she mouths the words and the line is typed out for that long. If
        /// another officer's card is up, this one waits its turn. False if there is no HUD to
        /// show it on.
        /// </summary>
        public static bool Show(Station station, string text, Mood mood = Mood.Neutral, float speaking = 0f)
        {
            if (Instance == null || string.IsNullOrEmpty(text)) return false;
            Instance.Add(station, text, mood, speaking);
            return true;
        }

        /// <summary>Take every card down at once (a level ending, the crew told to belay).</summary>
        public static void Clear()
        {
            if (Instance == null) return;
            Instance.waiting.Clear();
            Instance.up = false;
            Instance.Alpha = 0f;
        }

        void Add(Station station, string text, Mood mood, float speaking)
        {
            waiting.Add(new Line { who = Officer.For(station), text = text, mood = mood, speaking = Mathf.Max(0f, speaking), queued = Time.time });
            if (!up) Next();
        }

        /// <summary>The next line waiting: on her card, kept up if it is hers already.</summary>
        void Next()
        {
            if (waiting.Count == 0) return;
            var line = waiting[0];
            waiting.RemoveAt(0);
            bool same = up && now.who == line.who;
            now = line;
            if (!same)
            {
                anim.Reset();
                cardAt = Time.time;
            }
            up = true;
            fadeFrom = -1f;
            lineAt = Time.time;
            // typed in step with her voice, when its length is known
            typeRate = line.speaking > 0.1f ? Mathf.Max(6f, line.text.Length / line.speaking) : LettersPerSecond;
            saidBy = lineAt + line.text.Length / typeRate;
            anim.TalkUntil = saidBy + 0.25f;
            Shown.Add((line.who.station, line.text, Time.time));
            if (Shown.Count > 100) Shown.RemoveAt(0);
        }

        void Update()
        {
            float t = Time.time;
            for (int i = waiting.Count - 1; i >= 0; i--)
                if (t - waiting[i].queued > Stale) waiting.RemoveAt(i);
            if (!up)
            {
                Alpha = 0f;
                if (waiting.Count > 0) Next();
                if (!up) return;
            }
            bool more = waiting.Count > 0;
            // her next line follows straight on, on the same card (back up, if it had begun to fade)
            if (more && waiting[0].who == now.who && t >= saidBy + GiveWay * 0.5f) Next();
            else if (fadeFrom < 0f && t >= saidBy + (more ? GiveWay : Hold)) fadeFrom = t;
            float fade = more ? FadeQuick : FadeOut;
            float alphaOut = fadeFrom < 0f ? 1f : 1f - (t - fadeFrom) / fade;
            if (alphaOut <= 0f)
            {
                up = false;
                Alpha = 0f;
                if (more) Next();
                if (!up) return;
                alphaOut = 1f;
            }
            Alpha = Mathf.Min(Mathf.Clamp01((t - cardAt) / FadeIn), Mathf.Clamp01(alphaOut));
            anim.Animate(Officer.Nearest(now.mood));
        }

        /// <summary>Her line as far as she has got through it.</summary>
        public string TextShown
        {
            get
            {
                if (!up) return "";
                int n = Mathf.Clamp(Mathf.CeilToInt((Time.time - lineAt) * typeRate), 0, now.text.Length);
                return now.text.Substring(0, n);
            }
        }

        /// <summary>Where the card is on screen (GUI coordinates; zero when none is drawn).</summary>
        public static Rect Area { get; private set; }

        void OnGUI()
        {
            // (over the controls box, which reaches down this far: set in every event, before the
            // early return, since Unity orders the GUI behaviours by what is set in Layout too)
            GUI.depth = -10;
            if (Event.current.type != EventType.Repaint) return;
            Area = Rect.zero;
            if (!up || Alpha <= 0.002f || !HudSettings.ShowOfficers || Hud.ReelNoShip) return;
            var who = now.who;
            float s = Hud.S, a = Alpha;
            float pad = 8f * s, portrait = 112f * s;
            // above the ship's console, as wide as it (or in its corner, if there is none)
            var console = ShipConsole.Rect;
            float w = console.width > 0f ? Mathf.Max(console.width, 380f * s) : 440f * s;
            float x = console.width > 0f ? console.x : 10f * s;
            float bottom = console.height > 0f ? console.yMin - 8f * s : Screen.height - 10f * s;
            float textX = pad + portrait + pad + 2f * s, textW = w - textX - pad;
            var body = Hud.Text(14);
            if (wrapped == null || wrapped.fontSize != body.fontSize) wrapped = new GUIStyle(body) { wordWrap = true };
            string said = TextShown;
            string quote = $"\"{said}{(said.Length < now.text.Length ? "" : "\"")}";
            float head = 20f * s + 17f * s + 4f * s;
            // (as tall as the whole line will be, so the card doesn't grow as it is typed)
            float textH = head + wrapped.CalcHeight(new GUIContent($"\"{now.text}\""), textW);
            float h = Mathf.Max(portrait, textH) + pad * 2f;
            var card = new Rect(x, bottom - h, w, h);
            Area = card;

            var old = GUI.color;
            GUI.color = new Color(1f, 1f, 1f, a);
            // (a solid backing first: the controls box may be under it, and must not show through)
            Hud.Fill(card, new Color(0.02f, 0.03f, 0.06f, 0.93f * a));
            Hud.Panel(card);
            Hud.Fill(new Rect(card.x, card.y, card.width, Mathf.Max(1f, 2f * s)), Fade(who.colour, a));

            // her portrait
            var pr = new Rect(card.x + pad, card.y + pad, portrait, portrait);
            Hud.Fill(pr, new Color(0.01f, 0.02f, 0.05f, 0.95f * a));
            if (who.Face(Mood.Neutral, 0) != null) anim.DrawFace(pr, who.eyes, who.mouth, 0f);
            else GUI.Label(pr, "<color=#6a7a8a>NO SIGNAL</color>", Hud.Text(12, true, TextAnchor.MiddleCenter));
            PortraitAnimator.ScanLines(pr);
            Hud.Outline(pr, Mathf.Max(1f, 2f * s), Fade(who.colour, a));

            // who she is, and what she says
            string hex = ColorUtility.ToHtmlStringRGB(who.colour);
            float tx = card.x + textX, ty = card.y + pad;
            GUI.Label(new Rect(tx, ty, textW, 20f * s), $"<b><color=#{hex}>{who.name.ToUpperInvariant()}</color></b>", Hud.Text(15));
            ty += 20f * s;
            GUI.Label(new Rect(tx, ty, textW, 17f * s), $"<color=#8a95a3>{who.rank} · {who.StationName}</color>", Hud.Text(12));
            ty += 17f * s + 4f * s;
            GUI.Label(new Rect(tx, ty, textW, card.yMax - ty - pad), quote, wrapped);
            GUI.color = old;
        }

        static Color Fade(Color c, float a) => new Color(c.r, c.g, c.b, c.a * a);
    }
}
