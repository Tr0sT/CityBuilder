#nullable enable

using Domain.Models;
using Presentation.Views;
using System.Collections.Generic;
using UnityEngine;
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
            if (!Input.GetMouseButtonDown(0))
                return;

            if (_selectionModel.IsInMoveMode)
                return;

            var mousePosition = Input.mousePosition;
            var ray = _mainCamera.ScreenPointToRay(mousePosition);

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
