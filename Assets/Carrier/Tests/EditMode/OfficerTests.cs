using System;
using System.Linq;
using CarrierGame.Demo;
using NUnit.Framework;
using UnityEngine;

namespace CarrierGame.Tests
{
    /// <summary>The bridge officers: the roster, and every officer's portraits.</summary>
    public class OfficerTests
    {
        [Test]
        public void OneOfficerAtEachStation()
        {
            var stations = (Station[])Enum.GetValues(typeof(Station));
            Assert.That(Officer.Roster.Length, Is.EqualTo(5));
            Assert.That(Officer.Roster.Select(o => o.station), Is.EquivalentTo(stations));
            foreach (var s in stations) Assert.That(Officer.For(s).station, Is.EqualTo(s));
        }

        [Test]
        public void TheRosterIsAsThePlanNamesIt()
        {
            Assert.That(Officer.Roster.Select(o => o.slug), Is.EqualTo(new[] { "reyes", "haddad", "zhao", "volkova", "kahale" }));
            Assert.That(Officer.Roster.Select(o => o.name), Is.EqualTo(new[] { "Sofia Reyes", "Zara Haddad", "Mei Zhao", "Nadia Volkova", "Leilani Kahale" }));
            Assert.That(Officer.Roster.Select(o => o.rank), Is.EqualTo(new[] { "Lieutenant", "Lieutenant Commander", "Lieutenant", "Lieutenant", "Ensign" }));
        }

        [Test]
        public void NamesSlugsAndColoursAreUnique()
        {
            var r = Officer.Roster;
            Assert.That(r.Select(o => o.slug).Distinct().Count(), Is.EqualTo(r.Length), "slugs");
            Assert.That(r.Select(o => o.name).Distinct().Count(), Is.EqualTo(r.Length), "names");
            Assert.That(r.Select(o => o.Surname).Distinct().Count(), Is.EqualTo(r.Length), "surnames");
            // (nor the same as a captain's: the captain stays in command, and isn't mistaken for one)
            foreach (var c in Captain.Roster)
            {
                Assert.That(r.Select(o => o.slug), Has.No.Member(c.id), c.name);
                Assert.That(r.Select(o => o.Surname), Has.No.Member(c.name.Substring(c.name.LastIndexOf(' ') + 1)), c.name);
            }
            // the stations' colours told apart at a glance
            for (int i = 0; i < r.Length; i++)
                for (int j = i + 1; j < r.Length; j++)
                {
                    var a = r[i].colour; var b = r[j].colour;
                    float d = new Vector3(a.r - b.r, a.g - b.g, a.b - b.b).magnitude;
                    Assert.That(d, Is.GreaterThan(0.3f), $"{r[i].name} and {r[j].name}'s colours");
                }
        }

        [Test]
        public void AnOfficerIsFoundBySlugNameOrSurname()
        {
            foreach (var o in Officer.Roster)
            {
                Assert.That(Officer.Find(o.slug), Is.SameAs(o));
                Assert.That(Officer.Find(o.name.ToUpperInvariant()), Is.SameAs(o));
                Assert.That(Officer.Find(o.Surname), Is.SameAs(o));
            }
            Assert.That(Officer.Find("vasquez"), Is.Null);
            Assert.That(Officer.Find(""), Is.Null);
            Assert.That(Officer.Find(null), Is.Null);
        }

        [Test]
        public void EveryOfficerHasAll14Pictures()
        {
            Assert.That(Officer.FacesWanted, Is.EqualTo(14));
            foreach (var o in Officer.Roster)
            {
                Assert.That(o.FacesFound(), Is.EqualTo(14), o.name);
                Assert.That(Resources.Load<Texture2D>("Bridge/" + o.slug + "_neutral"), Is.Not.Null, o.name);
            }
        }

        [Test]
        public void EveryMoodHasAFace()
        {
            foreach (Mood m in Enum.GetValues(typeof(Mood)))
            {
                var near = Officer.Nearest(m);
                Assert.That(near == Mood.Neutral || Officer.Steps(near) > 0, Is.True, $"{m} shown as {near}");
                foreach (var o in Officer.Roster)
                {
                    Assert.That(o.Face(m, Officer.Steps(near)), Is.Not.Null, $"{o.name} {m}");
                    Assert.That(o.Face(m, 99), Is.SameAs(o.Face(m, Officer.Steps(near))), "past the last step: the last");
                }
            }
        }

        [Test]
        public void TheEyesAndMouthAreOnTheFace()
        {
            foreach (var o in Officer.Roster)
            {
                foreach (var r in new[] { o.eyes, o.mouth })
                {
                    Assert.That(r.xMin, Is.GreaterThanOrEqualTo(0f), o.name);
                    Assert.That(r.yMin, Is.GreaterThanOrEqualTo(0f), o.name);
                    Assert.That(r.xMax, Is.LessThanOrEqualTo(1f), o.name);
                    Assert.That(r.yMax, Is.LessThanOrEqualTo(1f), o.name);
                    Assert.That(r.width * r.height, Is.GreaterThan(0.01f), o.name);
                }
                Assert.That(o.eyes.center.y, Is.LessThan(o.mouth.center.y), $"{o.name}: the eyes above the mouth");
            }
        }
    }
}
