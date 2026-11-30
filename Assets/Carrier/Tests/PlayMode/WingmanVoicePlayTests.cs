using System.Collections;
using CarrierGame.Demo;
using CarrierGame.Voice;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace CarrierGame.Tests
{
    /// <summary>The wingman's voice in play, through the shared speech queue: a stock line is
    /// played from its clip, lines wait their turn, and the voice turned off says nothing.</summary>
    public class WingmanVoicePlayTests
    {
        GameObject go;
        bool was;

        [SetUp] public void SetUp() { was = WingmanVoice.Enabled; WingmanVoice.Enabled = true; }

        [TearDown]
        public void TearDown()
        {
            WingmanVoice.Enabled = was;
            if (go != null) Object.Destroy(go);
        }

        [UnityTest]
        public IEnumerator AStockLineIsPlayedFromItsClipAndTheNextWaits()
        {
            go = new GameObject("voice test");
            var v = go.AddComponent<SpeechQueue>();
            v.Add("wingman:Wingman", "holding position.");
            v.Add("wingman:Wingman", "docking.");
            yield return null;
            Assert.That(v.StockSpoken, Is.EqualTo(1), "the first at once");
            Assert.That(v.NowLine, Is.EqualTo("holding position."));
            Assert.That(v.NowSpeaker, Is.EqualTo("wingman:Wingman"));
            var src = go.GetComponent<AudioSource>();
            Assert.That(src.clip, Is.Not.Null);
            // (the second once the first is over; it's short)
            float until = Time.realtimeSinceStartup + 6f;
            while (v.StockSpoken < 2 && Time.realtimeSinceStartup < until) yield return null;
            Assert.That(v.StockSpoken, Is.EqualTo(2), "then the next");
            v.Hush();
            WingmanVoice.Enabled = false;
            v.Add("wingman:Wingman", "holding position.");
            yield return null;
            Assert.That(v.StockSpoken, Is.EqualTo(2), "off: nothing said");
        }

        [UnityTest]
        public IEnumerator ALineWithNoClipIsSpokenLiveInItsTurn()
        {
            go = new GameObject("voice test");
            var v = go.AddComponent<SpeechQueue>();
            v.Add("wingman:Wingman", "holding position.");
            v.Add("wingman:Wingman", "transferred 500 cr to Ann; 1,200 cr left.");
            yield return null;
            Assert.That(v.StockSpoken, Is.EqualTo(1));
            if (!SpeechQueue.LiveAvailable || (Application.platform != RuntimePlatform.WindowsEditor && Application.platform != RuntimePlatform.LinuxEditor))
                Assert.Ignore("no live voice here");
            float until = Time.realtimeSinceStartup + 8f;
            while (v.LiveSpoken < 1 && Time.realtimeSinceStartup < until) yield return null;
            Assert.That(v.LiveSpoken, Is.EqualTo(1), "after the stock clip, the live voice");
            Assert.That(v.NowLine, Does.StartWith("transferred"));
            Assert.That(go.GetComponent<AudioSource>().clip.frequency, Is.EqualTo(16000));
        }
    }
}
