using System.Runtime.CompilerServices;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using StratEngine.Resources;

namespace StratEngine.Graphics
{
    public sealed class RenderSystem
    {
        public const int FrameDrawCallsCapacity = 1024;

        private readonly List<DrawCall> _allFrameDrawCalls;
        private readonly AbstractWindow _window;

        public readonly Camera Camera;

        private Mesh _spriteMesh;

        public RenderSystem(AbstractWindow window)
        {
            _window = window;
            _allFrameDrawCalls = new List<DrawCall>();

            Camera = new Camera(new CameraData());
        }

        public void SetSpriteMesh(Mesh mesh)
        {
            _spriteMesh = mesh;
        }

        public void Update(Vector2 windowSize)
        {
            Camera.Update(windowSize);
        }

        public void Clear()
        {
            GL.Enable(EnableCap.Texture2D);
            GL.Enable(EnableCap.CullFace);

            GL.Clear(ClearBufferMask.ColorBufferBit);
        }

        public void FillBackground(Color4 color)
        {
            GL.ClearColor(color);
        }

        public void Display()
        {
            _allFrameDrawCalls.Clear();
            _window.SwapBuffers();

            GL.Disable(EnableCap.Texture2D);
            GL.Disable(EnableCap.CullFace);
        }

        public void Render()
        {
            GL.BindVertexArray(_spriteMesh.VAO.Handle);

            foreach (var batch in _allFrameDrawCalls)
            {
                GL.UseProgram(batch.ProgramHandle);
                GL.ActiveTexture(TextureUnit.Texture0);
                GL.BindTexture(TextureTarget.Texture2DArray, batch.TextureArrayHandle);

                unsafe
                {
                    var modelMatrix = Unsafe.Read<Matrix4>(batch.MatrixPointer.ToPointer());

                    GL.ProgramUniformMatrix4(batch.ProgramHandle, ShaderProgram.UniformModelLocation, false, ref modelMatrix);
                }

                GL.ProgramUniformMatrix4(batch.ProgramHandle, ShaderProgram.UniformProjectionViewLocation, false, ref Camera.Data.ViewProjection);

                GL.ProgramUniform1(batch.ProgramHandle, ShaderProgram.UniformTextureArrayLayerLocation, batch.TextureArrayLayer);
                GL.ProgramUniform1(batch.ProgramHandle, ShaderProgram.UniformTextureArrayUnitLocation, 0);

                GL.DrawElements(PrimitiveType.Triangles, 6, DrawElementsType.UnsignedByte, IntPtr.Zero);

                GL.BindTexture(TextureTarget.Texture2DArray, 0);
                GL.UseProgram(0);
            }

            GL.BindVertexArray(0);
        }

        public void 

        public void Draw(DrawCall drawCall)
        {
            _allFrameDrawCalls.Add(drawCall);
        }

        public void Resize(ResizeEventArgs e)
        {
            GL.Viewport(0, 0, e.Width, e.Height);
        }
    }
}
