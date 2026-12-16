namespace StratEngine.Cores
{
    public abstract class AbstractWorld
    {

    }

    public sealed class GameWorld : AbstractWorld
    {
        public readonly int MaxUnitCount;
        public readonly int MaxBuildingCount;

        public readonly Unit[] UnitsBuffer;
        public readonly Building[] BuildingsBuffer;

        public GameWorld(in int maxUnitCount, in int maxBuildingCount)
        {
            MaxUnitCount = maxUnitCount;
            MaxBuildingCount = maxBuildingCount;

            UnitsBuffer = new Unit[MaxUnitCount];
            BuildingsBuffer = new Building[MaxBuildingCount];
        }
    }

    public struct Building
    {

    }

    public struct Unit
    {
        
    }
}
