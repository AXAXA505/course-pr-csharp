using System;
using System.Numerics;

namespace Vending
{
    public static class NumericMath
    {
        public static T SafeDivide<T>(T numerator, T denominator)
            where T : INumber<T>
        {
            if (T.IsZero(denominator))
            {
                throw new DivideByZeroException("Знаменатель не может быть равен нулю.");
            }

            return numerator / denominator;
        }
    }
}
