using System.Linq;
using CarrierGame.Voice;
using NUnit.Framework;

namespace CarrierGame.Tests
{
    /// <summary>The browser's voice for each speaker, chosen by name from what the browser has
    /// (CarrierSpeech.jslib's list): a man's for the wingman, a woman's for each officer, a
    /// different one each where there are enough.</summary>
    public class WebVoicesTests
    {
        // (as Chrome on Windows lists them, a tab between the name and the language)
        const string Chrome = "Microsoft David - English (United States)\ten-US\n" +
                              "Microsoft Mark - English (United States)\ten-US\n" +
                              "Microsoft Zira - English (United States)\ten-US\n" +
                              "Google Deutsch\tde-DE\n" +
                              "Google US English\ten-US\n" +
                              "Google UK English Female\ten-GB\n" +
                              "Google UK English Male\ten-GB\n" +
                              "Google français\tfr-FR\n";
        // (Edge's online voices, and a few more)
        const string Edge = "Microsoft Aria Online (Natural) - English (United States)\ten-US\n" +
                            "Microsoft Guy Online (Natural) - English (United States)\ten-US\n" +
                            "Microsoft Jenny Online (Natural) - English (United States)\ten-US\n" +
                            "Microsoft Sonia Online (Natural) - English (United Kingdom)\ten-GB\n" +
                            "Microsoft Ryan Online (Natural) - English (United Kingdom)\ten-GB\n" +
                            "Microsoft Libby Online (Natural) - English (United Kingdom)\ten-GB\n" +
                            "Microsoft Natasha Online (Natural) - English (Australia)\ten-AU\n" +
                            "Microsoft Zira - English (United States)\ten-US\n" +
                            "Microsoft Katja Online (Natural) - German (Germany)\tde-DE\n";
        // (Safari on a Mac)
        const string Safari = "Alex\ten-US\nDaniel\ten-GB\nFred\ten-US\nKaren\ten-AU\nMoira\ten-IE\nSamantha\ten-US\nTessa\ten-ZA\nVictoria\ten-US\nAmélie\tfr-CA\n";

        [Test]
        public void TheListIsReadAsTheBrowserGivesIt()
        {
            var v = WebVoices.Parse(Chrome);
            Assert.That(v.Count, Is.EqualTo(8));
            Assert.That(v[2].name, Is.EqualTo("Microsoft Zira - English (United States)"));
            Assert.That(v[2].lang, Is.EqualTo("en-US"));
            Assert.That(WebVoices.Parse(""), Is.Empty);
            Assert.That(WebVoices.Parse(null), Is.Empty);
        }

        [Test]
        public void TheWingmanGetsAMansVoice()
        {
            Assert.That(WebVoices.Choose(WebVoices.Parse(Chrome), "wingman:Fang"), Does.StartWith("Microsoft David"));
            Assert.That(WebVoices.Choose(WebVoices.Parse(Edge), "wingman:Fang"), Does.StartWith("Microsoft Guy"));
            Assert.That(WebVoices.Choose(WebVoices.Parse(Safari), "wingman:Fang"), Is.EqualTo("Alex"));
            Assert.That(WebVoices.Choose(WebVoices.Parse("Samantha\ten-US\n"), "wingman"), Is.EqualTo("Samantha"), "none: any English one");
            Assert.That(WebVoices.Choose(WebVoices.Parse(""), "wingman"), Is.Null, "none at all: the browser's default");
        }

        [Test]
        public void EachOfficerGetsAWomansVoiceOfHerOwnWhereThereAreEnough()
        {
            foreach (var list in new[] { Edge, Safari })
            {
                var voices = WebVoices.Parse(list);
                var chosen = Speakers.Officers.Select(o => WebVoices.Choose(voices, o)).ToArray();
                Assert.That(chosen.Distinct().Count(), Is.EqualTo(chosen.Length), string.Join(", ", chosen));
                foreach (var c in chosen)
                    Assert.That(c, Does.Not.Contain("Guy").And.Not.Contain("Ryan").And.Not.Contain("Daniel").And.Not.Contain("Alex").And.Not.Contain("Fred")
                                      .And.Not.Contain("Katja"), "a woman's English voice");
            }
            // (Edge's natural voices are the better ones: first)
            Assert.That(WebVoices.Choose(WebVoices.Parse(Edge), "reyes"), Does.StartWith("Microsoft Aria"));
            Assert.That(WebVoices.Choose(WebVoices.Parse(Safari), "reyes"), Is.EqualTo("Samantha"));
        }

        [Test]
        public void OfficersShareWhenThereAreFewWomensVoicesButNeverAMans()
        {
            var voices = WebVoices.Parse(Chrome);
            var chosen = Speakers.Officers.Select(o => WebVoices.Choose(voices, o)).ToArray();
            Assert.That(chosen.Distinct(), Is.EquivalentTo(new[] { "Microsoft Zira - English (United States)", "Google UK English Female" }),
                        "Chrome on Windows has two: they take turns (each officer keeps her own pitch)");
            Assert.That(chosen[0], Is.Not.EqualTo(chosen[1]), "the first two differ");
            // (no woman's voice known by name: one that isn't a man's)
            var plain = WebVoices.Parse("Microsoft David - English (United States)\ten-US\nGoogle US English\ten-US\n");
            Assert.That(WebVoices.Choose(plain, "haddad"), Is.EqualTo("Google US English"));
            Assert.That(WebVoices.Choose(WebVoices.Parse("Microsoft David - English (United States)\ten-US\n"), "zhao"), Does.StartWith("Microsoft David"),
                        "only a man's: that, at her own pitch (better than none)");
        }
    }
}
