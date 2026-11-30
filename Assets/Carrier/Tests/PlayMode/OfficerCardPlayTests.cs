using System.Collections;
using CarrierGame.Demo;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace CarrierGame.Tests
{
    /// <summary>A bridge officer's card in play: it shows with her line typed out and her mouth
    /// moving, and fades after; cards take turns, and her next line keeps her card up.</summary>
    public class OfficerCardPlayTests
    {
        GameObject go;

        [TearDown]
        public void TearDown()
        {
            if (go != null) Object.Destroy(go);
        }

        [UnityTest]
        public IEnumerator ACardShowsAndFades()
        {
            if (OfficerCard.Instance == null) Assert.That(OfficerCard.Show(Station.Helm, "Aye."), Is.False, "no HUD, no card");
            go = new GameObject("officer card test");
            var card = go.AddComponent<OfficerCard>();
            yield return null;
            Assert.That(OfficerCard.Show(Station.Helm, "Aye. Course laid in for Gilgal.", Mood.Smile), Is.True);
            Assert.That(card.Showing, Is.SameAs(Officer.For(Station.Helm)));
            Assert.That(card.Text, Is.EqualTo("Aye. Course laid in for Gilgal."));
            Assert.That(card.Shown.Count, Is.EqualTo(1));
            // her line typed out as she says it, her mouth moving and her smile growing
            float until = Time.time + 2f;
            bool talked = false;
            while (Time.time < until && card.TextShown.Length < card.Text.Length)
            {
                if (card.Face.Shown == Mood.Talk) talked = true;
                yield return null;
            }
            Assert.That(card.TextShown, Is.EqualTo(card.Text), "typed out");
            Assert.That(card.Alpha, Is.EqualTo(1f).Within(0.01f), "fully shown");
            yield return new WaitForSeconds(0.5f);
            Assert.That(card.Face.Face, Is.EqualTo(Mood.Smile), "smiling");
            Assert.That(card.Face.Level, Is.GreaterThan(1f));
            Assert.That(talked, Is.True, "mouthing the line");
            // then it fades, a few seconds after
            until = Time.time + OfficerCard.Hold + OfficerCard.FadeOut + 2f;
            bool faded = false;
            while (Time.time < until && card.Showing != null)
            {
                if (card.Alpha > 0f && card.Alpha < 0.99f) faded = true;
                yield return null;
            }
            Assert.That(card.Showing, Is.Null, "gone");
            Assert.That(card.Alpha, Is.EqualTo(0f));
            Assert.That(faded, Is.True, "faded out, not cut");
        }

        [UnityTest]
        public IEnumerator CardsTakeTurns()
        {
            go = new GameObject("officer card test");
            var card = go.AddComponent<OfficerCard>();
            yield return null;
            OfficerCard.Show(Station.Helm, "Aye.", Mood.Neutral);
            OfficerCard.Show(Station.Tactical, "Missiles away.", Mood.Determined);
            Assert.That(card.Showing.station, Is.EqualTo(Station.Helm), "the first first");
            Assert.That(card.Waiting, Is.EqualTo(1), "the next waits");
            float until = Time.time + 3f;
            while (Time.time < until && card.Showing != null && card.Showing.station == Station.Helm) yield return null;
            Assert.That(card.Showing, Is.Not.Null);
            Assert.That(card.Showing.station, Is.EqualTo(Station.Tactical), "then hers, soon after");
            Assert.That(card.Waiting, Is.EqualTo(0));
            yield return new WaitForSeconds(0.4f);   // (her card faded in)

            // her next line, straight after: her card stays up
            OfficerCard.Show(Station.Tactical, "Target destroyed.", Mood.Smile);
            until = Time.time + 3f;
            float lowest = 1f;
            while (Time.time < until && card.Text != "Target destroyed.")
            {
                if (card.Showing != null) lowest = Mathf.Min(lowest, card.Alpha);
                yield return null;
            }
            Assert.That(card.Text, Is.EqualTo("Target destroyed."));
            Assert.That(card.Showing.station, Is.EqualTo(Station.Tactical));
            Assert.That(lowest, Is.GreaterThan(0.5f), "kept up between her lines");

            OfficerCard.Clear();
            Assert.That(card.Showing, Is.Null);
        }

        [UnityTest]
        public IEnumerator HerVoicesLengthSetsTheTyping()
        {
            go = new GameObject("officer card test");
            var card = go.AddComponent<OfficerCard>();
            yield return null;
            OfficerCard.Show(Station.Ops, "Scan complete.", Mood.Neutral, 2f);
            yield return new WaitForSeconds(0.8f);
            Assert.That(card.TextShown.Length, Is.LessThan(card.Text.Length), "still being said after 0.8 s of 2");
            Assert.That(card.TextShown.Length, Is.GreaterThan(0));
            yield return new WaitForSeconds(1.5f);
            Assert.That(card.TextShown, Is.EqualTo(card.Text), "said by 2 s");
        }
    }
}
