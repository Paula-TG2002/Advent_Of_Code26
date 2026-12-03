string[] lineas = File.ReadAllLines("Entry.txt");

var sorted_lines = lineas.GroupBy(linea => linea)
    .Select(grupo => new { Linea = grupo.Key, Cantidad = grupo.Count() })
    .OrderByDescending(resultado => resultado.Cantidad);
    //GOLD MODIFICATION .Reverse();

int mul = 1;
for(int i = 0; i < 3; i++)
{
    var r = sorted_lines.ElementAt(i);
    mul *= int.Parse(r.Linea);
}
Console.WriteLine($"Multiplicación: {mul}");