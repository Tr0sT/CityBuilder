#nullable enable

using System.Collections.Generic;

namespace Domain.Models
{
    public class GridModel
    {
        private readonly Dictionary<GridPosition, GridCell> _cells = new();
        private readonly int _width;
        private readonly int _height;

        public int Width => _width;
        public int Height => _height;

        public GridModel(int width, int height)
        {
            _width = width;
            _height = height;
            InitializeCells();
        }

        private void InitializeCells()
        {
            for (int x = 0; x < _width; x++)
            {
                for (int y = 0; y < _height; y++)
                {
                    var position = new GridPosition(x, y);
                    _cells[position] = new GridCell(position);
                }
            }
        }

        public bool IsValidPosition(GridPosition position)
        {
            return position.X >= 0 && position.X < _width && 
                   position.Y >= 0 && position.Y < _height;
        }

        public bool IsCellOccupied(GridPosition position)
        {
            if (!IsValidPosition(position))
                return true;

            return _cells.TryGetValue(position, out var cell) && cell.IsOccupied;
        }

        public bool TryPlaceBuilding(GridPosition position, BuildingData building)
        {
            if (!IsValidPosition(position) || IsCellOccupied(position))
                return false;

            if (_cells.TryGetValue(position, out var cell))
            {
                cell.Building = building;
                building.Position = position;
                return true;
            }

            return false;
        }

        public bool TryRemoveBuilding(GridPosition position)
        {
            if (!IsValidPosition(position) || !IsCellOccupied(position))
                return false;

            if (_cells.TryGetValue(position, out var cell))
            {
                cell.Building = null;
                return true;
            }

            return false;
        }

        public BuildingData? GetBuilding(GridPosition position)
        {
            if (_cells.TryGetValue(position, out var cell))
                return cell.Building;

            return null;
        }

        public IEnumerable<BuildingData> GetAllBuildings()
        {
            foreach (var cell in _cells.Values)
            {
                if (cell.IsOccupied)
                    yield return cell.Building;
            }
        }

        public GridCell? GetCell(GridPosition position)
        {
            return _cells.TryGetValue(position, out var cell) ? cell : null;
        }
    }
}
