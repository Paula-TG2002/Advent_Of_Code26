using System.Text;

string[] lines = File.ReadAllLines("Test.txt");
string[] data = new string[3];

int i = 0;
foreach (string line in lines)
{
    string[] parts = line.Split(":");
    data[i] = parts[1].Trim();
    i++;
}

Config config = new Config(data[0], int.Parse(data[1]), int.Parse(data[2]));

StringBuilder sb = new StringBuilder(config.Seed);
int n = 1;

while (sb.Length < config.Length + config.Start)
{
    char[] trozo = sb.ToString(n - 1, n).ToCharArray();
    Array.Reverse(trozo);
    sb.Append(trozo);
    n++;
}

Console.WriteLine(sb.ToString(config.Start -1, config.Length));

record Config(string Seed, int Start, int Length);
