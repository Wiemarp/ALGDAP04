using ALGDAP04.Collections;
using ALGDAP04.SocialMedia;

namespace ALGDAP04.Tests;

public class LruCacheTests
{
    [Fact]
    public void TryGetReturnsCachedPostAndReportsMissingPost()
    {
        var cache = new LruCache<int, Post>(2);
        var post = new Post(1, "Alice", "Hello!");
        cache.Put(post.Id, post);

        Assert.True(cache.TryGet(1, out var actual));
        Assert.Equal(post, actual);
        Assert.False(cache.TryGet(2, out _));
    }

    [Fact]
    public void AccessingPostMakesItRecentlyUsed()
    {
        var cache = new LruCache<int, Post>(2);
        cache.Put(1, new Post(1, "Alice", "First"));
        cache.Put(2, new Post(2, "Bob", "Second"));

        Assert.True(cache.TryGet(1, out _));
        cache.Put(3, new Post(3, "Charlie", "Third"));

        Assert.False(cache.TryGet(2, out _));
        Assert.True(cache.TryGet(1, out _));
        Assert.True(cache.TryGet(3, out _));
    }

    [Fact]
    public void UpdatingPostReplacesValueAndMakesItRecentlyUsed()
    {
        var cache = new LruCache<int, Post>(2);
        cache.Put(1, new Post(1, "Alice", "Original"));
        cache.Put(2, new Post(2, "Bob", "Second"));
        var updated = new Post(1, "Alice", "Updated");

        cache.Put(1, updated);
        cache.Put(3, new Post(3, "Charlie", "Third"));

        Assert.False(cache.TryGet(2, out _));
        Assert.True(cache.TryGet(1, out var actual));
        Assert.Equal(updated, actual);
        Assert.True(cache.TryGet(3, out _));
    }

    [Fact]
    public void CacheWorksWithOtherTypesAndCapacityOne()
    {
        var cache = new LruCache<string, int>(1);
        cache.Put("first", 10);
        cache.Put("second", 20);

        Assert.False(cache.TryGet("first", out _));
        Assert.True(cache.TryGet("second", out var value));
        Assert.Equal(20, value);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void CapacityMustBePositive(int capacity)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new LruCache<int, Post>(capacity));
    }
}
