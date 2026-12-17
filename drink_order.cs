using System;
using System.Collections.Generic;

namespace Vending
{
    public sealed class DrinkOrder
    {
        private IIngredientCheckPolicy _checkPolicy;

        public DrinkOrder(IIngredientCheckPolicy policy)
        {
            _checkPolicy = policy ?? throw new ArgumentNullException(nameof(policy));
        }

        public void SetIngredientCheckPolicy(IIngredientCheckPolicy policy)
        {
            _checkPolicy = policy ?? throw new ArgumentNullException(nameof(policy));
        }

        public void ValidateRecipe(Recipe recipe)
        {
            ArgumentNullException.ThrowIfNull(recipe);

            if (!_checkPolicy.Check(recipe))
            {
                throw new NoIngredientsAvailableException(
                    $"Невозможно приготовить рецепт \"{recipe.Name}\": {_checkPolicy.ErrorMessage}");
            }
        }

        public void ConfirmOrder(Recipe recipe, IReadOnlyCollection<IngredientContainer> containers)
        {
            ArgumentNullException.ThrowIfNull(recipe);
            ArgumentNullException.ThrowIfNull(containers);
            ValidateRecipe(recipe);

            var containersByIngredient = new Dictionary<Ingredient, IngredientContainer>();
            foreach (var container in containers)
            {
                ArgumentNullException.ThrowIfNull(container);
                if (!containersByIngredient.TryAdd(container.Ingredient, container))
                {
                    throw new InvalidRecipeOperationException(
                        $"Для ингредиента \"{container.Ingredient.Name}\" задано несколько контейнеров.");
                }
            }

            var requiredByContainer = new Dictionary<IngredientContainer, IngredientAmount>();
            foreach (var requirement in recipe.Requirements)
            {
                if (!containersByIngredient.TryGetValue(requirement.Ingredient, out var container))
                {
                    throw new NoIngredientsAvailableException(
                        $"Нет контейнера для ингредиента \"{requirement.Ingredient.Name}\".");
                }

                var requiredAmount = new IngredientAmount(requirement.Amount);
                requiredByContainer.TryGetValue(container, out var alreadyRequired);
                requiredByContainer[container] = alreadyRequired + requiredAmount;
            }

            foreach (var (container, requiredAmount) in requiredByContainer)
            {
                if (requiredAmount > container.CurrentAmount)
                {
                    throw new NoIngredientsAvailableException(
                        $"Недостаточно ингредиента \"{container.Ingredient.Name}\": " +
                        $"нужно {requiredAmount}, в наличии {container.CurrentAmount}.");
                }
            }

            foreach (var (container, requiredAmount) in requiredByContainer)
            {
                container.Remove(requiredAmount);
            }
        }
    }
}
