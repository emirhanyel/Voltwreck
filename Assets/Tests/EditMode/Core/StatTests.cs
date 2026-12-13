using System;
using Game.Core.Stats;
using NUnit.Framework;

namespace Game.Tests.EditMode.Core
{
    public class StatTests
    {
        private const float Tolerance = 1e-4f;

        // --- Calculation ---

        [Test]
        public void Value_NoModifiers_EqualsBaseValue()
        {
            var stat = new Stat(10f);

            Assert.That(stat.Value, Is.EqualTo(10f).Within(Tolerance));
        }

        [Test]
        public void Value_Flat_AddsToBase()
        {
            var stat = new Stat(10f);
            stat.AddModifier(StatModifier.Flat(5f));

            Assert.That(stat.Value, Is.EqualTo(15f).Within(Tolerance));
        }

        [Test]
        public void Value_PercentAdd_ScalesBase()
        {
            var stat = new Stat(10f);
            stat.AddModifier(StatModifier.PercentAdd(0.5f));

            Assert.That(stat.Value, Is.EqualTo(15f).Within(Tolerance));
        }

        [Test]
        public void Value_PercentMult_ScalesBase()
        {
            var stat = new Stat(10f);
            stat.AddModifier(StatModifier.PercentMult(0.5f));

            Assert.That(stat.Value, Is.EqualTo(15f).Within(Tolerance));
        }

        [Test]
        public void Value_MultiplePercentAdd_AreSummedNotCompounded()
        {
            var stat = new Stat(10f);
            stat.AddModifier(StatModifier.PercentAdd(0.5f));
            stat.AddModifier(StatModifier.PercentAdd(0.5f));

            // 10 * (1 + 0.5 + 0.5) = 20, not 10 * 1.5 * 1.5 = 22.5
            Assert.That(stat.Value, Is.EqualTo(20f).Within(Tolerance));
        }

        [Test]
        public void Value_MultiplePercentMult_Compound()
        {
            var stat = new Stat(10f);
            stat.AddModifier(StatModifier.PercentMult(0.5f));
            stat.AddModifier(StatModifier.PercentMult(0.5f));

            Assert.That(stat.Value, Is.EqualTo(22.5f).Within(Tolerance));
        }

        [Test]
        public void Value_NegativeModifiers_Reduce()
        {
            var stat = new Stat(10f);
            stat.AddModifier(StatModifier.Flat(-2f));
            stat.AddModifier(StatModifier.PercentMult(-0.5f));

            Assert.That(stat.Value, Is.EqualTo(4f).Within(Tolerance));
        }

        [Test]
        public void Value_Mixed_AppliesFlatThenPercentAddThenPercentMult()
        {
            var stat = new Stat(10f);
            stat.AddModifier(StatModifier.Flat(5f));
            stat.AddModifier(StatModifier.PercentAdd(0.1f));
            stat.AddModifier(StatModifier.PercentAdd(0.2f));
            stat.AddModifier(StatModifier.PercentMult(0.5f));
            stat.AddModifier(StatModifier.PercentMult(1f));

            // (10 + 5) * (1 + 0.3) * 1.5 * 2 = 58.5
            Assert.That(stat.Value, Is.EqualTo(58.5f).Within(Tolerance));
        }

        [Test]
        public void Value_Mixed_IndependentOfInsertionOrder()
        {
            var stat = new Stat(10f);
            stat.AddModifier(StatModifier.PercentMult(1f));
            stat.AddModifier(StatModifier.PercentAdd(0.2f));
            stat.AddModifier(StatModifier.PercentMult(0.5f));
            stat.AddModifier(StatModifier.Flat(5f));
            stat.AddModifier(StatModifier.PercentAdd(0.1f));

            Assert.That(stat.Value, Is.EqualTo(58.5f).Within(Tolerance));
        }

        [Test]
        public void BaseValue_Changed_UpdatesValue()
        {
            var stat = new Stat(10f);
            stat.AddModifier(StatModifier.PercentAdd(1f));
            Assert.That(stat.Value, Is.EqualTo(20f).Within(Tolerance));

            stat.BaseValue = 5f;

            Assert.That(stat.Value, Is.EqualTo(10f).Within(Tolerance));
        }

        // --- Removal ---

        [Test]
        public void RemoveModifier_Existing_RemovesOneAndReturnsTrue()
        {
            var stat = new Stat(10f);
            var modifier = StatModifier.Flat(5f);
            stat.AddModifier(modifier);
            stat.AddModifier(modifier);

            bool removed = stat.RemoveModifier(modifier);

            Assert.That(removed, Is.True);
            Assert.That(stat.Modifiers.Count, Is.EqualTo(1));
            Assert.That(stat.Value, Is.EqualTo(15f).Within(Tolerance));
        }

        [Test]
        public void RemoveModifier_Missing_ReturnsFalse()
        {
            var stat = new Stat(10f);
            stat.AddModifier(StatModifier.Flat(5f));

            Assert.That(stat.RemoveModifier(StatModifier.Flat(3f)), Is.False);
            Assert.That(stat.Value, Is.EqualTo(15f).Within(Tolerance));
        }

        [Test]
        public void RemoveModifier_SameValueDifferentSource_DoesNotMatch()
        {
            var stat = new Stat(10f);
            stat.AddModifier(StatModifier.Flat(5f, new object()));

            Assert.That(stat.RemoveModifier(StatModifier.Flat(5f, new object())), Is.False);
        }

        [Test]
        public void RemoveAllFromSource_RemovesOnlyThatSourcesModifiers()
        {
            var upgrade = new object();
            var buff = new object();
            var stat = new Stat(10f);
            stat.AddModifier(StatModifier.Flat(5f, upgrade));
            stat.AddModifier(StatModifier.PercentMult(1f, upgrade));
            stat.AddModifier(StatModifier.Flat(2f, buff));
            stat.AddModifier(StatModifier.Flat(1f));

            int removed = stat.RemoveAllFromSource(upgrade);

            Assert.That(removed, Is.EqualTo(2));
            Assert.That(stat.Modifiers.Count, Is.EqualTo(2));
            Assert.That(stat.Value, Is.EqualTo(13f).Within(Tolerance));
        }

        [Test]
        public void RemoveAllFromSource_UnknownSource_ReturnsZero()
        {
            var stat = new Stat(10f);
            stat.AddModifier(StatModifier.Flat(5f, new object()));

            Assert.That(stat.RemoveAllFromSource(new object()), Is.EqualTo(0));
            Assert.That(stat.Value, Is.EqualTo(15f).Within(Tolerance));
        }

        [Test]
        public void RemoveAllFromSource_Null_Throws()
        {
            var stat = new Stat(10f);

            Assert.Throws<ArgumentNullException>(() => stat.RemoveAllFromSource(null));
        }

        // --- Caching ---

        [Test]
        public void Value_ReadRepeatedlyWithoutChanges_CalculatesOnce()
        {
            var stat = new Stat(10f);
            stat.AddModifier(StatModifier.Flat(5f));
            stat.AddModifier(StatModifier.PercentAdd(0.5f));

            _ = stat.Value;
            _ = stat.Value;
            _ = stat.Value;

            Assert.That(stat.RecalculationCount, Is.EqualTo(1));
        }

        [Test]
        public void Value_NoListeners_ChangesAreLazy()
        {
            var stat = new Stat(10f);

            stat.AddModifier(StatModifier.Flat(1f));
            stat.AddModifier(StatModifier.Flat(2f));
            stat.BaseValue = 20f;

            Assert.That(stat.RecalculationCount, Is.EqualTo(0));
            Assert.That(stat.Value, Is.EqualTo(23f).Within(Tolerance));
            Assert.That(stat.RecalculationCount, Is.EqualTo(1));
        }

        [Test]
        public void Value_AfterChange_RecalculatesOnce()
        {
            var stat = new Stat(10f);
            _ = stat.Value;

            stat.AddModifier(StatModifier.Flat(5f));
            _ = stat.Value;
            _ = stat.Value;

            Assert.That(stat.RecalculationCount, Is.EqualTo(2));
        }

        [Test]
        public void NoOpChanges_DoNotInvalidateCache()
        {
            var stat = new Stat(10f);
            stat.AddModifier(StatModifier.Flat(5f, new object()));
            _ = stat.Value;

            stat.BaseValue = 10f;
            stat.RemoveModifier(StatModifier.Flat(99f));
            stat.RemoveAllFromSource(new object());
            _ = stat.Value;

            Assert.That(stat.RecalculationCount, Is.EqualTo(1));
        }

        // --- OnValueChanged ---

        [Test]
        public void OnValueChanged_RealChange_FiresOnceWithNewValue()
        {
            var stat = new Stat(10f);
            int calls = 0;
            float received = 0f;
            stat.OnValueChanged += v => { calls++; received = v; };

            stat.AddModifier(StatModifier.Flat(5f));

            Assert.That(calls, Is.EqualTo(1));
            Assert.That(received, Is.EqualTo(15f).Within(Tolerance));
        }

        [Test]
        public void OnValueChanged_FiresForEachKindOfChange()
        {
            var source = new object();
            var modifier = StatModifier.Flat(1f);
            var stat = new Stat(10f);
            int calls = 0;
            stat.OnValueChanged += _ => calls++;

            stat.BaseValue = 20f;                                 // 1
            stat.AddModifier(modifier);                           // 2
            stat.AddModifier(StatModifier.PercentAdd(1f, source)); // 3
            stat.RemoveModifier(modifier);                        // 4
            stat.RemoveAllFromSource(source);                     // 5

            Assert.That(calls, Is.EqualTo(5));
        }

        [Test]
        public void OnValueChanged_ChangeWithSameResult_DoesNotFire()
        {
            var stat = new Stat(10f);
            int calls = 0;
            stat.OnValueChanged += _ => calls++;

            stat.AddModifier(StatModifier.Flat(0f));
            stat.AddModifier(StatModifier.PercentAdd(0f));
            stat.AddModifier(StatModifier.PercentMult(0f));
            stat.BaseValue = 10f;
            stat.RemoveModifier(StatModifier.Flat(99f));
            stat.RemoveAllFromSource(new object());

            Assert.That(calls, Is.EqualTo(0));
        }

        [Test]
        public void OnValueChanged_SubscribedAfterLazyChanges_ComparesAgainstCurrentValue()
        {
            var stat = new Stat(10f);
            stat.AddModifier(StatModifier.Flat(5f)); // lazy, no listener yet
            float received = 0f;
            int calls = 0;
            stat.OnValueChanged += v => { calls++; received = v; };

            stat.AddModifier(StatModifier.Flat(0f));
            stat.AddModifier(StatModifier.Flat(1f));

            Assert.That(calls, Is.EqualTo(1));
            Assert.That(received, Is.EqualTo(16f).Within(Tolerance));
        }
    }
}
