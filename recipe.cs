using System;
using System.Collections.Generic;

namespace Vending
{
    public class Recipe
    {
        private readonly List<Requirement> _requirements = [];
        public string Name { get; }
        public int Count => _requirements.Count;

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

        public IReadOnlyList<Requirement> Requirements => _requirements;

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

            for (var index = 0; index < _requirements.Count; index++)
            {
                var requirement = _requirements[index];
                if (ReferenceEquals(requirement.Ingredient, ingredient))
                {
                    if (amount > int.MaxValue - requirement.Amount)
                    {
                        throw new InvalidRecipeOperationException(
                            "Суммарное количество ингредиента слишком велико.");
                    }

                    requirement.Amount += amount;
                    _requirements[index] = requirement;
                    return true;
                }
            }

            _requirements.Add(new Requirement { Ingredient = ingredient, Amount = amount });
            return true;
        }

        public bool HasIngredient(Ingredient ingredient)
        {
            foreach (var req in _requirements)
            {
                if (ReferenceEquals(req.Ingredient, ingredient))
                {
                    return true;
                }
            }
            return false;
        }

        public override string ToString()
        {
            string result = $"Рецепт \"{Name}\": {_requirements.Count} ингредиент(ов)\n";
            foreach (var req in _requirements)
            {
                result += $"  - {req.Ingredient.Name} x {req.Amount}\n";
            }
            return result.TrimEnd();
        }
    }
}