using System;
using System.Collections.Generic;
using System.Text;

namespace DAY6
{
    public static class Golden
    {
        public static Dictionary<Node, int> distancias(Node origen)
        {
            var dist = new Dictionary<Node, int> { [origen] = 0 };
            var cola = new Queue<Node>();
            cola.Enqueue(origen);

            while (cola.Count > 0)
            {
                Node actual = cola.Dequeue();
                foreach (Node vecino in actual.connections)
                {
                    if (dist.ContainsKey(vecino)) continue;
                    dist[vecino] = dist[actual] + 1;
                    cola.Enqueue(vecino);
                }
            }
            return dist;
        }

        public static (int fila, int col) getPosition(Node target, Dictionary<Node, int> distanciasA, Dictionary<Node, int> distanciasB, int lado)
        {
            int dA = distanciasA[target];
            int dB = distanciasB[target];

            int col = (dA - dB + lado) / 2;
            int row = dA - col;

            return (row, col);
        }

        public static (int x, int y) colocar((int fila, int col) p, (int a, int b, int c, int d) o, (int fila, int col) p1, (int x, int y) real1)
        {
            int df = p.fila - p1.fila;
            int dc = p.col - p1.col;

            int dx = o.a * df + o.b * dc;
            int dy = o.c * df + o.d * dc;

            return (real1.x + dx, real1.y + dy);
        }
    }
}
