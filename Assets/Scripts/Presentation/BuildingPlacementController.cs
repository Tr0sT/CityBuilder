#nullable enable

using Domain.MessagesDTO;
using Domain.Models;
using MessagePipe;
using Presentation.Views;
using Repositories;
using System.Collections.Generic;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Presentation
{
    public class BuildingPlacementController : IInitializable, ITickable
    {
        [Inject] private readonly GridModel _gridModel;
        [Inject] private readonly GridView _gridView;
        [Inject] private readonly BuildingConfigRepository _configRepository;
        [Inject] private readonly ISubscriber<BuildingTypeSelectedDTO> _typeSelectedSubscriber;
        [Inject] private readonly ISubscriber<BuildingPlacedDTO> _placedSubscriber;
        [Inject] private readonly ISubscriber<BuildingRemovedDTO> _removedSubscriber;
        [Inject] private readonly ISubscriber<BuildingMovedDTO> _movedSubscriber;
        [Inject] private readonly IPublisher<PlaceBuildingDTO> _placePublisher;

        private readonly Dictionary<GridPosition, BuildingView> _buildingViews = new();
        private BuildingType _selectedBuildingType = BuildingType.None;
        private GameObject? _ghostObject;
        private Camera? _mainCamera;

        public void Initialize()
        {
            _mainCamera = Camera.main;
            _typeSelectedSubscriber.Subscribe(HandleBuildingTypeSelected);
            _placedSubscriber.Subscribe(HandleBuildingPlaced);
            _removedSubscriber.Subscribe(HandleBuildingRemoved);
            _movedSubscriber.Subscribe(HandleBuildingMoved);
        }

        public void Tick()
        {
            if (_selectedBuildingType == BuildingType.None)
            {
                if (_ghostObject != null)
                {
                    Object.Destroy(_ghostObject);
                    _ghostObject = null;
                }
                _gridView.ClearHighlight();
                return;
            }

            UpdateGhostPosition();
            HandlePlacementInput();
        }

        private void HandleBuildingTypeSelected(BuildingTypeSelectedDTO dto)
        {
            _selectedBuildingType = dto.Type;
        }

        private void HandleBuildingPlaced(BuildingPlacedDTO dto)
        {
            var config = _configRepository.GetConfig(dto.Building.Type);
            if (config == null || config.Prefab == null)
                return;

            var buildingObject = Object.Instantiate(config.Prefab);
            var buildingView = buildingObject.GetComponent<BuildingView>();
            if (buildingView == null)
                buildingView = buildingObject.AddComponent<BuildingView>();

            buildingView.Initialize(dto.Building.Type, dto.Building.Position, dto.Building);
            _buildingViews[dto.Building.Position] = buildingView;
        }

        private void HandleBuildingRemoved(BuildingRemovedDTO dto)
        {
            if (_buildingViews.TryGetValue(dto.Position, out var buildingView))
            {
                Object.Destroy(buildingView.gameObject);
                _buildingViews.Remove(dto.Position);
            }
        }

        private void HandleBuildingMoved(BuildingMovedDTO dto)
        {
            if (_buildingViews.TryGetValue(dto.FromPosition, out var buildingView))
            {
                _buildingViews.Remove(dto.FromPosition);
                buildingView.UpdatePosition(dto.ToPosition);
                _buildingViews[dto.ToPosition] = buildingView;
            }
        }

        private void UpdateGhostPosition()
        {
            if (_mainCamera == null)
                return;

            var mousePosition = Input.mousePosition;
            var ray = _mainCamera.ScreenPointToRay(mousePosition);

            if (Physics.Raycast(ray, out var hit))
            {
                var gridPosition = _gridView.GetCellPositionFromWorldPoint(hit.point);
                var canPlace = _gridModel.IsValidPosition(gridPosition) && !_gridModel.IsCellOccupied(gridPosition);

                _gridView.HighlightCell(gridPosition, canPlace);

                if (_ghostObject == null)
                {
                    var config = _configRepository.GetConfig(_selectedBuildingType);
                    if (config != null && config.Prefab != null)
                    {
                        _ghostObject = Object.Instantiate(config.Prefab);
                        var renderer = _ghostObject.GetComponentInChildren<Renderer>();
                        if (renderer != null)
                        {
                            var material = renderer.material;
                            var color = material.color;
                            color.a = 0.5f;
                            material.color = color;
                        }
                    }
                }

                if (_ghostObject != null)
                {
                    _ghostObject.transform.position = new Vector3(gridPosition.X, 0.1f, gridPosition.Y);
                }
            }
        }

        private void HandlePlacementInput()
        {
            if (!Input.GetMouseButtonDown(0))
                return;

            var mousePosition = Input.mousePosition;
            var ray = _mainCamera.ScreenPointToRay(mousePosition);

            if (Physics.Raycast(ray, out var hit))
            {
                var gridPosition = _gridView.GetCellPositionFromWorldPoint(hit.point);

                if (_gridModel.IsValidPosition(gridPosition) && !_gridModel.IsCellOccupied(gridPosition))
                {
                    _placePublisher.Publish(new PlaceBuildingDTO
                    {
                        Type = _selectedBuildingType,
                        Position = gridPosition,
                        Level = 1,
                        IsLoadOperation = false
                    });
                }
            }
        }
    }
}
