namespace VisualizationOfAStar;

public sealed partial class AStarForm : Form
{
    private string[,] _map;
    private Point _start;
    private Point _destination;
    private int _cellSize = 20;

    private MyPriorityQueue _queue = new MyPriorityQueue();
    private List<Point> _visited = new List<Point>();
    private List<Point> _path = new List<Point>();
    private Dictionary<Point, Point> _origins = new Dictionary<Point, Point>();
    private Dictionary<Point, int> _gScore = new Dictionary<Point, int>();
    private bool foundPath = false;
   
    
    public AStarForm(string[,] map, Point start, Point destination)
    {
        _map = map;
        _start = start;
        _destination = destination;
        DoubleBuffered = true;
        ClientSize = new Size(map.GetLength(0) * _cellSize, map.GetLength(1) * _cellSize);

        _gScore[_start] = 0;
        _queue.Enqueue(_start, GetHeuristic(_start, _destination));
        _origins[_start] = _start;
        StartPathfinding();
    }

    private async void StartPathfinding()
    {
        while (!foundPath && _queue.Count > 0)
        {
            Step();
            Invalidate(); 
            await Task.Delay(20); 
        }
    }

    private void Step()
    {
        if (_queue.Count == 0) return;
        
        Point current = _queue.Dequeue();
        _visited.Add(current);
        
        if (current.Column == _destination.Column && current.Row == _destination.Row)
        {
            Console.WriteLine("Path is found");
            foundPath = true;
            Point cur = _destination;
            while (cur.Column != _start.Column || cur.Row != _start.Row)
            {
                _path.Add(cur);
                cur = _origins[cur];
            }
            _path.Add(_start);
            _path.Reverse();
            return;
        }
            
        int[] dRow = { -1, 1, 0, 0 };
        int[] dCol = { 0, 0, -1, 1 };

        for (int i = 0; i < 4; i++)
        {
            int nextCol = current.Column + dCol[i];
            int nextRow = current.Row + dRow[i];

            if (nextCol >= 0 && nextCol < _map.GetLength(0) && nextRow >= 0 &&
                nextRow < _map.GetLength(1) && _map[nextCol, nextRow] != "█")
            {
                Point neighbor = new Point(nextCol, nextRow);
                string trafficValue = _map[nextCol, nextRow];
                int weight;
                if (int.TryParse(trafficValue, out int n))
                {
                    weight = n;
                }
                else
                {
                    weight = 1;
                }

                int realGScore = _gScore[current] + weight;
                if (!_gScore.ContainsKey(neighbor) || realGScore < _gScore[neighbor])
                {
                    _gScore[neighbor] = realGScore;
                    int fScore = realGScore + GetHeuristic(neighbor, _destination);
                    _queue.Enqueue(neighbor,fScore);
                    _origins[neighbor] = current;
                }
            }
        }
    }

    private int GetHeuristic(Point a, Point b)
    {
        return Math.Abs(a.Column - b.Column) + Math.Abs(a.Row - b.Row);
    }
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e); 
        Graphics g = e.Graphics; 
        
        Text = $"A* Visualizer. I even did not die writing this code";

        for (int x = 0; x < _map.GetLength(0); x++)
        {
            for (int y = 0; y < _map.GetLength(1); y++)
            {
                Brush brush = Brushes.White;
                
                if (x == _start.Column && y == _start.Row)
                {
                    brush = Brushes.Cyan; 
                }
                else if (x == _destination.Column && y == _destination.Row)
                {
                    brush = Brushes.Red; 
                }
                else if (_map[x, y] == "█")
                {
                    brush = Brushes.Black;
                }
               
                else
                {
                    Point p = new Point(x, y);

                    if (_path.Contains(p)) 
                    {
                        brush = Brushes.Gold; 
                    }
                    else if (_visited.Contains(p)) 
                    {
                        brush = Brushes.SkyBlue; 
                    }
                }
                
                g.FillRectangle(brush, x * _cellSize, y * _cellSize, _cellSize - 1, _cellSize - 1);
            }
        }
    }

}