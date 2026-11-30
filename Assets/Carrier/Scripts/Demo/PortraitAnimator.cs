using System;
using UnityEngine;

namespace CarrierGame.Demo
{
    /// <summary>
    /// A living portrait's face, shared by the captain's (CaptainPortrait) and the bridge
    /// officers' (OfficerCard). Each expression has steps (a hint of it, clearly it, all of it): a
    /// new one grows through them, and on the way to another the face relaxes back down through
    /// the steps of the one it is leaving (quicker for a sudden shock), each step blended into the
    /// next. Over it run the blinks (eyelids half, then closed, then open; now and then twice) and
    /// the words (the lips parting and opening through two steps). Drawn, the head breathes and
    /// sways a little, and jolts when shaken.
    ///
    /// The owner says what mood to show (Animate, each frame), how long to mouth words (TalkUntil)
    /// and how hard the picture is shaken (DrawFace); the pictures come from the function it is
    /// made with (a mood and a step to a picture; 0 is the calm face).
    /// </summary>
    public class PortraitAnimator
    {
        readonly Func<Mood, int> steps;
        readonly Func<Mood, int, Texture2D> picture;

        // the expression on screen and how far into it (0 calm to its last step), and the blink
        // and talk tracks over it (0 none, 1 half, 2 full)
        Mood face = Mood.Neutral;
        float level;
        float blink, talk, blinkStart = -100f, talkTarget, nextMouth, nextBlink, swayPhase;

        /// <summary>The expression showing, and how strongly (0 to its last step).</summary>
        public Mood Face => face;
        public float Level => level;
        /// <summary>The picture on screen this moment (a blink or a word included).</summary>
        public Mood Shown { get; private set; } = Mood.Neutral;
        /// <summary>The mouth moves until this time (Time.time).</summary>
        public float TalkUntil = -1f;

        /// <summary>A face whose moods have `steps` steps each, and whose pictures `picture` gives
        /// (null where there are none).</summary>
        public PortraitAnimator(Func<Mood, int> steps, Func<Mood, int, Texture2D> picture)
        {
            this.steps = steps;
            this.picture = picture;
        }

        /// <summary>Start the blinks and the sway at a moment of their own (so two portraits don't
        /// blink together).</summary>
        public void Begin()
        {
            nextBlink = Time.time + UnityEngine.Random.Range(1.5f, 4f);
            swayPhase = UnityEngine.Random.Range(0f, 10f);
        }

        /// <summary>Back to the calm face at once, with nothing being said (a new face on the card).</summary>
        public void Reset()
        {
            face = Mood.Neutral;
            level = 0f;
            blink = talk = talkTarget = 0f;
            blinkStart = -100f;
            TalkUntil = -1f;
            Shown = Mood.Neutral;
        }

        /// <summary>Step the face toward `mood`, and run the blinks and words over it.</summary>
        public void Animate(Mood mood)
        {
            float dt = Time.deltaTime;
            // a shock comes on fast; anything else at an easy pace (steps a second)
            bool sudden = mood == Mood.Pain || mood == Mood.Alarmed;
            float rate = sudden ? 14f : 6f;
            if (face != mood && mood != Mood.Neutral && level > 0f)
                level = Mathf.MoveTowards(level, 0f, rate * 1.4f * dt);          // relax out of the old one
            else
            {
                if (level <= 0f && mood != Mood.Neutral) face = mood;
                float want = mood == Mood.Neutral ? 0f : steps(face);
                level = Mathf.MoveTowards(level, want, rate * dt);               // and into the new one
                if (level <= 0f) face = Mood.Neutral;
            }

            // blinks: eyelids half, closed, half, open, every few seconds (when the face is near rest)
            if (Time.time >= nextBlink)
            {
                if (!(face == Mood.Pain && level > 1.2f)) blinkStart = Time.time;
                nextBlink = Time.time + UnityEngine.Random.Range(2.2f, 5.5f) * (UnityEngine.Random.value < 0.15f ? 0.25f : 1f);   // now and then a double blink
            }
            float b = (Time.time - blinkStart) / 0.2f;                           // a blink takes 0.2 s
            blink = b < 0f || b > 1f ? 0f : 2f * (1f - Mathf.Abs(b * 2f - 1f));
            blink = Mathf.Min(2f, blink * 1.25f);

            bool mouthBusy = level > 1.2f && (face == Mood.Alarmed || face == Mood.Pain || face == Mood.Awe);
            if (Time.time < TalkUntil && !mouthBusy)
            {
                if (Time.time >= nextMouth)
                {
                    talkTarget = talkTarget > 0.5f ? UnityEngine.Random.Range(0f, 0.4f) : UnityEngine.Random.Range(1.2f, 2f);
                    nextMouth = Time.time + UnityEngine.Random.Range(0.07f, 0.14f);
                }
            }
            else talkTarget = 0f;
            talk = Mathf.MoveTowards(talk, talkTarget, 16f * dt);

            Shown = blink > 1f ? Mood.Blink : talk > 1f ? Mood.Talk : level > 0.5f ? face : Mood.Neutral;
        }

        // ------------------------------------------------------------------ drawing

        static Texture2D scan;

        /// <summary>Draw part of a picture (`band`, 0 to 1 from the top left) over the same part
        /// of what is there, `alpha` of the way.</summary>
        public static void LayerBand(Rect pic, Texture2D tex, Rect band, float alpha)
        {
            if (tex == null || alpha <= 0.002f) return;
            var old = GUI.color;
            GUI.color = new Color(old.r, old.g, old.b, old.a * Mathf.Clamp01(alpha));
            var at = new Rect(pic.x + band.x * pic.width, pic.y + band.y * pic.height, band.width * pic.width, band.height * pic.height);
            GUI.DrawTextureWithTexCoords(at, tex, new Rect(band.x, 1f - band.y - band.height, band.width, band.height));
            GUI.color = old;
        }

        /// <summary>Draw a picture over what is there, `alpha` of the way.</summary>
        public static void Layer(Rect pic, Texture2D tex, float alpha)
        {
            if (tex == null || alpha <= 0.002f) return;
            var old = GUI.color;
            GUI.color = new Color(old.r, old.g, old.b, old.a * Mathf.Clamp01(alpha));
            GUI.DrawTexture(pic, tex, ScaleMode.ScaleAndCrop);
            GUI.color = old;
        }

        /// <summary>Draw the face in `r` (GUI coordinates): breathing, swaying, jolted by `shake`
        /// (0 to 1), the expression at its step blended into the next, and the blink and the
        /// words over it (over the whole face near rest; over just `eyes` and `mouth`, 0 to 1
        /// from the top left, over a stronger expression, which stays as it is). It is drawn in
        /// GUI.color's alpha (a card fading out).</summary>
        public void DrawFace(Rect r, Rect eyes, Rect mouth, float shake)
        {
            float s = Hud.S;
            GUI.BeginGroup(r);
            // breathing, a slow sway of the head, and a jolt when hit
            float t = Time.time;
            float breath = Mathf.Sin(t * Mathf.PI * 2f / 4.3f);
            float zoom = 1.045f + 0.01f * breath;
            float sway = t + swayPhase;
            Vector2 drift = new Vector2(Mathf.Sin(sway * 0.83f) * 1.6f, Mathf.Sin(sway * 0.61f + 1f) * 1.1f - 1.4f * breath) * s;
            Vector2 jolt = shake > 0f ? new Vector2(Mathf.Sin(t * 91f), Mathf.Cos(t * 77f)) * (7f * s * shake) : Vector2.zero;
            float w = r.width * zoom, h = r.height * zoom;
            var pic = new Rect((r.width - w) * 0.5f + drift.x + jolt.x, (r.height - h) * 0.5f + drift.y + jolt.y, w, h);
            var matrix = GUI.matrix;
            GUIUtility.RotateAroundPivot(Mathf.Sin(sway * 0.47f) * 0.6f + (shake > 0f ? Mathf.Sin(t * 60f) * 1.5f * shake : 0f),
                                         new Vector2(r.width * 0.5f, r.height * 0.8f));
            // the expression: the step it is at, blended into the next one up
            int i = Mathf.FloorToInt(level);
            float f = level - i;
            var at = picture(face, i);
            if (at != null) GUI.DrawTexture(pic, at, ScaleMode.ScaleAndCrop);
            if (f > 0.002f) Layer(pic, picture(face, i + 1), f);
            // eyelids and words over it (half, then full): the whole face when it is near rest,
            // just the eyes or the mouth over a stronger expression (which stays as it is)
            bool whole = level <= 1.2f;
            if (blink > 0f)
            {
                var half = picture(Mood.Blink, 1);
                var shut = picture(Mood.Blink, 2);
                if (whole) { Layer(pic, half, Mathf.Min(1f, blink)); Layer(pic, shut, blink - 1f); }
                else { LayerBand(pic, half, eyes, Mathf.Min(1f, blink)); LayerBand(pic, shut, eyes, blink - 1f); }
            }
            if (talk > 0f)
            {
                var part = picture(Mood.Talk, 1);
                var open = picture(Mood.Talk, 2);
                if (whole && blink <= 0f) { Layer(pic, part, Mathf.Min(1f, talk)); Layer(pic, open, talk - 1f); }
                else { LayerBand(pic, part, mouth, Mathf.Min(1f, talk)); LayerBand(pic, open, mouth, talk - 1f); }
            }
            GUI.matrix = matrix;
            GUI.EndGroup();
        }

        /// <summary>The look of a comms screen over `r`: scan lines rolling slowly down.</summary>
        public static void ScanLines(Rect r)
        {
            float s = Hud.S;
            if (scan == null)
            {
                scan = new Texture2D(1, 4) { wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Point };
                scan.SetPixels(new[] { new Color(0, 0, 0, 0.22f), Color.clear, Color.clear, new Color(1, 1, 1, 0.03f) });
                scan.Apply();
            }
            GUI.DrawTextureWithTexCoords(r, scan, new Rect(0f, Time.time * 0.6f, 1f, r.height / (3f * s)));
        }
    }
}
