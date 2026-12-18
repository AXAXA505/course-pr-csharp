using System;
using System.Collections.Generic;
using System.Linq;

namespace Vending
{
    public sealed class DrinkOrder
    {
        public enum CupSize
        {
            Small,
            Medium,
            Large
        }

        private static readonly double[] s_cupMultipliers = [0.5, 1.0, 1.5];
        private Func<Recipe, bool> _ingredientCheck;
        private Func<BaseDrink, int, string> _receiptFormatter;

        public static ReadOnlySpan<double> CupMultipliers => s_cupMultipliers;

        public DrinkOrder(Func<Recipe, bool> ingredientCheck)
        {
            _ingredientCheck = ingredientCheck ??
                throw new ArgumentNullException(nameof(ingredientCheck));
            _receiptFormatter = (drink, volume) => $"{drink.Name} — {volume} мл";
        }

        public void SetIngredientCheck(Func<Recipe, bool> ingredientCheck)
        {
            _ingredientCheck = ingredientCheck ??
                throw new ArgumentNullException(nameof(ingredientCheck));
        }

        public void SetReceiptFormatter(Func<BaseDrink, int, string> receiptFormatter)
        {
            _receiptFormatter = receiptFormatter ??
                throw new ArgumentNullException(nameof(receiptFormatter));
        }

        public string FormatReceipt(BaseDrink drink, int volume) =>
            _receiptFormatter(drink, volume);

        public static List<Requirement> ScaleRequirements(Recipe recipe, CupSize size)
        {
            var multiplier = s_cupMultipliers[(int)size];
            return recipe.Requirements
                .Select(requirement => new Requirement
                {
                    Ingredient = requirement.Ingredient,
                    Amount = (int)Math.Round(requirement.Amount * multiplier)
                })
                .ToList();
        }

        public static bool HasRequiredBases(ReadOnlySpan<Requirement> requirements)
        {
            if (requirements.IsEmpty)
            {
                return false;
            }

            foreach (var requirement in requirements)
            {
                if (requirement.Ingredient.Type != Ingredient.IngredientType.Base ||
                    requirement.Amount <= 0)
                {
                    return false;
                }
            }

            return true;
        }

        public void ValidateRecipe(Recipe recipe)
        {
            ArgumentNullException.ThrowIfNull(recipe);
            if (!_ingredientCheck(recipe))
            {
                throw new NoIngredientsAvailableException(
                    $"Невозможно приготовить рецепт \"{recipe.Name}\": " +
                    "отсутствует обязательный ингредиент.");
            }
        }

        public void ConfirmOrder(
            Recipe recipe,
            IReadOnlyCollection<IngredientContainer> containers)
        {
            ArgumentNullException.ThrowIfNull(recipe);
            ArgumentNullException.ThrowIfNull(containers);
            ValidateRecipe(recipe);

            var duplicate = containers
                .GroupBy(container => container.Ingredient)
                .FirstOrDefault(group => group.Count() > 1);
            if (duplicate is not null)
            {
                throw new InvalidRecipeOperationException(
                    $"Для ингредиента \"{duplicate.Key.Name}\" задано несколько контейнеров.");
            }

            var allocations = recipe.Requirements
                .Select(requirement =>
                {
                    var container = containers.FirstOrDefault(candidate =>
                        ReferenceEquals(candidate.Ingredient, requirement.Ingredient));
                    if (container is null)
                    {
                        throw new NoIngredientsAvailableException(
                            $"Нет контейнера для ингредиента \"{requirement.Ingredient.Name}\".");
                    }

                    return (Container: container, Amount: new IngredientAmount(requirement.Amount));
                })
                .GroupBy(allocation => allocation.Container)
                .Select(group => (
                    Container: group.Key,
                    Amount: group.Aggregate(
                        new IngredientAmount(0),
                        (total, allocation) => total + allocation.Amount)))
                .ToList();

            var insufficient = allocations.FirstOrDefault(allocation =>
                allocation.Amount > allocation.Container.CurrentAmount);
            if (insufficient.Container is not null)
            {
                throw new NoIngredientsAvailableException(
                    $"Недостаточно ингредиента \"{insufficient.Container.Ingredient.Name}\": " +
                    $"нужно {insufficient.Amount}, в наличии {insufficient.Container.CurrentAmount}.");
            }

            allocations.ForEach(allocation => allocation.Container.Remove(allocation.Amount));
        }
    }
}
