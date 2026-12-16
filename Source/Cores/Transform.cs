using OpenTK.Mathematics;

namespace StratEngine.Cores
{
    public sealed class Transform
    {
        public Vector2 Position;

        public Transform(Vector2 position)
        {
            Position = position;
        }

        public Matrix4 GetMatrix()
        {
            return Matrix4.CreateTranslation(Position.X, Position.Y, 0.0f);
        }
    }
}
