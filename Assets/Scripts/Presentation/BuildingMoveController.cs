#nullable enable

using Domain.MessagesDTO;
using Domain.Models;
using MessagePipe;
using Presentation.Views;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Presentation
{
    public class BuildingMoveController : IInitializable, ITickable
    {
        [Inject] private readonly BuildingSelectionModel _selectionModel;
        [Inject] private readonly GridModel _gridModel;
        [Inject] private readonly GridView _gridView;
        [Inject] private readonly IPublisher<MoveBuildingDTO> _movePublisher;
        [Inject] private readonly ISubscriber<EnterMoveModeDTO> _enterMoveModeSubscriber;

        private Camera? _mainCamera;
        private bool _isMoveMode;

        public void Initialize()
        {
            _enterMoveModeSubscriber.Subscribe(HandleEnterMoveMode);
        }

        public void Tick()
        {
            if (_mainCamera == null)
                _mainCamera = Camera.main;

            HandleMoveInput();
        }

        private void HandleEnterMoveMode(EnterMoveModeDTO dto)
        {
            if (_selectionModel.SelectedBuilding.CurrentValue != null)
            {
                _isMoveMode = true;
                _selectionModel.IsInMoveMode = true;
            }
        }

        private void HandleMoveInput()
        {
            if (Input.GetKeyDown(KeyCode.M))
            {
                if (_selectionModel.SelectedBuilding.CurrentValue != null)
                {
                    _isMoveMode = true;
                    _selectionModel.IsInMoveMode = true;
                }
            }

            if (!_isMoveMode)
                return;

            if (!Input.GetMouseButtonDown(0))
                return;

            if (_mainCamera == null)
                return;

            var selectedBuilding = _selectionModel.SelectedBuilding.CurrentValue;
            if (selectedBuilding == null)
            {
                _isMoveMode = false;
                _selectionModel.IsInMoveMode = false;
                return;
            }

            var mousePosition = Input.mousePosition;
            var ray = _mainCamera.ScreenPointToRay(mousePosition);

            if (Physics.Raycast(ray, out var hit))
            {
                var targetPosition = _gridView.GetCellPositionFromWorldPoint(hit.point);

                if (!_gridModel.IsValidPosition(targetPosition))
                {
                    _isMoveMode = false;
                    _selectionModel.IsInMoveMode = false;
                    return;
                }

                if (_gridModel.IsCellOccupied(targetPosition))
                {
                    _isMoveMode = false;
                    _selectionModel.IsInMoveMode = false;
                    return;
                }

                var fromPosition = selectedBuilding.Position;

                _movePublisher.Publish(new MoveBuildingDTO
                {
                    FromPosition = fromPosition,
                    ToPosition = targetPosition
                });

                _isMoveMode = false;
                _selectionModel.IsInMoveMode = false;
            }
        }
    }
}
