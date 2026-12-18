using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;

namespace Vending
{
    public class Recipe
    {
        private readonly List<Requirement> _requirements = [];
        public string Name { get; }
        public int Count => _requirements.Count;
        public IReadOnlyList<Requirement> Requirements => _requirements;
        public ReadOnlySpan<Requirement> RequirementsSpan =>
            CollectionsMarshal.AsSpan(_requirements);

        public Recipe() : this("unknown") { }

        public Recipe(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                Console.WriteLine("[Recipe] Ошибка: имя рецепта не может быть пустым. Установлено имя \"unknown\".");
                Name = "unknown";
            }
            else
            {
                Name = name;
            }
        }
        public Recipe(Recipe other)
        {
            Name = other.Name;
            _requirements = new List<Requirement>(other._requirements);
            Console.WriteLine($"[Recipe] copy ctor: \"{Name}\"");
        }

        public bool AddIngredient(Ingredient? ingredient, int amount)
        {
            if (amount <= 0)
            {
                throw new InvalidRecipeOperationException(
                    "Количество ингредиента должно быть больше нуля.");
            }

            return AddIngredientCore(ingredient, amount);
        }

        public bool AddIngredient(Ingredient? ingredient, IngredientAmount amount)
        {
            if (amount.Value <= 0 || amount.Value > int.MaxValue
                || decimal.Truncate(amount.Value) != amount.Value)
            {
                throw new InvalidRecipeOperationException(
                    "Количество ингредиента для рецепта должно быть положительным целым числом.");
            }

            return AddIngredientCore(ingredient, decimal.ToInt32(amount.Value));
        }

        private bool AddIngredientCore(Ingredient? ingredient, int amount)
        {
            if (ingredient == null)
            {
                throw new InvalidRecipeOperationException("Нельзя добавить пустой ингредиент.");
            }

            var index = _requirements.FindIndex(
                requirement => ReferenceEquals(requirement.Ingredient, ingredient));
            if (index >= 0)
            {
                var requirement = _requirements[index];
                if (amount > int.MaxValue - requirement.Amount)
                {
                    throw new InvalidRecipeOperationException(
                        "Суммарное количество ингредиента слишком велико.");
                }

                requirement.Amount += amount;
                _requirements[index] = requirement;
                SortRequirements();
                return true;
            }

            _requirements.Add(new Requirement { Ingredient = ingredient, Amount = amount });
            SortRequirements();
            return true;
        }

        public void SortRequirements()
        {
            _requirements.Sort((left, right) => left.Ingredient.Type.CompareTo(right.Ingredient.Type));
        }

        public int RemoveEmptyRequirements() =>
            _requirements.RemoveAll(requirement => requirement.Amount <= 0);

        public int RemoveIngredient(Ingredient ingredient) =>
            _requirements.RemoveAll(requirement =>
                ReferenceEquals(requirement.Ingredient, ingredient));

        public bool HasIngredient(Ingredient ingredient) =>
            _requirements.FindIndex(requirement =>
                ReferenceEquals(requirement.Ingredient, ingredient)) >= 0;

        public int CountBaseIngredients() =>
            _requirements.Count(requirement =>
                requirement.Ingredient.Type == Ingredient.IngredientType.Base);

        public override string ToString()
        {
            var entries = _requirements.Select(requirement =>
                $"  - {requirement.Ingredient.Name} x {requirement.Amount}");
            return $"Рецепт \"{Name}\": {_requirements.Count} ингредиент(ов)\n" +
                string.Join("\n", entries);
        }
    }
}