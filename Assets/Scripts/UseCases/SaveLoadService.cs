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
    /// <summary>
    /// Сервис сохранения и загрузки состояния игры.
    /// </summary>
    public class SaveLoadService : IInitializable, IDisposable
    {
        [Inject] private readonly GridModel _gridModel;
        [Inject] private readonly ResourceModel _resourceModel;
        [Inject] private readonly IPublisher<PlaceBuildingDTO> _placePublisher;
        [Inject] private readonly IPublisher<RemoveBuildingDTO> _removePublisher;

        private CancellationTokenSource? _cts;
        private const string SaveKey = "CityBuilderSave";
        private const int AutoSaveIntervalSeconds = 60;
        private DateTime _nextAutoSaveTime;

        public void Initialize()
        {
            _cts = new CancellationTokenSource();
            _nextAutoSaveTime = DateTime.Now.AddSeconds(AutoSaveIntervalSeconds);
            StartAutoSave().Forget();
        }

        public void Dispose()
        {
            _cts?.Cancel();
            _cts?.Dispose();
        }

        /// <summary>
        /// Сохраняет текущее состояние игры в PlayerPrefs.
        /// </summary>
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

        /// <summary>
        /// Загружает состояние игры из PlayerPrefs.
        /// </summary>
        public void Load()
        {
            if (!PlayerPrefs.HasKey(SaveKey))
                return;

            var json = PlayerPrefs.GetString(SaveKey);
            var saveData = JsonUtility.FromJson<SaveData>(json);

            if (saveData == null)
                return;

            _resourceModel.Gold.Value = saveData.Gold;

            var buildings = new System.Collections.Generic.List<BuildingData>(_gridModel.GetAllBuildings());
            foreach (var building in buildings)
            {
                _removePublisher.Publish(new RemoveBuildingDTO { Position = building.Position });
            }
            foreach (var buildingData in saveData.Buildings)
            {
                _placePublisher.Publish(new PlaceBuildingDTO
                {
                    Type = (BuildingType)buildingData.Type,
                    Position = new GridPosition(buildingData.PositionX, buildingData.PositionY),
                    Level = buildingData.Level,
                    IsLoadOperation = true
                });
            }
        }

        /// <summary>
        /// Очищает поле
        /// </summary>
        public void Clear()
        {
            var buildings = new System.Collections.Generic.List<BuildingData>(_gridModel.GetAllBuildings());
            foreach (var building in buildings)
            {
                _removePublisher.Publish(new RemoveBuildingDTO { Position = building.Position });
            }

            _resourceModel.Gold.Value = 1000;
        }

        /// <summary>
        /// Возвращает количество секунд до следующего автосохранения.
        /// </summary>
        public int GetSecondsUntilAutoSave()
        {
            var timeLeft = (_nextAutoSaveTime - DateTime.Now).TotalSeconds;
            return Math.Max(0, (int)Math.Ceiling(timeLeft));
        }

        private async UniTaskVoid StartAutoSave()
        {
            while (!_cts.Token.IsCancellationRequested)
            {
                try
                {
                    await UniTask.Delay(TimeSpan.FromSeconds(AutoSaveIntervalSeconds), cancellationToken: _cts.Token);
                    Save();
                    _nextAutoSaveTime = DateTime.Now.AddSeconds(AutoSaveIntervalSeconds);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
            }
        }
    }
}
