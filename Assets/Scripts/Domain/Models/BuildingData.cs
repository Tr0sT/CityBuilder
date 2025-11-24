#nullable enable

using R3;

namespace Domain.Models
{
    public class BuildingData
    {
        public BuildingType Type { get; set; }
        public GridPosition Position { get; set; }
        public ReactiveProperty<int> CurrentLevel { get; private set; }

        public BuildingData(BuildingType type, GridPosition position, int initialLevel = 1)
        {
            Type = type;
            Position = position;
            CurrentLevel = new ReactiveProperty<int>(initialLevel);
        }
    }
}
