using StratEngine.Resources;

namespace StratEngine.Graphics
{
    public struct RenderBatch
    {
        public TextureArray TextureArray;
        public int ProgramHandle;
        public int TextureArrayLayer;
        public int InstanceCount;
        public int BaseInstanceId;
    }
}
