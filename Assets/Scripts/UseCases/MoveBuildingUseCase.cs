#nullable enable

using Domain.MessagesDTO;
using Domain.Models;
using MessagePipe;
using VContainer;
using VContainer.Unity;

namespace UseCases
{
    /// <summary>
    /// Сценарий использования для перемещения здания на карте.
    /// </summary>
    public class MoveBuildingUseCase : IInitializable
    {
        [Inject] private readonly GridModel _gridModel;
        [Inject] private readonly ISubscriber<MoveBuildingDTO> _moveSubscriber;
        [Inject] private readonly IPublisher<BuildingMovedDTO> _movedPublisher;

        public void Initialize()
        {
            _moveSubscriber.Subscribe(Handle);
        }

        private void Handle(MoveBuildingDTO dto)
        {
            if (!_gridModel.IsValidPosition(dto.FromPosition) || 
                !_gridModel.IsValidPosition(dto.ToPosition))
                return;

            if (!_gridModel.IsCellOccupied(dto.FromPosition))
                return;

            if (_gridModel.IsCellOccupied(dto.ToPosition))
                return;

            var building = _gridModel.GetBuilding(dto.FromPosition);
            if (building == null)
                return;

            if (_gridModel.TryRemoveBuilding(dto.FromPosition))
            {
                if (_gridModel.TryPlaceBuilding(dto.ToPosition, building))
                {
                    _movedPublisher.Publish(new BuildingMovedDTO 
                    { 
                        FromPosition = dto.FromPosition,
                        ToPosition = dto.ToPosition,
                        Building = building
                    });
                }
                else
                {
                    _gridModel.TryPlaceBuilding(dto.FromPosition, building);
                }
            }
        }
    }
}
