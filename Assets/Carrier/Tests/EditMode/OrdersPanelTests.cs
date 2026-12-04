using System;
using System.Linq;
using CarrierGame.Demo;
using NUnit.Framework;

namespace CarrierGame.Tests
{
    /// <summary>The ORDERS list (OrdersPanel): every example in it reads as the order and station
    /// it is listed under (the crew's through BridgeOrders, the wingman's through CoopBot), it
    /// lists every station with her officer, every order in the crew's help and the wingman's,
    /// and the wingman's "help" reply is made from the same table and fits one comms message.</summary>
    public class OrdersPanelTests
    {
        [Test]
        public void EveryExampleReadsAsTheOrderAndStationItNames()
        {
            var sections = OrdersPanel.Sections("Wingman");
            Assert.That(sections.Sum(x => x.rows.Count), Is.GreaterThan(50));
            foreach (var sec in sections)
                foreach (var r in sec.rows)
                {
                    Assert.That(r.example, Does.Not.Contain("<"), $"'{r.say}': every blank has an example");
                    if (sec.wingman)
                    {
                        string rest = CoopBot.AddressedPart(r.example, "Wingman");
                        Assert.That(rest, Is.Not.Null, $"'{r.example}' is to the wingman");
                        var p = CoopBot.ParseOrder(rest);
                        Assert.That(p.HasValue, Is.True, $"'{r.example}' is an order");
                        Assert.That(p.Value.kind, Is.EqualTo(r.kind), r.example);
                        Assert.That(p.Value.arg, Is.EqualTo(r.arg), r.example);
                        // (and not taken for the crew's: it starts with the wingman's name)
                        Assert.That(BridgeOrders.AddressedPart(r.example, out _), Is.Null, r.example);
                        continue;
                    }
                    var h = BridgeOrders.Read(r.example);
                    Assert.That(h, Is.Not.Null, $"'{r.example}' is for the crew");
                    Assert.That(h.Understood, Is.True, $"'{r.example}' is an order");
                    var o = h.orders[0];
                    Assert.That(o.kind, Is.EqualTo(r.kind), r.example);
                    if (r.station.HasValue) Assert.That(o.station, Is.EqualTo(r.station.Value), r.example);
                    if (r.arg.Length > 0) Assert.That(o.arg, Is.EqualTo(r.arg).IgnoreCase, r.example);
                    if (sec.title != "ANY STATION")
                        Assert.That(h.to, Is.EqualTo(r.station), $"'{r.example}' calls the station that does it");
                }
            // (several at once: both, one after another)
            Assert.That(BridgeOrders.Read("Helm, warp to Gilgal, then dock").orders.Select(x => x.kind), Is.EqualTo(new[] { "goto", "dock" }));
        }

        [Test]
        public void TheListHasEveryStationAndEveryOrderInTheHelp()
        {
            var sections = OrdersPanel.Sections("Ace");
            string text = OrdersPanel.Text("Ace");
            foreach (Station s in Enum.GetValues(typeof(Station)))
            {
                var o = Officer.For(s);
                Assert.That(sections.Count(x => x.title == BridgeOrders.Label(s)), Is.EqualTo(1), $"{s} has a section");
                Assert.That(text, Does.Contain($"{BridgeOrders.Label(s)}: {o.rank} {o.name}"), $"{s}'s officer");
                foreach (var w in BridgeOrders.WordsFor(s)) Assert.That(text, Does.Contain(w), $"{s} is called '{w}'");
            }
            foreach (var h in BridgeOrders.Help)
            {
                var sec = sections.First(x => x.title == BridgeOrders.Label(h.station));
                Assert.That(sec.rows.Select(r => r.say), Has.Member(h.say), $"the crew's '{h.say}' is listed under {h.station}");
            }
            var bot = sections.Single(x => x.wingman);
            Assert.That(bot.title, Is.EqualTo("AI WINGMAN"));
            Assert.That(bot.rows.Select(r => r.say), Is.EqualTo(CoopBot.Help.Select(h => h.say)), "the wingman's, in its help's order");
            Assert.That(bot.rows.All(r => r.example.StartsWith("Ace, ")), Is.True, "called by its name in the game");
            Assert.That(text, Does.Contain("ANY STATION").And.Contain("belay that").And.Contain("\"Helm, warp to Gilgal\"").And.Contain("\"Ace, salvage\""));
            Assert.That(OrdersPanel.HowToGive(), Does.Contain("Enter"), "it says how orders are typed");
        }

        [Test]
        public void TheWingmansHelpIsMadeFromItsTableAndFitsOneMessage()
        {
            string help = CoopBot.HelpReply;
            Assert.That(help, Does.StartWith("orders: "));
            Assert.That(help.Length + "Wingman: ".Length, Is.LessThanOrEqualTo(CoopChat.MaxLength), "one comms message");
            foreach (var h in CoopBot.Help) Assert.That(help, Does.Contain(h.say), "every order in the table, while they fit");
            Assert.That(help, Does.EndWith(CoopBot.HelpSeveral));
            Assert.That(CoopBot.Help.Select(h => h.kind).Distinct().Count(), Is.GreaterThan(15));
        }
    }
}
