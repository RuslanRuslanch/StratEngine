namespace StratEngine.Resources
{
    public struct MeshData
    {
        public VertexData[] Vertices;
        public byte[] Indices;
        public float[] Compressed;

        public MeshData(VertexData[] vertices, byte[] indices)
        {
            Vertices = vertices;
            Indices = indices;
            Compressed = new float[Vertices.Length * VertexData.VertexElementCount];

            Compress();
        }

        public void Compress()
        {
            for (int i = 0; i < Vertices.Length; i++)
            {
                var index = i * VertexData.VertexElementCount;

                Compressed[index + 0] = Vertices[i].Position.X;
                Compressed[index + 1] = Vertices[i].Position.Y;
                Compressed[index + 2] = Vertices[i].UV.X;
                Compressed[index + 3] = Vertices[i].UV.Y;
            }
        }
    }
}
