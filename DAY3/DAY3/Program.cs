string[] lineas = File.ReadAllLines("Entry.txt");
int suma = 0;

int isSquare(int x, int y)
{
    int n_cuadrado = 0;
    
    for (int j = x+1; j < (lineas[y].Length); j++)
    {
        int lado_cuadrado = j - x;
        if (lineas[y][j] == '#')
        {
            if (lado_cuadrado > 0 && y + lado_cuadrado < lineas.Length)
            {
                if (lineas[y + lado_cuadrado][x] == '#' && lineas[y + lado_cuadrado][j] == '#')
                {
                    n_cuadrado++;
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