using GameOfLife.Library;
using System;
using System.Diagnostics;

namespace GameOfLife.PerformanceTest
{
    class Program
    {
        static void Main(string[] args)
        {
            var grid = new GameOfLife.Library.LifeGrid(200, 200);

            var iterations = 10000;

            Console.WriteLine($"Number of iterations: {iterations}");

            grid.Randomise();
            var stopWatch = Stopwatch.StartNew();
            for (int i = 0; i < iterations; i++)
                grid.UpdateState();
            Console.WriteLine($"Flyweight state update: {stopWatch.ElapsedMilliseconds}");

        }
    }
}
