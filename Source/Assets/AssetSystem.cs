using OpenTK.Mathematics;

namespace StratEngine.Resources
{
    public sealed class AssetSystem
    {
        private readonly TextureLoader _textureLoader;
        private readonly ShaderProgramLoader _shaderProgramLoader;

        private readonly Dictionary<string, IAsset> _allLoadedAssets = new Dictionary<string, IAsset>();

        public AssetSystem()
        {
            _textureLoader = new TextureLoader();
            _shaderProgramLoader = new ShaderProgramLoader(this);
        }

        public T Get<T>(string name) where T : IAsset
        {
            if (!_allLoadedAssets.TryGetValue(name, out var asset))
            {
                throw new KeyNotFoundException($"Ресурс {name} не загружен");
            }

            return (T)asset;
        }

        public void LoadAll()
        {
            _allLoadedAssets.Add("sprite_mesh", CreateSpriteMesh());

            var filePaths = Directory.GetFiles(@"Assets\\", "*", SearchOption.AllDirectories);

            foreach (var filePath in filePaths)
            {
                Load<IAsset>(filePath);
            }
        }

        public void UnloadAll()
        {
            _allLoadedAssets.Clear();
        }

        public T Load<T>(string filePath) where T : IAsset
        {
            var fileName = Path.GetFileNameWithoutExtension(filePath);

            if (_allLoadedAssets.TryGetValue(fileName, out var asset))
            {
                return (T)asset;
            }

            var fileExtension = Path.GetExtension(filePath);

            asset = fileExtension switch
            {
                ".frag" => _shaderProgramLoader.Load(filePath),
                ".vert" => _shaderProgramLoader.Load(filePath),
                ".png" => _textureLoader.Load(filePath),
                ".jpg" => _textureLoader.Load(filePath),
                ".jpeg" => _textureLoader.Load(filePath),
                _ => throw new NotImplementedException($"Формат ассетов {fileExtension} не поддерживается"),
            };

            _allLoadedAssets.Add(fileName, asset);

            if (fileExtension == ".vert" || fileExtension == ".frag")
            {
                Console.WriteLine($"Загружена программа {fileName}");
            }
            else
            {
                Console.WriteLine($"Загружен ассет {fileName}{fileExtension}");
            }

            return (T)asset;
        }

        private Mesh CreateSpriteMesh()
        {
            var vertices = new VertexData[4]
            {
                new VertexData(Vector2.Zero, Vector2.Zero),
                new VertexData(Vector2.UnitX, Vector2.UnitX),
                new VertexData(Vector2.UnitY, Vector2.UnitY),
                new VertexData(Vector2.One, Vector2.One),
            };

            var indices = new byte[6]
            {
                0, 1, 2,
                1, 3, 2, 
            };

            var meshData = new MeshData(vertices, indices);

            return new Mesh(meshData);
        }
    }
}
