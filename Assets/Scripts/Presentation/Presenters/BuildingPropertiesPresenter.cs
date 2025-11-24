#nullable enable

using Domain.MessagesDTO;
using Domain.Models;
using MessagePipe;
using Presentation.Views;
using R3;
using Repositories;
using System;
using VContainer;
using VContainer.Unity;

namespace Presentation.Presenters
{
    public class BuildingPropertiesPresenter : IInitializable, IDisposable
    {
        [Inject] private readonly BuildingPropertiesView _view = null!;
        [Inject] private readonly BuildingSelectionModel _selectionModel = null!;
        [Inject] private readonly BuildingConfigRepository _configRepository = null!;
        [Inject] private readonly IPublisher<UpgradeBuildingDTO> _upgradePublisher = null!;
        [Inject] private readonly IPublisher<RemoveBuildingDTO> _removePublisher = null!;

        private IDisposable? _subscription;

        public void Initialize()
        {
            _view.OnUpgradeClicked += HandleUpgradeClicked;
            _view.OnDeleteClicked += HandleDeleteClicked;

            _subscription = _selectionModel.SelectedBuilding.Subscribe(HandleBuildingSelected);
        }

        public void Dispose()
        {
            _subscription?.Dispose();
        }

        private void HandleBuildingSelected(BuildingData? building)
        {
            if (building == null)
            {
                _view.Hide();
                return;
            }

            var config = _configRepository.GetConfig(building.Type);
            if (config == null)
                return;

            var currentLevel = building.CurrentLevel.CurrentValue;
            var income = config.GetIncomeForLevel(currentLevel);
            var canUpgrade = currentLevel < config.MaxLevel;
            var upgradeCost = canUpgrade ? config.GetCostForLevel(currentLevel + 1) : 0;

            _view.UpdateBuildingInfo(config.Name, currentLevel, income, upgradeCost, canUpgrade);
            _view.Show();
        }

        private void HandleUpgradeClicked()
        {
            var building = _selectionModel.SelectedBuilding.CurrentValue;
            if (building != null)
            {
                _upgradePublisher.Publish(new UpgradeBuildingDTO { Position = building.Position });
            }
        }

        private void HandleDeleteClicked()
        {
            var building = _selectionModel.SelectedBuilding.CurrentValue;
            if (building != null)
            {
                _removePublisher.Publish(new RemoveBuildingDTO { Position = building.Position });
                _selectionModel.DeselectBuilding();
            }
        }
    }
}
