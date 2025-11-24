#nullable enable

using R3;

namespace Domain.Models
{
    public class BuildingSelectionModel
    {
        public ReactiveProperty<BuildingData?> SelectedBuilding { get; private set; }

        public BuildingSelectionModel()
        {
            SelectedBuilding = new ReactiveProperty<BuildingData?>(null);
        }

        public void SelectBuilding(BuildingData? building)
        {
            SelectedBuilding.Value = building;
        }

        public void DeselectBuilding()
        {
            SelectedBuilding.Value = null;
        }
    }
}
