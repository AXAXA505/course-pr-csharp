using System;

namespace Vending
{
    public sealed class IngredientContainer
    {
        private const decimal PercentScale = 100m;

        public static IngredientAmount MaximumCapacity { get; } = new(250);

        public Ingredient Ingredient { get; }
        public IngredientAmount CurrentAmount { get; private set; }
        public IngredientAmount Capacity => MaximumCapacity;
        public decimal FillPercentage => CurrentAmount.Value / Capacity.Value * PercentScale;

        public IngredientContainer(Ingredient ingredient)
            : this(ingredient, new IngredientAmount(0))
        {
        }

        public IngredientContainer(Ingredient ingredient, IngredientAmount initialAmount)
        {
            Ingredient = ingredient ?? throw new ArgumentNullException(nameof(ingredient));
            if (initialAmount > MaximumCapacity)
            {
                throw new InvalidRecipeOperationException("Количество превышает вместимость контейнера (250 единиц).");
            }

            CurrentAmount = initialAmount;
        }

        public void Add(IngredientAmount amount)
        {
            EnsurePositive(amount);
            if (amount > MaximumCapacity - CurrentAmount)
            {
                throw new InvalidRecipeOperationException("Недостаточно места в контейнере.");
            }

            CurrentAmount += amount;
        }

        public void Remove(IngredientAmount amount)
        {
            EnsurePositive(amount);
            if (amount > CurrentAmount)
            {
                throw new NoIngredientsAvailableException(
                    $"Недостаточно ингредиента \"{Ingredient.Name}\" в контейнере.");
            }

            CurrentAmount -= amount;
        }

        public RefillResult Refill(IngredientAmount amount)
        {
            if (amount.Value <= 0)
            {
                return new InvalidAmount(amount);
            }

            var available = MaximumCapacity - CurrentAmount;
            if (amount > available)
            {
                return new OverflowWarning(amount, available);
            }

            CurrentAmount += amount;
            return new RefillOk(amount);
        }

        public override string ToString() =>
            $"Контейнер: {Ingredient.Name}; запас: {CurrentAmount}/{Capacity}; заполнен на {FillPercentage:0.##}%.";

        private static void EnsurePositive(IngredientAmount amount)
        {
            if (amount.Value <= 0)
            {
                throw new InvalidRecipeOperationException("Количество должно быть больше нуля.");
            }
        }
    }
}
