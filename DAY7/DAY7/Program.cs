using DAY7;

string[] lines = File.ReadAllLines("Entry.txt");

List<Node> nodes = new List<Node>();

void findShovel(Node src)
{
    if (src.ubicado) return;

    if (src.position.hint == PositionHint.BETWEEN)
    {
        Node a = nodes.Find(x => x.ID == src.position.hintA);
        Node b = nodes.Find(x => x.ID == src.position.hintB);
        findShovel(a);
        findShovel(b);
        int x = (a.position.x + b.position.x) / 2;
        int y = (a.position.y + b.position.y) / 2;

        src.SetPosition(x, y);
    }
    else if (src.position.hint == PositionHint.FROM)
    {
        Node referencia = nodes.Find(x => x.ID == src.position.hintB);
        findShovel(referencia);

        string[] despl = src.position.hintA.Split(",");
        int x = referencia.position.x + int.Parse(despl[0]);
        int y = referencia.position.y + int.Parse(despl[1]);

        src.SetPosition(x, y);
    }

}

foreach (string line in lines)
{
    string[] parts = line.Split(' ');
    Node node = new Node(parts[0]);

    if (line.Contains("is at"))
    {
        string[] coord = parts[3].Split(',');
        int x = int.Parse(coord[0]);
        int y = int.Parse(coord[1]);
        node.SetPosition(x, y);
    }

    if (line.Contains("between"))
    {
        node.position.setHint(PositionHint.BETWEEN, parts[3], parts[5]);
    }

    if (line.Contains("from"))
    {
        node.position.setHint(PositionHint.FROM, parts[2], parts[4]);
    }
    nodes.Add(node);
}

Node SHOVEL = nodes.Find(n => n.ID == "SHOVEL");

findShovel(SHOVEL);
SHOVEL.nodeToString();