using System.Collections.Generic;

namespace GameOfLife.Library
{
    public enum CellTypeId
    {
        Standard  = 0,
        Fertile   = 1,
        Resilient = 2,
        Toxic     = 3,
    }

    // Flyweight factory — guarantees one shared ICellType instance per CellTypeId.
    // Callers receive a reference to a shared object; they must not mutate it.
    public static class CellTypeRegistry
    {
        private static readonly Dictionary<CellTypeId, ICellType> Pool =
            new Dictionary<CellTypeId, ICellType>
            {
                [CellTypeId.Standard]  = new StandardCellType(),
                [CellTypeId.Fertile]   = new FertileCellType(),
                [CellTypeId.Resilient] = new ResilientCellType(),
                [CellTypeId.Toxic]     = new ToxicCellType(),
            };

        public static ICellType Get(CellTypeId id) => Pool[id];

        public static IReadOnlyDictionary<CellTypeId, ICellType> All => Pool;
    }
}
