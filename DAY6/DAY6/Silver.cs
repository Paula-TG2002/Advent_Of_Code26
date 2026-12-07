using System;
using System.Collections.Generic;
using System.Text;

namespace DAY6
{
    public static class Silver
    {
        public static void getMiddleNode(List<Node> nodes)
        {
            HashSet<Node> quedan = new HashSet<Node>(nodes);

            while (quedan.Count > 1)
            {
                var nodosAEliminar = quedan.Where(n => n.connections.Count(v => quedan.Contains(v)) < 4).ToList();
                foreach (var nodo in nodosAEliminar)
                {
                    quedan.Remove(nodo);
                }
            }

            Console.WriteLine($"Nodo del medio: {quedan.First().ID}");
        }
    }
}
