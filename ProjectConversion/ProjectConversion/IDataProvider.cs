public interface IDataProvider
{
    List<Dictionary<string, object>> Load(string path);
}