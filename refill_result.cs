namespace Vending
{
    public abstract record RefillResult;
    public sealed record RefillOk(IngredientAmount AmountAdded) : RefillResult;
    public sealed record OverflowWarning(
        IngredientAmount Requested,
        IngredientAmount Available) : RefillResult;
    public sealed record InvalidAmount(IngredientAmount Amount) : RefillResult;
}
