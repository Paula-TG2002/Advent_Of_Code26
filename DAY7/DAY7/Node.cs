using System;
using System.Collections.Generic;
using System.Text;

namespace DAY7
{
    public class Node
    {
        public string ID;
        public Position position;
        public bool ubicado;
        public Node(string id)
        {
            ID = id;
            position = new Position(-1, -1);
            ubicado = false;
        }

        public void SetPosition(int x, int y)
        {
            position = new Position(x, y);
            position.setHint(PositionHint.AT);
            ubicado = true;
        }

        public void nodeToString()
        {
            Console.WriteLine($"Node ID: {ID}, Position: ({position.x}, {position.y})");
        }
    }
}
