namespace _Project.Develop.Runtime.Infrastructure.DataProviders
{
    public interface IDataHandler<TData> where TData : ISaveData
    {
        void ReadFrom(TData data);
        void WriteTo(TData data);
    }
}