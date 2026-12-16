namespace StratEngine.Graphics
{
    public struct DrawCall
    {
        public IntPtr BoundsPointer;
        public IntPtr MatrixPointer;

        public int ProgramHandle;

        public int TextureArrayHandle;
        public int TextureArrayLayer;
    }
}
