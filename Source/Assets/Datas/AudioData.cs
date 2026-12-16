using OpenTK.Audio.OpenAL;

namespace StratEngine.Resources
{
    public struct AudioData
    {
        public IntPtr Data;
        public ALFormat Format;
        public int Size;
        public int Frequency;
    }
}
