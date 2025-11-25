#nullable enable

using System;
using System.Collections.Generic;

namespace Domain.Models
{
    /// <summary>
    /// Данные для сохранения состояния игры.
    /// </summary>
    [Serializable]
    public class SaveData
    {
        /// <summary>
        /// Количество золота игрока.
        /// </summary>
        public int Gold;
        
        /// <summary>
        /// Список сохранённых зданий.
        /// </summary>
        public List<BuildingSaveData> Buildings = new();
    }

    /// <summary>
    /// Данные одного здания для сохранения.
    /// </summary>
    [Serializable]
    public class BuildingSaveData
    {
        /// <summary>
        /// Тип здания (числовое значение BuildingType).
        /// </summary>
        public int Type;
        
        /// <summary>
        /// Уровень здания.
        /// </summary>
        public int Level;
        
        /// <summary>
        /// Координата X позиции здания.
        /// </summary>
        public int PositionX;
        
        /// <summary>
        /// Координата Y позиции здания.
        /// </summary>
        public int PositionY;
    }
}
