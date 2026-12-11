namespace Vending
{
    public sealed class InvalidRecipeOperationException : System.Exception
    {
        public InvalidRecipeOperationException(string message) : base(message) { }
    }

    public sealed class NoIngredientsAvailableException : System.Exception
    {
        public NoIngredientsAvailableException(string message) : base(message) { }
    }
}
