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
    /// Сценарий использования для размещения здания на карте.
    /// </summary>
    public class PlaceBuildingUseCase : IInitializable
    {
        [Inject] private readonly GridModel _gridModel;
        [Inject] private readonly ResourceModel _resourceModel;
        [Inject] private readonly BuildingConfigRepository _configRepository;
        [Inject] private readonly ISubscriber<PlaceBuildingDTO> _placeSubscriber;
        [Inject] private readonly IPublisher<BuildingPlacedDTO> _placedPublisher;

        public void Initialize()
        {
            _placeSubscriber.Subscribe(Handle);
        }

        private void Handle(PlaceBuildingDTO dto)
        {
            if (!_gridModel.IsValidPosition(dto.Position))
                return;

            if (_gridModel.IsCellOccupied(dto.Position))
                return;

            var config = _configRepository.GetConfig(dto.Type);
            if (config == null)
                return;

            var level = dto.Level > 0 ? dto.Level : 1;
            
            if (!dto.IsLoadOperation)
            {
                var cost = config.GetCostForLevel(level);
                if (!_resourceModel.CanAfford(cost))
                    return;

                if (!_resourceModel.Spend(cost))
                    return;
            }

            var building = new BuildingData(dto.Type, dto.Position, level);
            
            if (_gridModel.TryPlaceBuilding(dto.Position, building))
            {
                _placedPublisher.Publish(new BuildingPlacedDTO { Building = building });
            }
            else if (!dto.IsLoadOperation)
            {
                var cost = config.GetCostForLevel(level);
                _resourceModel.Add(cost);
            }
        }
    }
}
