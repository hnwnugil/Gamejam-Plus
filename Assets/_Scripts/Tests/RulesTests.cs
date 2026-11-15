using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using WarungMadura.Core;
using WarungMadura.Gameplay.Customers;
using WarungMadura.Gameplay.Dialogue;
using WarungMadura.Gameplay.Flow;
using WarungMadura.Gameplay.Inspection;
using WarungMadura.Gameplay.Rules;

namespace WarungMadura.Tests
{
    public class RulesTests
    {
        private readonly List<Object> _created = new();

        [TearDown]
        public void TearDown()
        {
            foreach (var o in _created) Object.DestroyImmediate(o);
            _created.Clear();
        }

        private T Make<T>() where T : ScriptableObject
        {
            var so = ScriptableObject.CreateInstance<T>();
            _created.Add(so);
            return so;
        }

        private CustomerData Customer(params string[] required)
        {
            var c = Make<CustomerData>();
            c.RequiredFlags = required;
            return c;
        }

        [Test]
        public void Queue_SkipsCustomerUntilFlagsPresent()
        {
            var a = Customer();
            var gated = Customer(Flags.SoldCigaretteToKid);
            var b = Customer();
            var flags = new HashSet<string>();

            var q = new CustomerQueue(new[] { a, gated, b });
            Assert.AreSame(a, q.Next(flags));
            Assert.AreSame(b, q.Next(flags), "pembeli ber-flag dilewati jika flag belum ada");
            Assert.IsNull(q.Next(flags));

            flags.Add(Flags.SoldCigaretteToKid);
            var q2 = new CustomerQueue(new[] { a, gated, b });
            q2.Next(flags);
            Assert.AreSame(gated, q2.Next(flags), "pembeli ber-flag muncul jika flag ada");
        }

        [Test]
        public void Queue_ForbiddenFlagPicksExactlyOneVariant()
        {
            var returning = Customer();
            returning.RequiredFlags = new[] { "x" };
            var filler = Customer();
            filler.ForbiddenFlags = new[] { "x" };
            var list = new[] { returning, filler };

            var without = new CustomerQueue(list);
            Assert.AreSame(filler, without.Next(new HashSet<string>()));
            Assert.IsNull(without.Next(new HashSet<string>()));

            var with = new CustomerQueue(list);
            var flags = new HashSet<string> { "x" };
            Assert.AreSame(returning, with.Next(flags));
            Assert.IsNull(with.Next(flags), "varian lain tidak ikut muncul");
        }

        [Test]
        public void Queue_ToleratesNullListAndEntries()
        {
            Assert.IsNull(new CustomerQueue(null).Next(new HashSet<string>()));
            var c = Customer();
            Assert.AreSame(c, new CustomerQueue(new[] { null, c }).Next(new HashSet<string>()));
        }

        [Test]
        public void Decision_ServeAddsMoneyFlagsCutscene_RefuseDoesNotAddMoney()
        {
            var cutServe = Make<CutsceneData>();
            var cutRefuse = Make<CutsceneData>();
            var c = Customer();
            c.Price = 5000;
            c.FlagsOnServe = new[] { "a", "" };
            c.FlagsOnRefuse = new[] { "b" };
            c.CutsceneOnServe = cutServe;
            c.CutsceneOnRefuse = cutRefuse;

            var s = new GameState();
            DecisionResolver.Apply(s, c, Decision.Serve);
            Assert.AreEqual(5000, s.Money);
            CollectionAssert.AreEquivalent(new[] { "a" }, s.Flags);
            CollectionAssert.AreEqual(new[] { cutServe }, s.PendingCutscenes);

            DecisionResolver.Apply(s, c, Decision.Refuse);
            Assert.AreEqual(5000, s.Money);
            Assert.IsTrue(s.Flags.Contains("b"));
            CollectionAssert.AreEqual(new[] { cutServe, cutRefuse }, s.PendingCutscenes);

            // Utang = Price negatif: melayani mengurangi uang, boleh sampai minus.
            c.Price = -8000;
            DecisionResolver.Apply(s, c, Decision.Serve);
            Assert.AreEqual(-3000, s.Money);
        }

        [Test]
        public void Ending_ThresholdIsInclusive_AndFiredAtMaxFailures()
        {
            var cfg = Make<GameConfig>();
            cfg.BadCutsceneThreshold = 3;
            cfg.MaxDepositFailures = 2;
            var s = new GameState { BadCutsceneCount = 3, DepositFailures = 1 };

            Assert.AreEqual(EndingId.WarungBerkah, EndingResolver.Final(s, cfg));
            Assert.IsFalse(EndingResolver.IsFired(s, cfg));

            s.BadCutsceneCount = 4;
            s.DepositFailures = 2;
            Assert.AreEqual(EndingId.LarisTapiRusak, EndingResolver.Final(s, cfg));
            Assert.IsTrue(EndingResolver.IsFired(s, cfg));
        }

        [Test]
        public void Patience_SpendEmpties_ZeroMeansInfinite()
        {
            var p = new PatienceTimer();
            p.Start(10f);
            p.Spend(3f);
            Assert.AreEqual(0.7f, p.Value01, 1e-4f);
            p.Tick(7f);
            Assert.IsTrue(p.IsEmpty);

            p.Start(0f);
            p.Tick(999f);
            p.Spend(999f);
            Assert.IsFalse(p.IsEmpty);
            Assert.AreEqual(1f, p.Value01);
        }

        [Test]
        public void Dialogue_GatedChoiceAppearsAfterCondition_LeafReturnsToRoot()
        {
            var open = new DialogueChoice { NextNodeId = "a" };
            var gated = new DialogueChoice { NextNodeId = "b", Requires = DialogueCondition.KtpInspected };
            var follow = new DialogueChoice { NextNodeId = "b" };
            var c = Customer();
            c.Dialogue = new[]
            {
                new DialogueNode { Id = "root", Choices = new[] { open, gated } },
                new DialogueNode { Id = "a", Choices = new[] { follow } },
                new DialogueNode { Id = "b" },
            };

            var d = new DialogueController();
            d.Start(c);
            CollectionAssert.AreEqual(new[] { open }, d.Choices);
            Assert.IsNull(d.Choose(gated), "pilihan terkunci tidak bisa dipilih");

            Assert.AreEqual("a", d.Choose(open).Id);
            CollectionAssert.AreEqual(new[] { follow }, d.Choices);
            Assert.AreEqual("b", d.Choose(follow).Id);

            d.Meet(DialogueCondition.KtpInspected);
            CollectionAssert.AreEqual(new[] { open, gated }, d.Choices, "ujung cabang kembali ke akar");

            d.Start(null);
            Assert.AreEqual(0, d.Choices.Count);
        }

        [Test]
        public void Inspection_OncePerTool_PhoneNeedsScreen_KtpAlwaysAllowed()
        {
            var c = Customer();
            c.HasKTP = false;
            var p = new PatienceTimer();
            p.Start(10f);
            var insp = new InspectionController();

            Assert.IsFalse(insp.TryInspect(c, InspectTool.Phone, p, 3f), "HP hanya untuk top-up");
            Assert.IsTrue(insp.TryInspect(c, InspectTool.KTP, p, 3f), "KTP tetap bisa ditanya walau tidak bawa");
            Assert.IsFalse(insp.TryInspect(c, InspectTool.KTP, p, 3f), "sekali per pembeli");
            Assert.AreEqual(0.7f, p.Value01, 1e-4f, "biaya hanya dipotong sekali");

            insp.Reset();
            Assert.IsTrue(insp.CanInspect(c, InspectTool.KTP));
        }
    }
}
