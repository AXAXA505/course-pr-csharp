using System;

namespace Vending
{
    public sealed class Soda : BaseDrink
    {
        public Soda() : base("газировка по умолчанию", "рецепт по умолчанию")
        {
            Console.WriteLine("[Soda] default ctor");
        }

        public Soda(string name, string recipeName) : base(name, recipeName)
        {
            Console.WriteLine($"[Soda] ctor: \"{Name}\"");
        }

        public Soda(string name, Recipe recipe) : base(name, recipe)
        {
            Console.WriteLine($"[Soda] ctor (shared recipe): \"{Name}\"");
        }

        public Soda(Soda other) : base(other)
        {
            Console.WriteLine("[Soda] copy ctor");
        }

        public override string GetCategory() => "Газировка";

        public override BaseDrink Clone() => new Soda(this);

        public override string Describe() =>
            base.Describe() + "\n  [Soda] газированный напиток; сиропы не поддерживаются.";
    }
}
