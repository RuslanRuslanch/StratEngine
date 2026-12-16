using OpenTK.Windowing.Desktop;

namespace StratEngine
{
    public abstract class AbstractWindow : GameWindow
    {
        public readonly Core Core;

        protected AbstractWindow(GameWindowSettings gameSettings, NativeWindowSettings nativeSettings) : base(gameSettings, nativeSettings)
        {
            Core = new Core(this);
        }

        protected override void OnLoad()
        {
            base.OnLoad();

            Core.Init();
        }

        protected override void OnUnload()
        {
            base.OnUnload();

            Core.Deinit();
        }
    }
}
