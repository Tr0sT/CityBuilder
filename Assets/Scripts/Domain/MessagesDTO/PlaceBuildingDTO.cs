#nullable enable

using Domain.Models;

namespace Domain.MessagesDTO
{
    public struct PlaceBuildingDTO
    {
        public BuildingType Type { get; set; }
        public GridPosition Position { get; set; }
        public int Level { get; set; }
        public bool IsLoadOperation { get; set; }
    }
}
