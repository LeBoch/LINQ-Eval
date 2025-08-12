using CsvHelper;
using CsvHelper.Configuration;
using System.Globalization;  


public class CsvDataProvider : IDataProvider
{
    public List<Dictionary<string, object>> Load(string path)
    {
        using var reader = new StreamReader(path);
        using var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture));
        var records = new List<Dictionary<string, object>>();
        csv.Read();
        csv.ReadHeader();
        var headers = csv.HeaderRecord;

        while (csv.Read())
        {
            var dict = new Dictionary<string, object>();
            foreach (var h in headers)
                dict[h] = csv.GetField(h);
            records.Add(dict);
        }
        return records;
    }
}