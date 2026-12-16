using OpenTK.Graphics.OpenGL4;

namespace StratEngine.Resources
{
    public sealed class TextureArray : IAsset
    {
        public readonly int Handle;

        public readonly TextureArrayData Data;

        public TextureArray(TextureArrayData data)
        {
            GL.CreateTextures(TextureTarget.Texture2DArray, 1, out Handle);

            GL.TextureParameter(Handle, TextureParameterName.TextureWrapS, (int)TextureWrapMode.ClampToBorder);
            GL.TextureParameter(Handle, TextureParameterName.TextureWrapT, (int)TextureWrapMode.ClampToBorder);
            GL.TextureParameter(Handle, TextureParameterName.TextureMinFilter, (int)TextureMinFilter.Linear);
            GL.TextureParameter(Handle, TextureParameterName.TextureMagFilter, (int)TextureMagFilter.Linear);

            GL.TextureStorage3D(Handle, 1, SizedInternalFormat.Rgba8, data.Size.X, data.Size.Y, data.Datas.Length);

            for (int layer = 0; layer < data.Datas.Length; layer++)
            {
                GL.TextureSubImage3D(Handle, 0, 0, 0, layer, data.Size.X, data.Size.Y, 1, PixelFormat.Rgba, PixelType.UnsignedByte, data.Datas[layer]);
            }

            Data = data;
        }
    }
}
