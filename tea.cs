using System;
using System.Collections.Generic;

namespace Vending
{
    public sealed class Tea : BaseDrink, ISweetenable
    {
        private readonly List<(string Name, int Amount)> _syrups = [];

        public Tea() : base("чай по умолчанию", "рецепт по умолчанию")
        {
            Console.WriteLine("[Tea] default ctor");
        }

        public Tea(string name, string recipeName) : base(name, recipeName)
        {
            Console.WriteLine($"[Tea] ctor: \"{Name}\"");
        }

        public Tea(string name, Recipe recipe) : base(name, recipe)
        {
            Console.WriteLine($"[Tea] ctor (shared recipe): \"{Name}\"");
        }

        public Tea(Tea other) : base(other)
        {
            _syrups.AddRange(other._syrups);
            Console.WriteLine("[Tea] copy ctor");
        }

        public override string GetCategory() => "Чай";

        public override BaseDrink Clone() => new Tea(this);

        public new string GetKind() => "Чай";

        public void AddSyrup(string syrupName, int amount)
        {
            if (string.IsNullOrWhiteSpace(syrupName) || amount <= 0)
            {
                throw new InvalidRecipeOperationException(
                    "Некорректное название или количество сиропа.");
            }

            _syrups.Add((syrupName, amount));
            Console.WriteLine($"Добавлен сироп: {syrupName} ({amount} мл)");
        }

        public bool HasSyrup(string syrupName) =>
            _syrups.Exists(syrup => syrup.Name == syrupName);

        public override string Describe()
        {
            var syrups = _syrups.Count == 0
                ? string.Empty
                : "\n  Сиропы: " + string.Join(", ", _syrups.ConvertAll(
                    syrup => $"{syrup.Name} ({syrup.Amount} мл)"));
            return $"ЧАЙ: {Header()}\n  Ингредиентов: {Recipe.Count}{syrups}";
        }
    }
}