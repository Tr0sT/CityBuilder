#nullable enable

using Domain.Models;

namespace Domain.MessagesDTO
{
    public struct BuildingUpgradedDTO
    {
        public GridPosition Position { get; set; }
        public int NewLevel { get; set; }
    }
}
