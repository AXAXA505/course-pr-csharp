using System;

namespace Vending
{
    public readonly struct IngredientAmount : IEquatable<IngredientAmount>
    {
        public decimal Value { get; }

        public IngredientAmount(decimal value)
        {
            if (value < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(value), "Количество не может быть отрицательным.");
            }

            Value = value;
        }

        public bool Equals(IngredientAmount other) => Value == other.Value;

        public override bool Equals(object? obj) =>
            obj is IngredientAmount other && Equals(other);

        public override int GetHashCode() => Value.GetHashCode();

        public override string ToString() => $"{Value:0.##} ед.";

        public static IngredientAmount operator +(IngredientAmount left, IngredientAmount right) =>
            new(left.Value + right.Value);

        public static IngredientAmount operator -(IngredientAmount left, IngredientAmount right)
        {
            if (right.Value > left.Value)
            {
                throw new InvalidOperationException("Количество не может стать отрицательным.");
            }

            return new IngredientAmount(left.Value - right.Value);
        }

        public static bool operator ==(IngredientAmount left, IngredientAmount right) =>
            left.Equals(right);

        public static bool operator !=(IngredientAmount left, IngredientAmount right) =>
            !left.Equals(right);

        public static bool operator <(IngredientAmount left, IngredientAmount right) =>
            left.Value < right.Value;

        public static bool operator >(IngredientAmount left, IngredientAmount right) =>
            left.Value > right.Value;

        public static bool operator <=(IngredientAmount left, IngredientAmount right) =>
            left.Value <= right.Value;

        public static bool operator >=(IngredientAmount left, IngredientAmount right) =>
            left.Value >= right.Value;
    }
}
