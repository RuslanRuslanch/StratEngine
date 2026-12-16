using OpenTK.Graphics.OpenGL4;

namespace StratEngine.Resources
{
    public sealed class ShaderProgramLoader : IAssetLoader<ShaderProgram>
    {
        private readonly ShaderLoader _shaderLoader;

        public ShaderProgramLoader(AssetSystem assetSystem)
        {
            _shaderLoader = new ShaderLoader();
        }

        public ShaderProgram Load(string filePath)
        {
            var shaderName = Path.GetFileNameWithoutExtension(filePath);
            var directoryName = Path.GetDirectoryName(filePath);

            var fragmentShader = _shaderLoader.Load($"{directoryName}\\{shaderName}.frag");
            var vertexShader = _shaderLoader.Load($"{directoryName}\\{shaderName}.vert");

            var shaderProgramData = new ShaderProgramData()
            {
                FragmentShader = fragmentShader,
                VertexShader = vertexShader,
            };

            var program = new ShaderProgram(shaderProgramData);

            GL.GetProgram(program.Handle, GetProgramParameterName.LinkStatus, out var errorCode);

            if (errorCode != (int)All.True)
            {
                GL.GetProgramInfoLog(program.Handle, out var log);

                throw new Exception($"Ошибка при линковки программы. Логи: {log}");
            }

            return program;
        }
    }
}
