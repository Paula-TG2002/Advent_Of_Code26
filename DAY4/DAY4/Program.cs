string[] lines = File.ReadAllLines("Entry.txt");

bool Funciona(string codigo, int k)
{
    char[] colorGrupo = new char[k];
    Array.Fill(colorGrupo, '?');

    for (int i = 0; i < codigo.Length; i++)
    {
        char c = codigo[i];
        int grupo = i % k;

        if (c == '?')
            continue;

        if (colorGrupo[grupo] == '?') {
            colorGrupo[grupo] = c;
        }
        else if (colorGrupo[grupo] != c)
        {
            return false;
        }
    }
    return true;
}

int minK(string codigo)
{
    for (int k = 1; k <= codigo.Length; k++)
    {
        if (Funciona(codigo, k))
            return k;
    }
    return codigo.Length;
}  

int suma = 0;
foreach (string line in lines)
{
    suma += minK(line);
}  
Console.WriteLine($"Suma: {suma}");