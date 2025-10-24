using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace MyGame
{
    public class Sword : Weapon
    {
        public Sword(Texture2D texture, Vector2 offset) : base(texture, offset) { }
        
        public override Rectangle GetCollisionBox(Vector2 playerPosition, float scale, SpriteEffects spriteEffects)
        {
            Vector2 weaponPosition = playerPosition + offset * scale;

            if (spriteEffects == SpriteEffects.FlipHorizontally)
            {
                weaponPosition.X = playerPosition.X - (offset.X * scale);
                weaponPosition.X -= 32;
            }
            else
            {
                weaponPosition.X = playerPosition.X + (offset.X * scale);
            }

            return new Rectangle((int)weaponPosition.X, (int)weaponPosition.Y, 32, 32);
        }

         public override void Draw(SpriteBatch spriteBatch, Vector2 playerPosition, float scale, SpriteEffects spriteEffects)
        {
            Vector2 weaponPosition = playerPosition + offset * scale;

            if (spriteEffects == SpriteEffects.FlipHorizontally)
            {
                weaponPosition.X = playerPosition.X - (offset.X * scale);
                weaponPosition.X -= 32;
            }
            else
            {
                weaponPosition.X = playerPosition.X + (offset.X * scale);
            }

            spriteBatch.Draw(texture, weaponPosition, null, Color.White, 0f, Vector2.Zero, scale, spriteEffects, 0f);
        }
    }
}