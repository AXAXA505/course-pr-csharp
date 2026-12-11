using System;
using static System.Console;

namespace Vending
{
    using DrinkCatalog = System.Collections.Generic.List<BaseDrink>; // псевдоним типа

    class Program
    {
        private static void AddSyrup(ISweetenable drink, string name, int amount)
        {
            drink.AddSyrup(name, amount);
            WriteLine($"Сироп найден через интерфейс: {drink.HasSyrup(name)}");
        }

        static void Main()
        {
            OutputEncoding = System.Text.Encoding.UTF8;

            var coffee = new Coffee("Латте", "Рецепт Латте");
            var tea = new Tea("Зелёный чай", "Рецепт зелёного чая");
            var soda = new Soda("Кола", "Рецепт Колы");
            BaseDrink baseReference = coffee;

            // === Раннее и позднее связывание ===
            WriteLine("\n=== Раннее и позднее связывание ===");
            WriteLine($"BaseDrink.GetKind(): {baseReference.GetKind()}");
            WriteLine($"Coffee.GetKind(): {coffee.GetKind()}");
            WriteLine($"Виртуальный GetCategory(): {baseReference.GetCategory()}");

            // === Интерфейс ISweetenable и проверка типа ===
            WriteLine("\n=== Интерфейс ISweetenable и проверка типа ===");
            DrinkCatalog drinks = [coffee, tea, soda];
            foreach (var drink in drinks)
            {
                if (drink is ISweetenable sweetenable)
                {
                    AddSyrup(sweetenable, "Ванильный", 15);
                }
                else
                {
                    WriteLine($"{drink.Name}: сиропы не поддерживаются.");
                }

                var maybeSweetenable = drink as ISweetenable;
                WriteLine($"Приведение as ISweetenable: {(maybeSweetenable is null ? "нет" : "да")}");
            }

            // === IComparable<Coffee>: сортировка по названию ===
            WriteLine("\n=== IComparable<Coffee>: сортировка по названию ===");
            Coffee[] coffees =
            [
                new Coffee("Раф", "Рецепт рафа"),
                new Coffee("Американо", "Рецепт американо"),
                new Coffee("Латте", "Рецепт латте")
            ];
            Array.Sort(coffees);
            foreach (var sortedCoffee in coffees)
            {
                WriteLine(sortedCoffee.Name);
            }

            // === Исключение предметной области и finally ===
            WriteLine("\n=== Исключение предметной области и finally ===");
            try
            {
                AddSyrup(coffee, "Сироп с неверным количеством", 0);
            }
            catch (InvalidRecipeOperationException error)
            {
                WriteLine($"Добавление отклонено: {error.Message}");
            }
            finally
            {
                WriteLine("Попытка добавления сиропа завершена.");
            }

            // === Проверка рецепта с разными политиками ===
            WriteLine("\n=== Проверка рецепта с разными политиками ===");
            var baseIngredient = new Ingredient("Кофе", Ingredient.IngredientType.Base);
            var recipe = new Recipe("Латте");
            recipe.AddIngredient(baseIngredient, 20);
            WriteLine("В рецепте есть основа, но не добавлен топпинг.");

            var order = new DrinkOrder(new StrictCheckPolicy());
            try
            {
                order.ValidateRecipe(recipe);
                WriteLine("Строгая политика: рецепт прошёл проверку.");
            }
            catch (NoIngredientsAvailableException error)
            {
                WriteLine($"Строгая политика отклонила рецепт: {error.Message}");
            }

            order.SetIngredientCheckPolicy(new AllowMissingToppingPolicy());
            try
            {
                order.ValidateRecipe(recipe);
                WriteLine("Мягкая политика: рецепт прошёл проверку, можно готовить.");
            }
            catch (NoIngredientsAvailableException error)
            {
                WriteLine($"Мягкая политика отклонила рецепт: {error.Message}");
            }

            // === Проверка обязательной основы ===
            WriteLine("\n=== Проверка обязательной основы ===");
            var topping = new Ingredient("Карамель", Ingredient.IngredientType.Topping);
            var recipeWithoutBase = new Recipe("Кофе без основы");
            recipeWithoutBase.AddIngredient(topping, 5);
            try
            {
                order.ValidateRecipe(recipeWithoutBase);
                WriteLine("Рецепт прошёл проверку.");
            }
            catch (NoIngredientsAvailableException error)
            {
                WriteLine($"Приготовление запрещено: {error.Message}");
            }

            // === Конец программы ===
            WriteLine("\n=== Конец программы ===");
        }
    }
}