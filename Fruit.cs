using System.ComponentModel.DataAnnotations;
using System.Numerics;
using SFML.Graphics;
using SFML.System;
using SnackySnackey;

namespace GreedySnake
{
    class Fruit : GameObject
    {
        RectangleShape mFruitShape;

        public Vector2f Position
        {
            get{ return mFruitShape.Position; }
            set { mFruitShape.Position = value; }
        }

        public Fruit(Grid grid)
        {
            mFruitShape = new RectangleShape(new SFML.System.Vector2f(grid.GridCellSize, grid.GridCellSize));
            mFruitShape.FillColor = Color.Red;
        }
        public override void Render(RenderWindow window)
        {
            window.Draw(mFruitShape);
        }

        public override void Update(float deltaTime)
        {
            throw new NotImplementedException();
        }

        protected override void Start()
        {
            throw new NotImplementedException();
        }
    }
}