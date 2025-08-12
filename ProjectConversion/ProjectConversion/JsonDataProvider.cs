using Newtonsoft.Json.Linq;

public class JsonDataProvider : IDataProvider
    {
        public List<Dictionary<string, object>> Load(string path)
        {
            var json = File.ReadAllText(path);
            var array = JArray.Parse(json);
            var list = new List<Dictionary<string, object>>();
            foreach (JObject obj in array)
            {
                var dict = obj.Properties()
                              .ToDictionary(p => p.Name, p => (object)p.Value.ToString());
                list.Add(dict);
            }
            return list;
        }
    }