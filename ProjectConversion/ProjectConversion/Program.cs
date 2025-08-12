class Program
{
    static void Main()
    {
        Console.WriteLine("=== Conversion & Prévisualisation LINQ ===\n");

        // Choix du provider source
        Console.Write("Chemin du fichier source : ");
        var sourcePath = Console.ReadLine();
        Console.Write("Format (csv/json) : ");
        var srcFmt = Console.ReadLine()?.ToLower();
        IDataProvider provider = srcFmt == "json"
            ? new JsonDataProvider()
            : new CsvDataProvider();

        var data = provider.Load(sourcePath);
        Console.WriteLine($"Données chargées : {data.Count} enregistrements\n");

        // Menu opérations
        var current = data.AsEnumerable();
        while (true)
        {
            Console.WriteLine("Opérations : 1) Recherche  2) Tri  3) Groupage  4) Afficher  5) Exporter  0) Quitter");
            Console.Write("> ");
            var cmd = Console.ReadLine();
            if (cmd == "0") break;

            switch (cmd)
            {
                case "1":
                    Console.Write("Champ à rechercher : ");
                    var fld = Console.ReadLine();
                    Console.Write("Terme de recherche : ");
                    var term = Console.ReadLine();
                    current = current
                        .Where(d => d.ContainsKey(fld)
                              && d[fld]?.ToString()
                                    .IndexOf(term ?? "", StringComparison.OrdinalIgnoreCase) >= 0);
                    Console.WriteLine("Recherche appliquée.\n");
                    break;

                case "2":
                    Console.Write("Champ de tri : ");
                    var sortFld = Console.ReadLine();
                    Console.Write("Ordre (asc/desc) : ");
                    var ord = Console.ReadLine();
                    current = (ord == "desc")
                        ? current.OrderByDescending(d => d.ContainsKey(sortFld) ? d[sortFld] : null)
                        : current.OrderBy(d => d.ContainsKey(sortFld) ? d[sortFld] : null);
                    Console.WriteLine("Tri appliqué.\n");
                    break;

                case "3":
                    Console.Write("Champ de groupage : ");
                    var grpFld = Console.ReadLine();
                    var groups = current.GroupBy(d => d.ContainsKey(grpFld) ? d[grpFld] : null);
                    Console.WriteLine($"Groupes sur '{grpFld}' :");
                    foreach (var g in groups)
                        Console.WriteLine($"  Valeur = {g.Key}  => {g.Count()} enregistrements");
                    Console.WriteLine();
                    break;

                case "4":
                    // Prévisualisation (10 par page)
                    var page = 0;
                    var list = current.ToList();
                    while (true)
                    {
                        Console.WriteLine($"\n--- Page {page + 1}/{Math.Ceiling(list.Count / 10.0)} ---");
                        foreach (var row in list.Skip(page * 10).Take(10))
                        {
                            Console.WriteLine(string.Join(" | ", row.Select(kv => $"{kv.Key}={kv.Value}")));
                        }
                        Console.Write("Suivant (n), Précédent (p), Quitter (q) : ");
                        var c = Console.ReadKey().KeyChar;
                        Console.WriteLine();
                        if (c == 'n' && (page + 1) * 10 < list.Count) page++;
                        else if (c == 'p' && page > 0) page--;
                        else if (c == 'q') break;
                    }
                    break;

                case "5":
                    Console.Write("Format de sortie (csv/json) : ");
                    var outFmt = Console.ReadLine()?.ToLower();
                    IExporter exporter = outFmt == "json"
                        ? new JsonExporter()
                        : new CsvExporter();

                    Console.Write("Chemin du fichier de sortie : ");
                    var outPath = Console.ReadLine();

                    Console.Write("Champs à exporter (séparés par des virgules) : ");
                    var champs = Console.ReadLine()
                                     .Split(',', StringSplitOptions.RemoveEmptyEntries)
                                     .Select(s => s.Trim());

                    exporter.Export(current.ToList(), outPath, champs);
                    Console.WriteLine("Export terminé.\n");
                    break;

                default:
                    Console.WriteLine("Commande inconnue.\n");
                    break;
            }
        }

        Console.WriteLine("Fin du programme.");
    }
}
