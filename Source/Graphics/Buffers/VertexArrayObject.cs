using OpenTK.Graphics.OpenGL4;

namespace StratEngine.Graphics
{
    public sealed class VertexArrayObject
    {
        public readonly int Handle;

        public VertexArrayObject()
        {
            GL.CreateVertexArrays(1, out Handle);
        }

        public void BindIBO(BufferObject ibo)
        {
            GL.VertexArrayElementBuffer(Handle, ibo.Handle);
        }

        public void BindVBO(BufferObject vbo, int bindingIndex, int offset, int stride)
        {
            GL.VertexArrayVertexBuffer(Handle, bindingIndex, vbo.Handle, offset, stride);
        }

        public void SetAttribute(int attribIndex, int bindingIndex, int size, VertexAttribType type, bool normalized, int relativeOffset)
        {
            GL.EnableVertexArrayAttrib(Handle, attribIndex);
            GL.VertexArrayAttribFormat(Handle, attribIndex, size, type, normalized, relativeOffset);
            GL.VertexArrayAttribBinding(Handle, attribIndex, bindingIndex);
        }
    }
}
