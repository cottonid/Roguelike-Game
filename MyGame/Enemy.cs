using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MyGame
{
    public class EnemyData
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int HP { get; set; }
        public int Damage { get; set; }
        public float Speed { get; set; }
    }

    public class Enemy : GameObject
    {
        private Vector2 initialPosition;
        public int Damage { get; set; }
        public int HP { get; set; }
        public string Name { get; set; }
        public float Speed { get; set; }
        public Animation idleAnimation;
        private Animation runAnimation;
        private Animation attackAnimation;
        public Animation currentAnimation { get; set; }
        public bool hasCollidedWithPlayer { get; private set; }
        public bool isAlive { get; private set; }
        public bool isBoss { get; set; }
        public bool isBossDefeated { get; set; }
        private float attackCooldown = 4f;
        private float lastAttackTime = 0f;
        private float orbThrowCooldown = 0.4f;
        private float lastOrbThrowTime = 0f;
        private List<GreenOrb> orbs = new List<GreenOrb>();
        private Texture2D greenOrbTexture;

        public Enemy(Animation idleAnimation, Animation runAnimation, Animation attackAnimation, Vector2 Position, EnemyData data, bool isBoss = false) : base(idleAnimation.Texture) // Constructor for the enemy class
        {
            initialPosition = Position;
            this.Position = Position;
            Scale = 2f;
            Damage = data.Damage;
            HP = data.HP;
            Name = data.Name;
            Speed = data.Speed;
            isAlive = true;
            this.isBoss = isBoss;

            if (isBoss)
            {
                Scale = 4f;
            }

            this.idleAnimation = idleAnimation;
            this.runAnimation = runAnimation;
            this.attackAnimation = attackAnimation;
            currentAnimation = idleAnimation;
        }

        // Inherent properties from GameObject that are being overriden
        public override Rectangle Bounds => new Rectangle((int)Position.X - 8, (int)Position.Y - 8, 32, 32);
        public override Vector2 Origin => new Vector2(16, 16);
        public override Texture2D Texture => _texture2D;

        public void MoveTowards(Vector2 targetPosition, GameTime gameTime, Dictionary<Vector2, int> collisions, Texture2D greenOrbTexture) // Makes the enemy chase the player if they are wihin a radius and also checks tile collisions
        {
            if (hasCollidedWithPlayer) return;

            this.greenOrbTexture = greenOrbTexture;

            Vector2 direction = targetPosition - Position;
            float distance = direction.Length();
            if (distance > 0)
            {
                direction.Normalize();

                Vector2 velocity = direction * Speed * (float)gameTime.ElapsedGameTime.TotalSeconds;
                Vector2 newPosition = Position + velocity;

                if (!IsCollidingWithTile(newPosition, collisions))
                {
                    Position = newPosition;
                    currentAnimation = runAnimation;
                }
                else
                {
                    currentAnimation = idleAnimation;
                }

                if (isBoss && distance < 500 && (float)gameTime.TotalGameTime.TotalSeconds - lastAttackTime > attackCooldown) // If the enemy is a boss and the player is within a certain radius, the boss will attack/play an attack animation
                {
                    currentAnimation = attackAnimation;
                    lastAttackTime = (float)gameTime.TotalGameTime.TotalSeconds;
                }
                else if (isBoss && (float)gameTime.TotalGameTime.TotalSeconds - lastAttackTime <= attackCooldown)
                {
                    currentAnimation = attackAnimation; // Keep the attack animation for the duration of the cooldown

                    if ((float)gameTime.TotalGameTime.TotalSeconds - lastOrbThrowTime > orbThrowCooldown)
                    {
                        ThrowGreenOrb(targetPosition);
                        lastOrbThrowTime = (float)gameTime.TotalGameTime.TotalSeconds;
                    }
                }

            }
            else 
            {
                currentAnimation = idleAnimation;
            }

            foreach (var orb in orbs)
            {
                orb.Update(gameTime);
            }
        }

        private void ThrowGreenOrb(Vector2 targetPosition) // Throws a green orb at the player
        {
            Vector2 direction = targetPosition - Position;
            GreenOrb orb = new GreenOrb(greenOrbTexture, Position, direction);
            orbs.Add(orb);
        }

        public void CheckOrbCollisions(Player player) // Checks if the player has collided with any of the orbs
        {
            foreach (var orb in orbs)
            {
                if (orb.BoundingBoxCollide(player))
                {
                    player.TakeDamage(1);
                    orbs.Remove(orb);
                    break;
                }
            }
        }

        public void TakeDamage(int damage)
        {
            damage += 6;
            HP -= damage;

            if (HP < 0) HP = 0;

            if (HP == 0)
            {
                isAlive = false;

                if (isBoss)
                {
                    isBossDefeated = true;
                }
            }
        }

        public void HandleCollisionWithPlayer()
        {
            hasCollidedWithPlayer = true;
        }

        private bool IsCollidingWithTile(Vector2 position, Dictionary<Vector2, int> collisions) // Checks if the enemy is colliding with a tile using their bounding box and the tile collision box
        {
            int tileSize = 32; // The size of each tile after scaling up
            int collisionBoxSize = 8; 
            int padding = 22;

            Rectangle enemyBounds = new Rectangle(
                (int)position.X - padding / 2,
                (int)position.Y - padding / 2,
                (int)(currentAnimation.FrameWidth * Scale),
                (int)(currentAnimation.FrameHeight * Scale)
            );

            foreach (var entry in collisions)
            {
                Vector2 tilePos = entry.Key * tileSize;
                int tileID = entry.Value;

                if (tileID == 93 || tileID == 0) // The tile ID for the collision tiles
                {
                    Rectangle tileBounds = new Rectangle(
                        (int)(tilePos.X + tileSize - collisionBoxSize),
                        (int)(tilePos.Y + tileSize - collisionBoxSize),
                        collisionBoxSize,
                        collisionBoxSize
                    );

                    if (enemyBounds.Intersects(tileBounds))
                    {
                        return true;
                    }

                }
            }

            return false;
        }

        public void ResetCollision()
        {
            hasCollidedWithPlayer = false;
        }

        public void Reset()
        {
            Position = initialPosition;
            hasCollidedWithPlayer = false;
            currentAnimation = idleAnimation;
            currentAnimation.Reset();
        }

        public override void Update(GameTime gameTime)
        {
            if (!isAlive)
            {
                currentAnimation.Update(gameTime);
                return;
            }
            
            currentAnimation.Update(gameTime);
        }

        public override void Draw(SpriteBatch batch)
        {
            if (!isAlive) return;

            Rectangle sourceRectangle = currentAnimation.GetCurrentFrameRectangle();
            batch.Draw(currentAnimation.Texture, Position, sourceRectangle, Color.White, Rotation, Origin, Scale, SpriteEffects.None, 0f);

            foreach (var orb in orbs)
            {
                orb.Draw(batch);
            }
        }
    }
}