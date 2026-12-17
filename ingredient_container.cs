using System;

namespace Vending
{
    public sealed class IngredientContainer
    {
        public static IngredientAmount MaximumCapacity { get; } = new(250);

        public Ingredient Ingredient { get; }
        public IngredientAmount CurrentAmount { get; private set; }
        public IngredientAmount Capacity => MaximumCapacity;
        public decimal FillPercentage => CurrentAmount.Value / Capacity.Value * 100m;

        internal IngredientAmount CurrentAmountForAssembly => CurrentAmount;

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
