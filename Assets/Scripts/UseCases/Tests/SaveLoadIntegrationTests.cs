#nullable enable

using Domain.Models;
using NUnit.Framework;
using UnityEngine;

namespace UseCases.Tests
{
    /// <summary>
    /// Интеграционные тесты для проверки цепочки Place → Save → Load.
    /// </summary>
    [TestFixture]
    public class SaveLoadIntegrationTests
    {
        private GridModel _gridModel = null!;
        private ResourceModel _resourceModel = null!;

        [SetUp]
        public void SetUp()
        {
            _gridModel = new GridModel(32, 32);
            _resourceModel = new ResourceModel(10000);
            
            PlayerPrefs.DeleteKey("CityBuilderSave");
        }

        [TearDown]
        public void TearDown()
        {
            PlayerPrefs.DeleteKey("CityBuilderSave");
        }

        [Test]
        public void PlaceSaveLoad_RestoresGameState()
        {
            var position1 = new GridPosition(5, 5);
            var position2 = new GridPosition(10, 10);
            
            var building1 = new BuildingData(BuildingType.House, position1, 1);
            var building2 = new BuildingData(BuildingType.Farm, position2, 1);
            
            _gridModel.TryPlaceBuilding(position1, building1);
            _gridModel.TryPlaceBuilding(position2, building2);
            
            var initialGold = _resourceModel.Gold.CurrentValue;
            
            var saveData = new SaveData
            {
                Gold = initialGold
            };
            
            foreach (var building in _gridModel.GetAllBuildings())
            {
                saveData.Buildings.Add(new BuildingSaveData
                {
                    Type = (int)building.Type,
                    Level = building.CurrentLevel.CurrentValue,
                    PositionX = building.Position.X,
                    PositionY = building.Position.Y
                });
            }
            
            var json = JsonUtility.ToJson(saveData);
            PlayerPrefs.SetString("CityBuilderSave", json);
            PlayerPrefs.Save();
            
            var newGridModel = new GridModel(32, 32);
            var newResourceModel = new ResourceModel(0);
            
            var loadedJson = PlayerPrefs.GetString("CityBuilderSave");
            var loadedData = JsonUtility.FromJson<SaveData>(loadedJson);
            
            Assert.IsNotNull(loadedData);
            newResourceModel.Gold.Value = loadedData!.Gold;
            
            foreach (var buildingData in loadedData.Buildings)
            {
                var loadedBuilding = new BuildingData(
                    (BuildingType)buildingData.Type,
                    new GridPosition(buildingData.PositionX, buildingData.PositionY),
                    buildingData.Level
                );
                newGridModel.TryPlaceBuilding(loadedBuilding.Position, loadedBuilding);
            }
            
            Assert.AreEqual(initialGold, newResourceModel.Gold.CurrentValue);
            
            var loadedBuilding1 = newGridModel.GetBuilding(position1);
            var loadedBuilding2 = newGridModel.GetBuilding(position2);
            
            Assert.IsNotNull(loadedBuilding1);
            Assert.IsNotNull(loadedBuilding2);
            Assert.AreEqual(BuildingType.House, loadedBuilding1!.Type);
            Assert.AreEqual(BuildingType.Farm, loadedBuilding2!.Type);
            Assert.AreEqual(position1, loadedBuilding1.Position);
            Assert.AreEqual(position2, loadedBuilding2.Position);
        }

        [Test]
        public void SaveLoad_PreservesResourcesAndBuildingCount()
        {
            var building1 = new BuildingData(BuildingType.House, new GridPosition(1, 1), 1);
            var building2 = new BuildingData(BuildingType.House, new GridPosition(2, 2), 1);
            var building3 = new BuildingData(BuildingType.Farm, new GridPosition(3, 3), 1);
            
            _gridModel.TryPlaceBuilding(building1.Position, building1);
            _gridModel.TryPlaceBuilding(building2.Position, building2);
            _gridModel.TryPlaceBuilding(building3.Position, building3);
            
            var goldBeforeSave = _resourceModel.Gold.CurrentValue;
            var buildingCountBeforeSave = 0;
            foreach (var _ in _gridModel.GetAllBuildings())
                buildingCountBeforeSave++;
            
            var saveData = new SaveData
            {
                Gold = goldBeforeSave
            };
            
            foreach (var building in _gridModel.GetAllBuildings())
            {
                saveData.Buildings.Add(new BuildingSaveData
                {
                    Type = (int)building.Type,
                    Level = building.CurrentLevel.CurrentValue,
                    PositionX = building.Position.X,
                    PositionY = building.Position.Y
                });
            }
            
            var json = JsonUtility.ToJson(saveData);
            PlayerPrefs.SetString("CityBuilderSave", json);
            PlayerPrefs.Save();
            
            var newGridModel = new GridModel(32, 32);
            var newResourceModel = new ResourceModel(0);
            
            var loadedJson = PlayerPrefs.GetString("CityBuilderSave");
            var loadedData = JsonUtility.FromJson<SaveData>(loadedJson);
            
            Assert.IsNotNull(loadedData);
            newResourceModel.Gold.Value = loadedData!.Gold;
            
            foreach (var buildingData in loadedData.Buildings)
            {
                var loadedBuilding = new BuildingData(
                    (BuildingType)buildingData.Type,
                    new GridPosition(buildingData.PositionX, buildingData.PositionY),
                    buildingData.Level
                );
                newGridModel.TryPlaceBuilding(loadedBuilding.Position, loadedBuilding);
            }
            
            Assert.AreEqual(goldBeforeSave, newResourceModel.Gold.CurrentValue);
            
            var buildingCountAfterLoad = 0;
            foreach (var _ in newGridModel.GetAllBuildings())
                buildingCountAfterLoad++;
            
            Assert.AreEqual(buildingCountBeforeSave, buildingCountAfterLoad);
            Assert.AreEqual(3, buildingCountAfterLoad);
        }

        [Test]
        public void SaveLoad_PreservesBuildingLevels()
        {
            var position = new GridPosition(7, 7);
            var building = new BuildingData(BuildingType.Mine, position, 1);
            
            _gridModel.TryPlaceBuilding(position, building);
            building.CurrentLevel.Value = 3;
            
            var saveData = new SaveData
            {
                Gold = _resourceModel.Gold.CurrentValue
            };
            
            foreach (var b in _gridModel.GetAllBuildings())
            {
                saveData.Buildings.Add(new BuildingSaveData
                {
                    Type = (int)b.Type,
                    Level = b.CurrentLevel.CurrentValue,
                    PositionX = b.Position.X,
                    PositionY = b.Position.Y
                });
            }
            
            var json = JsonUtility.ToJson(saveData);
            PlayerPrefs.SetString("CityBuilderSave", json);
            PlayerPrefs.Save();
            
            var newGridModel = new GridModel(32, 32);
            var loadedJson = PlayerPrefs.GetString("CityBuilderSave");
            var loadedData = JsonUtility.FromJson<SaveData>(loadedJson);
            
            Assert.IsNotNull(loadedData);
            
            foreach (var buildingData in loadedData!.Buildings)
            {
                var buildingToPlace = new BuildingData(
                    (BuildingType)buildingData.Type,
                    new GridPosition(buildingData.PositionX, buildingData.PositionY),
                    buildingData.Level
                );
                newGridModel.TryPlaceBuilding(buildingToPlace.Position, buildingToPlace);
            }
            
            var loadedBuilding = newGridModel.GetBuilding(position);
            
            Assert.IsNotNull(loadedBuilding);
            Assert.AreEqual(BuildingType.Mine, loadedBuilding!.Type);
            Assert.AreEqual(3, loadedBuilding.CurrentLevel.CurrentValue);
        }
    }
}
