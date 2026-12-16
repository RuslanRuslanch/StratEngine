using OpenTK.Graphics.OpenGL4;

namespace StratEngine.Resources
{
    public sealed class ShaderProgram : IAsset
    {
        public const int UniformProjectionViewLocation = 2;
        public const int UniformModelLocation = 3;
        public const int UniformTextureArrayLayerLocation = 4;
        public const int UniformTextureArrayUnitLocation = 5;

        public readonly int Handle;

        public readonly ShaderProgramData Data;

        public ShaderProgram(ShaderProgramData data)
        {
            Handle = GL.CreateProgram();

            GL.AttachShader(Handle, data.FragmentShader.Handle);
            GL.AttachShader(Handle, data.VertexShader.Handle);

            GL.LinkProgram(Handle);

            Data = data;
        }
    }
}
