string[] lineas = File.ReadAllLines("Entry.txt");
int suma = 0;

bool hayAlmohadilla(int x, int y)
{
    return y >= 0 && y < lineas.Length && x >= 0 && x < lineas[y].Length && lineas[y][x] == '#';
}

int isSquare(int x, int y)
{
    int n_cuadrado = 0;

    for (int fila = y; fila < lineas.Length; fila++)
    {
        for (int j = x + 1; j < (lineas[fila].Length); j++)
        {
            int dx = j - x;
            int dy = fila - y;

            if (lineas[fila][j] == '#')
            {
                if (hayAlmohadilla(x - dy, y + dx) && hayAlmohadilla(j - dy, fila + dx))
                {
                    if (lineas[y + dx][x - dy] == '#' && lineas[fila + dx][j - dy] == '#')
                    {
                        n_cuadrado++;
                    }
                }
            }
        }
    }
    return n_cuadrado;
}

for (int i = 0; i < lineas.Length; i++)
{
    for (int j = 0; j < lineas[i].Length; j++)
    {
        if (lineas[i][j] == '#')
        {
            int n = isSquare(j, i);
            if (n > 0)
            {
                suma += n;
            }
        }
    }
}

Console.WriteLine($"Total squares found: {suma}");