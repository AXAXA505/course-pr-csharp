using System;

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
    }
}
