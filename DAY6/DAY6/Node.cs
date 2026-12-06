using System;
using System.Collections.Generic;
using System.Text;

namespace DAY6
{
    public class Node
    {
        public int ID;
        public HashSet<Node> connections;
        public int totalConnections;

        public Node (int id)
        {
            ID = id;
            connections = new HashSet<Node>();
            totalConnections = 0;
        }

        public void AddConnection(Node node)
        {
            connections.Add(node);
            totalConnections++;
        }

        public void AddConnections(HashSet<Node> newConnections)
        {
            connections.UnionWith(newConnections);
            totalConnections += newConnections.Count;
        }

        public void addEntryConnection(Node node)
        {
            connections.Add(node);
            totalConnections++;
        }
    }
}
