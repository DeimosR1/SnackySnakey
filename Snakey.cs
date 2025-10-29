using System.Numerics;
using GreedySnake;
using SFML.Graphics;
using SFML.System;
using SFML.Window;

namespace SnackySnackey
{
    
    class Snakey : GameObject
    {
        RectangleShape mSnakeHead;

        List<RectangleShape> mBodyParts;
        Grid mGrid;

        Vector2f mMoveDir;
        float mMoveSpeed = 50f;

        float mUpdateMovementInterval;

        float mTimeElapsedSinceLastMovementUpdate;

        public Vector2f HeadPosition;

        public Snakey(Grid grid, int startingBodyPartCount = 1)
        {
            mGrid = grid;
            mSnakeHead = new RectangleShape(new Vector2f(grid.GridCellSize, grid.GridCellSize));
            mSnakeHead.FillColor = Color.Green;
            mSnakeHead.Position = grid.CenterPoint;
            HeadPosition = mSnakeHead.Position;
            mMoveDir = new Vector2f(1f, 0f);

            mBodyParts = new List<RectangleShape>();

            for (int i = 0; i < startingBodyPartCount; i++)
            {
                RectangleShape newBodyPart = new RectangleShape(mSnakeHead.Size);
                newBodyPart.FillColor = Color.Cyan;
                newBodyPart.Position = mSnakeHead.Position - mMoveDir * (i + 1) * mGrid.GridCellSize;

                mBodyParts.Add(newBodyPart);
            }

            mUpdateMovementInterval = grid.GridCellSize / mMoveSpeed;
        }
        public override void Render(RenderWindow window)
        {
            window.Draw(mSnakeHead);
            foreach (RectangleShape bodypart in mBodyParts)
            {
                window.Draw(bodypart);
            }
        }

        public override void Update(float deltaTime)
        {
            HandleInput();

            
            mTimeElapsedSinceLastMovementUpdate += deltaTime;
            if (mTimeElapsedSinceLastMovementUpdate >= mUpdateMovementInterval)
            {
                mTimeElapsedSinceLastMovementUpdate = 0;
                HeadPosition = mSnakeHead.Position;
                UpdateMovement();
                HitWall();
                HitBody();

            }
        }

        private void UpdateMovement()
        {
            Vector2f prevPartPosition = mSnakeHead.Position;
            mSnakeHead.Position += mMoveDir * mGrid.GridCellSize;

            foreach (RectangleShape bodypart in mBodyParts)
            {
                Vector2f currentBodyPartPosition = bodypart.Position;
                bodypart.Position = prevPartPosition;
                prevPartPosition = currentBodyPartPosition;
            }
        }

        private void HitWall()
        {
            if (mSnakeHead.Position.X >= mGrid.GridFullSize.X)
            {
                mSnakeHead.Position = (0, mSnakeHead.Position.Y);
            }
            if (mSnakeHead.Position.Y >= mGrid.GridFullSize.X)
            {
                mSnakeHead.Position = (mSnakeHead.Position.X, 0);
            }
            if (mSnakeHead.Position.X <= -0.1f)
            {
                mSnakeHead.Position = (mGrid.GridFullSize.X - mGrid.GridCellSize, mSnakeHead.Position.Y);
            }
            if (mSnakeHead.Position.Y <= -0.1f)
            {
                mSnakeHead.Position = (mSnakeHead.Position.X, mGrid.GridFullSize.Y - mGrid.GridCellSize);
            }
        }

        public bool HitBody()
        {
            foreach (RectangleShape bodypart in mBodyParts)
            {
                if (mSnakeHead.Position == bodypart.Position)
                {
                    Console.WriteLine("Dying");
                    return true;
                }
            }
            return false;
        }

        private void HandleInput()
        {
            Vector2f desiredMoveDir = mMoveDir;
            if (Keyboard.IsKeyPressed(Keyboard.Key.Up) || Keyboard.IsKeyPressed(Keyboard.Key.W))
            {
                desiredMoveDir = new Vector2f(0f, -1f);
            }

            if (Keyboard.IsKeyPressed(Keyboard.Key.Down) || Keyboard.IsKeyPressed(Keyboard.Key.S))
            {
                desiredMoveDir = new Vector2f(0f, 1f);
            }

            if (Keyboard.IsKeyPressed(Keyboard.Key.Left) || Keyboard.IsKeyPressed(Keyboard.Key.A))
            {
                desiredMoveDir = new Vector2f(-1f, 0f);
            }

            if (Keyboard.IsKeyPressed(Keyboard.Key.Right) || Keyboard.IsKeyPressed(Keyboard.Key.D))
            {
                desiredMoveDir = new Vector2f(1f, 0f);
            }

            if (desiredMoveDir != -mMoveDir)
            {
                mMoveDir = desiredMoveDir;
            }
        }

        protected override void Start()
        {

        }

        public void CreateBodyPart(int BodyPartCount)
        {
            RectangleShape newBodyPart = new RectangleShape(mSnakeHead.Size);
            newBodyPart.FillColor = Color.Cyan;
            foreach (RectangleShape bodypart in mBodyParts)
            {
                newBodyPart.Position = bodypart.Position - bodypart.Position * mGrid.GridCellSize;
            }

            mBodyParts.Add(newBodyPart);
        }

        internal bool IsOccupyingPosition(Vector2f fruitPosition)
        {
            foreach (RectangleShape bodypart in mBodyParts)
            {
                if (bodypart.Position == fruitPosition)
                {
                    return true;
                }
                else { return false; }
            }
            if (mSnakeHead.Position == fruitPosition)
            {
                CreateBodyPart(1);
                return true;
            }
            else { return false; }

        }
    }
}