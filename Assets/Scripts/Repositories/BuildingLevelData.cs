#nullable enable

using System;
using UnityEngine;

namespace Repositories
{
    /// <summary>
    /// Данные об уровне улучшения здания.
    /// </summary>
    [Serializable]
    public class BuildingLevelData
    {
        /// <summary>
        /// Номер уровня.
        /// </summary>
        [field: SerializeField] public int Level { get; private set; }
        
        /// <summary>
        /// Стоимость улучшения до этого уровня.
        /// </summary>
        [field: SerializeField] public int UpgradeCost { get; private set; }
        
        /// <summary>
        /// Доход здания на этом уровне за тик.
        /// </summary>
        [field: SerializeField] public int Income { get; private set; }
    }
}
