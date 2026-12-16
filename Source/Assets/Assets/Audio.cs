using OpenTK.Audio.OpenAL;

namespace StratEngine.Resources
{
    public sealed class Audio : IAsset
    {
        public readonly int Handle;

        public readonly AudioData Data;

        public Audio(AudioData data)
        {
            Handle = AL.GenBuffer();

            AL.BufferData(Handle, data.Format, data.Data, data.Size, data.Frequency);

            Data = data;
        }
    }
}
