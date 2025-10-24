using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;

namespace MyGame
{
    public enum GunType
    {
        Revolver,
        M92Pistol,
        LugerPistol,
        AK47Rifle,
        M15Rifle,
        Shotgun,
        MP5SMG,
        M24Sniper
    }
    public class Gun : Weapon // Handles all guns within the game which are inherited from the Weapon class
    {
        private List<Bullet> bullets;
        private Texture2D bulletTexture;
        private Vector2 origin;
        private FollowCamera camera;
        private Game1 game1;
        private float shootCooldown;
        private float shootTimer = 0f;
        public int ammoCapacity;
        public int currentAmmo;
        private float reloadTime;
        public float scaleFactor { get; private set;}
        private float reloadTimer = 0f;
        private int damage;
        private bool isReloading = false;
        public GunType Type;
        public Gun(Texture2D texture, Vector2 offset, Texture2D bulletTexture, FollowCamera camera, Game1 game1, GunType type) : base(texture, offset)
        {
            this.bulletTexture = bulletTexture;
            this.game1 = game1;
            this.camera = camera;
            this.Type = type;

            bullets = new List<Bullet>();
            origin = Vector2.Zero;
            
            switch (type) // Scales the gun sprites based on the gun type
            {
                case GunType.AK47Rifle:
                    scaleFactor = 0.8f;
                    break;
                case GunType.LugerPistol:
                    scaleFactor = 0.8f;
                    break;
                case GunType.Shotgun:
                    scaleFactor = 0.8f;
                    break;
                default:
                    scaleFactor = 1.0f;
                    break;
            }
        }

        public void ResetAmmo()
        {
            currentAmmo = ammoCapacity;
        }

        public void LoadGunData(int gunID) // Loading guns from database 
        {
            string query = "SELECT type, damage, fire_rate, ammo_capacity, reload_time FROM guns WHERE gun_id = @gun_id";

            using (var connection = new MySqlConnection(Database.connectionString))
            {
                connection.Open();
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@gun_id", gunID);
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            Type = (GunType)Enum.Parse(typeof(GunType), reader.GetString("type"));
                            damage = reader.GetInt32("damage");
                            shootCooldown = 1 / reader.GetFloat("fire_rate");
                            ammoCapacity = reader.GetInt32("ammo_capacity");
                            reloadTime = reader.GetFloat("reload_time");
                            currentAmmo = ammoCapacity;
                        }
                    }
                }
            }
        }

        public override Rectangle GetCollisionBox(Vector2 playerPosition, float scale, SpriteEffects spriteEffects) // Returns the collision box of the weapon
        {
            Vector2 weaponPosition = playerPosition + offset * scale;
            
            if (spriteEffects == SpriteEffects.FlipHorizontally) // Flips the weapon sprite if the player is facing left
            {
                weaponPosition.X = playerPosition.X - (offset.X * scale);
                weaponPosition.X -= 32;
            }
            else
            {
                weaponPosition.X = playerPosition.X + (offset.X * scale);
            }

            return new Rectangle((int)weaponPosition.X, (int)weaponPosition.Y, texture.Width, texture.Height);
        }

        public void Shoot(Vector2 playerPosition)
        {
            if (shootTimer >= shootCooldown && currentAmmo > 0 && !isReloading) // Shoots a bullet in the direction of the cursor if the player is not reloading and has ammo
            {   
                MouseState mouseState = Mouse.GetState();
                Vector2 screenCursorPosition = new Vector2(mouseState.X, mouseState.Y);
                Vector2 worldCursorPosition = camera.ScreenToWorld(screenCursorPosition);
                Vector2 direction = worldCursorPosition - playerPosition;
                direction.Normalize();

                float angle = (float)Math.Atan2(worldCursorPosition.Y - playerPosition.Y, worldCursorPosition.X - playerPosition.X); // Calculates the angle of the bullet based on the cursor position
                bool isFlipped = angle > Math.PI / 2 || angle < -Math.PI / 2;
                Vector2 offset = new Vector2(20,-12);

                if (isFlipped)
                {
                    offset.X = -20;
                    offset.Y = -12;
                    angle += (float)Math.PI;
                }

                if (Type == GunType.Shotgun) // Shotgun spread
                {
                    float spreadAngle = 0.1f;
                    int numBullets = 5;

                    for (int i = 0; i < numBullets; i++)
                    {
                        float currentAngle = angle + spreadAngle * (i - numBullets / 2);
                        Vector2 bulletDirection = new Vector2((float)Math.Cos(currentAngle), (float)Math.Sin(currentAngle));
                        float shotgunOffsetX = offset.X * (float)Math.Cos(currentAngle) - offset.Y * (float)Math.Sin(currentAngle);
                        float shotgunOffsetY = offset.X * (float)Math.Sin(currentAngle) + offset.Y * (float)Math.Cos(currentAngle);
                        Vector2 shotgunBulletStartPosition = playerPosition + new Vector2(shotgunOffsetX, shotgunOffsetY);

                        bullets.Add(new Bullet(bulletTexture, shotgunBulletStartPosition, bulletDirection, damage));
                    }
                }
            
                float offsetX = offset.X * (float)Math.Cos(angle) - offset.Y * (float)Math.Sin(angle); // Calculates the offset of the bullet from the player's position
                float offsetY = offset.X * (float)Math.Sin(angle) + offset.Y * (float)Math.Cos(angle); 
                Vector2 bulletStartPosition = playerPosition + new Vector2(offsetX, offsetY);
                
                if (Type != GunType.Shotgun)
                {
                    bullets.Add(new Bullet(bulletTexture, bulletStartPosition, direction, damage));
                }
                
                currentAmmo--;
                shootTimer = 0f;
            }
        }

        public void StartReload()
        {
            if (currentAmmo < ammoCapacity && !isReloading) // Starts the reload timer if the player is not already reloading
            {
                isReloading = true;
                reloadTimer = 0f;
            }
        }

        public void Reload(GameTime gameTime)
        {
            if (isReloading)
            {
                reloadTimer += (float)gameTime.ElapsedGameTime.TotalSeconds;
                if (reloadTimer >= reloadTime)
                {
                    currentAmmo = ammoCapacity;
                    reloadTimer = 0f;
                    isReloading = false;
                }
            }
        }

        public bool IsReloading()
        {
            return isReloading;
        }

        public void Update(GameTime gameTime)
        {
            shootTimer += (float)gameTime.ElapsedGameTime.TotalSeconds;
            
            foreach (var bullet in bullets)
            {
                bullet.Update(game1.GetEnemies(), game1.GetCollisions());
            }

            for (int i = bullets.Count - 1; i >= 0; i--) // Removes bullets that are out of bounds or have collided with enemies or tiles
            {
                if (!bullets[i].IsVisible)
                {
                    bullets.RemoveAt(i);
                }
            }

            Reload(gameTime);
        }

        public override void Draw(SpriteBatch spriteBatch, Vector2 playerPosition, float scale, SpriteEffects spriteEffects)
        {
            Vector2 weaponPosition = playerPosition + offset * scale;
            MouseState mouseState = Mouse.GetState();
            Vector2 screenCursorPosition = new Vector2(mouseState.X, mouseState.Y);
            Vector2 worldCursorPosition = camera.ScreenToWorld(screenCursorPosition);
            float angle = (float)Math.Atan2(worldCursorPosition.Y - weaponPosition.Y, worldCursorPosition.X - weaponPosition.X);

            if (angle > Math.PI / 2 || angle < -Math.PI / 2) // Flips the gun sprite if the player is facing left
            {
                spriteEffects = SpriteEffects.FlipHorizontally;
                weaponPosition.X = playerPosition.X - (offset.X * scale);
                weaponPosition.X -= 10;
                origin = new Vector2(texture.Width - 3, texture.Height);
                angle += (float)Math.PI;
            }
            else
            {
                spriteEffects = SpriteEffects.None;
                weaponPosition.X = playerPosition.X + (offset.X * scale);
                weaponPosition.X += 4;
                origin = new Vector2(3, texture.Height);
            }

            spriteBatch.Draw(texture, weaponPosition, null, Color.White, angle, origin, scale * scaleFactor, spriteEffects, 0f);

            foreach (var bullet in bullets)
            {
                bullet.Draw(spriteBatch);
            }
        }
    }
}