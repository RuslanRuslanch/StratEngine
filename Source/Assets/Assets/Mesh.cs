using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using StratEngine.Graphics;

namespace StratEngine.Resources
{
    public sealed class Mesh : IAsset
    {
        public const int PositionLocation = 0;
        public const int UVLocation = 1;

        public readonly MeshData Data;

        public readonly VertexArrayObject VAO;
        public readonly BufferObject VBO;
        public readonly BufferObject IBO;

        public Mesh(MeshData data)
        {
            Data = data;

            VAO = new VertexArrayObject();
            VBO = new BufferObject();
            IBO = new BufferObject();

            VBO.SetData<float>(Data.Compressed, BufferUsageHint.StaticDraw);
            IBO.SetData<byte>(Data.Indices, BufferUsageHint.StaticDraw);

            VAO.BindIBO(IBO);
            VAO.BindVBO(VBO, 0, 0, VertexData.VertexByteSize);

            VAO.SetAttribute(PositionLocation, 0, 2, VertexAttribType.Float, false, 0);
            VAO.SetAttribute(UVLocation, 0, 2, VertexAttribType.Float, false, Vector2.SizeInBytes);
        }
    }
}
