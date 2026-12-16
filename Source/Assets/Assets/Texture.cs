using OpenTK.Graphics.OpenGL4;

namespace StratEngine.Resources
{
    public sealed class Texture : IAsset
    {
        public readonly int Handle;

        public readonly TextureData Data;

        public Texture(TextureData data)
        {
            GL.CreateVertexArrays(1, out Handle);

            GL.TextureParameter(Handle, TextureParameterName.TextureWrapS, (int)TextureWrapMode.ClampToBorder);
            GL.TextureParameter(Handle, TextureParameterName.TextureWrapT, (int)TextureWrapMode.ClampToBorder);
            GL.TextureParameter(Handle, TextureParameterName.TextureMinFilter, (int)TextureMinFilter.Linear);
            GL.TextureParameter(Handle, TextureParameterName.TextureMagFilter, (int)TextureMagFilter.Linear);

            GL.TextureStorage2D(Handle, 1, SizedInternalFormat.Rgba8, data.Size.X, data.Size.Y);
            GL.TextureSubImage2D(Handle, 0, 0, 0, data.Size.X, data.Size.Y, PixelFormat.Rgba, PixelType.UnsignedByte, data.Data);

            Data = data;
        }
    }
}
