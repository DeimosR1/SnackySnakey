using SFML.Graphics;

namespace SnackySnackey
{
    abstract class GameObject
    {
        bool mInitialized = false;
        public void Init()
        {
            if (!mInitialized)
            {
                Start();
                mInitialized = true;
            }
        }

        protected abstract void Start();
        public abstract void Update(float deltaTime);

        public abstract void Render(RenderWindow window);
    }
}