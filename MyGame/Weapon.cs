using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace MyGame
{
    public abstract class Weapon // Handles all weapons within the game which are inherited from the Weapon class
    {
        public Texture2D texture { get; set; }
        public Vector2 offset { get; set; }

        public Weapon(Texture2D texture, Vector2 offset)
        {
            this.texture = texture;
            this.offset = offset;
        }

        public abstract void Draw(SpriteBatch spriteBatch, Vector2 playerPosition, float scale, SpriteEffects spriteEffects);
        public abstract Rectangle GetCollisionBox(Vector2 playerPosition, float scale, SpriteEffects spriteEffects);
    }
}