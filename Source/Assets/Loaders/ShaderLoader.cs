using OpenTK.Graphics.OpenGL4;

namespace StratEngine.Resources
{
    public sealed class ShaderLoader : IAssetLoader<Shader>
    {
        public Shader Load(string filePath)
        {
            var fileExtension = Path.GetExtension(filePath);

            var shaderType = GetShaderType(fileExtension);
            var shaderSourceCode = File.ReadAllText(filePath);

            var shaderData = new ShaderData()
            {
                Type = shaderType,
                Source = shaderSourceCode,
            };

            var shader = new Shader(shaderData);

            GL.GetShader(shader.Handle, ShaderParameter.CompileStatus, out var errorCode);

            if (errorCode != (int)All.True)
            {
                GL.GetShaderInfoLog(shader.Handle, out var log);

                throw new Exception($"Ошибка при компиляции {shader.Data.Type} шейдера. Логи: {log}");
            }

            return shader;
        }

        private ShaderType GetShaderType(string extension)
        {
            return extension switch
            {
                ".frag" => ShaderType.FragmentShader,
                ".vert" => ShaderType.VertexShader,
                _ => throw new NotImplementedException()
            };
        }
    }
}
