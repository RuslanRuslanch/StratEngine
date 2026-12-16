using OpenTK.Mathematics;

namespace StratEngine.Graphics
{
    public sealed class CameraData
    {
        public Matrix4 Projection;
        public Matrix4 View;
        public Matrix4 ViewProjection;

        public CameraData()
        {
            Projection = Matrix4.Identity;
            View = Matrix4.Identity;
            ViewProjection = Matrix4.Identity;
        }
    }
}
