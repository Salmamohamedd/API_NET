namespace Domain.Contracts
{
    public interface ICacheRepository
    {
        // Get => already cached [return data] => return response caching
        Task<string?> GetAsync(string key);
        // Set => no caching happened [first time to call endpoint] => apply caching
        Task SetAsync(string key, object value, TimeSpan duration);
    }
}
