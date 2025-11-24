#nullable enable

using Domain.Models;
using Presentation.Views;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using VContainer;
using VContainer.Unity;

namespace Presentation
{
    public class BuildingSelectionController : ITickable
    {
        [Inject] private readonly BuildingSelectionModel _selectionModel;
        [Inject] private readonly GridModel _gridModel;
        [Inject] private readonly GridView _gridView;

        private Camera? _mainCamera;

        public void Tick()
        {
            if (_mainCamera == null)
                _mainCamera = Camera.main;

            HandleSelectionInput();
        }

        private void HandleSelectionInput()
        {
            var mouse = Mouse.current;
            if (mouse == null || !mouse.leftButton.wasPressedThisFrame)
                return;

            var mousePosition = mouse.position.ReadValue();
            var ray = _mainCamera.ScreenPointToRay(new Vector3(mousePosition.x, mousePosition.y, 0));

            if (Physics.Raycast(ray, out var hit))
            {
                var gridPosition = _gridView.GetCellPositionFromWorldPoint(hit.point);
                var building = _gridModel.GetBuilding(gridPosition);

                if (building != null)
                {
                    _selectionModel.SelectBuilding(building);
                }
                else
                {
                    _selectionModel.DeselectBuilding();
                }
            }
        }
    }
}
