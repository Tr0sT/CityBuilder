#nullable enable

using Cysharp.Threading.Tasks;
using Domain.MessagesDTO;
using Domain.Models;
using MessagePipe;
using System;
using System.Threading;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace UseCases
{
    public class SaveLoadService : IInitializable, IDisposable
    {
        [Inject] private readonly GridModel _gridModel;
        [Inject] private readonly ResourceModel _resourceModel;
        [Inject] private readonly IPublisher<PlaceBuildingDTO> _placePublisher;

        private CancellationTokenSource? _cts;
        private const string SaveKey = "CityBuilderSave";
        private const int AutoSaveIntervalSeconds = 60;

        public void Initialize()
        {
            _cts = new CancellationTokenSource();
            StartAutoSave().Forget();
        }

        public void Dispose()
        {
            _cts?.Cancel();
            _cts?.Dispose();
        }

        public void Save()
        {
            var saveData = new SaveData
            {
                Gold = _resourceModel.Gold.CurrentValue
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
            PlayerPrefs.SetString(SaveKey, json);
            PlayerPrefs.Save();
        }

        public void Load()
        {
            if (!PlayerPrefs.HasKey(SaveKey))
                return;

            var json = PlayerPrefs.GetString(SaveKey);
            var saveData = JsonUtility.FromJson<SaveData>(json);

            if (saveData == null)
                return;

            _resourceModel.Gold.Value = saveData.Gold;

            foreach (var buildingData in saveData.Buildings)
            {
                _placePublisher.Publish(new PlaceBuildingDTO
                {
                    Type = (BuildingType)buildingData.Type,
                    Position = new GridPosition(buildingData.PositionX, buildingData.PositionY)
                });
            }
        }

        private async UniTaskVoid StartAutoSave()
        {
            while (!_cts.Token.IsCancellationRequested)
            {
                try
                {
                    await UniTask.Delay(TimeSpan.FromSeconds(AutoSaveIntervalSeconds), cancellationToken: _cts.Token);
                    Save();
                }
                catch (OperationCanceledException)
                {
                    break;
                }
            }
        }
    }
}
