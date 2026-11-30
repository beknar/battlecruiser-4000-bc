using System.Collections;
using System.Collections.Generic;
using CarrierGame.Demo;
using CarrierGame.Voice;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace CarrierGame.Tests
{
    /// <summary>The bridge officers' voices in play: each officer's live voice makes sound
    /// through the shared queue, in her turn, saying who is speaking as she starts; an urgent
    /// line goes before those waiting; and Bridge crew voice turned off leaves the wingman's.</summary>
    public class BridgeVoicePlayTests
    {
        GameObject go;
        bool wasBridge, wasWingman;
        readonly List<(string speaker, string text)> started = new List<(string, string)>();

        void OnSpeaking(string speaker, string text) => started.Add((speaker, text));

        [SetUp]
        public void SetUp()
        {
            wasBridge = BridgeVoice.Enabled;
            wasWingman = WingmanVoice.Enabled;
            BridgeVoice.Enabled = true;
            WingmanVoice.Enabled = true;
            started.Clear();
            SpeechQueue.Speaking += OnSpeaking;
        }

        [TearDown]
        public void TearDown()
        {
            SpeechQueue.Speaking -= OnSpeaking;
            BridgeVoice.Enabled = wasBridge;
            WingmanVoice.Enabled = wasWingman;
            if (go != null) Object.Destroy(go);
        }

        static bool Desktop => Application.platform == RuntimePlatform.WindowsEditor || Application.platform == RuntimePlatform.LinuxEditor;

        [UnityTest]
        public IEnumerator EachOfficersLiveVoiceMakesSound()
        {
            if (!Desktop) Assert.Ignore("the live voice is built for Windows and Linux");
            go = new GameObject("bridge voice test");
            var q = go.AddComponent<SpeechQueue>();
            var src = go.GetComponent<AudioSource>();
            int n = 0;
            foreach (var slug in Speakers.Officers)
            {
                // (numbers: never a stock line, so the live voice says it)
                q.Add(slug, $"Station report {n + 2}: all 34 systems green.");
                float until = Time.realtimeSinceStartup + 10f;
                while (q.LiveSpoken <= n && Time.realtimeSinceStartup < until) yield return null;
                if (!SpeechQueue.LiveAvailable) Assert.Ignore("no live voice here (the library didn't start)");
                Assert.That(q.LiveSpoken, Is.EqualTo(n + 1), $"{slug} spoke");
                Assert.That(q.NowSpeaker, Is.EqualTo(slug));
                Assert.That(SpeechQueue.IsSpeaking(slug) || SpeechQueue.Instance != q, Is.True);
                var clip = src.clip;
                Assert.That(clip, Is.Not.Null, slug);
                Assert.That(clip.frequency, Is.EqualTo(16000), slug);
                Assert.That(clip.length, Is.InRange(1.2f, 8f), $"{slug}: a sentence's length");
                var data = new float[clip.samples];
                clip.GetData(data, 0);
                double sum = 0;
                // (after the intercom's chime: her voice)
                int from = 16000 * 13 / 100;
                for (int i = from; i < data.Length; i++) sum += data[i] * data[i];
                Assert.That(System.Math.Sqrt(sum / (data.Length - from)), Is.GreaterThan(0.05), $"{slug}: speech, not silence");
                Assert.That(src.isPlaying, Is.True, $"{slug}: playing");
                Debug.Log($"[Voice] {slug}: {SpeechQueue.LiveVoiceOf(slug)}, {clip.length:0.00} s");
                q.Hush();
                n++;
            }
            Assert.That(started.Count, Is.EqualTo(5), "each said who was speaking as she started");
            Assert.That(started[0].speaker, Is.EqualTo("reyes"));
        }

        [UnityTest]
        public IEnumerator AnUrgentLineGoesFirstAndTheBridgeCanBeHushed()
        {
            if (!Desktop) Assert.Ignore("the live voice is built for Windows and Linux");
            go = new GameObject("bridge voice test");
            var q = go.AddComponent<SpeechQueue>();
            // (the first starts at once; then two wait, the urgent one put before the other)
            q.Add("wingman:Wingman", "holding position.");
            yield return null;
            q.Add("zhao", "Wing launched, 6 fighters.");
            q.Add("haddad", "Missile inbound, 2 kilometres.", urgent: true);
            float until = Time.realtimeSinceStartup + 12f;
            while (started.Count < 2 && Time.realtimeSinceStartup < until) yield return null;
            if (!SpeechQueue.LiveAvailable) Assert.Ignore("no live voice here");
            Assert.That(started.Count, Is.GreaterThanOrEqualTo(2));
            Assert.That(started[1].speaker, Is.EqualTo("haddad"), "the urgent line next");
            BridgeVoice.Enabled = false;
            // (turning it off hushes the game's own queue: this one, unless the game made its own)
            if (SpeechQueue.Instance != q) q.Hush(wingman: false, bridge: true);
            Assert.That(q.Waiting, Is.EqualTo(0), "the officers' lines dropped with their voice");
            q.Add("volkova", "Scan complete.");
            Assert.That(q.Waiting, Is.EqualTo(0), "off: not queued");
            q.Add("wingman:Wingman", "docking.");
            Assert.That(q.Waiting, Is.EqualTo(1), "the wingman still speaks");
        }
    }
}
