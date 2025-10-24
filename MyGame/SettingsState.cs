using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;

namespace MyGame
{
    public class SettingsState
    {
        private List<Button> buttons;
        private MouseState previousMouseState;
        private SpriteFont font;
        public SettingsState(Texture2D settingsButtonsTexture, Texture2D quitToMenuButtonTexture, SpriteFont font)
        {
            this.font = font;

            buttons = new List<Button>
            {
                new Button(settingsButtonsTexture, font, "W", new Rectangle(100, 110, settingsButtonsTexture.Width, settingsButtonsTexture.Height), Color.Black),
                new Button(settingsButtonsTexture, font, "A", new Rectangle(50, 170, settingsButtonsTexture.Width, settingsButtonsTexture.Height), Color.Black),
                new Button(settingsButtonsTexture, font, "S", new Rectangle(100, 170, settingsButtonsTexture.Width, settingsButtonsTexture.Height), Color.Black),
                new Button(settingsButtonsTexture, font, "D", new Rectangle(150, 170, settingsButtonsTexture.Width, settingsButtonsTexture.Height), Color.Black),
                new Button(settingsButtonsTexture, font, "LMB", new Rectangle(100, 250, settingsButtonsTexture.Width, settingsButtonsTexture.Height), Color.Black),
                new Button(settingsButtonsTexture, font, "Esc", new Rectangle(100, 330, settingsButtonsTexture.Width, settingsButtonsTexture.Height), Color.Black),
                new Button(settingsButtonsTexture, font, "R", new Rectangle(100, 410, settingsButtonsTexture.Width, settingsButtonsTexture.Height), Color.Black),
                new Button(settingsButtonsTexture, font, "E", new Rectangle(100, 490, settingsButtonsTexture.Width, settingsButtonsTexture.Height), Color.Black),
                new Button(quitToMenuButtonTexture, font, "Return To Menu", new Rectangle(750, 30, quitToMenuButtonTexture.Width, quitToMenuButtonTexture.Height), Color.Black)
            };
        }

        public GameState Update(MouseState currentMouseState)
        {
            foreach (var button in buttons)
            {
                if (button.IsClicked(currentMouseState, previousMouseState))
                {
                    switch (button.Text)
                    {
                        case "Return To Menu":
                            return GameState.Menu;
                    }
                }
            }

            previousMouseState = currentMouseState;
            return GameState.Settings;
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.DrawString(font, "WASD to move", new Vector2(250, 150), Color.White);
            spriteBatch.DrawString(font, "Left Click to shoot/attack", new Vector2(200, 250), Color.White);
            spriteBatch.DrawString(font, "Esc to quit game without saving", new Vector2(200, 330), Color.White);
            spriteBatch.DrawString(font, "R to reload", new Vector2(200, 410), Color.White);
            spriteBatch.DrawString(font, "E to interact", new Vector2(200, 490), Color.White);

            foreach (var button in buttons)
            {
                button.Draw(spriteBatch);
            }
        }
    }
}
