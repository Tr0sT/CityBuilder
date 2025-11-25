#nullable enable

namespace Domain.Models
{
    /// <summary>
    /// Перечисление типов зданий в игре.
    /// </summary>
    public enum BuildingType
    {
        /// <summary>
        /// Отсутствие здания.
        /// </summary>
        None = 0,
        
        /// <summary>
        /// Жилой дом.
        /// </summary>
        House = 1,
        
        /// <summary>
        /// Ферма для производства ресурсов.
        /// </summary>
        Farm = 2,
        
        /// <summary>
        /// Шахта для добычи ресурсов.
        /// </summary>
        Mine = 3
    }
}
