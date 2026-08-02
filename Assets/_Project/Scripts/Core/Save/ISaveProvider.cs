namespace UnityEcosystem.Core.Save
{
    /// <summary>
    /// Interface for data saving/loading providers.
    /// Supports saving custom data classes.
    /// </summary>
    public interface ISaveProvider
    {
        void Save<T>(string key, T data) where T : class;
        T Load<T>(string key) where T : class;
        bool Exists(string key);
        void Delete(string key);
    }
}
