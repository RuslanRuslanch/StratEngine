namespace StratEngine.Resources
{
    public interface IAssetLoader<T> where T : IAsset
    {
        public T Load(string filePath);
    }
}
