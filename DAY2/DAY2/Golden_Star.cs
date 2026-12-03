using System;
using System.Collections.Generic;
using System.Text;

namespace DAY2
{
    public static class Golden_Star
    {
        public static string run(string linea)
        {
            Color current = Color.Red;
            StringBuilder sb = new StringBuilder();

            int[] quedan = new int[6];
            foreach (char c in linea)
            {
                quedan[(int)ColorHelper.LetraAColor(c)]++;
            }

            for (int i = 0; i < linea.Length; i++)
            {
                int max = 0;
                char next = 'r';

                for (int k = 0; k < 6; k++)
                {
                    if (quedan[k] == 0) continue;
                    Color candidato = (Color)k;
                    if (candidato == current)
                    {
                        next = "roygbv"[k];
                        max = 6;
                    }
                    else
                    {
                        int distancia = ColorHelper.Distancia(current, candidato);
                        if (distancia > max)
                        {
                            max = distancia;
                            next = "roygbv"[k];
                        }
                    }   
                }
                current = ColorHelper.LetraAColor(next);
                quedan[(int)current]--;
                sb.Append(next);
            }
            Console.WriteLine($"Linea final: {sb.ToString()}");
            return sb.ToString();
        }
    }
}
