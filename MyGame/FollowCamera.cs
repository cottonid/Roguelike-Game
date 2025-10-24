using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace MyGame
{
    public class FollowCamera // Camera class that follows the player's movements
    {
        private Vector2 position;
        private Vector2 mapSize;
        private Vector2 screenSize;

        public FollowCamera(Vector2 position, Vector2 mapSize, Vector2 screenSize)
        {
            this.position = position;
            this.mapSize = mapSize;
            this.screenSize = screenSize;
        }

        public void ResetPosition(Vector2 newPosition)
        {
            position = newPosition;
        }

        public Vector2 ScreenToWorld(Vector2 screenPosition)
        {
            return screenPosition - position;
        }

        public void Follow(Rectangle target)
        {
            // Calculate new camera position to center the target (player) on the screen
            Vector2 newPosition = new Vector2(
                -target.X + (screenSize.X / 2 - target.Width / 2),
                -target.Y + (screenSize.Y / 2 - target.Height / 2)
            );

            // Clamp the camera position to ensure it doesn't show areas outside the map
            newPosition.X = MathHelper.Clamp(newPosition.X, -mapSize.X + screenSize.X, 0);
            newPosition.Y = MathHelper.Clamp(newPosition.Y, -mapSize.Y + screenSize.Y, 0);

            position = newPosition;
        }

        public Matrix GetTransformMatrix()
        {
            // Create a transformation matrix that translates the view based on camera position
            return Matrix.CreateTranslation(new Vector3(position, 0));
        }

        public Vector2 Position
        {
            get { return position; }
        }
    }
}
