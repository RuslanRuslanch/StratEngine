using OpenTK.Compute.OpenCL;
using OpenTK.Mathematics;
using StbImageSharp;

namespace StratEngine.Resources
{
    public sealed class TextureLoader : IAssetLoader<Texture>
    {
        public TextureLoader()
        {
            StbImage.stbi_set_flip_vertically_on_load(1);
        }

        public Texture Load(string filePath)
        {
            using (var stream = File.OpenRead(@filePath))
            {
                var image = ImageResult.FromStream(stream, ColorComponents.RedGreenBlueAlpha);
                var data = new TextureData();

                data.Size = new Vector2i(image.Width, image.Height);

                unsafe
                {
                    fixed (byte* pointer = image.Data)
                    {
                        data.Data = (IntPtr)pointer;
                    } 
                }

                return new Texture(data);
            }
        }
    }
}
