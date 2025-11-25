#nullable enable

namespace Domain.Models
{
    /// <summary>
    /// Представляет одну ячейку сетки карты.
    /// </summary>
    public class GridCell
    {
        /// <summary>
        /// Позиция ячейки на сетке.
        /// </summary>
        public GridPosition Position { get; set; }
        
        /// <summary>
        /// Здание, расположенное в этой ячейке, или null, если ячейка пуста.
        /// </summary>
        public BuildingData? Building { get; set; }
        
        /// <summary>
        /// Указывает, занята ли ячейка зданием.
        /// </summary>
        public bool IsOccupied => Building != null;

        public GridCell(GridPosition position)
        {
            Position = position;
            Building = null;
        }
    }
}
