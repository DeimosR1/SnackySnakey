using System.Numerics;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using GreedySnake;
using SFML.Graphics;
using SFML.System;
using SFML.Window;

namespace SnackySnackey
{
    class Application
    {
        public RenderWindow Window
        {
            get;
            private set;
        }

        private Clock mClock;
        private Snakey mSnakey;

        private Fruit mFruit;

        private Grid mGrid;
        private int mFixedFrameRate;

        private bool mGamePaused;

        private Text mGameOverText;
        private void WindowClosed(object? sender, EventArgs args)
        {
            Console.WriteLine("Closing App");
            Window.Close();
        }

        public Application()
        {
            BeginGame();
        }

        void BeginGame()
        {
            mGrid = new Grid(20, 20);

            Window = new RenderWindow(new VideoMode((uint)mGrid.GridFullSize.X, (uint)mGrid.GridFullSize.Y), "Snacky Snakey");
            Window.Closed += WindowClosed;

            mClock = new Clock();
            mFixedFrameRate = 60;

            mSnakey = new Snakey(mGrid);
            mFruit = new Fruit(mGrid);
            mGamePaused = false;

            mGameOverText = new Text("Game Over\nPress Enter to Restart.", new Font("GOUDYSTO.ttf"), 15);
            mGameOverText.Position = new Vector2f(mGrid.CenterPoint.X, mGrid.CenterPoint.Y);

            mGameOverText.Origin = new Vector2f(mGameOverText.GetGlobalBounds().Width / 2f, mGameOverText.GetGlobalBounds().Height / 2f);

            RandomFruitPosition();
        }
        void GameOver()
        {

            if (mSnakey.HitBody())
            {
                mGamePaused = true;
                //Window.Close();
            }
        }

        void RandomFruitPosition()
        {
            Vector2f fruitPosition = mGrid.GetRandomPosition();
            while (mSnakey.IsOccupyingPosition(fruitPosition))
            {
                fruitPosition = mGrid.GetRandomPosition();
            }

            mFruit.Position = fruitPosition;
        }

        void FruitIsEaten()
        {
            if (mFruit.Position == mSnakey.HeadPosition)
            {
                RandomFruitPosition();
                mSnakey.CreateBodyPart(1);
            }
        }

        public void Run()
        {


            mClock.Restart();
            float fixedDeltaTime = 1f / mFixedFrameRate;
            float accumulativeTime = 0f;

            int maxUpdateCount = 5;
            int updateCount = 0;
            bool shouldRender = false;

            while (Window.IsOpen)
            {
                Window.DispatchEvents();
                accumulativeTime += mClock.Restart().AsSeconds();

                while (accumulativeTime >= fixedDeltaTime && updateCount < maxUpdateCount)
                {
                    shouldRender = true;
                    updateCount++;
                    accumulativeTime -= fixedDeltaTime;
                    Update(fixedDeltaTime);

                    if (updateCount == maxUpdateCount)
                    {
                        updateCount = 0;
                    }
                }

                if (shouldRender)
                {
                    Window.Clear();
                    Render();
                    Window.Display();
                    shouldRender = false;
                }


            }
        }

        private void Render()
        {
            mFruit.Render(Window);
            mSnakey.Render(Window);
            if (mGamePaused)
            {
                Window.Draw(mGameOverText);
            }
        }

        private void Update(float deltaTime)
        {
            if (!mGamePaused)
            {
                //Console.WriteLine($"Updating at Framerate: {1 / deltaTime}");
                FruitIsEaten();
                mSnakey.Update(deltaTime);
                GameOver();
            }
            ResetInput();


        }

        private void ResetInput()
        {
            if (Keyboard.IsKeyPressed(Keyboard.Key.Escape))
            {
                WindowClosed(null, new EventArgs());
            }
            if (mGamePaused)
            {
                if (Keyboard.IsKeyPressed(Keyboard.Key.Enter))
                {
                    Window.Close();
                    BeginGame();
                    mGamePaused = false;
                }

            }
        }
    }
}
