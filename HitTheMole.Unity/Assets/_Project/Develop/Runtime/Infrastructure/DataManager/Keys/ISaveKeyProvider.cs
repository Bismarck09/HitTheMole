namespace _Project.Develop.Runtime.Infrastructure.Keys
{
    public interface ISaveKeyProvider
    {
        string KeyFor<TData>() where TData : ISaveData;
    }
}