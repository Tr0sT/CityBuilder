#nullable enable

using Domain.Models;
using NUnit.Framework;

namespace Domain.Tests
{
    [TestFixture]
    public class GridModelTests
    {
        private GridModel _gridModel = null!;

        [SetUp]
        public void SetUp()
        {
            _gridModel = new GridModel(32, 32);
        }

        [Test]
        public void InitializeGrid_CreatesCorrectDimensions()
        {
            Assert.AreEqual(32, _gridModel.Width);
            Assert.AreEqual(32, _gridModel.Height);
        }

        [Test]
        public void IsValidPosition_WithValidPosition_ReturnsTrue()
        {
            var position = new GridPosition(10, 10);
            Assert.IsTrue(_gridModel.IsValidPosition(position));
        }

        [Test]
        public void IsValidPosition_WithInvalidPosition_ReturnsFalse()
        {
            var position = new GridPosition(-1, 10);
            Assert.IsFalse(_gridModel.IsValidPosition(position));

            position = new GridPosition(10, -1);
            Assert.IsFalse(_gridModel.IsValidPosition(position));

            position = new GridPosition(33, 10);
            Assert.IsFalse(_gridModel.IsValidPosition(position));

            position = new GridPosition(10, 33);
            Assert.IsFalse(_gridModel.IsValidPosition(position));
        }

        [Test]
        public void TryPlaceBuilding_OnEmptyCell_ReturnsTrue()
        {
            var position = new GridPosition(5, 5);
            var building = new BuildingData(BuildingType.House, position);

            var result = _gridModel.TryPlaceBuilding(position, building);

            Assert.IsTrue(result);
            Assert.IsTrue(_gridModel.IsCellOccupied(position));
        }

        [Test]
        public void TryPlaceBuilding_OnOccupiedCell_ReturnsFalse()
        {
            var position = new GridPosition(5, 5);
            var building1 = new BuildingData(BuildingType.House, position);
            var building2 = new BuildingData(BuildingType.Farm, position);

            _gridModel.TryPlaceBuilding(position, building1);
            var result = _gridModel.TryPlaceBuilding(position, building2);

            Assert.IsFalse(result);
        }

        [Test]
        public void TryRemoveBuilding_RemovesBuilding()
        {
            var position = new GridPosition(5, 5);
            var building = new BuildingData(BuildingType.House, position);

            _gridModel.TryPlaceBuilding(position, building);
            Assert.IsTrue(_gridModel.IsCellOccupied(position));

            var result = _gridModel.TryRemoveBuilding(position);

            Assert.IsTrue(result);
            Assert.IsFalse(_gridModel.IsCellOccupied(position));
        }

        [Test]
        public void GetBuilding_ReturnsCorrectBuilding()
        {
            var position = new GridPosition(5, 5);
            var building = new BuildingData(BuildingType.Mine, position);

            _gridModel.TryPlaceBuilding(position, building);
            var retrieved = _gridModel.GetBuilding(position);

            Assert.AreEqual(building, retrieved);
            Assert.AreEqual(BuildingType.Mine, retrieved.Type);
        }

        [Test]
        public void GetBuilding_OnEmptyCell_ReturnsNull()
        {
            var position = new GridPosition(5, 5);
            var building = _gridModel.GetBuilding(position);

            Assert.IsNull(building);
        }
    }
}
