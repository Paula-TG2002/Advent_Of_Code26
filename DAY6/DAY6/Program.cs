using DAY6;
using System.Text.RegularExpressions;

var test = new Config("Test.txt", (11, 20), (10, 22), (12, 20), 7);
var entry = new Config("Entry.txt", (47, 30), (29, 59), (56, 35), 2026);

Config cfg = entry;

string[] lines = File.ReadAllLines(cfg.FILE);
string text = File.ReadAllText(cfg.FILE);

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

int lado = (int)Math.Sqrt(nodes.Count) - 1;
Node A = nodes.Find(n => n.connections.Count == 2);
Node B = null;

Dictionary<Node, int> distanciasA = Golden.distancias(A);
foreach (var d in distanciasA)
{
    if (d.Value == lado && d.Key.connections.Count == 2)
    {
        B = d.Key;
        break;
    }
}

Dictionary<Node, int> distanciasB = Golden.distancias(B);

//Silver.getMiddleNode(nodes);

var orientaciones = new (int a, int b, int c, int d)[]
{
    ( 1, 0, 0, 1), (-1, 0, 0, 1), ( 1, 0, 0,-1), (-1, 0, 0,-1),
    ( 0, 1, 1, 0), ( 0,-1, 1, 0), ( 0, 1,-1, 0), ( 0,-1,-1, 0)
};

var p1 = Golden.getPosition(nodes.Find(n => n.ID == 1), distanciasA, distanciasB, lado);
var p2 = Golden.getPosition(nodes.Find(n => n.ID == 2), distanciasA, distanciasB, lado);
var p3 = Golden.getPosition(nodes.Find(n => n.ID == 3), distanciasA, distanciasB, lado);
var pObj = Golden.getPosition(nodes.Find(n => n.ID == cfg.Objetivo), distanciasA, distanciasB, lado);

foreach (var o in orientaciones)
{
    if (Golden.colocar(p2, o, p1, cfg.Real1) == cfg.Real2 && Golden.colocar(p3, o, p1, cfg.Real1) == cfg.Real3)
    {
        Console.WriteLine($"La luz cae en: {Golden.colocar(pObj, o, p1, cfg.Real1)}");
        break;
    }
}

record Config(string FILE,
              (int x, int y) Real1,
              (int x, int y) Real2,
              (int x, int y) Real3,
              int Objetivo);