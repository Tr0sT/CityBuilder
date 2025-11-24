#nullable enable

using Domain.Models;

namespace Domain.MessagesDTO
{
    public struct PlaceBuildingDTO
    {
        public BuildingType Type { get; set; }
        public GridPosition Position { get; set; }
    }
}
