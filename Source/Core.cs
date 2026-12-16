using System.Runtime.InteropServices;
using OpenTK.Mathematics;
using StratEngine.Audios;
using StratEngine.Graphics;
using StratEngine.Resources;

namespace StratEngine
{
    public sealed class Core
    {
        public readonly AbstractWindow Window;

        public readonly AudioSystem AudioSystem;
        public readonly AssetSystem AssetSystem;
        public readonly RenderSystem RenderSystem;
        public readonly NavigationSystem NavigationSystem;

        public Core(AbstractWindow window)
        {
            Window = window;

            AudioSystem = new AudioSystem();
            AssetSystem = new AssetSystem();
            RenderSystem = new RenderSystem(window);
            NavigationSystem = new NavigationSystem();
        }

        public void Init()
        {
            AssetSystem.LoadAll();
        }

        public void Deinit()
        {
            AssetSystem.UnloadAll();
        }
    }
}
