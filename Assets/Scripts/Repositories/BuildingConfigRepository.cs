#nullable enable

using Domain.Models;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Repositories
{
    /// <summary>
    /// Хранилище конфигураций зданий. ScriptableObject для настройки параметров зданий в редакторе.
    /// </summary>
    [CreateAssetMenu(fileName = "BuildingConfigs", menuName = "CityBuilder/Building Configs")]
    public class BuildingConfigRepository : ScriptableObject
    {
        [SerializeField] private List<BuildingConfig> _buildings = new();

        private Dictionary<BuildingType, BuildingConfig>? _buildingDict;

        /// <summary>
        /// Инициализирует внутренний словарь конфигураций для быстрого доступа по типу здания.
        /// </summary>
        public void Initialize()
        {
            _buildingDict = _buildings.ToDictionary(b => b.Type);
        }

        /// <summary>
        /// Получает конфигурацию здания по типу.
        /// </summary>
        /// <param name="type">Тип здания.</param>
        /// <returns>Конфигурация здания или null, если не найдена.</returns>
        public BuildingConfig? GetConfig(BuildingType type)
        {
            if (_buildingDict == null)
                Initialize();

            return _buildingDict.TryGetValue(type, out var config) ? config : null;
        }

        /// <summary>
        /// Получает все конфигурации зданий.
        /// </summary>
        /// <returns>Коллекция всех конфигураций зданий.</returns>
        public IEnumerable<BuildingConfig> GetAllConfigs()
        {
            return _buildings;
        }

        /// <summary>
        /// Проверяет наличие конфигурации для указанного типа здания.
        /// </summary>
        /// <param name="type">Тип здания.</param>
        /// <returns>True, если конфигурация существует.</returns>
        public bool HasConfig(BuildingType type)
        {
            if (_buildingDict == null)
                Initialize();

            return _buildingDict.ContainsKey(type);
        }
    }
}
