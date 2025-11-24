#nullable enable

using System;
using System.Collections.Generic;

namespace Domain.Models
{
    [Serializable]
    public class SaveData
    {
        public int Gold;
        public List<BuildingSaveData> Buildings = new();
    }

    [Serializable]
    public class BuildingSaveData
    {
        public int Type;
        public int Level;
        public int PositionX;
        public int PositionY;
    }
}
