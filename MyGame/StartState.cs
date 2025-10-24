using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MyGame
{
    public class StartState
    {
        private Player player;
        private List<Items> items;
        private Weapon weapon;
        private Weapon randomWeapon;
        private Gun gun;
        private Game1 game1;
        private Sword sword;
        private int level;
        private SpriteFont font;
        private Texture2D mapTexture;
        private Texture2D gunTexture;
        private Texture2D uiBackground;
        private Animation heartAnimation;
        private Dictionary<Vector2, int> foreground;
        private Dictionary<Vector2, int> background;
        private Dictionary<Vector2, int> middleground;
        private Dictionary<Vector2, int> collisions;
        private List<Enemy> enemies;
        public bool isChestOpened = false;
        public bool hasPickedUpItemOrGun = false;
        private Vector2 weaponPosition = new Vector2(900, 150);
        private Vector2 itemPosition = new Vector2(1400, 850);
        private const float ChaseRadius = 400f;
        private const float StopRadius = 600f;

        public StartState(Player player, Game1 game1, Texture2D gunTexture, Texture2D uiBackground, SpriteFont font, List<Enemy> enemies, Texture2D mapTexture, Animation heartAnimation, Dictionary<Vector2, int> foreground, Dictionary<Vector2, int> background, Dictionary<Vector2, int> middleground, Dictionary<Vector2, int> collisions, int currentLevel)
        {
            this.player = player;
            this.game1 = game1;
            this.gunTexture = gunTexture;
            this.font = font;
            this.enemies = enemies;
            this.mapTexture = mapTexture;
            this.heartAnimation = heartAnimation;
            this.foreground = foreground;
            this.background = background;
            this.middleground = middleground;
            this.collisions = collisions;
            this.uiBackground = uiBackground;
            this.level = currentLevel;
            items = Items.LoadItemsFromDatabase(game1);

            LoadCurrentWeapon(1);
        }

        private void LoadCurrentWeapon(int player_id)
        {
            string query = "SELECT current_weapon FROM player WHERE player_id = @player_id";
            using (var connection = new MySqlConnection(Database.connectionString))
            {
                connection.Open();
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@player_id", player_id);
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string currentWeapon = reader.GetString("current_weapon");
                            switch (currentWeapon)
                            {
                                case "Sword":
                                    weapon = game1.sword;
                                    gunTexture = game1.swordTexture;
                                    break;
                                case "Revolver":
                                    weapon = game1.revolver;
                                    gunTexture = game1.revolverTexture;
                                    break;
                                case "LugerPistol":
                                    weapon = game1.lugerPistol;
                                    gunTexture = game1.lugerPistolTexture;
                                    break;
                                case "M92Pistol":
                                    weapon = game1.m92Pistol;
                                    gunTexture = game1.m92PistolTexture;
                                    break;
                                case "AK47Rifle":
                                    weapon = game1.ak47Rifle;
                                    gunTexture = game1.ak47RifleTexture;
                                    break;
                                case "M15Rifle":
                                    weapon = game1.m15Rifle;
                                    gunTexture = game1.m15RifleTexture;
                                    break;
                                case "MP5SMG":
                                    weapon = game1.mp5Smg;
                                    gunTexture = game1.mp5SmgTexture;
                                    break;
                                case "M24Sniper":
                                    weapon = game1.m24Sniper;
                                    gunTexture = game1.m24SniperTexture;
                                    break;
                                case "Shotgun":
                                    weapon = game1.shotgun;
                                    gunTexture = game1.shotgunTexture;
                                    break;
                            }
                        }
                    }
                }
            }
            if (weapon is Gun)
            {
                gun = (Gun)weapon;
            }
            else if (weapon is Sword)
            {
                sword = (Sword)weapon;
            }
        }
        private void DrawOutlinedText(SpriteBatch spriteBatch, SpriteFont font, string text, Vector2 position, Color textColor, Color outlineColor, int outlineThickness)
        {
            // Draw outline
            for (int x = -outlineThickness; x <= outlineThickness; x++)
            {
                for (int y = -outlineThickness; y <= outlineThickness; y++)
                {
                    if (x != 0 || y != 0)
                    {
                        spriteBatch.DrawString(font, text, position + new Vector2(x, y), outlineColor);
                    }
                }
            }
            // Draw main text
            spriteBatch.DrawString(font, text, position, textColor);
        }

        public void Update(GameTime gameTime)
        {
            player.Update(gameTime);
            foreach (var enemy in enemies)
            {
                float distanceToPlayer = Vector2.Distance(enemy.Position, player.Position);

                // Check collision with player
                if (player.BoundingBoxCollide(enemy))
                {
                    enemy.HandleCollisionWithPlayer();
                    player.TakeDamage(enemy.Damage);
                }
                else
                {
                    enemy.ResetCollision();
                }

                if (distanceToPlayer < ChaseRadius && !enemy.hasCollidedWithPlayer) // Chase the player if they are within the chase radius
                {
                    enemy.MoveTowards(player.Position, gameTime, collisions, game1.greenOrbTexture);
                    enemy.CheckOrbCollisions(player);
                }
                else if (distanceToPlayer > StopRadius || enemy.hasCollidedWithPlayer) // Stop chasing the player if they are outside the stop radius
                {
                    enemy.currentAnimation = enemy.idleAnimation;
                }

                if (enemy.isBossDefeated == true) // If the boss is defeated, change the game state to win
                {
                    game1.ChangeGameState(GameState.Win);
                }

                enemy.Update(gameTime);
            }
            HandleWeaponPickup(); 
            HandleChestInteraction();
            HandleItemPickup();
            heartAnimation.Update(gameTime);
            game1.chestAnimation.Update(gameTime); 
        }

        private void DrawTiles(Dictionary<Vector2, int> tiles, SpriteBatch spriteBatch, int tileSize, int totalTileSize, int numTilesPerRow, Texture2D mapTexture)
        {
            foreach (var tile in tiles)
            {
                Rectangle rectangle = new Rectangle((int)tile.Key.X * tileSize, (int)tile.Key.Y * tileSize, tileSize, tileSize);

                int x = tile.Value % numTilesPerRow;
                int y = tile.Value / numTilesPerRow;

                Rectangle source = new Rectangle(x * totalTileSize, y * totalTileSize, totalTileSize, totalTileSize);

                spriteBatch.Draw(mapTexture, rectangle, source, Color.White);
            }
        }
        private bool IsPlayerNearWeapon() // Checking if the player is near the weapon
        {
            float distance = Vector2.Distance(player.Position, weaponPosition);
            return distance < 50;
        }

        private bool IsPlayerNearChest()
        {
            foreach (var chestPosition in game1.chestLocations)
            {
                float distance = Vector2.Distance(player.Position, chestPosition);
                if (distance < 100)
                {
                    return true;
                }
            }
            return false;
        }

        private bool IsPlayerNearItem()
        {
            float distance = Vector2.Distance(player.Position, itemPosition);
            return distance < 50;
        }

        private void HandleWeaponPickup() // Picking up weapons and switching weapons
        {
            if (!hasPickedUpItemOrGun && IsPlayerNearWeapon() && Keyboard.GetState().IsKeyDown(Keys.E))
            {
                if (randomWeapon != null)
                {
                    player.SetCurrentWeapon(randomWeapon);
                    randomWeapon = null;
                    hasPickedUpItemOrGun = true;
                }
            }
        }

        private void HandleItemPickup()
        {
            foreach (var item in items)
            {
                if (!hasPickedUpItemOrGun && IsPlayerNearItem() && Keyboard.GetState().IsKeyDown(Keys.E))
                {
                    player.UseItem(item);
                    items.Remove(item);
                    hasPickedUpItemOrGun = true;
                    break;
                }
            }            
        }

        private void HandleChestInteraction()
        {
            if (hasPickedUpItemOrGun)
            {
                return;
            }
            if (IsPlayerNearChest() && Keyboard.GetState().IsKeyDown(Keys.E)) // Open chest and get random item or gun
            {
                isChestOpened = true;
                Vector2 chestPosition = game1.chestLocations.First(chestPosition => Vector2.Distance(player.Position, chestPosition) < 100);

                Random random = new Random();
                int index = random.Next(game1.allItemsAndGuns.Count);
                object randomItemOrGun = game1.allItemsAndGuns[index];

                if (randomItemOrGun is Items item)
                {
                    itemPosition = chestPosition;
                    items.Add(item);
                }
                else if (randomItemOrGun is Gun gun)
                {
                    weaponPosition = chestPosition;
                    randomWeapon = gun;
                }
            }
        }
        public void Draw(SpriteBatch spriteBatch, int TilesPerRow)
        {
            int tileSize = 32;
            int numTilesPerRow = TilesPerRow;
            int totalTileSize = tileSize / 2;

            DrawTiles(background, spriteBatch, tileSize, totalTileSize, numTilesPerRow, mapTexture);

            DrawTiles(foreground, spriteBatch, tileSize, totalTileSize, numTilesPerRow, mapTexture);
            player.Draw(spriteBatch);
            
            foreach (var enemy in enemies)
            {
                enemy.Draw(spriteBatch);
            }
            
            DrawTiles(middleground, spriteBatch, tileSize, totalTileSize, numTilesPerRow, mapTexture);

            foreach (var chestPosition in game1.chestLocations)
            {
                if (isChestOpened)
                {
                    spriteBatch.Draw(game1.chestOpenTexture, chestPosition, null, Color.White, 0f, Vector2.Zero, 1.8f, SpriteEffects.None, 0f);
                }
                else 
                {
                    game1.chestAnimation.Draw(spriteBatch, chestPosition, 1.8f, 0f, Vector2.Zero, SpriteEffects.None);  
                }
            }
            
            spriteBatch.End();
            spriteBatch.Begin(samplerState: SamplerState.PointClamp);

            Vector2 healthBarPosition = new Vector2(20, 20);
            const float HeartScale = 0.05f;
            int healthBarWidth = (int)(500 * HeartScale * player.MaxHP);

            spriteBatch.Draw(uiBackground, new Rectangle((int)healthBarPosition.X, (int)healthBarPosition.Y, healthBarWidth, (int)(heartAnimation.Texture.Height * HeartScale)), Color.White);

            for (int i = 0; i < player.MaxHP; i++)
            {
                Vector2 position = healthBarPosition + new Vector2(i * 500 * HeartScale, 0); 
                Color heartColor = (i < player.HP) ? Color.White : Color.Transparent;
                spriteBatch.Draw(heartAnimation.Texture, position, heartAnimation.GetCurrentFrameRectangle(), heartColor, 0f, Vector2.Zero, HeartScale, SpriteEffects.None, 0f);
            }

            if (player.weapon is Gun gun) // Display ammo count and gun texture UI
            {
                string ammoText = gun.IsReloading() ? "Reloading..." : $"Ammo: {gun.currentAmmo}/{gun.ammoCapacity}";
                Vector2 ammoPosition = healthBarPosition + new Vector2(5, 35);
                spriteBatch.Draw(uiBackground, new Rectangle((int)ammoPosition.X - 5, (int)ammoPosition.Y - 5, (int)font.MeasureString(ammoText).X + 40, (int)font.MeasureString(ammoText).Y + 10), Color.White);
                DrawOutlinedText(spriteBatch, font, ammoText, ammoPosition, Color.White, Color.Black, 2);

                Vector2 gunTexturePosition = ammoPosition + new Vector2(font.MeasureString(ammoText).X + 5, font.MeasureString(ammoText).Y - gunTexture.Height * 2 + 5);
                spriteBatch.Draw(gun.texture, gunTexturePosition, null, Color.White, 0f, Vector2.Zero, 2f, SpriteEffects.None, 0f);
            }
                        
            spriteBatch.End();
            spriteBatch.Begin(samplerState: SamplerState.PointClamp);
        }
    }
}
