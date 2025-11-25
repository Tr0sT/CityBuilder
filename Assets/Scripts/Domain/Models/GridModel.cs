#nullable enable

using System.Collections.Generic;

namespace Domain.Models
{
    /// <summary>
    /// Модель сетки карты, управляющая размещением зданий.
    /// </summary>
    public class GridModel
    {
        private readonly Dictionary<GridPosition, GridCell> _cells = new();
        private readonly int _width;
        private readonly int _height;

        /// <summary>
        /// Ширина сетки.
        /// </summary>
        public int Width => _width;
        
        /// <summary>
        /// Высота сетки.
        /// </summary>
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

        /// <summary>
        /// Проверяет, находится ли позиция в пределах сетки.
        /// </summary>
        /// <param name="position">Позиция для проверки.</param>
        /// <returns>True, если позиция валидна.</returns>
        public bool IsValidPosition(GridPosition position)
        {
            return position.X >= 0 && position.X < _width && 
                   position.Y >= 0 && position.Y < _height;
        }

        /// <summary>
        /// Проверяет, занята ли ячейка зданием.
        /// </summary>
        /// <param name="position">Позиция ячейки.</param>
        /// <returns>True, если ячейка занята.</returns>
        public bool IsCellOccupied(GridPosition position)
        {
            if (!IsValidPosition(position))
                return true;

            return _cells.TryGetValue(position, out var cell) && cell.IsOccupied;
        }

        /// <summary>
        /// Пытается разместить здание на указанной позиции.
        /// </summary>
        /// <param name="position">Позиция для размещения.</param>
        /// <param name="building">Данные здания.</param>
        /// <returns>True, если размещение успешно.</returns>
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

        /// <summary>
        /// Пытается удалить здание с указанной позиции.
        /// </summary>
        /// <param name="position">Позиция здания.</param>
        /// <returns>True, если удаление успешно.</returns>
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

        /// <summary>
        /// Получает здание на указанной позиции.
        /// </summary>
        /// <param name="position">Позиция здания.</param>
        /// <returns>Данные здания или null, если ячейка пуста.</returns>
        public BuildingData? GetBuilding(GridPosition position)
        {
            if (_cells.TryGetValue(position, out var cell))
                return cell.Building;

            return null;
        }

        /// <summary>
        /// Получает все здания на карте.
        /// </summary>
        /// <returns>Коллекция всех зданий.</returns>
        public IEnumerable<BuildingData> GetAllBuildings()
        {
            foreach (var cell in _cells.Values)
            {
                if (cell.IsOccupied)
                    yield return cell.Building;
            }
        }

        /// <summary>
        /// Получает ячейку сетки по позиции.
        /// </summary>
        /// <param name="position">Позиция ячейки.</param>
        /// <returns>Ячейка или null, если позиция невалидна.</returns>
        public GridCell? GetCell(GridPosition position)
        {
            return _cells.TryGetValue(position, out var cell) ? cell : null;
        }
    }
}
