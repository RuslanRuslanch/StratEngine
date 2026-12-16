using OpenTK.Graphics.OpenGL4;

namespace StratEngine.Resources
{
    public sealed class Shader : IAsset
    {
        public readonly int Handle;

        public readonly ShaderData Data;

        public Shader(ShaderData data)
        {
            Handle = GL.CreateShader(data.Type);

            GL.ShaderSource(Handle, data.Source);
            GL.CompileShader(Handle);

            Data = data;
        }
    }
}
