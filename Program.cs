using System;
using System.Threading;

namespace RobotCleaner
{
  public class Map
  {
    private enum CellType { Empty, Dirt, Obstacle, Cleaned };
    private CellType[,] _grid;
    public int Width {get; private set;}
    public int Height {get; private set;}

    public Map(int width, int height)
    {
      this.Width = width;
      this.Height = height;
      _grid = new CellType[width, height];
      for (int x = 0; x < width; x++)
      {
        for (int y = 0; y < height; y++ )
        {
          _grid[x,y] = CellType.Empty;
        }
      }
    }

    public bool IsInBounds(int x, int y)
    {
      return x >= 0 && x < this.Width && y >= 0 && y < this.Height;
    }

    public bool IsDirt(int x, int y){
      return IsInBounds(x,y) && _grid[x,y] == CellType.Dirt;
    }

    public bool IsObstacle(int x, int y){
      return IsInBounds(x,y) && _grid[x,y] == CellType.Obstacle;
    }

    public void AddObstacle(int x, int y)
    {
      _grid[x, y] = CellType.Obstacle;
    }
    
    public void AddDirt(int x, int y)
    {
      _grid[x, y] = CellType.Dirt;
    }

    public void Clean(int x, int y)
    {
      if( IsInBounds(x,y))
      {
        _grid[x, y] = CellType.Cleaned;
      }
    }
    
    public bool HasDirt()
    {
      for (int x = 0; x < Width; x++)
      {
        for (int y = 0; y < Height; y++)
        {
          if (_grid[x, y] == CellType.Dirt)
            return true;
        }
      }
      return false;
    }
    
    public void Display(int robotX, int robotY)
    {
      Console.Clear();
      Console.WriteLine("Vacuum cleaner robot simulation");
      Console.WriteLine("--------------------------------");
      Console.WriteLine("Legends: #=Obstacles, D=Dirt, .=Empty, R=Robot, C=Cleaned");

      for (int y = 0; y < this.Height; y++)
      {
        for (int x = 0; x < this.Width; x++)
        {
          if( x==robotX && y == robotY)
          {
            Console.Write("R ");
          }
          else
          {
            switch(_grid[x,y])
            {
              case CellType.Empty: Console.Write(". "); break;
              case CellType.Dirt: Console.Write("D "); break;
              case CellType.Obstacle: Console.Write("# "); break;
              case CellType.Cleaned: Console.Write("C "); break;
            }
          }
        }
        Console.WriteLine();
      }
      Thread.Sleep(200);
    }
  }

  public interface IStrategy
  {
    void Clean(Robot robot);
  }

  public class Robot
  {
    private readonly Map _map;
    private readonly IStrategy _strategy;

    public int X {get; set;}
    public int Y {get; set;}

    public Map Map { get { return _map;}}

    public Robot(Map map, IStrategy strategy)
    {
      _map = map;
      _strategy = strategy;
      X = 0;
      Y = 0;
    }

    public bool Move(int newX, int newY)
    {
      if( _map.IsInBounds(newX, newY) && !_map.IsObstacle(newX, newY) )
      {
        X = newX;
        Y = newY;
        _map.Display(X, Y);
        return true;
      }
      return false;
    }

    public void CleanCurrentSpot()
    {
      if(_map.IsDirt(X, Y))
      {
        _map.Clean(X, Y);
        _map.Display(X, Y);
      }
    }

    public void StartCleaning()
    {
      _strategy.Clean(this);
    }
  }

  public class PerimeterHuggerStrategy : IStrategy
  {
    public void Clean(Robot robot)
    {
      robot.CleanCurrentSpot();
      
      while (robot.Move(robot.X + 1, robot.Y))
      {
        robot.CleanCurrentSpot();
      }
      
      while (robot.Move(robot.X, robot.Y + 1))
      {
        robot.CleanCurrentSpot();
      }
      
      while (robot.Move(robot.X - 1, robot.Y))
      {
        robot.CleanCurrentSpot();
      }
      
      while (robot.Move(robot.X, robot.Y - 1))
      {
        robot.CleanCurrentSpot();
      }
    }
  }

  public class SpiralStrategy : IStrategy
  {
    public void Clean(Robot robot)
    {
      robot.CleanCurrentSpot();
      
      int segmentLength = 1;
      int stepsTaken = 0;
      int direction = 0;
      int turnsCompleted = 0;
      
      bool canMove = true;
      
      while (canMove)
      {
        int newX = robot.X;
        int newY = robot.Y;
        
        switch (direction)
        {
          case 0: newX = robot.X + 1; break;
          case 1: newY = robot.Y + 1; break;
          case 2: newX = robot.X - 1; break;
          case 3: newY = robot.Y - 1; break;
        }
        
        if (robot.Move(newX, newY))
        {
          robot.CleanCurrentSpot();
          stepsTaken++;
          
          if (stepsTaken == segmentLength)
          {
            stepsTaken = 0;
            direction = (direction + 1) % 4;
            turnsCompleted++;
            
            if (turnsCompleted % 2 == 0)
            {
              segmentLength++;
            }
          }
        }
        else
        {
          bool isStuck = true;
          for (int i = 0; i < 4; i++)
          {
            int testX = robot.X;
            int testY = robot.Y;
            
            switch (i)
            {
              case 0: testX++; break;
              case 1: testY++; break;
              case 2: testX--; break;
              case 3: testY--; break;
            }
            
            if (robot.Map.IsInBounds(testX, testY) && !robot.Map.IsObstacle(testX, testY))
            {
              isStuck = false;
              break;
            }
          }
          
          if (isStuck)
          {
            canMove = false;
          }
          else
          {
            stepsTaken = 0;
            direction = (direction + 1) % 4;
            turnsCompleted++;
            
            if (turnsCompleted % 2 == 0)
            {
              segmentLength++;
            }
          }
        }
      }
    }
  }

  public class SomeStrategy : IStrategy
  {
    public void Clean(Robot robot)
    {
        int direction = 1;
        for (int y = 0; y < robot.Map.Height; y++)
        {
            int startX = (direction == 1) ? 0 : robot.Map.Width - 1;
            int endX = (direction == 1) ? robot.Map.Width : -1;
            
            for (int x = startX; x != endX; x += direction)
            {
                robot.Move(x, y);
                robot.CleanCurrentSpot();
            }
            direction *= -1;
        }
    }
  }

  public class Program
  {
    public static void Main(string[] args)
    {
      Console.WriteLine("Initialize robot");

      Map map = new Map(20, 10);
      map.AddDirt(5, 3);
      map.AddDirt(10, 8);
      map.AddDirt(1, 1);
      map.AddObstacle(2, 5);
      map.AddObstacle(12, 1);

      IStrategy strategy = new SpiralStrategy();

      Robot robot = new Robot(map, strategy);
      robot.StartCleaning();

      Console.WriteLine("Done.");
    }
  }
}
