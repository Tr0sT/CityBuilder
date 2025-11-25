#nullable enable

using R3;

namespace Domain.Models
{
    /// <summary>
    /// Данные о здании на карте.
    /// </summary>
    public class BuildingData
    {
        /// <summary>
        /// Тип здания.
        /// </summary>
        public BuildingType Type { get; set; }
        
        /// <summary>
        /// Позиция здания на сетке.
        /// </summary>
        public GridPosition Position { get; set; }
        
        /// <summary>
        /// Текущий уровень здания. Реактивное свойство для отслеживания изменений.
        /// </summary>
        public ReactiveProperty<int> CurrentLevel { get; private set; }

        /// <summary>
        /// Инициализирует данные здания.
        /// </summary>
        /// <param name="type">Тип здания.</param>
        /// <param name="position">Позиция на сетке.</param>
        /// <param name="initialLevel">Начальный уровень здания.</param>
        public BuildingData(BuildingType type, GridPosition position, int initialLevel = 1)
        {
            Type = type;
            Position = position;
            CurrentLevel = new ReactiveProperty<int>(initialLevel);
        }
    }
}
