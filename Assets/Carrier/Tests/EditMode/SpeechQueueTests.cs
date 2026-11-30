using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using CarrierGame.Voice;
using NUnit.Framework;
using UnityEngine;

namespace CarrierGame.Tests
{
    /// <summary>The shared speech queue: the order lines are said in (urgent ones first, else as
    /// they came), old lines dropped, speakers known by their names, and every speaker (the
    /// wingman and each bridge officer) with a voice of her own, live and stock.</summary>
    public class SpeechQueueTests
    {
        static SpeechQueue.Line L(string speaker, string text, float at, bool urgent = false) =>
            new SpeechQueue.Line { speaker = speaker, text = text, at = at, urgent = urgent };

        [Test]
        public void LinesAreSaidInTurnAndUrgentOnesFirst()
        {
            var q = new SpeechQueue.Lines();
            q.Add(L("wingman:Fang", "one", 0f));
            q.Add(L("reyes", "two", 1f));
            q.Add(L("haddad", "missile inbound", 2f, urgent: true));
            q.Add(L("zhao", "three", 3f));
            q.Add(L("volkova", "shields down", 4f, urgent: true));
            Assert.That(q.Count, Is.EqualTo(5));
            Assert.That(Enumerable.Range(0, 5).Select(_ => q.Take().text).ToArray(),
                        Is.EqualTo(new[] { "missile inbound", "shields down", "one", "two", "three" }),
                        "the urgent ones at the front, in the order they came; then the rest as they came");
            Assert.That(q.Take(), Is.Null);
            Assert.That(q.Peek(), Is.Null);
        }

        [Test]
        public void ALineWaitingMoreThanTwelveSecondsIsDropped()
        {
            var q = new SpeechQueue.Lines();
            q.Add(L("reyes", "old", 0f));
            q.Add(L("haddad", "old but urgent", 1f, urgent: true));
            q.Add(L("zhao", "new", 10f));
            Assert.That(q.DropOld(12f), Is.Empty, "12 s is still in time");
            var gone = q.DropOld(13.5f);
            Assert.That(gone.Select(l => l.text).ToArray(), Is.EquivalentTo(new[] { "old", "old but urgent" }));
            Assert.That(q.Count, Is.EqualTo(1));
            Assert.That(q.Peek().text, Is.EqualTo("new"));
            Assert.That(SpeechQueue.MaxWait, Is.EqualTo(12f));
        }

        [Test]
        public void HushingOneKindLeavesTheOther()
        {
            var q = new SpeechQueue.Lines();
            q.Add(L("wingman:Fang", "holding", 0f));
            q.Add(L("reyes", "aye", 0f));
            q.Add(L("kahale", "message passed", 0f));
            var gone = q.Remove(l => Speakers.Id(l.speaker) != Speakers.Wingman);
            Assert.That(gone.Count, Is.EqualTo(2));
            Assert.That(q.Peek().speaker, Is.EqualTo("wingman:Fang"));
        }

        [Test]
        public void SpeakersAreKnownByTheirNames()
        {
            Assert.That(Speakers.Id("wingman:Fang Hunter"), Is.EqualTo("wingman"));
            Assert.That(Speakers.Id("Wingman"), Is.EqualTo("wingman"));
            Assert.That(Speakers.Id(" Reyes "), Is.EqualTo("reyes"));
            Assert.That(Speakers.IsOfficer("haddad"), Is.True);
            Assert.That(Speakers.IsOfficer("wingman:Fang"), Is.False);
            Assert.That(Speakers.For("wingman:Fang").sound, Is.EqualTo("radio"));
            Assert.That(Speakers.For("volkova").sound, Is.EqualTo("intercom"));
            Assert.That(Speakers.For("nobody"), Is.Null);
        }

        static string Root => Path.GetDirectoryName(Application.dataPath);

        [Test]
        public void EverySpeakerHasAVoice()
        {
            var ids = new[] { Speakers.Wingman }.Concat(Speakers.Officers).ToArray();
            Assert.That(Speakers.Officers, Is.EqualTo(new[] { "reyes", "haddad", "zhao", "volkova", "kahale" }), "the roster's slugs, in its order");
            Assert.That(Speakers.All.Keys, Is.EquivalentTo(ids), "speakers.json has the wingman and the five officers, no one else");
            string piperLicence = File.ReadAllText(Path.Combine(Root, "Tools", "Voice", "THIRD_PARTY_PIPER.txt"));
            foreach (var id in ids)
            {
                var v = Speakers.For(id);
                Assert.That(v, Is.Not.Null, id);
                Assert.That(v.flite, Is.Not.Empty, $"{id}: a live voice");
                Assert.That(v.pitch, Is.InRange(0.8f, 1.2f), $"{id}: pitch");
                Assert.That(v.pace, Is.InRange(0.8f, 1.2f), $"{id}: pace");
                Assert.That(v.webPitch, Is.InRange(0.7f, 1.3f), $"{id}: the browser's pitch");
                Assert.That(v.webRate, Is.InRange(0.8f, 1.3f), $"{id}: the browser's rate");
                Assert.That(v.length, Is.InRange(0.8f, 1.2f), $"{id}: Piper's length_scale");
                // (Piper's voices: only those free to ship, each with its model card kept and its credit given)
                Assert.That(v.piper, Does.Not.Contain("lessac"), $"{id}: never lessac (non-commercial)");
                Assert.That(File.Exists(Path.Combine(Root, "Tools", "Voice", $"piper_{v.piper}_MODEL_CARD.md")), Is.True, $"{id}: {v.piper}'s model card is kept");
                Assert.That(piperLicence, Does.Contain(v.piper), $"{id}: {v.piper} is credited in THIRD_PARTY_PIPER.txt");
                string card = File.ReadAllText(Path.Combine(Root, "Tools", "Voice", $"piper_{v.piper}_MODEL_CARD.md"));
                Assert.That(Regex.IsMatch(card, @"License:\s*(public domain|CC0|CC BY 4\.0|https://creativecommons\.org/licenses/by/4\.0/)", RegexOptions.IgnoreCase), Is.True,
                            $"{id}: {v.piper} is public domain or CC BY");
            }
            foreach (var id in Speakers.Officers)
            {
                var v = Speakers.For(id);
                Assert.That(v.sound, Is.EqualTo("intercom"), $"{id}: on the bridge, over the intercom");
                Assert.That(v.web, Is.EqualTo("female"), id);
                Assert.That(v.folder, Is.EqualTo(BridgeVoice.Folder + "/" + id), id);
                Assert.That(v.flite, Is.Not.EqualTo("kal16"), $"{id}: not the wingman's (male) voice");
                if (v.flite != "slt")
                    Assert.That(Speakers.IsVoiceFile(Path.Combine(Root, "Tools", "Voice", "flite", "voices", v.flite + ".flitevox")), Is.True,
                                $"{id}: {v.flite}.flitevox is in Tools/Voice/flite/voices (git lfs pull, if it's only a pointer)");
            }
            Assert.That(Speakers.Officers.Select(id => Speakers.For(id).flite).Distinct().Count(), Is.EqualTo(5), "a live voice each");
            Assert.That(Speakers.Officers.Select(id => Speakers.For(id).piper).Distinct().Count(), Is.EqualTo(5), "a stock voice each");
            Assert.That(Speakers.Officers.Select(id => Speakers.For(id).pitch).Distinct().Count(), Is.EqualTo(5),
                        "a pitch each (so that, sharing slt without the voice files, they still sound apart)");
            Assert.That(Speakers.Officers.Select(id => Speakers.For(id).webPitch).Distinct().Count(), Is.EqualTo(5), "a browser pitch each");
            Assert.That(Speakers.For("wingman").folder, Is.EqualTo(Demo.WingmanVoice.Folder));
        }

        [Test]
        public void TheEditorFindsTheOfficersVoiceFiles()
        {
            string dir = Speakers.FindVoices(Application.dataPath, true);
            if (dir == null) Assert.Ignore("no .flitevox voices in Tools/Voice/flite/voices (or only Git LFS's pointers: git lfs pull)");
            foreach (var id in Speakers.Officers)
            {
                string f = Speakers.FliteVoice(Speakers.For(id));
                Assert.That(f == "slt" || f.EndsWith(".flitevox"), Is.True, $"{id}: {f}");
            }
            Assert.That(Speakers.Officers.Select(id => Speakers.FliteVoice(Speakers.For(id))).Distinct().Count(), Is.EqualTo(5), "a voice each");
            Assert.That(Speakers.FliteVoice(Speakers.For("wingman")), Is.EqualTo("kal16"));
            Assert.That(Speakers.FindVoices(Path.Combine(Root, "no such place", "Assets"), false), Is.Null);
        }
    }
}
