using CsvHelper;
using CsvHelper.Configuration;
using System.Globalization;
using System.Linq;

public class CsvExporter : IExporter
{
    public void Export(List<Dictionary<string, object>> data, string path, IEnumerable<string> fieldsToExport)
    {
        var headers = fieldsToExport.ToList();

        using var writer = new StreamWriter(path);
        using var csv = new CsvWriter(writer, new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            HasHeaderRecord = false
        });

        headers.ForEach(h => csv.WriteField(h));
        csv.NextRecord();

        var lines = data
            .Select(row =>
            {
                var ci = new Dictionary<string, object>(row, StringComparer.OrdinalIgnoreCase);
                return headers
                    .Select(h => ci.TryGetValue(h, out var v) ? v?.ToString() ?? "" : "")
                    .ToList();
            });

        foreach (var line in lines)
        {
            line.ForEach(cell => csv.WriteField(cell));
            csv.NextRecord();
        }
    }
}
