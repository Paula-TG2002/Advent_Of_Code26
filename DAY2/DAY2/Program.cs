using DAY2;

string WAYPOINT = "roygbv";
Color current_position = Color.Red;
int suma = 0;

string[] lineas = File.ReadAllLines("Files/Entry.txt");
string linea = lineas[0];

linea = Golden_Star.run(linea);

foreach (char c in linea)
{
    Color color = ColorHelper.LetraAColor(c);
    if (color == current_position)
    {
        suma+= 6;
    }
    else
    {
        suma += ColorHelper.Distancia(current_position, color);
        current_position = color;
    }
}

Console.WriteLine($"Suma: {suma}");