using System;
using static System.Console;

namespace Vending
{
    class Program
    {
        static void Main()
        {
            OutputEncoding = System.Text.Encoding.UTF8;

            var coffeeIngredient = new Ingredient("Кофе", Ingredient.IngredientType.Base);
            var recipe = new Recipe("Латте");
            recipe.AddIngredient(coffeeIngredient, 10);
            recipe.AddIngredient(coffeeIngredient, new IngredientAmount(5));
            WriteLine("\n=== Перегрузка функций и методов ===");
            WriteLine("Recipe.AddIngredient(int): добавлено 10");
            WriteLine("Recipe.AddIngredient(IngredientAmount): добавлено 5");
            WriteLine(recipe);

            var amount = new IngredientAmount(5);
            amount += new IngredientAmount(3);
            amount -= new IngredientAmount(2);
            WriteLine("\n=== Перегрузка операторов ===");
            WriteLine($"5 + 3 - 2 = {amount}");
            WriteLine($"amount == 6: {amount == new IngredientAmount(6)}");
            WriteLine($"amount != 7: {amount != new IngredientAmount(7)}");

            var container = new IngredientContainer(
                coffeeIngredient, new IngredientAmount(20));
            WriteLine("\n=== Переопределение ToString() ===");
            WriteLine(container);

            WriteLine("\n=== Internal ===");
            WriteLine($"Запас через internal-член сборки: {container.CurrentAmountForAssembly}");

            WriteLine("\n=== Шаблонная функция ===");
            WriteLine($"SafeDivide<int>(20, 4) = {NumericMath.SafeDivide(20, 4)}");
            WriteLine($"SafeDivide<decimal>(20, 4) = {NumericMath.SafeDivide(20m, 4m)}");

            WriteLine("\n=== Шаблонный класс ===");
            var coffeeCatalog = new DrinkCatalog<Coffee>();
            coffeeCatalog.Add(new Coffee("Латте", "Рецепт Латте"));
            WriteLine($"Кофе «Латте»: " +
                $"{coffeeCatalog.FindBy(item => item.Name, "Латте").Count}");

            var teaCatalog = new DrinkCatalog<Tea>();
            teaCatalog.Add(new Tea("Зелёный чай", "Рецепт зелёного чая"));
            WriteLine($"Чай «Зелёный чай»: " +
                $"{teaCatalog.FindBy(item => item.Name, "Зелёный чай").Count}");
        }
    }
}
