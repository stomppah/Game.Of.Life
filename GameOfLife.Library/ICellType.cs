using System.Drawing;

namespace GameOfLife.Library
{
    // Flyweight interface: intrinsic state is the cell's behavior rules and appearance.
    // Extrinsic state (alive/dead, position) is stored in LifeGrid and passed in at runtime.
    public interface ICellType
    {
        string Name { get; }
        Color Color { get; }
        CellState GetNextState(CellState currentState, int liveNeighbours);
    }

    // Classic Conway's Game of Life rules (B3/S23)
    internal sealed class StandardCellType : ICellType
    {
        public string Name => "Standard";
        public Color Color => Color.White;

        public CellState GetNextState(CellState currentState, int liveNeighbours)
        {
            if (currentState == CellState.Alive)
                return (liveNeighbours == 2 || liveNeighbours == 3) ? CellState.Alive : CellState.Dead;
            return liveNeighbours == 3 ? CellState.Alive : CellState.Dead;
        }
    }

    // Born with 2-3 neighbours, survives with 2-4 (B23/S234) — spreads quickly
    internal sealed class FertileCellType : ICellType
    {
        public string Name => "Fertile";
        public Color Color => Color.LightGreen;

        public CellState GetNextState(CellState currentState, int liveNeighbours)
        {
            if (currentState == CellState.Alive)
                return (liveNeighbours >= 2 && liveNeighbours <= 4) ? CellState.Alive : CellState.Dead;
            return (liveNeighbours == 2 || liveNeighbours == 3) ? CellState.Alive : CellState.Dead;
        }
    }

    // Born normally (B3), survives with 1-5 neighbours (B3/S15) — hard to kill
    internal sealed class ResilientCellType : ICellType
    {
        public string Name => "Resilient";
        public Color Color => Color.CornflowerBlue;

        public CellState GetNextState(CellState currentState, int liveNeighbours)
        {
            if (currentState == CellState.Alive)
                return (liveNeighbours >= 1 && liveNeighbours <= 5) ? CellState.Alive : CellState.Dead;
            return liveNeighbours == 3 ? CellState.Alive : CellState.Dead;
        }
    }

    // Survives only with exactly 2 neighbours, born with 2-4 (B234/S2) — unstable but aggressive
    internal sealed class ToxicCellType : ICellType
    {
        public string Name => "Toxic";
        public Color Color => Color.Orange;

        public CellState GetNextState(CellState currentState, int liveNeighbours)
        {
            if (currentState == CellState.Alive)
                return liveNeighbours == 2 ? CellState.Alive : CellState.Dead;
            return (liveNeighbours >= 2 && liveNeighbours <= 4) ? CellState.Alive : CellState.Dead;
        }
    }
}
