using System.Text;

long acc = 2026;
string[] lines = File.ReadAllLines("Entry.txt");

void operate(string[] parts)
{
    long val;

    if (parts[2] == "acc")
    {
        val = long.Parse(parts[4]);
    }
    else
    {
        val = long.Parse(parts[2]);
        if (parts[3] == "-")
        {
            acc = val - acc;
            return;
        }
    }

    if (parts[3] == "+")
    {
        acc += val;
    }
    else
    {
        acc -= val;
    }
}

foreach (string line in lines)
{
    string[] parts = line.Split(' ');

    if (line.Contains("if acc"))
    {
        if (parts[7] == "<")
        {
            if (acc < long.Parse(parts[8]))
            {
                operate(parts);
            }
        } else
        {
            if (acc > long.Parse(parts[8]))
            {
                operate(parts);
            }
        }
    } else
    {
        operate(parts);
    }
}

Console.WriteLine(acc);