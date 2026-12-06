using DAY6;
using System.Text.RegularExpressions;

string FILE = "Entry.txt";

string[] lines = File.ReadAllLines(FILE);
string text = File.ReadAllText(FILE);

List<Node> nodes = new List<Node>();

List<int> distintos = Regex.Matches(text, @"\d+")
                            .Select(m => int.Parse(m.Value))
                            .Distinct()
                            .ToList();

foreach (int id in distintos)
{
    nodes.Add(new Node(id));
}

foreach (string line in lines)
{
    HashSet<Node> connections = new HashSet<Node>();
    string[] parts = line.Split('-');
    if (parts[1].Contains(","))
    {
        string[] subParts = parts[1].Split(',');
        foreach (string subPart in subParts)
        {
            connections.Add(nodes.Find(n => n.ID == int.Parse(subPart)));
        }
        nodes.Find(n => n.ID == int.Parse(parts[0])).AddConnections(connections);
    }
    else
    {
        nodes.Find(n => n.ID == int.Parse(parts[0])).AddConnection(nodes.Find(n => n.ID == int.Parse(parts[1])));
    }
}

foreach (Node node in nodes)
{
    foreach (Node sub in nodes)
    {
        if (sub.ID == node.ID) continue;
        
        if (sub.connections.Contains(node))
        {
            node.addEntryConnection(sub);
        }
    }
}

HashSet<Node> quedan = new HashSet<Node>(nodes);

while (quedan.Count > 1)
{
    var nodosAEliminar = quedan.Where(n => n.connections.Count(v => quedan.Contains(v)) < 4).ToList();
    foreach (var nodo in nodosAEliminar)
    {
        quedan.Remove(nodo);
    }

    Console.WriteLine($"Quedan: {quedan.Count}");
}

Console.WriteLine($"Nodo del medio: {quedan.First().ID}");