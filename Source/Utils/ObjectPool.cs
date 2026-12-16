namespace StratEngine.Cores
{
    public sealed class ObjectPool<T>
    {
        public readonly T[] Buffer;
        public readonly int Length;

        private readonly Func<T> _createFunc;
        private readonly Action<T> _deleteFunc;

        private readonly Action<T> _onActivateFunc;
        private readonly Action<T> _onDeactivateFunc;

        private readonly Queue<int> _freeTByIndices;

        public ObjectPool(int length, Func<T> createFunc, Action<T> deleteFunc, Action<T> onActivateFunc, Action<T> onDeactivateFunc)
        {
            Length = length;
            Buffer = new T[length];

            _createFunc = createFunc;
            _deleteFunc = deleteFunc;

            _onActivateFunc = onActivateFunc;
            _onDeactivateFunc = onDeactivateFunc;

            _freeTByIndices = new Queue<int>(length);
        }

        public void Init()
        {
            for (int i = 0; i < Length; i++)
            {
                Buffer[i] = _createFunc.Invoke();

                _freeTByIndices.Enqueue(i);
            }
        }

        public void Deinit()
        {
            for (int i = 0; i < Length; i++)
            {
                _deleteFunc.Invoke(Buffer[i]);
            }

            _freeTByIndices.Clear();
        }

        public T Get()
        {
            var obj = Buffer[_freeTByIndices.Dequeue()];

            _onActivateFunc.Invoke(obj);

            return obj;
        }

        public void Free(T obj)
        {
            var index = Buffer.IndexOf(obj);
            _freeTByIndices.Enqueue(index);

            _onDeactivateFunc.Invoke(obj);
        }
    }
}
