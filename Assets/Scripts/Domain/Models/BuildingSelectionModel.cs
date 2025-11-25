#nullable enable

using R3;

namespace Domain.Models
{
    /// <summary>
    /// Модель выбора здания игроком.
    /// </summary>
    public class BuildingSelectionModel
    {
        /// <summary>
        /// Текущее выбранное здание. Реактивное свойство для отслеживания изменений.
        /// </summary>
        public ReactiveProperty<BuildingData?> SelectedBuilding { get; private set; }

        /// <summary>
        /// Флаг режима перемещения здания.
        /// </summary>
        public bool IsInMoveMode { get; set; }

        public BuildingSelectionModel()
        {
            SelectedBuilding = new ReactiveProperty<BuildingData?>(null);
            IsInMoveMode = false;
        }

        /// <summary>
        /// Выбирает здание.
        /// </summary>
        /// <param name="building">Здание для выбора.</param>
        public void SelectBuilding(BuildingData? building)
        {
            SelectedBuilding.Value = building;
        }

        /// <summary>
        /// Снимает выбор здания.
        /// </summary>
        public void DeselectBuilding()
        {
            SelectedBuilding.Value = null;
        }
    }
}
