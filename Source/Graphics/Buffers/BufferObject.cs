using System.Runtime.CompilerServices;
using OpenTK.Graphics.OpenGL4;

namespace StratEngine.Graphics
{
    public sealed class BufferObject
    {
        public readonly int Handle;

        public BufferObject()
        {
            GL.CreateBuffers(1, out Handle);
        }

        public void SetData(IntPtr data, int size, BufferUsageHint hint)
        {
            GL.NamedBufferData(Handle, size, data, hint);
        }

        public void SetSubData(IntPtr data, int size, int offset)
        {
            GL.NamedBufferSubData(Handle, offset, size, data);
        }

        public void SetData<T>(T[] data, BufferUsageHint hint) where T : unmanaged
        {
            GL.NamedBufferData(Handle, data.Length * Unsafe.SizeOf<T>(), data, hint);
        }

        public void SetSubData<T>(T[] data, int size, int offset) where T : unmanaged
        {
            GL.NamedBufferSubData(Handle, offset, size, data);
        }

        public IntPtr MapRange(int offset, int length, BufferAccessMask access)
        {
            return GL.MapNamedBufferRange(Handle, offset, length, access);
        }

        public IntPtr Map(BufferAccess access)
        {
            return GL.MapNamedBuffer(Handle, access);
        }

        public void Unmap()
        {
            GL.UnmapNamedBuffer(Handle);
        }
    }
}
