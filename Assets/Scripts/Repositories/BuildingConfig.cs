#nullable enable

using Domain.Models;
using System;
using System.Linq;
using UnityEngine;

namespace Repositories
{
    /// <summary>
    /// Конфигурация здания, содержащая информацию о типе, стоимости и уровнях улучшения.
    /// </summary>
    [Serializable]
    public class BuildingConfig
    {
        /// <summary>
        /// Тип здания.
        /// </summary>
        [field: SerializeField] public BuildingType Type { get; private set; }
        
        /// <summary>
        /// Название здания.
        /// </summary>
        [field: SerializeField] public string Name { get; private set; }
        
        /// <summary>
        /// Базовая стоимость постройки здания первого уровня.
        /// </summary>
        [field: SerializeField] public int BaseCost { get; private set; }
        
        /// <summary>
        /// Префаб здания для визуализации.
        /// </summary>
        [field: SerializeField] public GameObject? Prefab { get; private set; }
        
        /// <summary>
        /// Массив данных об уровнях улучшения здания.
        /// </summary>
        [field: SerializeField] public BuildingLevelData[] Levels { get; private set; } = Array.Empty<BuildingLevelData>();

        /// <summary>
        /// Максимальный уровень улучшения здания.
        /// </summary>
        public int MaxLevel => Levels.Length;

        /// <summary>
        /// Получает стоимость постройки или улучшения здания до указанного уровня.
        /// </summary>
        /// <param name="level">Уровень здания.</param>
        /// <returns>Стоимость в золоте.</returns>
        public int GetCostForLevel(int level)
        {
            if (level <= 1)
                return BaseCost;

            var levelData = Levels.FirstOrDefault(l => l.Level == level);
            return levelData?.UpgradeCost ?? 0;
        }

        /// <summary>
        /// Получает доход здания на указанном уровне.
        /// </summary>
        /// <param name="level">Уровень здания.</param>
        /// <returns>Доход в золоте за тик.</returns>
        public int GetIncomeForLevel(int level)
        {
            var levelData = Levels.FirstOrDefault(l => l.Level == level);
            return levelData?.Income ?? 0;
        }
    }
}
