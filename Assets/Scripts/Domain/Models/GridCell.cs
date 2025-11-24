#nullable enable

namespace Domain.Models
{
    public class GridCell
    {
        public GridPosition Position { get; set; }
        public BuildingData? Building { get; set; }
        public bool IsOccupied => Building != null;

        public GridCell(GridPosition position)
        {
            Position = position;
            Building = null;
        }
    }
}
