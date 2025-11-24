#nullable enable

using R3;

namespace Domain.Models
{
    public class ResourceModel
    {
        public ReactiveProperty<int> Gold { get; private set; }

        public ResourceModel(int initialGold = 1000)
        {
            Gold = new ReactiveProperty<int>(initialGold);
        }

        public bool CanAfford(int cost)
        {
            return Gold.CurrentValue >= cost;
        }

        public bool Spend(int amount)
        {
            if (!CanAfford(amount))
                return false;

            Gold.Value -= amount;
            return true;
        }

        public void Add(int amount)
        {
            if (amount > 0)
            {
                Gold.Value += amount;
            }
        }
    }
}
