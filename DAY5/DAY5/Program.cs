string[] lines = File.ReadAllLines("Entry.txt");
string[] parts = lines[0].Split(' ').Select(p => p.TrimStart('[').TrimEnd(']')).ToArray();

long getValue(string op, long value)
{
    switch (op.First())
    {
        case '*':
            value *= long.Parse(op.TrimStart('*'));
            break;

        case '/':
            value /= long.Parse(op.TrimStart('/'));
            break;

        case 'o':
            value = long.Parse(Convert.ToString(value, 8));
            break;

        case 'b':
            value /= 10;
            break;

        default:
            if (op.Contains("->"))
            {
                string[] parts = op.Split("->");
                value = long.Parse(value.ToString().Replace(parts[0], parts[1]));
            }
            else
            {
                value *= 10;
                value += long.Parse(op);
            }
            break;
    }
    return value;
}

HashSet<long> alcanzados = new HashSet<long>();

void explorar(long valor, int pulsaciones)
{
    alcanzados.Add(valor);           
    if (pulsaciones == 3) return;    

    foreach (string boton in parts)
    {
        long nuevoValor = getValue(boton, valor);
        explorar(nuevoValor, pulsaciones + 1);
    }
}

explorar(0, 0);
Console.WriteLine(alcanzados.Sum());
