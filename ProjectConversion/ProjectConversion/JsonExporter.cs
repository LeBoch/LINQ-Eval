using Newtonsoft.Json;

public class JsonExporter : IExporter
{
    public void Export(List<Dictionary<string, object>> data, string path, IEnumerable<string> fieldsToExport)
    {
        var headers = fieldsToExport.ToList();

        // Crée pour chaque ligne un nouveau dictionnaire garantissant
        // la présence de *toutes* les clés demandées
        var filtered = data
            .Select(d => headers.ToDictionary(
                h => h,
                h => d.TryGetValue(h, out var v) ? v : null    // on met `null` si absent
            ))
            .ToList();

        File.WriteAllText(path,
            JsonConvert.SerializeObject(filtered,
                Formatting.Indented));
    }
}
