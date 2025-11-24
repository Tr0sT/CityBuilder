#nullable enable

using Domain.Models;

namespace Domain.MessagesDTO
{
    public struct MoveBuildingDTO
    {
        public GridPosition FromPosition { get; set; }
        public GridPosition ToPosition { get; set; }
    }
}
