using OpenTK.Mathematics;

namespace StratEngine.Graphics
{
    public sealed class Camera
    {
        public const float ZNear = -10.0f;
        public const float ZFar = 10.0f;

        public readonly CameraData Data;

        public Vector2 Position;
        public float Zoom;

        public Camera(CameraData data)
        {
            Data = data;
            Position = Vector2.Zero;
            Zoom = 1.0f;
        }

        public void Update(Vector2 windowSize)
        {
            var position = new Vector3(Position.X, Position.Y, 0.0f);

            Data.Projection = Matrix4.CreateOrthographicOffCenter(0, windowSize.X, 0, windowSize.Y, ZNear, ZFar);
            Data.View = Matrix4.LookAt(position, position - Vector3.UnitZ, Vector3.UnitY);
            Data.ViewProjection = Data.View * Data.Projection;
        } 
    }
}
