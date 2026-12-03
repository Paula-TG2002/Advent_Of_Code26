namespace DAY2
{
    public enum Color
    {
        Red,
        Orange,
        Yellow,
        Green,
        Blue,
        Purple
    }

    public static class ColorHelper
    {
        public static Color LetraAColor(char letra) => letra switch
        {
            'r' => Color.Red,
            'o' => Color.Orange,
            'y' => Color.Yellow,
            'g' => Color.Green,
            'b' => Color.Blue,
            'v' => Color.Purple,
            _ => throw new ArgumentException($"Letra desconocida: {letra}")
        };
    }
}