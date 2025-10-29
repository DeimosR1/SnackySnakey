using SFML.System;

namespace SnackySnackey
{
    class Grid
    {
        public int GridCellSize { get; private set; }
        public int GridRowCloumnCount { get; private set; }

        private Vector2f mGridFullSize;
        public Vector2f GridFullSize => mGridFullSize;

        private Vector2f mGridCenterPoint;
        public Vector2f CenterPoint => mGridCenterPoint;

        private Random mRandom;

        public Grid(int gridCellSize, int rowCloumnCount)
        {
            GridCellSize = gridCellSize;
            GridRowCloumnCount = rowCloumnCount;

            mGridFullSize = new Vector2f(gridCellSize * GridRowCloumnCount, gridCellSize * GridRowCloumnCount);
            mGridCenterPoint = GridFullSize / 2f;

            mRandom = new Random();
        }

        public Vector2f GetRandomPosition()
        {
            int randomColumn = mRandom.Next(0, GridRowCloumnCount);
            int randomRow = mRandom.Next(0, GridRowCloumnCount);
            return new Vector2f(randomRow * GridCellSize, randomColumn * GridCellSize);
        }
    }
}