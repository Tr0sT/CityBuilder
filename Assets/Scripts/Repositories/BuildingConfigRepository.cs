#nullable enable

using Domain.Models;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Repositories
{
    [CreateAssetMenu(fileName = "BuildingConfigs", menuName = "CityBuilder/Building Configs")]
    public class BuildingConfigRepository : ScriptableObject
    {
        [SerializeField] private List<BuildingConfig> _buildings = new();

        private Dictionary<BuildingType, BuildingConfig>? _buildingDict;

        public void Initialize()
        {
            _buildingDict = _buildings.ToDictionary(b => b.Type);
        }

        public BuildingConfig? GetConfig(BuildingType type)
        {
            if (_buildingDict == null)
                Initialize();

            return _buildingDict.TryGetValue(type, out var config) ? config : null;
        }

        public IEnumerable<BuildingConfig> GetAllConfigs()
        {
            return _buildings;
        }

        public bool HasConfig(BuildingType type)
        {
            if (_buildingDict == null)
                Initialize();

            return _buildingDict.ContainsKey(type);
        }
    }
}
