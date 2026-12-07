namespace _Project.Develop.Runtime.Infrastructure.Serializer
{
    public interface ISaveSerializer
    {
        string Serialize<TData>(TData data) where TData : ISaveData;
        TData Deserialize<TData>(string data) where TData : ISaveData;
    }
}