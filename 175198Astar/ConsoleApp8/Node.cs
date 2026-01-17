using System;
using System.Collections.Generic;
public class Node
{
    public int x;
    public int y;
    public int Value;
    public double g;
    public double h;
    public double f{get{return g+h;}}
    public Node parent;
    public List<Node> Path()
    {
        List<Node> path = new List<Node>();
        Node node = this;
        while (node != null)
        {
            path.Add(node);
            node = node.parent;
        }
        path.Reverse();
        return path;
    }
}