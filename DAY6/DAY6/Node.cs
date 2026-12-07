using System;
using System.Collections.Generic;
using System.Text;

namespace DAY6
{
    public class Node
    {
        public int ID;
        public HashSet<Node> connections;
        public Node (int id)
        {
            ID = id;
            connections = new HashSet<Node>();
        }

        public void AddConnection(Node node)
        {
            connections.Add(node);
        }

        public void AddConnections(HashSet<Node> newConnections)
        {
            connections.UnionWith(newConnections);
        }

        public void addEntryConnection(Node node)
        {
            connections.Add(node);
        }
    }
}
