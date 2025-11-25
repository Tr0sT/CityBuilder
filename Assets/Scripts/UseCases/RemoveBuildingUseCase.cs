#nullable enable

using Domain.MessagesDTO;
using Domain.Models;
using MessagePipe;
using VContainer;
using VContainer.Unity;

namespace UseCases
{
    /// <summary>
    /// Сценарий использования для удаления здания с карты.
    /// </summary>
    public class RemoveBuildingUseCase : IInitializable
    {
        [Inject] private readonly GridModel _gridModel;
        [Inject] private readonly ISubscriber<RemoveBuildingDTO> _removeSubscriber;
        [Inject] private readonly IPublisher<BuildingRemovedDTO> _removedPublisher;

        public void Initialize()
        {
            _removeSubscriber.Subscribe(Handle);
        }

        private void Handle(RemoveBuildingDTO dto)
        {
            if (!_gridModel.IsValidPosition(dto.Position))
                return;

            if (!_gridModel.IsCellOccupied(dto.Position))
                return;

            if (_gridModel.TryRemoveBuilding(dto.Position))
            {
                _removedPublisher.Publish(new BuildingRemovedDTO { Position = dto.Position });
            }
        }
    }
}
