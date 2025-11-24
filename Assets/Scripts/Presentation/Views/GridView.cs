#nullable enable

using Domain.Models;
using System.Collections.Generic;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Presentation.Views
{
    public class GridView : MonoBehaviour, IInitializable
    {
        [SerializeField] private GameObject? _cellPrefab;
        [SerializeField] private Transform? _gridContainer;
        [SerializeField] private Material? _normalMaterial;
        [SerializeField] private Material? _canPlaceMaterial;
        [SerializeField] private Material? _cannotPlaceMaterial;

        [Inject] private GridModel _gridModel = null!;

        private readonly Dictionary<GridPosition, GameObject> _cellObjects = new();
        private readonly Dictionary<GridPosition, Renderer> _cellRenderers = new();
        private GridPosition _currentHighlightedCell = new(-1, -1);

        public void Initialize()
        {
            InitializeGrid();
        }

        private void InitializeGrid()
        {
            if (_cellPrefab == null || _gridContainer == null || _gridModel == null)
                return;

            for (int x = 0; x < _gridModel.Width; x++)
            {
                for (int y = 0; y < _gridModel.Height; y++)
                {
                    var position = new GridPosition(x, y);
                    var cellObject = Instantiate(_cellPrefab, _gridContainer);
                    cellObject.transform.position = new Vector3(x, 0, y);
                    cellObject.name = $"Cell_{x}_{y}";

                    _cellObjects[position] = cellObject;

                    var renderer = cellObject.GetComponent<Renderer>();
                    if (renderer != null && _normalMaterial != null)
                    {
                        _cellRenderers[position] = renderer;
                        renderer.material = _normalMaterial;
                    }
                }
            }
        }

        public void HighlightCell(GridPosition position, bool canPlace)
        {
            ClearHighlight();

            if (!_gridModel.IsValidPosition(position))
                return;

            _currentHighlightedCell = position;

            if (_cellRenderers.TryGetValue(position, out var renderer))
            {
                var material = canPlace ? _canPlaceMaterial : _cannotPlaceMaterial;
                if (material != null)
                    renderer.material = material;
            }
        }

        public void ClearHighlight()
        {
            if (_currentHighlightedCell.X < 0 || _currentHighlightedCell.Y < 0)
                return;

            if (_cellRenderers.TryGetValue(_currentHighlightedCell, out var renderer) && _normalMaterial != null)
            {
                renderer.material = _normalMaterial;
            }

            _currentHighlightedCell = new GridPosition(-1, -1);
        }

        public GridPosition GetCellPositionFromWorldPoint(Vector3 worldPoint)
        {
            int x = Mathf.RoundToInt(worldPoint.x);
            int y = Mathf.RoundToInt(worldPoint.z);
            return new GridPosition(x, y);
        }
    }
}
