#nullable enable

using Domain.MessagesDTO;
using Domain.Models;
using MessagePipe;
using UnityEngine.InputSystem;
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
            var keyboard = Keyboard.current;
            if (keyboard == null)
                return;

            if (keyboard.digit1Key.wasPressedThisFrame)
            {
                _selectPublisher.Publish(new BuildingTypeSelectedDTO { Type = BuildingType.House });
            }

            if (keyboard.digit2Key.wasPressedThisFrame)
            {
                _selectPublisher.Publish(new BuildingTypeSelectedDTO { Type = BuildingType.Farm });
            }

            if (keyboard.digit3Key.wasPressedThisFrame)
            {
                _selectPublisher.Publish(new BuildingTypeSelectedDTO { Type = BuildingType.Mine });
            }

            if (keyboard.deleteKey.wasPressedThisFrame)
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
