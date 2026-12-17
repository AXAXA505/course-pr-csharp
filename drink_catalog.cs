using System;
using System.Collections.Generic;

namespace Vending
{
    public sealed class DrinkCatalog<TDrink>
        where TDrink : BaseDrink
    {
        private readonly List<TDrink> _drinks = [];

        public int Count => _drinks.Count;
        public IReadOnlyList<TDrink> Drinks => _drinks;

        public void Add(TDrink drink)
        {
            ArgumentNullException.ThrowIfNull(drink);
            _drinks.Add(drink);
        }

        public IReadOnlyList<TDrink> FindBy<TValue>(
            Func<TDrink, TValue> selector,
            TValue value,
            IEqualityComparer<TValue>? comparer = null)
        {
            ArgumentNullException.ThrowIfNull(selector);
            comparer ??= EqualityComparer<TValue>.Default;
            var matches = new List<TDrink>();

            foreach (var drink in _drinks)
            {
                if (comparer.Equals(selector(drink), value))
                {
                    matches.Add(drink);
                }
            }

            return matches;
        }
    }
}
