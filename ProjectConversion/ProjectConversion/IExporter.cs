public interface IExporter
{
    void Export(List<Dictionary<string, object>> data, string path, IEnumerable<string> fieldsToExport);
}