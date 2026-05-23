using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace GameOfLife.Library
{
    public interface ICell
    {
        CellState State { get; }
        ICell Create();
    }

    [Serializable()]
    public class Neighborhood : ICell
    {
        private readonly ICell[,] grid;

        private readonly int gridHeight;
        private readonly int gridWidth;

        public Neighborhood(int gridHeight, int gridWidth, ICell prototype)
        {
            this.gridHeight = gridHeight;
            this.gridWidth = gridWidth;
            this.grid = new ICell[gridHeight, gridWidth];
            for (int row = 0; row < gridHeight; ++row)
            {
                for (int col = 0; col < gridWidth; ++col)
                {
                    grid[row, col] = prototype.Create();
                }
            }
        }

        public CellState State => CellState.Dead;

        public ICell Create()
        {
            return new Neighborhood(gridHeight, gridWidth, grid[0, 0]);
        }
    }

    [Serializable()]
    public class Resident : ICell
    {
        public Resident(CellState state)
        {
            State = state;
        }

        public CellState State { get; }

        public ICell Create()
        {
            return this;
        }
    }
}
