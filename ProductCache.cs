using Microsoft.Extensions.Caching.Memory;
using ShopApi.Data;
using ShopApi.Models;

namespace ShopApi.Services;

public class ProductCache(IMemoryCache cache, ShopRepository repository, IConfiguration config)
{
    private const string Key = "products";

    public IReadOnlyList<Product> GetAll() => cache.GetOrCreate(Key, entry =>
    {
        var seconds = config.GetValue("Cache:ProductsExpirySeconds", 60);
        entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(seconds);
        return repository.GetAll();
    })!;

    // Called after every write so readers do not keep seeing old data.
    public void Clear() => cache.Remove(Key);
}
