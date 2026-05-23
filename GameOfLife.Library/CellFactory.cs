using System;
using System.Collections.Generic;
using System.Text;

namespace GameOfLife.Library
{
    public static class CellFactory
    {
        private static readonly ICell DeadCell = new Resident(CellState.Dead);
        private static readonly ICell AliveCell = new Resident(CellState.Alive);

        public static ICell GetCell()
        {
            return DeadCell;
        }

        public static ICell GetCell(CellState state)
        {
            return state == CellState.Alive ? AliveCell : DeadCell;
        }
    }
}
