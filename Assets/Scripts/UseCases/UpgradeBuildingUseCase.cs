#nullable enable

using Domain.MessagesDTO;
using Domain.Models;
using MessagePipe;
using Repositories;
using VContainer;
using VContainer.Unity;

namespace UseCases
{
    /// <summary>
    /// Сценарий использования для улучшения здания.
    /// </summary>
    public class UpgradeBuildingUseCase : IInitializable
    {
        [Inject] private readonly GridModel _gridModel;
        [Inject] private readonly ResourceModel _resourceModel;
        [Inject] private readonly BuildingConfigRepository _configRepository;
        [Inject] private readonly ISubscriber<UpgradeBuildingDTO> _upgradeSubscriber;
        [Inject] private readonly IPublisher<BuildingUpgradedDTO> _upgradedPublisher;

        public void Initialize()
        {
            _upgradeSubscriber.Subscribe(Handle);
        }

        private void Handle(UpgradeBuildingDTO dto)
        {
            if (!_gridModel.IsValidPosition(dto.Position))
                return;

            var building = _gridModel.GetBuilding(dto.Position);
            if (building == null)
                return;

            var config = _configRepository.GetConfig(building.Type);
            if (config == null)
                return;

            var currentLevel = building.CurrentLevel.CurrentValue;
            if (currentLevel >= config.MaxLevel)
                return;

            var upgradeCost = config.GetCostForLevel(currentLevel + 1);
            if (!_resourceModel.CanAfford(upgradeCost))
                return;

            if (!_resourceModel.Spend(upgradeCost))
                return;

            var newLevel = currentLevel + 1;
            building.CurrentLevel.Value = newLevel;

            _upgradedPublisher.Publish(new BuildingUpgradedDTO 
            { 
                Position = dto.Position,
                NewLevel = newLevel
            });
        }
    }
}
