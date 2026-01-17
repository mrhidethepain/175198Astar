using System;
using System.Collections.Generic;
using System.Threading;
using System.Linq;
using System.Reflection;
using System.Security.AccessControl;
using System.Drawing;
using System.Diagnostics.Metrics;
enum Direction
{
    Up,
    Down,
    Left,
    Right
}
namespace Program
{
    class Program
    {

        public static readonly int size = 20;
        public static LinkedList<Position> body = new LinkedList<Position>();
        public static Direction currentDirection = Direction.Up;
        public static Position apple;
        public static Random rand = new Random();
        public static int score = 0;
        static void Main(string[] args)
        {
            MapPath();
            Console.WriteLine("Teraz zagraj w Snake`a samemu lub zobacz jak działa algorytm\n1-zagraj sam 2-sprawdz jak działa algorytm");
            int x = int.Parse(Console.ReadLine());

            switch (x)
            {
                case 1:
                    Console.Clear();
                    Snake();
                    break;

                case 2:
                    Console.Clear();
                    AutoSnake();
                    break;
                default:
                    Console.WriteLine("ERROR");
                    break;
            }
        }
        public static void MapPath()
        {
            string[] lines = File.ReadAllLines("grid.txt");
            int cols = 20;
            int rows = 20;
            Node[,] map = new Node[cols, rows];
            for (int y = 0; y < rows; y++)
            {
                string[] values = lines[rows - 1 - y].Split(' ');
                for (int x = 0; x < cols; x++)
                {
                    map[x, y] = new Node
                    {
                        x = x,
                        y = y,
                        Value = int.Parse(values[x]),
                        g = double.MaxValue
                    };
                }
            }
            Node start = map[0, 0];
            Node goal = map[19, 19];
            start.g = 0;
            Astar astar = new Astar();
            List<Node> path = astar.FindPath(start, goal, map);
            if (path != null)
            {
                foreach (Node n in path)
                {
                    map[n.x, n.y].Value = 3;
                    Console.WriteLine($"({n.x}, {n.y})");
                }
            }
            else Console.WriteLine("Brak drogi!");
            ShowMap(map);
        }
        static void ShowMap(Node[,] map)
        {
            int size = map.GetLength(0);
            for (int y = size - 1; y >= 0; y--)
            {
                for (int x = 0; x < size; x++)
                {
                    int v = map[x, y].Value;
                    Console.Write(v + " ");
                }
                Console.WriteLine();
            }
        }
        public static void RemoveTail()
        {
            Console.SetCursorPosition(2 * (body.Last.Value.x + 1), body.Last.Value.y + 1);
            Console.Write(" ");
            body.RemoveLast();
        }
        static bool CheckForBody(Position pos)
        {
            return body.Any(coord => { return coord.x == pos.x && coord.y == pos.y; });
        }
        static void ChangeDir(ConsoleKeyInfo key)
        {
            switch (key.Key)
            {
                case ConsoleKey.UpArrow:
                    if (currentDirection != Direction.Down)
                        currentDirection = Direction.Up;
                    break;
                case ConsoleKey.DownArrow:
                    if (currentDirection != Direction.Up)
                        currentDirection = Direction.Down;
                    break;
                case ConsoleKey.LeftArrow:
                    if (currentDirection != Direction.Right)
                        currentDirection = Direction.Left;
                    break;
                case ConsoleKey.RightArrow:
                    if (currentDirection != Direction.Left)
                        currentDirection = Direction.Right;
                    break;
            }
        }
        static void DrawBoard()
        {
            for (int i = 0; i <= size + 1; i++)
                for (int j = 0; j <= size + 1; j++)
                {
                    if (i == 0 || j == 0 || i == size + 1 || j == size + 1)
                    {
                        Console.SetCursorPosition(2 * i, j);
                        Console.Write("5");
                    }
                }
        }
        static void PlaceApple()
        {
            score++;
            do
            {
                apple = new Position(rand.Next(0, size), rand.Next(0, size));
            } while (body.Any(coord => coord.x == apple.x && coord.y == apple.y));
            Console.SetCursorPosition(2 * (apple.x + 1), apple.y + 1);
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write("@");
            Console.ResetColor();
        }
        static void Snake()
        {
            Console.CursorVisible = false;
            body.AddLast(new Position(size / 2, size / 2));
            PlaceApple();
            DrawBoard();
            bool gameOver = false;
            while (!gameOver)
            {
                if (Console.KeyAvailable)
                {
                    var key = Console.ReadKey(true);
                    ChangeDir(key);
                }
                Thread.Sleep(150);
                var head = body.First.Value;
                Position newPos = new Position(head.x, head.y);
                switch (currentDirection)
                {
                    case Direction.Up: newPos.y--; break;
                    case Direction.Down: newPos.y++; break;
                    case Direction.Left: newPos.x--; break;
                    case Direction.Right: newPos.x++; break;
                }
                if (CheckForBody(newPos))
                {
                    gameOver = true;
                    break;
                }
                if (newPos.x == -1 || newPos.x == size || newPos.y == -1 || newPos.y == size)
                {
                    gameOver = true;
                    break;
                }
                Console.SetCursorPosition(2 * (head.x + 1), head.y + 1);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write("5");
                body.AddFirst(newPos);
                if (newPos.x == apple.x && newPos.y == apple.y)
                {
                    PlaceApple();
                }
                else
                {
                    RemoveTail();
                }
                Console.SetCursorPosition(2 * (newPos.x + 1), newPos.y + 1);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write("O");
                Console.ResetColor();
            }
            Console.Clear();
            Console.SetCursorPosition(0, 0);
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"      KONIEC GRY! TWOJE PUNKTY: {score}   ");
            Console.ResetColor();
        }
        public static void AutoSnake()
        {
            Node[,] Snakemap = new Node[size, size];
            for (int x = 0; x < size; x++)
            {
                for (int y = 0; y < size; y++)
                {
                    Snakemap[x, y] = new Node { x = x, y = y, Value = 0 };
                    if (x == -1 || y == -1 || x == size+1 || y == size+1)
                    {
                        Snakemap[x, y].Value = 5;
                    }
                }
            }
            Console.CursorVisible = false;
            DrawBoard();
            body.AddLast(new Position(9, 9));
            PlaceApple();
            bool gameOver = false;
            while (!gameOver)
            {
                Thread.Sleep(150);
                Position head = body.First.Value;
                Position newPos = new Position(head.x, head.y);
                Node start = Snakemap[head.x, head.y];
                Node goal = Snakemap[apple.x, apple.y];
                Astar astar = new Astar();
                foreach (Node n in Snakemap)
                {
                    n.g = double.MaxValue;
                    n.h = 0;
                    n.parent = null;
                    n.Value = 0;
                }
                foreach (var pos in body)
                {
                    body.Skip(1);
                    Snakemap[pos.x, pos.y].Value = 5;
                }
                start.g = 0;
                List<Node> path = astar.FindPath(start, goal, Snakemap);
                if (path != null)
                {
                    Node nextStep = path[1];
                    if (nextStep.x > head.x) currentDirection = Direction.Right;
                    else if (nextStep.x < head.x) currentDirection = Direction.Left;
                    else if (nextStep.y > head.y) currentDirection = Direction.Down;
                    else if (nextStep.y < head.y) currentDirection = Direction.Up;
                }
                else
                {
                    var tailPos = body.Last.Value;
                    int oldVal = Snakemap[tailPos.x, tailPos.y].Value;
                    Snakemap[tailPos.x, tailPos.y].Value = 0;
                    path = astar.FindPath(start, Snakemap[tailPos.x, tailPos.y], Snakemap);
                    Snakemap[tailPos.x, tailPos.y].Value = oldVal;
                    if (path != null)
                    {
                        Node nextStep = path[1];
                        if (nextStep.x > head.x) currentDirection = Direction.Right;
                        else if (nextStep.x < head.x) currentDirection = Direction.Left;
                        else if (nextStep.y > head.y) currentDirection = Direction.Down;
                        else if (nextStep.y < head.y) currentDirection = Direction.Up;
                    }
                    else
                    {
                        var neighbours = astar.Compass(Snakemap[head.x, head.y], Snakemap);
                        if (neighbours.Count > 0)
                        {
                            Node safeStep=neighbours[0];
                            if (safeStep.x > head.x)
                            {
                                currentDirection = Direction.Right;
                            }
                            else if (safeStep.x < head.x)
                            {
                                currentDirection = Direction.Left;
                            }
                            else if (safeStep.y > head.y)
                            {
                                currentDirection = Direction.Down;
                            }
                            else if (safeStep.y < head.y)
                            {
                                currentDirection = Direction.Up;
                            }
                        }
                    }
                }
                    switch (currentDirection)
                    {
                        case Direction.Up: newPos.y--; break;
                        case Direction.Down: newPos.y++; break;
                        case Direction.Left: newPos.x--; break;
                        case Direction.Right: newPos.x++; break;
                    }
                    if (CheckForBody(newPos))
                    {
                        gameOver = true;
                        break;
                    }
                    if (newPos.x == -1 || newPos.x == size || newPos.y == -1 || newPos.y == size)
                    {
                        gameOver = true;
                        break;
                    }
                    Console.SetCursorPosition(2 * (head.x + 1), head.y + 1);
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write("5");
                    body.AddFirst(newPos);
                    if (newPos.x == apple.x && newPos.y == apple.y)
                    {
                        PlaceApple();
                    }
                    else
                    {
                        RemoveTail();
                    }
                    Console.SetCursorPosition(2 * (newPos.x + 1), newPos.y + 1);
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write("O");
                    Console.ResetColor();
                }
            Console.Clear();
            Console.SetCursorPosition(0, 0);
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"      KONIEC GRY! TWOJE PUNKTY: {score}   ");
            Console.ResetColor();
        }
        
        
    }
}


