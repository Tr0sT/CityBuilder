#nullable enable

using R3;

namespace Domain.Models
{
    /// <summary>
    /// Модель ресурсов игрока.
    /// </summary>
    public class ResourceModel
    {
        /// <summary>
        /// Количество золота игрока. Реактивное свойство для отслеживания изменений.
        /// </summary>
        public ReactiveProperty<int> Gold { get; private set; }

        /// <summary>
        /// Инициализирует модель ресурсов с начальным количеством золота.
        /// </summary>
        /// <param name="initialGold">Начальное количество золота.</param>
        public ResourceModel(int initialGold = 1000)
        {
            Gold = new ReactiveProperty<int>(initialGold);
        }

        /// <summary>
        /// Проверяет, достаточно ли золота для покупки.
        /// </summary>
        /// <param name="cost">Стоимость покупки.</param>
        /// <returns>True, если золота достаточно.</returns>
        public bool CanAfford(int cost)
        {
            return Gold.CurrentValue >= cost;
        }

        /// <summary>
        /// Тратит указанное количество золота.
        /// </summary>
        /// <param name="amount">Количество золота для траты.</param>
        /// <returns>True, если операция успешна.</returns>
        public bool Spend(int amount)
        {
            if (!CanAfford(amount))
                return false;

            Gold.Value -= amount;
            return true;
        }

        /// <summary>
        /// Добавляет золото игроку.
        /// </summary>
        /// <param name="amount">Количество золота для добавления.</param>
        public void Add(int amount)
        {
            if (amount > 0)
            {
                Gold.Value += amount;
            }
        }
    }
}
