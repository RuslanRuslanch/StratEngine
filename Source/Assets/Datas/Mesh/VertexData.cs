using OpenTK.Mathematics;

namespace StratEngine.Resources
{
    public struct VertexData
    {
        public const int VertexElementCount = 4;
        public const int VertexByteSize = VertexElementCount * sizeof(float);

        public Vector2 Position;
        public Vector2 UV;

        public VertexData(Vector2 position, Vector2 uv)
        {
            Position = position;
            UV = uv;
        }
    }
}
