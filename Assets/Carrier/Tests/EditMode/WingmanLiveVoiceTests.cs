using CarrierGame.Demo;
using CarrierGame.Voice;
using NUnit.Framework;
using UnityEngine;

namespace CarrierGame.Tests
{
    /// <summary>The live voice (Flite, for lines with no stock clip): a sentence comes out as
    /// speech of a sensible length, with the radio's sound on it for the wingman and the
    /// intercom's for an officer, and what's written for reading is made speakable first.</summary>
    public class WingmanLiveVoiceTests
    {
        static bool Desktop => Application.platform == RuntimePlatform.WindowsEditor || Application.platform == RuntimePlatform.LinuxEditor;

        static void AssertSpeech(float[] samples, int rate, float from, float to)
        {
            Assert.That(samples, Is.Not.Null, "the speech engine (Plugins/x86_64) is there");
            Assert.That(rate, Is.EqualTo(16000));
            float seconds = samples.Length / (float)rate;
            Assert.That(seconds, Is.InRange(from, to), "about two seconds of speech");
            double sum = 0;
            float peak = 0f;
            foreach (var v in samples) { sum += v * v; peak = Mathf.Max(peak, Mathf.Abs(v)); }
            Assert.That(System.Math.Sqrt(sum / samples.Length), Is.GreaterThan(0.05), "not silence");
            Assert.That(peak, Is.LessThanOrEqualTo(1f), "no clipping past full scale");
        }

        [Test]
        public void ASentenceComesOutAsSpeech()
        {
            var samples = SpeechQueue.SpeakNow("wingman:Fang", "Transferred 500 credits to Ann.", out int rate);
            if (!Desktop) Assert.Ignore("the live voice is built for Windows and Linux");
            AssertSpeech(samples, rate, 1.2f, 5f);
        }

        [Test]
        public void AnOfficerSpeaksInHerOwnVoice()
        {
            if (!Desktop) Assert.Ignore("the live voice is built for Windows and Linux");
            var wing = SpeechQueue.SpeakNow("wingman", "Course laid in for Gilgal, 34 t aboard.", out int r1);
            var reyes = SpeechQueue.SpeakNow("reyes", "Course laid in for Gilgal, 34 t aboard.", out int r2);
            AssertSpeech(reyes, r2, 1.2f, 6f);
            Assert.That(reyes.Length, Is.Not.EqualTo(wing.Length), "not the wingman's voice");
        }

        [Test]
        public void WhatsWrittenForReadingIsMadeSpeakable()
        {
            Assert.That(SpeechQueue.Speakable("taking 34 t of ore; 1,200 cr left."), Is.EqualTo("taking 34 tonnes of ore, 1200 credits left."));
            Assert.That(SpeechQueue.Speakable("hull 62%"), Is.EqualTo("hull 62 percent"));
            Assert.That(SpeechQueue.Speakable("3.4 km off"), Is.EqualTo("3.4 kilometres off"));
            Assert.That(SpeechQueue.Speakable("12,345,678 cr"), Is.EqualTo("12345678 credits"), "millions too");
            Assert.That(WingmanVoice.ForReading("orders: follow me / follow <name>, hold"), Is.True, "help: read, not heard");
            Assert.That(WingmanVoice.ForReading("transferred 500 cr to Ann; 1,200 cr left."), Is.False);
        }

        [Test]
        public void TheRadioSoundAddsTheSquelchesAndKeepsTheLevel()
        {
            var pcm = new short[16000];
            for (int i = 0; i < pcm.Length; i++) pcm[i] = (short)(8000 * Mathf.Sin(i * 2f * Mathf.PI * 800f / 16000f));
            var o = SpeechQueue.Radio(pcm, 16000);
            Assert.That(o.Length, Is.EqualTo(16000 + 1120 + 800), "70 ms of squelch before, 50 ms after");
            float peak = 0f;
            foreach (var v in o) peak = Mathf.Max(peak, Mathf.Abs(v));
            Assert.That(peak, Is.InRange(0.5f, 0.91f));
        }

        [Test]
        public void TheIntercomSoundAddsTheChimeAndKeepsTheLevel()
        {
            var pcm = new short[16000];
            for (int i = 0; i < pcm.Length; i++) pcm[i] = (short)(8000 * Mathf.Sin(i * 2f * Mathf.PI * 800f / 16000f));
            var o = SpeechQueue.Intercom(pcm, 16000);
            Assert.That(o.Length, Is.EqualTo(800 * 2 + 480 + 16000 + 640), "two 50 ms notes and 30 ms before, 40 ms after");
            float chime = 0f, voice = 0f;
            for (int i = 0; i < 1600; i++) chime = Mathf.Max(chime, Mathf.Abs(o[i]));
            for (int i = 2080; i < o.Length; i++) voice = Mathf.Max(voice, Mathf.Abs(o[i]));
            Assert.That(chime, Is.InRange(0.1f, 0.2f), "a light chime");
            Assert.That(voice, Is.InRange(0.5f, 0.86f), "the voice at the stock clips' level");
        }
    }
}
