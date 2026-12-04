using System;
using System.Collections.Generic;

namespace Vending
{
    public class Coffee : BaseDrink, ISweetenable, IComparable<Coffee>
    {
        private readonly List<(string Name, int Amount)> _syrups = [];

        public Coffee() : base("кофе по умолчанию", "рецепт по умолчанию")
        {
            Console.WriteLine("[Coffee] default ctor");
        }

        public Coffee(string name, string recipeName) : base(name, recipeName)
        {
            Console.WriteLine($"[Coffee] ctor: \"{Name}\"");
        }

        public Coffee(string name, Recipe recipe) : base(name, recipe)
        {
            Console.WriteLine($"[Coffee] ctor (shared recipe): \"{Name}\"");
        }

        public Coffee(Coffee other) : base(other)
        {
            _syrups.AddRange(other._syrups);
            Console.WriteLine("[Coffee] copy ctor");
        }

        public override string GetCategory() => "Кофе";

        public override BaseDrink Clone() => new Coffee(this);

        public new string GetKind() => "Кофе"; // 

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

        public int CompareTo(Coffee? other) =>
            string.Compare(Name, other?.Name, StringComparison.CurrentCulture);

        public override string Describe()
        {
            var syrups = _syrups.Count == 0
                ? string.Empty
                : "\n  Сиропы: " + string.Join(", ", _syrups.ConvertAll(
                    syrup => $"{syrup.Name} ({syrup.Amount} мл)"));
            return base.Describe()
                + "\n  [Coffee] содержит кофеин, употреблять в умеренном количестве."
                + syrups;
        }
    }
}