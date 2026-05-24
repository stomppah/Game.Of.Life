using System;
using System.Runtime.Serialization;
using System.Threading;
using System.Threading.Tasks;

namespace GameOfLife.Library
{
    [Serializable()]
    public class LifeGrid : ICell, ISerializable
    {
        private readonly int gridHeight;
        private readonly int gridWidth;

        public CellState[,] CurrentState;
        private CellState[,] nextState;

        public ICell[,] CurrentGrid;
        private ICell[,] nextGrid;

        // Flyweight ids for each grid position — one shared ICellType object per id.
        // Cell types don't change between generations, so a single array is sufficient.
        public CellTypeId[,] CellTypeIds;

        public CellState State => CellState.Dead;

        public LifeGrid(int gridHeight, int gridWidth) : this(gridHeight, gridWidth, CellFactory.GetCell()) { }

        public LifeGrid(int gridHeight, int gridWidth, ICell prototype)
        {
            this.gridHeight = gridHeight;
            this.gridWidth = gridWidth;

            CurrentState = new CellState[gridHeight, gridWidth];
            nextState = new CellState[gridHeight, gridWidth];

            CurrentGrid = new ICell[gridHeight, gridWidth];
            nextGrid = new ICell[gridHeight, gridWidth];

            CellTypeIds = new CellTypeId[gridHeight, gridWidth]; // defaults to Standard (0)

            Parallel.For(0, gridHeight, row =>
            {
                for (int col = 0; col < gridWidth; col++)
                {
                    CurrentState[row, col] = CellState.Dead;
                    nextState[row, col] = CellState.Dead;
                    CurrentGrid[row, col] = CellFactory.GetCell(CellState.Dead);
                    nextGrid[row, col] = CellFactory.GetCell(CellState.Dead);
                }
            });
        }

        public ICell Create()
        {
            return new LifeGrid(gridHeight, gridWidth);
        }

        public void UpdateState()
        {
            Parallel.For(0, gridHeight, row =>
            {
                for (int col = 0; col < gridWidth; col++)
                {
                    int liveNeighbours = GetLiveNeighbours(CurrentState, row, col);
                    var type = CellTypeRegistry.Get(CellTypeIds[row, col]);
                    var newState = type.GetNextState(CurrentState[row, col], liveNeighbours);
                    nextState[row, col] = newState;
                    nextGrid[row, col] = CellFactory.GetCell(newState);
                }
            });

            SwapBuffers();
        }

        public void SetCellType(int row, int col, CellTypeId typeId)
        {
            if (row >= 0 && row < gridHeight && col >= 0 && col < gridWidth)
                CellTypeIds[row, col] = typeId;
        }

        public void RandomiseCellTypes()
        {
            var typeCount = System.Enum.GetValues(typeof(CellTypeId)).Length;
            var localRandom = new ThreadLocal<Random>(() => new Random(Guid.NewGuid().GetHashCode()));
            Parallel.For(0, gridHeight, row =>
            {
                var rng = localRandom.Value;
                for (int col = 0; col < gridWidth; col++)
                    CellTypeIds[row, col] = (CellTypeId)rng.Next(typeCount);
            });
            localRandom.Dispose();
        }

        public void AddAliveCell(int x, int y, int cellPixelSize)
        {
            int row = y / cellPixelSize;
            int col = x / cellPixelSize;

            if (row < 0 || row >= gridHeight || col < 0 || col >= gridWidth)
            {
                return;
            }

            CurrentState[row, col] = CellState.Alive;
            CurrentGrid[row, col] = CellFactory.GetCell(CellState.Alive);
        }

        private int GetLiveNeighbours(CellState[,] stateGrid, int positionX, int positionY)
        {
            int liveNeighbours = 0;
            for (int i = -1; i <= 1; i++)
            {
                for (int j = -1; j <= 1; j++)
                {
                    if (i == 0 && j == 0)
                    {
                        continue;
                    }

                    int neighbourX = positionX + i;
                    int neighbourY = positionY + j;

                    if (neighbourX >= 0 && neighbourX < gridHeight && neighbourY >= 0 && neighbourY < gridWidth)
                    {
                        if (stateGrid[neighbourX, neighbourY] == CellState.Alive)
                        {
                            liveNeighbours++;
                        }
                    }
                }
            }

            return liveNeighbours;
        }

        public void Randomise()
        {
            var localRandom = new ThreadLocal<Random>(() => new Random(Guid.NewGuid().GetHashCode()));

            Parallel.For(0, gridHeight, row =>
            {
                var random = localRandom.Value;
                for (int col = 0; col < gridWidth; col++)
                {
                    var next = random.Next(6);
                    var newState = next < 5 ? CellState.Dead : CellState.Alive;
                    CurrentState[row, col] = newState;
                    CurrentGrid[row, col] = CellFactory.GetCell(newState);
                }
            });

            localRandom.Dispose();
        }

        private void SwapBuffers()
        {
            var oldState = CurrentState;
            CurrentState = nextState;
            nextState = oldState;

            var oldGrid = CurrentGrid;
            CurrentGrid = nextGrid;
            nextGrid = oldGrid;
        }

        public void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            info.AddValue("gridHeight", gridHeight);
            info.AddValue("gridWidth", gridWidth);
            info.AddValue("CurrentState", CurrentState);
            info.AddValue("nextState", nextState);
            info.AddValue("CellTypeIds", CellTypeIds);
        }

        public LifeGrid(SerializationInfo info, StreamingContext ctxt)
        {
            gridHeight = info.GetInt32("gridHeight");
            gridWidth = info.GetInt32("gridWidth");

            CurrentState = (CellState[,])info.GetValue("CurrentState", typeof(CellState[,]));
            nextState = (CellState[,])info.GetValue("nextState", typeof(CellState[,]));

            // Graceful fallback: old save files don't include CellTypeIds (all default to Standard)
            try
            {
                CellTypeIds = (CellTypeId[,])info.GetValue("CellTypeIds", typeof(CellTypeId[,]));
            }
            catch (SerializationException)
            {
                CellTypeIds = new CellTypeId[gridHeight, gridWidth];
            }

            CurrentGrid = new ICell[gridHeight, gridWidth];
            nextGrid = new ICell[gridHeight, gridWidth];

            Parallel.For(0, gridHeight, row =>
            {
                for (int col = 0; col < gridWidth; col++)
                {
                    CurrentGrid[row, col] = CellFactory.GetCell(CurrentState[row, col]);
                    nextGrid[row, col] = CellFactory.GetCell(nextState[row, col]);
                }
            });
        }
    }
}
