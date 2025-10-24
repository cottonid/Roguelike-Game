using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;

namespace MyGame
{
    public class MenuState
    {
        private List<Button> buttons;
        private MouseState previousMouseState;
        private SpriteFont font;
        private Vector2 gameTitlePosition;
        private string gameTitle = "Into The Dungeon";

        public MenuState(Texture2D startButtonTexture, Texture2D settingsButtonTexture, Texture2D quitButtonTexture, SpriteFont font)
        {
            this.font = font;

            buttons = new List<Button>
            {
                new Button(startButtonTexture, font, "Start", new Rectangle(50, 200, startButtonTexture.Width, startButtonTexture.Height), Color.Black),
                new Button(settingsButtonTexture, font, "Controls", new Rectangle(50, 270, settingsButtonTexture.Width, settingsButtonTexture.Height), Color.Black),
                new Button(quitButtonTexture, font, "Quit", new Rectangle(50, 340, quitButtonTexture.Width, quitButtonTexture.Height), Color.Black)
            };
        }

        public GameState Update(MouseState currentMouseState)
        {
            foreach (var button in buttons)
            {
                if (button.IsClicked(currentMouseState, previousMouseState)) // Checks if the button is clicked and which button is clicked, switching the game state accordingly
                {
                    switch (button.Text)
                    {
                        case "Start":
                            return GameState.Start;
                        case "Controls":
                            return GameState.Settings;
                        case "Quit":
                            return GameState.Quit;
                    }
                }
            }

            previousMouseState = currentMouseState;
            return GameState.Menu;
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            gameTitlePosition = new Vector2(50, 100);

            spriteBatch.DrawString(font, gameTitle, gameTitlePosition, Color.White, 0, Vector2.Zero, 2.0f, SpriteEffects.None, 0);

            foreach (var button in buttons)
            {
                button.Draw(spriteBatch);
            }
        }
    }
}
