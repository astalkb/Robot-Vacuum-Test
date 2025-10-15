using NUnit.Framework;
using RobotCleaner;
using System;
using System.IO;

namespace RobotCleaner.Tests
{
  [TestFixture]
  public class RobotCleanerTests
  {
    [SetUp]
    public void Setup()
    {
      Console.SetOut(TextWriter.Null);
    }

    [TearDown]
    public void TearDown()
    {
      var standardOutput = new StreamWriter(Console.OpenStandardOutput());
      standardOutput.AutoFlush = true;
      Console.SetOut(standardOutput);
    }

    [Test]
    public void PerimeterHuggerStrategy_CleansPerimeterDirt()
    {
      Map map = new Map(10, 10);

      map.AddDirt(0, 0);
      map.AddDirt(9, 0);
      map.AddDirt(9, 9);
      map.AddDirt(0, 9);
      map.AddDirt(5, 0);
      map.AddDirt(9, 4);
      map.AddDirt(3, 9);
      map.AddDirt(0, 5);

      IStrategy strategy = new PerimeterHuggerStrategy();
      Robot robot = new Robot(map, strategy);
      robot.Move(0, 0);
      robot.StartCleaning();

      Assert.IsFalse(map.HasDirt(), "PerimeterHugger should clean all dirt in the perimeter");
    }

    [Test]
    public void SpiralStrategy_CleansAllDirt()
    {
      Map map = new Map(10, 10);

      map.AddDirt(1, 1);
      map.AddDirt(4, 4);
      map.AddDirt(8, 2);
      map.AddDirt(6, 7);
      map.AddDirt(3, 8);
      map.AddDirt(9, 9);

      IStrategy strategy = new SpiralStrategy();
      Robot robot = new Robot(map, strategy);
      robot.StartCleaning();

      Assert.IsFalse(map.HasDirt(), "SpiralStrategy should clean all dirt in the map");
    }
  }
}
