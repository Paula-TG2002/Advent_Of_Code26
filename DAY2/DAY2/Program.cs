using DAY2;

string WAYPOINT = "roygbv";
Color current_position = Color.Red;
int suma = 0;

string[] lineas = File.ReadAllLines("Entry.txt");
string linea = lineas[0];
foreach (char c in linea)
{
    Color color = ColorHelper.LetraAColor(c);
    if (color == current_position)
    {
        suma+= 6;
    }
    else
    {
        int diff = (int)color - (int)current_position;
        if (diff < 0)
        {
            int final = (int)Color.Purple - (int)current_position;
            suma += final + (int)color + 1;
        }
        else
        {
            suma += diff;
        }
        current_position = color;
    }
}

Console.WriteLine($"Suma: {suma}");