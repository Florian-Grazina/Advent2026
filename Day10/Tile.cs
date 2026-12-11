using Common;
using System.Text.RegularExpressions;

namespace Day10
{
    internal class Tile
    {
        public TileEnum TileEnum { get; set; }

        public Coords Coords { get; }
        public int Steps { get; private set; } = 1;

        public int Result { get; set; } = 0;

        public Tile(Coords coords, TileEnum tileEnum)
        {
            Coords = coords;
            TileEnum = tileEnum;
        }

        public override string ToString() => GetName();
             
        internal string GetName()
        {
            return TileEnum switch
            {
                TileEnum.Shelter => "S",
                TileEnum.Robot => "@",
                TileEnum.Wall => "#",
                TileEnum.Empty => ".",
                _ => throw new NotImplementedException("oops")
            };
        }

        public void Spread(Tile[,] map)
        {
            // if wall -> Nothing
            if (TileEnum != TileEnum.Robot)
                return;

            // check neighboors
            Dictionary<MapDirection, Tile> neighboursTiles = MapHelper.GetNeighbours(map, Coords);

            // if all walls or robots -> become wall
            if (neighboursTiles.Values.All(t => t.TileEnum is TileEnum.Wall or TileEnum.Robot))
                TileEnum = TileEnum.Wall;

            bool hasMoved = false;

            foreach (Tile tile in neighboursTiles.Values)
            {
                // if empty -> ShelterTile
                if(tile.TileEnum == TileEnum.Empty)
                {
                    tile.TransformInRobot(Steps + 1);
                    hasMoved = true;
                }

                // if shelter -> ShleterTile / Register
                else if (tile.TileEnum == TileEnum.Shelter)
                {
                    tile.TransformInRobot(Steps + 1);
                    TriggerRobotReached();
                    hasMoved = true;
                }

                if (tile.TileEnum == TileEnum.Robot)
                    TransferStepsIfLower(Steps + 1);
            }

            if (hasMoved)
                TileEnum = TileEnum.Wall;
        }

        public void TransformInRobot(int steps)
        {
            Steps = steps;
            TileEnum = TileEnum.Robot;
        }

        public void TriggerRobotReached()
        {
            Result = Steps;
        }

        public void TransferStepsIfLower(int steps)
        {
            if (steps < Steps)
                Steps = steps;
        }
    }

    internal enum TileEnum
    {
        Shelter,
        Wall,
        Robot,
        Empty
    }
}
