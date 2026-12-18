using System.Linq;

namespace Vending
{
    public interface IIngredientCheckPolicy
    {
        bool Check(Recipe recipe);
        string ErrorMessage { get; }
    }

    public sealed class StrictCheckPolicy : IIngredientCheckPolicy
    {
        public bool Check(Recipe recipe)
        {
            return recipe.Requirements.Count > 0 &&
                recipe.Requirements.All(requirement => requirement.Amount > 0) &&
                recipe.Requirements.Any(requirement =>
                    requirement.Ingredient.Type == Ingredient.IngredientType.Base) &&
                recipe.Requirements.Any(requirement => requirement.Ingredient.IsTopping);
        }

        public string ErrorMessage => "Для полного рецепта нужны основа и топпинг.";
    }

    public sealed class AllowMissingToppingPolicy : IIngredientCheckPolicy
    {
        public bool Check(Recipe recipe)
        {
            return recipe.Requirements.Any(requirement =>
                requirement.Ingredient.Type == Ingredient.IngredientType.Base);
        }

        public string ErrorMessage => "Отсутствует обязательная основа.";
    }
}
