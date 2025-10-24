using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;

namespace MyGame
{
    public class Animation
    {
        public Texture2D Texture { get; }
        public int FrameWidth { get; }
        public int FrameHeight { get; }
        public int FrameCount { get; }
        public int CurrentFrame { get; private set; }
        public float FrameTime { get; }
        public float Timer { get; private set; }

        public Animation(Texture2D texture, int frameWidth, int frameHeight, int frameCount, float frameTime) // Constructor handling animated sprites
        {
            Texture = texture;
            FrameWidth = frameWidth;
            FrameHeight = frameHeight;
            FrameCount = frameCount;
            FrameTime = frameTime;
            CurrentFrame = 0;
            Timer = 0f;
        }

        public void Reset()
        {
            CurrentFrame = 0;
            Timer = 0f;
        }

        public Rectangle GetCurrentFrameRectangle() // Creates a rectangle for the current frame of the animation since a spritesheet has many images in one so each sprite needs to be cut out separately
        {   
            int row = CurrentFrame / (Texture.Width / FrameWidth);
            int column = CurrentFrame % (Texture.Width / FrameWidth);
            return new Rectangle(column * FrameWidth, row * FrameHeight, FrameWidth, FrameHeight);
        }

        public void Update(GameTime gameTime)
        {
            Timer += (float)gameTime.ElapsedGameTime.TotalSeconds;

            if (Timer >= FrameTime)
            {
                Timer = 0f;
                CurrentFrame = (CurrentFrame + 1) % FrameCount; // Loops the animation, controls the duration of the current frame
            }
        }

        public void Draw(SpriteBatch spriteBatch, Vector2 position, float scale, float rotation, Vector2 origin, SpriteEffects spriteEffects)
        {
            int row = CurrentFrame / (Texture.Width / FrameWidth);
            int column = CurrentFrame % (Texture.Width / FrameWidth);

            Rectangle sourceRectangle = new Rectangle(column * FrameWidth, row * FrameHeight, FrameWidth, FrameHeight);
            spriteBatch.Draw(Texture, position, sourceRectangle, Color.White, rotation, origin, scale, spriteEffects, 0f);
        }
    }
}
