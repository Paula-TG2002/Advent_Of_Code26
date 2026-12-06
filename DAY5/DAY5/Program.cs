string[] lines = File.ReadAllLines("Entry.txt");
string[] parts = lines[0].Split(' ').Select(p => p.TrimStart('[').TrimEnd(']')).ToArray();

long getValue(string op, long value)
{
    long tmp_value = value;
    switch (op.First())
    {
        case '*':
            tmp_value *= long.Parse(op.TrimStart('*'));
            break;

        case '/':
            tmp_value /= long.Parse(op.TrimStart('/'));
            break;

        case 'o':
            tmp_value = long.Parse(Convert.ToString(tmp_value, 8));
            break;

        case 'b':
            tmp_value /= 10;
            break;

        default:
            if (op.Contains("->"))
            {
                string[] parts = op.Split("->");
                tmp_value = long.Parse(tmp_value.ToString().Replace(parts[0], parts[1]));
            }
            else
            {
                tmp_value *= 10;
                tmp_value += long.Parse(op);
            }
            break;
    }

    if (tmp_value.ToString().Length <= 4)
    {
        return tmp_value;
    }
    return value;
}

HashSet<long> alcanzados = new HashSet<long>();

void explorar(long valor)
{
    if (!alcanzados.Add(valor)) return;

    foreach (string boton in parts)
    {
        explorar(getValue(boton, valor));
    }
}

explorar(0);
Console.WriteLine(alcanzados.Sum());
