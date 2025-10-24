using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace MyGame
{
    public class Bullet
    {
        private Texture2D texture;
        private Vector2 position;
        private Vector2 direction;
        private float speed = 5f;
        private int damage;
        public bool IsVisible { get; private set; }

        public Bullet(Texture2D texture, Vector2 position, Vector2 direction, int damage) // Constructor for the bullets fired by the player's gun
        {
            this.texture = texture;
            this.position = position;
            this.direction = direction;
            this.damage = damage;
            IsVisible = true;
        }

        public Rectangle GetCollisionBox()
        {
            return new Rectangle((int)position.X, (int)position.Y, texture.Width, texture.Height);
        }

        public void Update(List<Enemy> enemies, Dictionary<Vector2, int> collisions) // Manages collisions of the bullets with enemies, tiles and the player and tracks bullet position
        {
            position += direction * speed;

            Rectangle bulletBounds = GetCollisionBox();
            foreach (var enemy in enemies)
            {
                if (bulletBounds.Intersects(enemy.Bounds))
                {
                    enemy.TakeDamage(damage);
                    IsVisible = false;
                    return;
                }
            }

            foreach (var entry in collisions)
            {
                Vector2 tilePos = entry.Key * 32;
                int tileID = entry.Value;

                if (tileID == 93 || tileID == 0)
                {
                    Rectangle tileBounds = new Rectangle((int)tilePos.X, (int)tilePos.Y, 32, 32);
                    if (bulletBounds.Intersects(tileBounds))
                    {
                        IsVisible = false;
                        return;
                    }
                }
            }
            // Check if the bullet is out of bounds
            if (position.X < 0 || position.X > 800 || position.Y < 0 || position.Y > 600)
            {
                IsVisible = true;
            }
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            if (IsVisible)
            {
                spriteBatch.Draw(texture, position, Color.White);
            }
        }
    }
}