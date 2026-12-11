namespace Vending
{
    public interface ISweetenable
    {
        void AddSyrup(string syrupName, int amount);
        bool HasSyrup(string syrupName);
    }
}
