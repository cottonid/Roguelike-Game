using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace MyGame
{
    public class GreenOrb : GameObject
    {
        private Vector2 direction;
        private float speed = 200f;
        private float scale = 0.04f;

        public GreenOrb(Texture2D texture, Vector2 position, Vector2 direction) : base(texture)
        {
            this.Position = position;
            this.direction = direction;
            this.direction.Normalize();
        }

        // Properties that the GreenOrb class will inherit from GameObject
        public override Rectangle Bounds => new Rectangle((int)Position.X, (int)Position.Y, (int)(32 * scale), (int)(32 * scale));
        public override Vector2 Origin => new Vector2(16, 16);
        public override Texture2D Texture => _texture2D;

        public override void Update(GameTime gameTime)
        {
            Position += direction * speed * (float)gameTime.ElapsedGameTime.TotalSeconds;
        }

        public override void Draw(SpriteBatch batch)
        {
            batch.Draw(Texture, Position, null, Color.White, Rotation, Origin, scale, SpriteEffects.None, 0f);
        }
    }
}