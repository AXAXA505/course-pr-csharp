using System;

namespace Vending
{
    public abstract class BaseDrink
    {
        private string _name;
        private Recipe _recipe;
        public string Name => _name;
        public Recipe Recipe => _recipe;
        public bool IsValid => _recipe.Count > 0;
        protected string Header() => $"{GetCategory()} \"{_name}\"";

        // === ctors ===
        protected BaseDrink(BaseDrink other)
        {
            _name = other._name;
            _recipe = new Recipe(other._recipe); // глубокая копия
            Console.WriteLine($"[BaseDrink] copy ctor: \"{_name}\"");
        }

        public BaseDrink(string name, Recipe recipe)
        {
            if (string.IsNullOrEmpty(name))
            {
                Console.WriteLine("[BaseDrink] Ошибка: имя напитка не может быть пустым. Установлено имя \"unknown\".");
                _name = "unknown";
            }
            else
            {
                _name = name;
            }
            if (recipe == null)
            {
                throw new ArgumentNullException(nameof(recipe));
            }
            _recipe = recipe;
            Console.WriteLine($"[BaseDrink] ctor: \"{_name}\"");
        }

        public BaseDrink(string name, string recipeName) : this(name, new Recipe(recipeName)) { }


        // === абстрактные методы ===
        public abstract string GetCategory();
        public abstract BaseDrink Clone();

        // === раннее связывание ===
        public string GetKind() => "Напиток из автомата";

        // === виртуальные методы ===
        public virtual string Describe()
        {
            return $"Напиток: {Header()}";
        }

        // === recipe ===
        public bool AddIngredient(Ingredient? ingredient, int amount) => _recipe.AddIngredient(ingredient, amount);

        public override string ToString() => Describe();
    }
}