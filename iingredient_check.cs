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
            if (recipe.Count == 0)
            {
                return false;
            }

            var hasBase = false;
            var hasTopping = false;
            foreach (var requirement in recipe.Requirements)
            {
                if (requirement.Amount <= 0)
                {
                    return false;
                }

                hasBase |= requirement.Ingredient.Type == Ingredient.IngredientType.Base;
                hasTopping |= requirement.Ingredient.IsTopping;
            }

            return hasBase && hasTopping;
        }

        public string ErrorMessage => "Для полного рецепта нужны основа и топпинг.";
    }

    public sealed class AllowMissingToppingPolicy : IIngredientCheckPolicy
    {
        public bool Check(Recipe recipe)
        {
            if (recipe.Count == 0)
            {
                return false;
            }

            var hasBase = false;
            foreach (var requirement in recipe.Requirements)
            {
                if (requirement.Ingredient.Type == Ingredient.IngredientType.Base)
                {
                    hasBase = true;
                }
            }

            return hasBase;
        }

        public string ErrorMessage => "Отсутствует обязательная основа.";
    }
}
