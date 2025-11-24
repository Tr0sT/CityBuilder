#nullable enable

using Domain.Models;
using System;
using UnityEngine;

namespace Repositories
{
    [Serializable]
    public class BuildingConfig
    {
        [field: SerializeField] public BuildingType Type { get; private set; }
        [field: SerializeField] public string Name { get; private set; }
        [field: SerializeField] public int BaseCost { get; private set; }
        [field: SerializeField] public int BaseIncome { get; private set; }
        [field: SerializeField] public int MaxLevel { get; private set; }
        [field: SerializeField] public int UpgradeCostMultiplier { get; private set; }
        [field: SerializeField] public GameObject? Prefab { get; private set; }

        public int GetCostForLevel(int level)
        {
            if (level <= 1)
                return BaseCost;

            return BaseCost * (int)Math.Pow(UpgradeCostMultiplier, level - 1);
        }

        public int GetIncomeForLevel(int level)
        {
            if (level <= 1)
                return BaseIncome;

            return BaseIncome * level;
        }
    }
}
