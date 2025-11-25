#nullable enable

using Domain.MessagesDTO;
using Domain.Models;
using MessagePipe;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Infrastructure
{
    public class InputService : IInitializable, ITickable
    {
        [Inject] private readonly IPublisher<BuildingTypeSelectedDTO> _selectPublisher;
        [Inject] private readonly IPublisher<RemoveBuildingDTO> _deletePublisher;
        [Inject] private readonly BuildingSelectionModel _selectionModel;

        public void Initialize()
        {
        }

        public void Tick()
        {
            HandleHotkeys();
        }

        private void HandleHotkeys()
        {
            if (Input.GetKeyDown(KeyCode.Alpha1))
            {
                _selectPublisher.Publish(new BuildingTypeSelectedDTO { Type = BuildingType.House });
            }

            if (Input.GetKeyDown(KeyCode.Alpha2))
            {
                _selectPublisher.Publish(new BuildingTypeSelectedDTO { Type = BuildingType.Farm });
            }

            if (Input.GetKeyDown(KeyCode.Alpha3))
            {
                _selectPublisher.Publish(new BuildingTypeSelectedDTO { Type = BuildingType.Mine });
            }

            if (Input.GetKeyDown(KeyCode.Delete))
            {
                var selectedBuilding = _selectionModel.SelectedBuilding.CurrentValue;
                if (selectedBuilding != null)
                {
                    _deletePublisher.Publish(new RemoveBuildingDTO { Position = selectedBuilding.Position });
                    _selectionModel.DeselectBuilding();
                }
            }
        }
    }
}
