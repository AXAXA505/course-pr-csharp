using System;
using System.Collections.Generic;
using System.Linq;
using static System.Console;

namespace Vending
{
    internal static class Program
    {
        private static void Main()
        {
            OutputEncoding = System.Text.Encoding.UTF8;

            var coffee = new Ingredient("Кофе", Ingredient.IngredientType.Base);
            var tea = new Ingredient("Зелёный чай", Ingredient.IngredientType.Base);
            var milk = new Ingredient("Молоко", Ingredient.IngredientType.Topping);
            var ice = new Ingredient("Лёд", Ingredient.IngredientType.Ice);

            var latte = new Coffee("Латте", "Латте");
            latte.AddIngredient(coffee, 30);
            latte.AddIngredient(milk, 20);
            latte.AddIngredient(ice, 10);
            latte.AddSyrup("Карамель", 10);

            var greenTea = new Tea("Зелёный чай", "Зелёный чай");
            greenTea.AddIngredient(tea, 15);
            greenTea.AddIngredient(ice, 5);

            var cola = new Soda("Кола", "Кола");
            cola.AddIngredient(ice, 10);

            var drinks = new List<BaseDrink> { latte, greenTea, cola };
            var menu = new SortedDictionary<string, BaseDrink>(
                drinks.ToDictionary(drink => drink.Name));

            WriteLine("=== Полиморфное меню (List<BaseDrink>) ===");
            drinks.ForEach(drink => WriteLine(drink));

            WriteLine("\n=== Ассоциативное меню (SortedDictionary) ===");
            foreach (var (name, drink) in menu)
            {
                WriteLine($"{name} — {drink.GetCategory()}");
            }

            var foundDrink = menu.Values.FirstOrDefault(drink => drink.Name == "Кола");
            if (foundDrink is not null)
            {
                WriteLine($"\nFirstOrDefault: найден напиток {foundDrink.Name}");
            }

            var categories = new[] { "Кофе", "Чай", "Газировка" };
            var teaCategory = Array.Find(categories, category => category == "Чай");
            WriteLine($"Find: категория {teaCategory} есть в меню");
            WriteLine($"Find в рецепте: есть ли кофе — {latte.Recipe.HasIngredient(coffee)}");
            WriteLine($"Find сиропа: есть ли карамель — {latte.HasSyrup("Карамель")}");

            var teaNames = drinks
                .Where(drink => drink.GetCategory() == "Чай")
                .Select(drink => drink.Name);
            WriteLine($"Чайные напитки: {string.Join(", ", teaNames)}");

            var latteRecipe = latte.Recipe;
            latteRecipe.SortRequirements();
            var baseCount = latteRecipe.Requirements
                .TakeWhile(requirement =>
                    requirement.Ingredient.Type == Ingredient.IngredientType.Base)
                .Count();
            var basesValid = DrinkOrder.HasRequiredBases(
                latteRecipe.RequirementsSpan[..baseCount]);
            WriteLine(
                $"Базовых ингредиентов в латте: {latteRecipe.CountBaseIngredients()}; " +
                $"проверка через ReadOnlySpan: {basesValid}");

            if (latteRecipe.Requirements.Any(requirement =>
                    requirement.Ingredient.Type == Ingredient.IngredientType.Ice))
            {
                WriteLine("Этот напиток готовится со льдом.");
            }

            var largeRecipe = DrinkOrder.ScaleRequirements(
                latteRecipe, DrinkOrder.CupSize.Large);
            WriteLine("Рецепт для большого стакана: " +
                string.Join("; ", largeRecipe.Select(requirement =>
                    $"{requirement.Ingredient.Name} x {requirement.Amount}")));

            var stock = new List<IngredientContainer>
            {
                new(coffee, new IngredientAmount(150)),
                new(tea, new IngredientAmount(12)),
                new(milk, new IngredientAmount(35)),
                new(ice, new IngredientAmount(15))
            };
            var emptiest = stock.MinBy(container => container.CurrentAmount.Value)!;
            var fullest = stock.MaxBy(container => container.CurrentAmount.Value)!;
            WriteLine($"\nMinBy: {emptiest.Ingredient.Name} — {emptiest.CurrentAmount}");
            WriteLine($"MaxBy: {fullest.Ingredient.Name} — {fullest.CurrentAmount}");

            const decimal kLowStockThreshold = 20m;
            var lowStock = stock
                .Where(container => container.FillPercentage < kLowStockThreshold)
                .ToList();
            var lowStockBackup = lowStock.ToList();
            WriteLine(
                $"Where/ToList: контейнеров ниже {kLowStockThreshold}% — {lowStock.Count}; " +
                $"ToList создал резервную копию из {lowStockBackup.Count} элементов.");

            var mRefillQueue = new LinkedList<WeakReference<IngredientContainer>>();
            lowStock.ForEach(container =>
            {
                var weakReference = new WeakReference<IngredientContainer>(container);
                if (container.Ingredient.Type == Ingredient.IngredientType.Base)
                {
                    mRefillQueue.AddFirst(weakReference);
                }
                else
                {
                    mRefillQueue.AddLast(weakReference);
                }
            });

            var sortedQueue = mRefillQueue
                .Select(weakReference =>
                    weakReference.TryGetTarget(out var container) ? container : null)
                .Where(container => container is not null)
                .Select(container => container!)
                .OrderBy(container => container.Ingredient.Type)
                .ThenBy(container => container.CurrentAmount.Value)
                .ToArray();
            mRefillQueue.Clear();
            Array.ForEach(sortedQueue, container =>
                mRefillQueue.AddLast(new WeakReference<IngredientContainer>(container)));
            mRefillQueue.ToList().ForEach(weakReference =>
            {
                if (weakReference.TryGetTarget(out var container))
                {
                    WriteLine($"Очередь заправки: {container}");
                }
            });

            var emptyRecipe = new Recipe("Проверка очистки");
            var temporaryIngredient = new Ingredient(
                "Временный топпинг", Ingredient.IngredientType.Topping);
            emptyRecipe.AddIngredient(temporaryIngredient, 1);
            WriteLine(
                $"RemoveAll: удалено требований — {emptyRecipe.RemoveIngredient(temporaryIngredient)}; " +
                $"осталось {emptyRecipe.Count}");

            var refilledContainer = lowStock.FirstOrDefault();
            if (refilledContainer is not null)
            {
                PrintRefillResult(refilledContainer.Refill(new IngredientAmount(30)));
                PrintRefillResult(refilledContainer.Refill(new IngredientAmount(0)));
                PrintRefillResult(refilledContainer.Refill(
                    IngredientContainer.MaximumCapacity));

                lowStock.Remove(refilledContainer);
                var queuedReference = mRefillQueue.FirstOrDefault(weakReference =>
                    weakReference.TryGetTarget(out var target) &&
                    ReferenceEquals(target, refilledContainer));
                if (queuedReference is not null)
                {
                    mRefillQueue.Remove(queuedReference);
                }
                WriteLine("Remove: контейнер удалён из списка низких остатков и очереди.");
            }

            PrintParam("Параметр string", "Латте");
            PrintParam("Параметр int", 250);
            PrintParam("Параметр double", DrinkOrder.CupMultipliers[2]);

            var minLevel = 50;
            Func<int, bool> checkCapturedLevel = amount => amount < minLevel;
            minLevel = 150;
            WriteLine(
                $"C#-лямбда захватила переменную: проверка 100 < актуального порога " +
                $"150 — {checkCapturedLevel(100)}");

            var order = new DrinkOrder(recipe => recipe.CountBaseIngredients() > 0);
            var legacyPolicy = new AllowMissingToppingPolicy();
            order.ValidateRecipe(latteRecipe);
            WriteLine(
                $"Проверка объектом политики (ЛР 5): {legacyPolicy.Check(latteRecipe)}; " +
                "проверка Func-лямбдой: true");
            WriteLine($"Короткий чек: {order.FormatReceipt(latte, 250)}");
            order.SetReceiptFormatter((drink, volume) =>
                $"{drink.Name} — {volume} мл; состав: " +
                string.Join("; ", drink.Recipe.Requirements.Select(requirement =>
                    $"{requirement.Ingredient.Name} x {requirement.Amount} г")));
            WriteLine($"Чек техника: {order.FormatReceipt(latte, 250)}");
            order.ConfirmOrder(latteRecipe, stock);

            WriteLine("Остатки после приготовления:");
            stock.ForEach(container => WriteLine($"  {container}"));
        }

        private static void PrintParam<T>(string label, T value) =>
            WriteLine($"{label}: {value}");

        private static void PrintRefillResult(RefillResult result)
        {
            var message = result switch
            {
                RefillOk success =>
                    $"Заправка выполнена: +{success.AmountAdded.Value:0.##} ед.",
                OverflowWarning overflow =>
                    $"Перелив: запрошено {overflow.Requested.Value:0.##}, " +
                    $"доступно {overflow.Available.Value:0.##} ед.",
                InvalidAmount invalid =>
                    $"Некорректное количество для заправки: {invalid.Amount.Value:0.##} ед.",
                _ => throw new ArgumentOutOfRangeException(nameof(result))
            };
            WriteLine(message);
        }
    }
}
