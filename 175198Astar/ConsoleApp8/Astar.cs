using System;
using System.Collections.Generic;
public class Astar
{
    public static double Euklides(Node a, Node b)
    {
        return Math.Sqrt(Math.Pow(a.x - b.x, 2) + Math.Pow(a.y - b.y, 2));
    }
    public List<Node> Compass(Node a, Node[,] map)
    {
        List<Node> neighbors = new List<Node>();
        int rows = map.GetLength(0);
        int cols = map.GetLength(1);
        int[,] directions = new int[,] { { 0, 1 }, { 0, -1 }, { -1, 0 }, { 1, 0 } };
        for (int i = 0; i < directions.GetLength(0); i++)
        {
            int newX = a.x + directions[i, 0];
            int newY = a.y + directions[i, 1];
            if (newX >= 0 && newX < rows && newY >= 0 && newY < cols)
            {
                if (map[newX, newY].Value != 5)
                {
                    neighbors.Add(map[newX, newY]);
                }
            }
        }
        return neighbors;
    }
    public List<Node> FindPath(Node start, Node goal, Node[,] map)
    {
        List<Node> LO = new List<Node>();
        HashSet<Node> LZ = new HashSet<Node>();
        LO.Add(start);
        while (LO.Count > 0)
        {
            Node current = LO[0];
            for (int i = 1; i < LO.Count; i++)
            {
                if (LO[i].f < current.f || (LO[i].f == current.f && LO[i].h < current.h))
                {
                    current = LO[i];
                }
            }
            if (current.x == goal.x && current.y == goal.y)
            {
                return current.Path();
            }
            LO.Remove(current);
            LZ.Add(current);
            foreach (Node neighbor in Compass(current, map))
            {
                if (LZ.Contains(neighbor))
                {
                    continue;
                }
                double tempg = current.g + Euklides(current, neighbor);
                if (!LO.Contains(neighbor))
                {
                    LO.Add(neighbor);
                }
                else if (tempg >= neighbor.g)
                {
                    continue;
                }
                neighbor.parent = current;
                neighbor.g = tempg;
                neighbor.h = Euklides(neighbor, goal);
            }
        }
        return null;
    }
}