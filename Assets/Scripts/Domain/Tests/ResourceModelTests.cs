#nullable enable

using Domain.Models;
using NUnit.Framework;

namespace Domain.Tests
{
    [TestFixture]
    public class ResourceModelTests
    {
        private ResourceModel _resourceModel = null!;

        [SetUp]
        public void SetUp()
        {
            _resourceModel = new ResourceModel(1000);
        }

        [Test]
        public void Initialize_WithInitialGold_SetsCorrectValue()
        {
            Assert.AreEqual(1000, _resourceModel.Gold.CurrentValue);
        }

        [Test]
        public void CanAfford_WithSufficientGold_ReturnsTrue()
        {
            Assert.IsTrue(_resourceModel.CanAfford(500));
        }

        [Test]
        public void CanAfford_WithInsufficientGold_ReturnsFalse()
        {
            Assert.IsFalse(_resourceModel.CanAfford(1500));
        }

        [Test]
        public void Spend_WithSufficientGold_DeductsAmount()
        {
            var result = _resourceModel.Spend(300);

            Assert.IsTrue(result);
            Assert.AreEqual(700, _resourceModel.Gold.CurrentValue);
        }

        [Test]
        public void Spend_WithInsufficientGold_ReturnsFalse()
        {
            var result = _resourceModel.Spend(1500);

            Assert.IsFalse(result);
            Assert.AreEqual(1000, _resourceModel.Gold.CurrentValue);
        }

        [Test]
        public void Add_AddsGoldCorrectly()
        {
            _resourceModel.Add(500);

            Assert.AreEqual(1500, _resourceModel.Gold.CurrentValue);
        }
    }
}
