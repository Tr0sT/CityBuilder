#nullable enable

using Domain.Models;

namespace Domain.MessagesDTO
{
    public struct BuildingMovedDTO
    {
        public GridPosition FromPosition { get; set; }
        public GridPosition ToPosition { get; set; }
        public BuildingData Building { get; set; }
    }
}
